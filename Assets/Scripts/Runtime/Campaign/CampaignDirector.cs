using CursedCommerce.Config;
using CursedCommerce.Core;
using CursedCommerce.Items;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

namespace CursedCommerce.Campaign
{
    /// <summary>
    /// Applique la campagne à la journée : mois en cours (décor, lumière, règles spéciales), événement du jour
    /// (tiré au matin, gardé dans la sauvegarde), effets des événements (livraison, panne, police, nuit sanglante).
    /// </summary>
    public class CampaignDirector : MonoBehaviour
    {
        [Header("Références")]
        [SerializeField] private GameController game;

        [Tooltip("Lumière globale 2D de la scène (ambiance des saisons, panne de courant).")]
        [SerializeField] private Light2D globalLight;

        [Tooltip("Intensité normale de la lumière de la boutique (1 = neutre, plus = pièce plus claire). " +
                 "Une panne de courant la multiplie par l'intensité de l'événement.")]
        [Range(0.5f, 2f)] [SerializeField] private float baseLightIntensity = 1.3f;

        [Tooltip("Tilemap du sol de la boutique (décor des saisons).")]
        [SerializeField] private Tilemap floorMap;

        [Tooltip("Tilemap des murs de la boutique.")]
        [SerializeField] private Tilemap wallMap;

        [Tooltip("Tuile de sol d'origine (remplacée par celle du mois).")]
        [SerializeField] private TileBase baseFloorTile;

        [Tooltip("Tuile de mur d'origine (remplacée par celle du mois).")]
        [SerializeField] private TileBase baseWallTile;

        private TileBase currentFloor;
        private TileBase currentWall;
        private string pendingDeliveryMessage;
        private bool trendsChanged;

        /// <summary>Mois (saison) du jour en cours, ou null s'il n'y a pas de campagne.</summary>
        public SeasonDefinition CurrentSeason { get; private set; }

        /// <summary>Événement du jour, ou null.</summary>
        public DayEventDefinition TodayEvent { get; private set; }

        /// <summary>Rumeur du jour (règle temporaire), ou null.</summary>
        public DailyRumorDefinition TodayRumor { get; private set; }

        /// <summary>Objectif du jour, ou null.</summary>
        public DailyObjectiveDefinition TodayObjective { get; private set; }

        /// <summary>Progression d'un objectif de journée (vente, rachat, créature abattue…).</summary>
        public void Progress(ObjectiveKind kind, int amount = 1)
        {
            RunState state = game.State;
            if (TodayObjective == null || state.objectiveDone || TodayObjective.kind != kind || TodayObjective.CheckedAtNight) return;
            state.objectiveProgress += amount;
            if (state.objectiveProgress >= TodayObjective.target) Complete(state);
        }

        /// <summary>Le soir : objectifs vérifiés à la fermeture (gain du jour, aucun innocent abattu). Renvoie une ligne pour la nuit.</summary>
        public string CheckObjectiveAtNight(DayReport report)
        {
            RunState state = game.State;
            if (TodayObjective == null) return null;
            if (!state.objectiveDone && TodayObjective.CheckedAtNight)
            {
                bool ok = TodayObjective.kind == ObjectiveKind.EarnMoney
                    ? report.Net(state.money) >= TodayObjective.target
                    : report.InnocentsKilled == 0;
                if (ok) Complete(state);
            }
            GameTexts texts = game.Config.texts;
            return state.objectiveDone
                ? string.Format(texts.objectiveNightDoneFormat, TodayObjective.Text)
                : string.Format(texts.objectiveNightFailedFormat, TodayObjective.Text);
        }

        private void Complete(RunState state)
        {
            state.objectiveDone = true;
            CursedCommerce.Core.AudioManager.Play(a => a.objectiveDone);
            state.AddMoney(TodayObjective.rewardMoney);
            state.ChangeReputation(TodayObjective.rewardReputation);
            game.ShowMessage(string.Format(game.Config.texts.objectiveDoneFormat, ObjectiveRewardText(TodayObjective)));
        }

        public string ObjectiveRewardText(DailyObjectiveDefinition objective)
        {
            return string.Format(game.Config.texts.objectiveRewardFormat, objective.rewardMoney, objective.rewardReputation);
        }

