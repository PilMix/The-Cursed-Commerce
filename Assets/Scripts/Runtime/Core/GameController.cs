using System;
using System.Collections.Generic;
using CursedCommerce.Config;
using CursedCommerce.DayCycle;
using CursedCommerce.Interface;
using CursedCommerce.Trading;
using CursedCommerce.Views;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CursedCommerce.Core
{
    /// <summary>
    /// Chef d'orchestre de la scène de jeu : état de la partie, horloge, sauvegarde en début de journée,
    /// écrans de pause / nuit / fin, conditions de défaite et de victoire.
    /// </summary>
    public class GameController : MonoBehaviour
    {
        [Header("Réglages")]
        [Tooltip("Configuration du jeu (pointe vers tous les réglages et les textes).")]
        [SerializeField] private GameConfig config;

        [Header("Références de la scène")]
        [SerializeField] private ViewManager viewManager;
        [SerializeField] private HudView hud;
        [SerializeField] private ServiceScreen serviceScreen;
        [SerializeField] private EndScreen endScreen;
        [SerializeField] private DayReportScreen dayReportScreen;

        [Tooltip("Écran des pages d'histoire (intro, début de mois, fin).")]
        [SerializeField] private StoryScreen storyScreen;

        [Tooltip("Campagne : mois (saisons), événements du jour (facultatif).")]
        [SerializeField] private Campaign.CampaignDirector campaignDirector;

        [Header("Tests")]
        [Tooltip("Multiplie la vitesse de l'horloge pour tester plus vite (1 = vitesse normale). " +
                 "Remettre à 1 avant de juger le rythme du jeu.")]
        [Range(1f, 60f)] [SerializeField] private float debugClockSpeed = 1f;

        /// <summary>État de la partie en cours.</summary>
        public RunState State { get; private set; }

        /// <summary>Horloge de la journée en cours.</summary>
        public DayClock Clock { get; private set; }

        public GameConfig Config => config;

        /// <summary>Ce qui s'est passé aujourd'hui (bilan du soir, demande observée).</summary>
        public DayReport Report { get; } = new DayReport();

        /// <summary>Difficulté de la partie en cours (choisie sur la page d'accueil).</summary>
        public DifficultyProfile Difficulty => State != null ? config.FindDifficulty(State.difficultyId) : config.difficulty;

        /// <summary>La partie (ou la journée) est-elle terminée (écran de fin affiché) ?</summary>
        public bool IsRunEnded => runEnded;

        /// <summary>
        /// Indique si la boutique est vide (fin de la fermeture de midi / du soir).
        /// Branché par le système de clients ; vide par défaut tant qu'il n'existe pas.
        /// </summary>
        public Func<bool> IsShopEmpty { get; set; } = () => true;

        /// <summary>Déclenché au début de chaque journée (après la sauvegarde).</summary>
        public event Action DayStarted;

        private bool runEnded;
        private bool waitingForStory;
        private int lastHealth;

        private void Start()
        {
            State = GameSession.CreateStartState(config);
            lastHealth = State.health;
            GameSession.RequestContinue(); // un « Reprendre » ultérieur rechargera la sauvegarde du jour

            Clock = new DayClock(config.daySchedule);
            Clock.PhaseChanged += OnPhaseChanged;

            serviceScreen.Hide();
            endScreen.Hide();
            if (dayReportScreen != null) dayReportScreen.Hide();
            BeginDay();
        }

        private void Update()
        {
            UpdateAmbience();
            if (runEnded) return;

            if (!InCombat && !ClockPaused && !waitingForStory) Clock.Tick(Time.deltaTime * debugClockSpeed, IsShopEmpty());
            if (State.health < lastHealth)
            {
                hud.FlashDamage();
                AudioManager.Play(a => a.hurt);
            }
            lastHealth = State.health;
            CheckDefeat();
            if (campaignDirector != null) hud.ObjectiveLine = campaignDirector.ObjectiveHudText();
            hud.Refresh(State, Clock, config.texts);
        }

        /// <summary>Multiplicateur du loyer selon la difficulté.</summary>
        public float RentMultiplier => Difficulty != null ? Difficulty.rentMultiplier : 1f;

        /// <summary>Amélioration de boutique possédée de cet effet, ou null.</summary>
        public Upgrades.ShopUpgradeDefinition OwnedUpgrade(Upgrades.ShopUpgradeKind kind)
        {
            return Upgrades.UpgradeRules.Owned(State, config.shopUpgrades, kind);
        }

        /// <summary>Le vendeur est blessé : dégâts réduits par le comptoir blindé (le HUD joue le son et le voile rouge).</summary>
        public void Hurt(int amount, DamageSource source)
        {
            float scale = Difficulty != null ? Difficulty.damageTakenMultiplier : 1f;
            int scaled = Mathf.Max(1, Mathf.RoundToInt(amount * scale));
            State.TakeDamage(Upgrades.UpgradeRules.ReducedDamage(scaled, OwnedUpgrade(Upgrades.ShopUpgradeKind.ArmoredCounter)), source);
            Hurted?.Invoke();
        }

        /// <summary>Ajoute une créature au bestiaire du carnet (première rencontre).</summary>
        public void LearnCreature(Customers.CustomerTypeDefinition type, System.Collections.Generic.IEnumerable<Customers.TellDefinition> tells = null)
        {
            if (type == null || string.IsNullOrEmpty(type.bestiaryName)) return;
            ConfirmTells(type, tells);
            string id = type.name;
            if (State.knownCreatureIds.Contains(id)) return;
            State.knownCreatureIds.Add(id);
            ShowMessage(string.Format(config.texts.journalNewCreatureFormat, type.bestiaryName));
        }

        /// <summary>
        /// Bestiaire : les indices vus sur une créature identifiée (abattue, photographiée) sont confirmés et notés.
        /// </summary>
        public void ConfirmTells(Customers.CustomerTypeDefinition type, System.Collections.Generic.IEnumerable<Customers.TellDefinition> tells)
        {
            if (type == null || tells == null) return;
            foreach (Customers.TellDefinition tell in tells)
            {
                if (tell == null) continue;
                string key = type.name + "|" + tell.name;
                if (!State.confirmedTells.Contains(key)) State.confirmedTells.Add(key);
            }
        }

        /// <summary>Ajoute la prochaine lettre d'Armand au carnet (renvoie false s'il n'en reste plus).</summary>
        public bool FindNextLetter()
        {
            Campaign.LetterDefinition letter = config.campaign != null ? config.campaign.NextLetter(State) : null;
            if (letter == null) return false;
            State.foundLetterIds.Add(letter.Id);
            ShowMessage(string.Format(config.texts.letterFoundFormat, letter.title));
            return true;
        }

        /// <summary>Résumé de la journée en cours (page du registre ; aussi utilisé pour la page « aujourd'hui »).</summary>
        public DayRecord BuildDayRecord()
        {
            DayRecord record = Report.ToRecord(State);
            if (campaignDirector != null)
            {
                record.seasonName = campaignDirector.CurrentSeason != null ? campaignDirector.CurrentSeason.displayName : null;
                record.eventName = campaignDirector.TodayEvent != null ? campaignDirector.TodayEvent.displayName : null;
                record.rumorName = campaignDirector.TodayRumor != null ? campaignDirector.TodayRumor.displayName : null;
                record.rumorText = campaignDirector.TodayRumor != null ? campaignDirector.TodayRumor.text : null;
                record.objectiveText = campaignDirector.TodayObjective != null ? campaignDirector.TodayObjective.Text : null;
            }
            record.objectiveDone = State.objectiveDone;
            return record;
        }

        /// <summary>Registre : une créature (ou un boss) de plus abattue.</summary>
        public void CountKill(string id) => RunState.Increment(State.killCounts, id);

        /// <summary>Registre : visite d'un client régulier (comptée une fois par jour).</summary>
        public void MeetRegular(Customers.RegularCustomerDefinition regular)
        {
            if (regular == null || lastRegularMet == regular.Id + "@" + State.day) return;
            lastRegularMet = regular.Id + "@" + State.day;
            RunState.Increment(State.regularVisits, regular.Id);
        }

        private string lastRegularMet;

        /// <summary>Note une visite de client régulier dans le carnet (une fois par visite).</summary>
        public void NoteRegular(string name, string line)
        {
            string note = string.Format(config.texts.regularNoteFormat, State.day, name, line);
            if (!State.regularNotes.Contains(note)) State.regularNotes.Add(note);
        }

        /// <summary>Demande une secousse d'écran (hurlement…).</summary>
        public void RequestShake(float amplitude) => ShakeRequested?.Invoke(amplitude);

        public event Action<float> ShakeRequested;

        /// <summary>Déclenché quand le vendeur est blessé (secousse d'écran, sursaut…).</summary>
        public event Action Hurted;

        /// <summary>Message temporaire à l'écran (amende, prime, attaque…).</summary>
        public void ShowMessage(string text)
        {
            hud.ShowMessage(text);
        }

        /// <summary>
        /// La boutique est-elle « active » (ouverte ou en fermeture) ? Faux pendant la pause, la nuit et après la fin.
        /// </summary>
        public bool IsShopActive => !runEnded && !InCombat && Clock != null && Clock.Phase != DayPhase.LunchBreak && Clock.Phase != DayPhase.Night;

        /// <summary>Un combat en QTE est en cours : le temps de la boutique est suspendu.</summary>
        public bool InCombat { get; set; }

        /// <summary>Horloge arrêtée (tutoriel) : les clients bougent, mais l'heure n'avance pas.</summary>
        public bool ClockPaused { get; set; }

        /// <summary>Campagne en cours (saison, événement du jour), ou null.</summary>
        public Campaign.CampaignDirector CampaignDirector => campaignDirector;

        /// <summary>
        /// Durée de la partie en jours (campagne : nombre de mois × jours par mois ; sinon « Journée > jours pour gagner »).
        /// Sert aussi de repère à la progression de la difficulté (clients, entités, indices…).
        /// </summary>
        public int TotalDays => config.campaign != null && config.campaign.months.Count > 0
            ? config.campaign.TotalDays(config.economy.daysPerMonth)
            : config.daySchedule.daysToWin;

        /// <summary>Début de journée : sauvegarde puis ouverture à 8h.</summary>
        private void BeginDay()
        {
            if (campaignDirector != null) campaignDirector.PrepareDay(State); // événement du jour, avant la sauvegarde
            List<Campaign.StoryPage> story = StoryForToday();
            SaveSystem.Save(State);
            Report.Reset(State.money, State.trust, State.reputation);

            if (story.Count > 0 && storyScreen != null)
            {
                // Histoire d'abord (horloge à l'arrêt), puis ouverture de la boutique.
                waitingForStory = true;
                storyScreen.Show(story, config.texts, () =>
                {
                    waitingForStory = false;
                    OpenShop();
                });
                return;
            }
            OpenShop();
        }

        /// <summary>
        /// Pages d'histoire à montrer ce matin : l'intro au premier jour, puis celles du mois au premier jour de chaque
        /// mois (une seule fois, jamais en mode infini après le premier tour). Marque ces pages comme vues.
        /// </summary>
        private List<Campaign.StoryPage> StoryForToday()
        {
            var pages = new List<Campaign.StoryPage>();
            Campaign.CampaignDefinition campaign = config.campaign;
            if (campaign == null || campaign.months.Count == 0) return pages;
            int dpm = Mathf.Max(1, config.economy.daysPerMonth);
            int month = (State.day - 1) / dpm + 1;
            if (State.storyMonthShown >= month || month > campaign.months.Count) return pages;
            if (State.storyMonthShown == 0) pages.AddRange(campaign.introPages);
            Campaign.SeasonDefinition season = campaign.SeasonFor(State.day, dpm);
            if (season != null) pages.AddRange(season.storyPages);
            State.storyMonthShown = month;
            return pages;
        }

        /// <summary>Ouverture de la boutique à 8h.</summary>
        private void OpenShop()
        {
            viewManager.AllowManualSwitch = true;
            Clock.StartDay();
            if (campaignDirector != null)
            {
                campaignDirector.ApplyDay(State);
                hud.SeasonName = campaignDirector.CurrentSeason != null ? campaignDirector.CurrentSeason.displayName : null;
            }
            RefreshMusic();
            DayStarted?.Invoke();
        }

        /// <summary>
        /// Ambiances en boucle : horloge de la boutique ouverte, grésillement pendant une panne, battement de cœur
        /// quand les PV sont bas. Tout s'arrête en pause (menu), à la fin de la partie et hors des heures d'ouverture.
        /// </summary>
        private void UpdateAmbience()
        {
            AudioManager audio = AudioManager.Instance;
            if (audio == null || audio.Config == null) return;
            AudioConfig sounds = audio.Config;
            bool running = !runEnded && Time.timeScale > 0f && State != null;
            bool shopOpen = running && IsShopActive;
            bool outage = shopOpen && campaignDirector != null && campaignDirector.TodayEvent != null &&
                          campaignDirector.TodayEvent.kind == Campaign.DayEventKind.PowerOutage;
            bool lowHealth = running && State.maxHealth > 0 && State.health > 0 && (IsShopActive || InCombat) &&
                             State.health * 100 < State.maxHealth * sounds.heartbeatBelowHealthPercent;

            AudioManager.Loop(a => a.shopAmbience, shopOpen && !InCombat, sounds.shopAmbienceVolume);
            AudioManager.Loop(a => a.powerHum, outage, sounds.powerHumVolume);
            AudioManager.Loop(a => a.heartbeat, lowHealth, sounds.heartbeatVolume);
        }

        /// <summary>Musique selon le moment de la journée (boutique ouverte = jour, pause et nuit = nuit).</summary>
        public void RefreshMusic()
        {
            bool open = Clock != null && (Clock.Phase == DayPhase.Morning || Clock.Phase == DayPhase.Afternoon
                                          || Clock.Phase == DayPhase.MorningClosing || Clock.Phase == DayPhase.AfternoonClosing);
            // La saison peut avoir ses propres musiques ; sinon, celles de Audio.asset.
            Campaign.SeasonDefinition season = campaignDirector != null ? campaignDirector.CurrentSeason : null;
            AudioClip seasonMusic = season == null ? null : open ? season.dayMusic : season.nightMusic;
            AudioManager.Music(a => seasonMusic != null ? seasonMusic : open ? a.dayMusic : a.nightMusic);
        }

        private void OnPhaseChanged(DayPhase phase)
        {
            RefreshMusic();
            if (runEnded) return;
            if (phase == DayPhase.LunchBreak) EnterLunchBreak();
            else if (phase == DayPhase.Night) EnterNight();
        }

        private void EnterLunchBreak()
        {
            LockOnShopView();
            GameTexts texts = config.texts;
            int daysUntil = ShopServices.DaysUntilRent(State.day, config.economy);
            string info = string.Format(texts.rentUpcomingFormat,
                ShopServices.RentAmount(State.day + daysUntil, config.economy, RentMultiplier), daysUntil);
            serviceScreen.Open(State, config, texts.lunchBreakTitle, info, texts.resumeAfternoon, () =>
            {
                serviceScreen.Hide();
                viewManager.AllowManualSwitch = true;
                Clock.ResumeAfternoon();
            });
        }

        private void EnterNight()
        {
            LockOnShopView();

            // Objectif du jour vérifié avant les charges et le loyer.
            string objectiveLine = campaignDirector != null ? campaignDirector.CheckObjectiveAtNight(Report) : null;

            // Événement : visite de la police (amende avant le loyer).
            string policeLine = campaignDirector != null ? campaignDirector.OnNightStart(State, Report) : null;

            // Pièces anciennes du fantôme : elles tombent en poussière.
            string dustLine = null;
            if (State.vanishingCoins > 0)
            {
                State.AddMoney(-State.vanishingCoins);
                dustLine = string.Format(config.texts.vanishingCoinsFormat, State.vanishingCoins);
                State.vanishingCoins = 0;
            }

            // Charges du soir (électricité, chauffage…).
            int charges = ShopServices.DailyCharges(State.day, config.economy);
            if (charges > 0)
            {
                State.AddMoney(-charges);
                Report.RecordCharges(charges);
            }

            // Amendes impayées ou loyer impossible à régler : faillite.
            if (State.money < 0 || !ShopServices.TryPayRentIfDue(State, config.economy, out bool rentWasDue, RentMultiplier))
            {
                EndRun(RunEnding.NoMoneyLeft);
                return;
            }
            if (rentWasDue) Report.RecordRent(ShopServices.RentAmount(State.day, config.economy, RentMultiplier));

            // Registre : la page de la journée est écrite (une seule par jour, même si la journée a été rejouée).
            State.history.RemoveAll(r => r.day == State.day);
            State.history.Add(BuildDayRecord());

            // Objets maudits en stock : ils tourmentent le vendeur pendant la nuit.
            int curseDamage = StockService.NightCurseDamage(State, config.itemCatalog);
            if (curseDamage > 0)
            {
                State.TakeDamage(curseDamage, DamageSource.Attack);
                if (State.IsDead)
                {
                    EndRun(RunEnding.Died);
                    return;
                }
            }

            if (!State.infinite && State.day >= TotalDays)
            {
                GameSettings.InfiniteUnlocked = true; // la campagne terminée débloque le mode infini
                EndRun(RunEnding.Victory);
                return;
            }

            GameTexts texts = config.texts;
            int daysUntilNextRent = rentWasDue
                ? config.economy.rentIntervalDays
                : ShopServices.DaysUntilRent(State.day, config.economy);
            string info = string.Format(texts.rentUpcomingFormat, ShopServices.RentAmount(State.day + daysUntilNextRent, config.economy, RentMultiplier), daysUntilNextRent);
            if (rentWasDue) info = string.Format(texts.rentPaidFormat, ShopServices.RentAmount(State.day, config.economy, RentMultiplier)) + "\n" + info;
            if (curseDamage > 0) info += "\n" + string.Format(texts.curseNightFormat, curseDamage);
            if (!string.IsNullOrEmpty(policeLine)) info += "\n" + policeLine;
            if (!string.IsNullOrEmpty(dustLine)) info += "\n" + dustLine;
            if (!string.IsNullOrEmpty(objectiveLine)) info += "\n" + objectiveLine;
            if (campaignDirector != null)
            {
                string orders = campaignDirector.OrdersLine(State);
                if (!string.IsNullOrEmpty(orders)) info += "\n" + orders;
            }

            // Objets maudits gardés cette nuit : ils attirent plus d'entités demain.
            int entityBonus = StockService.CursedEntityBonus(State, config.itemCatalog);
            if (entityBonus > 0) info += "\n" + string.Format(texts.curseEntitiesFormat, entityBonus);

            System.Action openNight = () => serviceScreen.Open(State, config, string.Format(texts.nightTitleFormat, State.day), info,
                string.Format(texts.sleepFormat, State.day + 1), () =>
                {
                    serviceScreen.Hide();
                    State.entityBonusPercent = StockService.CursedEntityBonus(State, config.itemCatalog);
                    State.day++;
                    BeginDay();
                }, showWholesaler: true);

            // D'abord le bilan de la journée, puis l'écran de nuit.
            if (dayReportScreen == null)
            {
                openNight();
                return;
            }
            dayReportScreen.Show(Report, State, texts, () =>
            {
                dayReportScreen.Hide();
                openNight();
            });
        }

        private void CheckDefeat()
        {
            if (State.IsDead)
            {
                EndRun(State.lastDamageSource == DamageSource.Commission ? RunEnding.CommissionFailed : RunEnding.Died);
            }
            else if (config.economy.lowReputationLosesDay && State.reputation <= config.economy.reputationDefeatThreshold)
            {
                EndRun(RunEnding.ShopDeserted);
            }
        }

        /// <summary>Termine la partie (ou la journée) et affiche l'écran de fin correspondant.</summary>
        public void EndRun(RunEnding ending)
        {
            if (runEnded) return;
            runEnded = true;
            LockOnShopView();
            serviceScreen.Hide();
            if (dayReportScreen != null) dayReportScreen.Hide();
            hud.Refresh(State, Clock, config.texts);

            GameTexts texts = config.texts;
            if (ending == RunEnding.Victory)
            {
                SaveSystem.Delete();
                Campaign.EndingDefinition ending2 = config.campaign != null ? config.campaign.PickEnding(State) : null;
                EndingText screenText = ending2 != null ? ending2.screen : texts.victory;
                System.Action showVictory = () => endScreen.Show(screenText, texts.backToMenu, LoadMainMenu);
                var pages = ending2 != null ? ending2.pages : (config.campaign != null ? config.campaign.endingPages : null);
                if (storyScreen != null && pages != null) storyScreen.Show(pages, texts, showVictory);
                else showVictory();
                return;
            }

            // Défaite : on peut reprendre au début de la journée en cours (sauvegarde du matin).
            EndingText shown = EndingFor(ending, texts);
            if (State.infinite)
            {
                shown = new EndingText(shown.title, shown.message + "\n" + string.Format(texts.infiniteScoreFormat, State.day - 1));
            }
            endScreen.Show(shown, string.Format(texts.retryDayFormat, State.day), RetryDay, texts.backToMenu, LoadMainMenu);
        }

        private static EndingText EndingFor(RunEnding ending, GameTexts texts)
        {
            switch (ending)
            {
                case RunEnding.NoMoneyLeft: return texts.noMoneyLeft;
                case RunEnding.CommissionFailed: return texts.commissionFailed;
                case RunEnding.ShopDeserted: return texts.shopDeserted;
                case RunEnding.Victory: return texts.victory;
                default: return texts.died;
            }
        }

        private void LockOnShopView()
        {
            viewManager.SwitchTo(ViewId.Shop);
            viewManager.AllowManualSwitch = false;
        }

        private void RetryDay()
        {
            GameSession.RequestContinue();
            SceneManager.LoadScene(config.gameScene);
        }

        private void LoadMainMenu()
        {
            SceneManager.LoadScene(config.mainMenuScene);
        }

        private void OnValidate()
        {
            if (config == null) Debug.LogWarning($"[{name}] GameController : configuration du jeu non assignée.", this);
        }
    }
}