        /// <summary>Texte de l'objectif pour le HUD (avec la progression), ou null.</summary>
        public string ObjectiveHudText()
        {
            RunState state = game.State;
            if (TodayObjective == null || state == null) return null;
            if (state.objectiveDone) return string.Format(game.Config.texts.objectiveHudDoneFormat, TodayObjective.Text);
            return TodayObjective.CheckedAtNight
                ? string.Format(game.Config.texts.objectiveHudNightFormat, TodayObjective.Text)
                : string.Format(game.Config.texts.objectiveHudFormat, TodayObjective.Text, state.objectiveProgress, TodayObjective.target);
        }

        /// <summary>Boss qui viendra ce soir, ou null.</summary>
        public Combat.BossDefinition TodayBoss { get; private set; }

        /// <summary>Puissance du boss de ce soir (semaine du mois, forme finale).</summary>
        public Combat.BossStrength TodayBossStrength { get; private set; }

        private CampaignDefinition Campaign => game.Config.campaign;
        private int DaysPerMonth => game.Config.economy.daysPerMonth;

        /// <summary>Points de % d'entités en plus aujourd'hui (mois + nuit sanglante + tours du mode infini).</summary>
        public int EntityPercentBonus
        {
            get
            {
                int bonus = CurrentSeason != null ? CurrentSeason.entityPercentBonus : 0;
                if (TodayEvent != null && TodayEvent.kind == DayEventKind.BloodyNight) bonus += TodayEvent.entityPercentBonus;
                if (TodayRumor != null && TodayRumor.entityBonusOnlyFor == null) bonus += TodayRumor.entityPercentBonus;
                if (Campaign != null && game.State != null && game.State.infinite)
                {
                    bonus += Campaign.Loop(game.State.day, DaysPerMonth) * Campaign.infiniteEntityBonusPerLoop;
                }
                return bonus;
            }
        }

        public float CustomerMultiplier => (CurrentSeason != null ? CurrentSeason.customerMultiplier : 1f)
                                           * (TodayRumor != null ? TodayRumor.customerMultiplier : 1f);

        public float ExtraMoodLossPerSecond => (CurrentSeason != null ? CurrentSeason.extraMoodLossPerSecond : 0f)
                                               + (TodayRumor != null ? TodayRumor.extraMoodLossPerSecond : 0f);

        public float BountyMultiplier => (TodayEvent != null && TodayEvent.kind == DayEventKind.BloodyNight ? TodayEvent.bountyMultiplier : 1f)
                                         * (TodayRumor != null ? TodayRumor.bountyMultiplier : 1f);

        /// <summary>Points de % en plus pour une créature précise (rumeur du jour ciblée), 0 sinon.</summary>
        public float CreatureBonusPercent(Customers.CustomerTypeDefinition type)
        {
            return TodayRumor != null && TodayRumor.entityBonusOnlyFor != null && TodayRumor.entityBonusOnlyFor == type
                ? TodayRumor.entityPercentBonus : 0f;
        }

        /// <summary>Cet indice de visage est-il masqué aujourd'hui par la rumeur (ex. pas de sueur par grand froid) ?</summary>
        public bool IsTellHidden(Customers.CustomerTypeDefinition type, Customers.TellDefinition tell)
        {
            if (TodayRumor == null || TodayRumor.hiddenTell == null || tell != TodayRumor.hiddenTell) return false;
            return TodayRumor.hiddenTellOnlyFor == null || TodayRumor.hiddenTellOnlyFor == type;
        }

        /// <summary>État imposé par la rumeur à un objet apporté (« une fausse GameBoy circule »), ou null.</summary>
        public ItemConditionDefinition RumorCondition(ItemDefinition item, float random01)
        {
            if (TodayRumor == null || TodayRumor.rumorItem == null || TodayRumor.rumorItem != item) return null;
            return random01 * 100f < TodayRumor.rumorItemChancePercent ? TodayRumor.rumorItemCondition : null;
        }

        /// <summary>Amende pour une vente trop chère (contrôle des prix de la rumeur), 0 sinon.</summary>
        public int OverpriceFine(int price, int advisedPrice)
        {
            if (TodayRumor == null || TodayRumor.priceCapPercent <= 0 || advisedPrice <= 0) return 0;
            return price * 100 > advisedPrice * TodayRumor.priceCapPercent ? TodayRumor.overpriceFine : 0;
        }

        /// <summary>Premier jour d'apparition d'une créature (selon la difficulté), ou 0 si elle n'est pas dans le trafic.</summary>
        public int CreatureFirstDay(Customers.CustomerTypeDefinition type)
        {
            if (type == null) return 0;
            int delay = game.Difficulty != null ? game.Difficulty.creatureDelayDays : 0;
            TrafficConfig traffic = game.Config.traffic;
            if (type == traffic.mimicCustomer) return traffic.mimicFromDay + delay;
            if (type == traffic.zombieCustomer) return traffic.zombieFromDay + delay;
            if (type == traffic.doubleCustomer) return traffic.doubleFromDay + delay;
            foreach (ExtraEntity extra in traffic.extraEntities)
            {
                if (extra != null && extra.type == type) return extra.fromDay + delay;
            }
            return 0;
        }

        private void Awake()
        {
            currentFloor = baseFloorTile;
            currentWall = baseWallTile;
        }

        /// <summary>
        /// Avant la sauvegarde du matin : tire l'événement du jour (une seule fois par jour) et applique la livraison
        /// mystère au stock, pour qu'une journée rejouée retrouve le même événement.
        /// </summary>
        public void PrepareDay(RunState state)
        {
            pendingDeliveryMessage = null;
            if (Campaign != null && state.objectiveDay != state.day)
            {
                DailyObjectiveDefinition objective = Campaign.RollObjective(state, () => Random.value);
                state.objectiveId = objective != null ? objective.Id : null;
                state.objectiveDay = state.day;
                state.objectiveProgress = 0;
                state.objectiveDone = false;
            }
            trendsChanged = Trading.MarketRules.UpdateTrends(state, game.Config.market, game.Config.itemCatalog, state.day, () => Random.value);
            if (Campaign == null) return;

            if (state.eventDay != state.day)
            {
                // Un événement arrive toujours pour la première fois à son « premier jour » (c'est la nouveauté du jour) ;
                // sinon, pas d'événement un jour de boss ni un jour de nouveauté : une seule chose nouvelle à la fois.
                DayEventDefinition rolled = Campaign.events.Find(e => e != null && e.minDay == state.day && !IsBossDay(state.day));
                if (rolled == null && !IsBossDay(state.day) && !IsNoveltyDay(state.day)) rolled = Campaign.RollEvent(state.day, () => Random.value);
                state.eventId = rolled != null ? rolled.Id : null;
                state.eventDay = state.day;
                state.eventDeliveryDone = false;
            }

            // Rumeur du jour : seulement un jour « calme » (sans boss, nouveauté ni événement) pour ne pas tout empiler.
            if (state.rumorDay != state.day)
            {
                DailyRumorDefinition rumor = null;
                if (string.IsNullOrEmpty(state.eventId) && !IsBossDay(state.day) && !IsNoveltyDay(state.day))
                {
                    rumor = Campaign.RollRumor(state.day, t => state.day >= CreatureFirstDay(t), () => Random.value, state.rumorId);
                }
                state.rumorId = rumor != null ? rumor.Id : null;
                state.rumorDay = state.day;
            }

            DayEventDefinition today = Campaign.FindEvent(state.eventId);
            if (today != null && today.kind == DayEventKind.MysteryDelivery && !state.eventDeliveryDone)
            {
                Deliver(state, today);
                state.eventDeliveryDone = true;
            }
        }

        private void Deliver(RunState state, DayEventDefinition dayEvent)
        {
            GameConfig config = game.Config;
            ItemDefinition item = config.itemCatalog.PickWeighted(state.day, true, Random.value);
            if (item == null) return;
            bool cursed = dayEvent.cursedCondition != null && Random.value * 100f < dayEvent.deliveryCursedChancePercent;
            ItemConditionDefinition condition = cursed ? dayEvent.cursedCondition : config.economy.standardCondition;
            if (condition == null) return;
            state.AddStock(item.Id, condition.Id, 1, 0);
            pendingDeliveryMessage = string.Format(config.texts.deliveryFormat, item.displayName);
        }

        /// <summary>Début de journée : mois, décor, lumière, annonces.</summary>
        public void ApplyDay(RunState state)
        {
            CurrentSeason = Campaign != null ? Campaign.SeasonFor(state.day, DaysPerMonth) : null;
            TodayEvent = Campaign != null ? Campaign.FindEvent(state.eventId) : null;
            TodayRumor = Campaign != null && state.rumorDay == state.day ? Campaign.FindRumor(state.rumorId) : null;

            PlanBoss(state);
            ApplyTiles(CurrentSeason);
            if (globalLight != null)
            {
                globalLight.color = CurrentSeason != null ? CurrentSeason.ambientLight : Color.white;
                globalLight.intensity = TodayEvent != null && TodayEvent.kind == DayEventKind.PowerOutage
                    ? TodayEvent.lightIntensity * baseLightIntensity : baseLightIntensity;
            }

            // Annonces : nouveau mois, événement, livraison.
            GameTexts texts = game.Config.texts;
            bool firstDayOfMonth = (state.day - 1) % Mathf.Max(1, DaysPerMonth) == 0;
            if (CurrentSeason != null && firstDayOfMonth)
            {
                string intro = string.Format(texts.seasonStartFormat, CurrentSeason.displayName);
                if (!string.IsNullOrEmpty(CurrentSeason.introText)) intro += "\n" + CurrentSeason.introText;
                game.ShowMessage(intro);
            }
            if (TodayEvent != null) game.ShowMessage(TodayEvent.announcement);
            if (TodayRumor != null) game.ShowMessage(string.Format(texts.rumorFormat, TodayRumor.text));
            if (TodayBoss != null) game.ShowMessage(TodayBossStrength.finalForm ? texts.bossFinalAnnouncement : texts.bossDayAnnouncement);
            if (!string.IsNullOrEmpty(pendingDeliveryMessage)) game.ShowMessage(pendingDeliveryMessage);
            if (trendsChanged) game.ShowMessage(TrendsLine(state));
            AnnounceNewThings(state);
            TodayObjective = Campaign != null ? Campaign.FindObjective(state.objectiveId) : null;
            // L'objectif s'affiche dans son cadre en haut à gauche (et dans le registre) : pas de message en double.
        }

        /// <summary>Jour de boss ? (dernier jour de chaque semaine du mois, si le mois a un boss).</summary>
        private void PlanBoss(RunState state)
        {
            TodayBoss = null;
            BossFightConfig settings = game.Config.bossFight;
            if (CurrentSeason == null || CurrentSeason.boss == null || settings == null) return;
            int week = Combat.BossRules.BossWeek(state.day, DaysPerMonth, settings.bossEveryDays);
            if (week <= 0) return;
            int perMonth = Combat.BossRules.BossesPerMonth(DaysPerMonth, settings.bossEveryDays);
            int loop = Campaign.Loop(state.day, DaysPerMonth);
            TodayBoss = CurrentSeason.boss;
            Combat.BossStrength strength = Combat.BossRules.Strength(TodayBoss, week, week >= perMonth, loop, perMonth);
            if (game.Difficulty != null) strength.health = Mathf.Max(1, Mathf.RoundToInt(strength.health * game.Difficulty.bossHealthMultiplier));
            TodayBossStrength = strength;
        }

        /// <summary>
        /// Rumeurs et nouveautés du jour : une créature qui fait sa première apparition, une amélioration qui arrive à
        /// l'atelier, les commandes qui deviennent possibles. Le jeu s'enrichit ainsi petit à petit.
        /// </summary>
        private void AnnounceNewThings(RunState state)
        {
            GameConfig config = game.Config;
            int delay = game.Difficulty != null ? game.Difficulty.creatureDelayDays : 0;
            TrafficConfig traffic = config.traffic;
            if (state.day == traffic.mimicFromDay + delay) Say(traffic.mimicIntroMessage);
            if (state.day == traffic.zombieFromDay + delay) Say(traffic.zombieIntroMessage);
            if (state.day == traffic.doubleFromDay + delay) Say(traffic.doubleIntroMessage);
            foreach (ExtraEntity extra in traffic.extraEntities)
            {
                if (extra != null && state.day == extra.fromDay + delay) Say(extra.introMessage);
            }
            if (config.market != null && state.day == config.market.ordersFromDay) Say(config.market.ordersIntroMessage);
            foreach (Upgrades.ShopUpgradeDefinition upgrade in config.shopUpgrades)
            {
                if (upgrade != null && state.day == upgrade.minDay) Say(string.Format(config.texts.newInWorkshopFormat, upgrade.displayName));
            }
        }

        /// <summary>Un boss vient-il ce jour-là ?</summary>
        public bool IsBossDay(int day)
        {
            BossFightConfig settings = game.Config.bossFight;
            if (Campaign == null || settings == null) return false;
            SeasonDefinition season = Campaign.SeasonFor(day, DaysPerMonth);
            return season != null && season.boss != null && Combat.BossRules.BossWeek(day, DaysPerMonth, settings.bossEveryDays) > 0;
        }

        /// <summary>
        /// Jour de nouveauté : première apparition d'une créature, d'une amélioration, d'un événement, des commandes,
        /// des tendances, du Colporteur ou de Givre &amp; Fils (selon la difficulté pour les créatures).
        /// </summary>
        public bool IsNoveltyDay(int day)
        {
            GameConfig config = game.Config;
            int delay = game.Difficulty != null ? game.Difficulty.creatureDelayDays : 0;
            TrafficConfig traffic = config.traffic;
            if (day == traffic.mimicFromDay + delay || day == traffic.zombieFromDay + delay || day == traffic.doubleFromDay + delay) return true;
            foreach (ExtraEntity extra in traffic.extraEntities)
            {
                if (extra != null && day == extra.fromDay + delay) return true;
            }
            if (config.market != null && (day == config.market.ordersFromDay || day == config.market.trendsFromDay)) return true;
            foreach (Upgrades.ShopUpgradeDefinition upgrade in config.shopUpgrades)
            {
                if (upgrade != null && day == upgrade.minDay) return true;
            }
            if (Campaign == null) return false;
            foreach (DayEventDefinition dayEvent in Campaign.events)
            {
                if (dayEvent != null && day == dayEvent.minDay) return true;
            }
            return day == Campaign.peddlerFromDay || day == Campaign.rivalFromDay;
        }

        private void Say(string message)
        {
            if (!string.IsNullOrEmpty(message)) game.ShowMessage(message);
        }

        /// <summary>« Tendances de la semaine : en vogue … ; boudés … ».</summary>
        public string TrendsLine(RunState state)
        {
            GameTexts texts = game.Config.texts;
            return string.Format(texts.trendsFormat, Names(state.hotItemIds), Names(state.coldItemIds));
        }

        /// <summary>« Commandes en attente : … » (ou null s'il n'y en a pas).</summary>
        public string OrdersLine(RunState state)
        {
            if (state.orders.Count == 0) return null;
            GameTexts texts = game.Config.texts;
            var parts = new System.Collections.Generic.List<string>();
            foreach (CustomerOrder order in state.orders)
            {
                ItemDefinition item = game.Config.itemCatalog.FindItem(order.itemId);
                if (item != null) parts.Add(string.Format(texts.orderEntryFormat, item.displayName, order.dueDay, order.price));
            }
            return string.Format(texts.ordersFormat, string.Join(", ", parts));
        }

        private string Names(System.Collections.Generic.List<string> ids)
        {
            var names = new System.Collections.Generic.List<string>();
            foreach (string id in ids)
            {
                ItemDefinition item = game.Config.itemCatalog.FindItem(id);
                if (item != null) names.Add(item.displayName);
            }
            return names.Count > 0 ? string.Join(", ", names) : game.Config.texts.trendsNone;
        }

        private void ApplyTiles(SeasonDefinition season)
        {
            TileBase floor = season != null && season.floorTile != null ? season.floorTile : baseFloorTile;
            TileBase wall = season != null && season.wallTile != null ? season.wallTile : baseWallTile;
            if (floorMap != null && currentFloor != null && floor != null && floor != currentFloor) floorMap.SwapTile(currentFloor, floor);
            if (wallMap != null && currentWall != null && wall != null && wall != currentWall) wallMap.SwapTile(currentWall, wall);
            currentFloor = floor;
            currentWall = wall;
        }

        /// <summary>
        /// Début de nuit : visite de la police (amende par objet faux ou maudit en stock).
        /// Renvoie une ligne à afficher sur l'écran de nuit (ou null).
        /// </summary>
        public string OnNightStart(RunState state, DayReport report)
        {
            if (TodayEvent == null || TodayEvent.kind != DayEventKind.PoliceInspection) return null;
            int suspicious = 0;
            foreach (StockEntry entry in state.stock)
            {
                ItemConditionDefinition condition = game.Config.itemCatalog.FindCondition(entry.conditionId);
                if (condition != null && (condition.isCursed || !condition.visibleToBuyers)) suspicious += entry.quantity;
            }
            GameTexts texts = game.Config.texts;
            if (suspicious == 0) return texts.policeClear;
            int fine = suspicious * TodayEvent.finePerSuspiciousItem;
            state.AddMoney(-fine);
            report.RecordFine(fine);
            return string.Format(texts.policeFineFormat, suspicious, fine);
        }
    }
}
