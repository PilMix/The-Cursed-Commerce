using System.Collections.Generic;
using System.Linq;
using System.Text;
using CursedCommerce.Campaign;
using CursedCommerce.Combat;
using CursedCommerce.Config;
using CursedCommerce.Controls;
using CursedCommerce.Core;
using CursedCommerce.Customers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CursedCommerce.Interface
{
    /// <summary>
    /// Registre de la boutique : un livre ouvert (deux pages) qu'on feuillette. Onglets : Journées (une page par jour :
    /// objectif, ventes, primes, bilan), Clients (une page par client rencontré ; les inconnus restent des silhouettes),
    /// Bilan (statistiques de la partie) et Lettres d'Armand. S'ouvre avec la touche J ou en cliquant sur la feuille
    /// posée sur le comptoir. Le jeu continue pendant qu'il est ouvert.
    /// </summary>
    public class LedgerBook : MonoBehaviour
    {
        /// <summary>Contenu d'une page du livre.</summary>
        private class Page
        {
            public string title;
            public string subtitle;
            public string body;
            public Sprite image;
            public bool silhouette;
        }

        /// <summary>Éléments d'une page (gauche ou droite).</summary>
        [System.Serializable]
        private class PageView
        {
            public TMP_Text title;
            public TMP_Text subtitle;
            public Image image;
            public TMP_Text body;
            public TMP_Text number;
        }

        private enum Tab { Days, Clients, Stats, Letters, Help }

        [SerializeField] private GameController game;
        [SerializeField] private GameInput input;
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private PageView leftPage;
        [SerializeField] private PageView rightPage;
        [SerializeField] private Button previousButton;
        [SerializeField] private Button nextButton;
        [SerializeField] private Button closeButton;
        [SerializeField] private TMP_Text closeLabel;

        [Tooltip("Onglets dans l'ordre : Journées, Clients, Bilan, Lettres, Aide.")]
        [SerializeField] private Button[] tabButtons = new Button[5];
        [SerializeField] private TMP_Text[] tabLabels = new TMP_Text[5];

        [Tooltip("Couleur de l'onglet ouvert / des autres.")]
        [SerializeField] private Color activeTabColor = new Color(0.62f, 0.2f, 0.18f);
        [SerializeField] private Color idleTabColor = new Color(0.36f, 0.25f, 0.18f);

        [Tooltip("Couleur des silhouettes (clients pas encore rencontrés).")]
        [SerializeField] private Color silhouetteColor = new Color(0f, 0f, 0f, 0.88f);

        [Tooltip("Couleurs du texte : gain / perte.")]
        [SerializeField] private Color gainColor = new Color(0.16f, 0.45f, 0.16f);
        [SerializeField] private Color lossColor = new Color(0.62f, 0.12f, 0.1f);

        private readonly List<Page> pages = new List<Page>();
        private Tab tab = Tab.Days;
        private int spread;

        public bool IsOpen => root != null && root.activeSelf;

        private GameTexts Texts => game.Config.texts;

        private void Start()
        {
            titleText.text = Texts.ledgerTitle;
            closeLabel.text = Texts.ledgerClose;
            string[] labels = { Texts.ledgerDaysTab, Texts.ledgerClientsTab, Texts.ledgerStatsTab, Texts.ledgerLettersTab, Texts.ledgerHelpTab };
            AddMissingTabs(labels.Length);
            for (int i = 0; i < tabButtons.Length && i < labels.Length; i++)
            {
                if (tabButtons[i] == null) continue;
                Tab captured = (Tab)i;
                if (tabLabels[i] != null) tabLabels[i].text = labels[i];
                tabButtons[i].onClick.AddListener(() => Show(captured, true));
            }
            previousButton.onClick.AddListener(() => Turn(-1));
            nextButton.onClick.AddListener(() => Turn(1));
            closeButton.onClick.AddListener(Close);
            root.SetActive(false);
        }

        /// <summary>
        /// Scène montée avec moins d'onglets que le livre n'en a (ex. avant l'onglet Aide) : on copie le dernier onglet,
        /// décalé du même pas que les autres, pour ne pas avoir à remonter le livre.
        /// </summary>
        private void AddMissingTabs(int count)
        {
            int existing = tabButtons.Length;
            if (existing >= count || existing < 2 || tabButtons[existing - 1] == null || tabButtons[existing - 2] == null) return;
            var last = (RectTransform)tabButtons[existing - 1].transform;
            Vector2 step = last.anchoredPosition - ((RectTransform)tabButtons[existing - 2].transform).anchoredPosition;
            System.Array.Resize(ref tabButtons, count);
            System.Array.Resize(ref tabLabels, count);
            for (int i = existing; i < count; i++)
            {
                Button copy = Instantiate(tabButtons[existing - 1], last.parent);
                copy.name = "Tab" + i;
                copy.onClick.RemoveAllListeners();
                ((RectTransform)copy.transform).anchoredPosition = last.anchoredPosition + step * (i - existing + 1);
                copy.transform.SetSiblingIndex(last.GetSiblingIndex() + (i - existing + 1));
                tabButtons[i] = copy;
                tabLabels[i] = copy.GetComponentInChildren<TMP_Text>(true);
            }
            FitTabsBeforeClose();
        }

        /// <summary>Resserre les onglets pour qu'ils tiennent entre le premier onglet et le bouton Fermer.</summary>
        private void FitTabsBeforeClose()
        {
            if (closeButton == null || tabButtons.Length == 0 || tabButtons[0] == null) return;
            var first = (RectTransform)tabButtons[0].transform;
            var close = (RectTransform)closeButton.transform;
            float left = first.anchoredPosition.x - first.sizeDelta.x * 0.5f;
            float right = close.anchoredPosition.x - close.sizeDelta.x * 0.5f - 4f;
            float slot = (right - left) / tabButtons.Length;
            for (int i = 0; i < tabButtons.Length; i++)
            {
                if (tabButtons[i] == null) continue;
                var rt = (RectTransform)tabButtons[i].transform;
                rt.sizeDelta = new Vector2(slot - 2f, rt.sizeDelta.y);
                rt.anchoredPosition = new Vector2(left + slot * (i + 0.5f), rt.anchoredPosition.y);
            }
        }

        private void Update()
        {
            // Un combat (ou la fin de partie) referme le livre : on ne lit pas pendant qu'une créature attaque.
            if (IsOpen && (game.InCombat || game.IsRunEnded)) Close();
            if (input == null || game.IsRunEnded || game.InCombat || Time.timeScale <= 0f) return;
            if (input.JournalPressedThisFrame)
            {
                if (IsOpen) Close();
                else Open();
            }
        }

        /// <summary>Ouvre le registre (à la dernière page des journées la première fois).</summary>
        public void Open()
        {
            if (game.IsRunEnded) return;
            TooltipView.Hide();
            Show(tab, true);
        }

        public void Close()
        {
            root.SetActive(false);
        }

        private void Show(Tab newTab, bool resetPage)
        {
            tab = newTab;
            root.SetActive(true);
            pages.Clear();
            switch (tab)
            {
                case Tab.Days: BuildDays(); break;
                case Tab.Clients: BuildClients(); break;
                case Tab.Stats: BuildStats(); break;
                case Tab.Help: BuildHelp(); break;
                default: BuildLetters(); break;
            }
            if (pages.Count == 0) pages.Add(new Page { body = Texts.ledgerBlankPage });
            int spreads = SpreadCount;
            // Journées : on ouvre sur la page la plus récente ; ailleurs, au début.
            if (resetPage) spread = tab == Tab.Days ? spreads - 1 : 0;
            spread = Mathf.Clamp(spread, 0, spreads - 1);
            for (int i = 0; i < tabButtons.Length; i++)
            {
                if (tabButtons[i] != null) tabButtons[i].image.color = i == (int)tab ? activeTabColor : idleTabColor;
            }
            Render();
        }

        private int SpreadCount => Mathf.Max(1, (pages.Count + 1) / 2);

        private void Turn(int direction)
        {
            int before = spread;
            spread = Mathf.Clamp(spread + direction, 0, SpreadCount - 1);
            if (spread != before) CursedCommerce.Core.AudioManager.Play(a => a.pageTurn);
            Render();
        }

        private void Render()
        {
            Fill(leftPage, spread * 2);
            Fill(rightPage, spread * 2 + 1);
            previousButton.interactable = spread > 0;
            nextButton.interactable = spread < SpreadCount - 1;
        }

        private void Fill(PageView view, int index)
        {
            Page page = index < pages.Count ? pages[index] : null;
            view.title.text = page?.title ?? string.Empty;
            view.subtitle.text = page?.subtitle ?? string.Empty;
            view.subtitle.gameObject.SetActive(!string.IsNullOrEmpty(page?.subtitle));
            view.body.text = MoneyText.CleanSignedZeroes(page?.body ?? string.Empty);
            bool hasImage = page != null && page.image != null;
            view.image.gameObject.SetActive(hasImage);
            if (hasImage)
            {
                view.image.sprite = page.image;
                view.image.color = page.silhouette ? silhouetteColor : Color.white;
            }
            if (view.number != null) view.number.text = page != null ? (index + 1).ToString() : string.Empty;
        }

        // ------------------------------------------------------------------ Journées

        private void BuildDays()
        {
            var records = new List<DayRecord>(game.State.history);
            records.Sort((a, b) => a.day.CompareTo(b.day));
            bool todayWritten = records.Count > 0 && records[records.Count - 1].day >= game.State.day;
            bool live = !todayWritten; // la journée en cours (la page du soir est écrite à la tombée de la nuit)
            if (live) records.Add(game.BuildDayRecord());
            // Une page par jour depuis le jour 1, même pour les jours sans notes (partie commencée avant le registre).
            int lastDay = Mathf.Max(records.Count > 0 ? records[records.Count - 1].day : 0, live ? game.State.day : game.State.day - 1);
            for (int day = 1; day <= lastDay; day++)
            {
                DayRecord record = records.Find(r => r.day == day);
                pages.Add(record != null
                    ? DayPage(record, live && day == game.State.day)
                    : new Page { title = string.Format(Texts.ledgerDayTitleFormat, day), body = Texts.ledgerMissingDay });
            }
        }

        private Page DayPage(DayRecord r, bool live)
        {
            var sb = new StringBuilder();
            if (!string.IsNullOrEmpty(r.eventName)) sb.Append(string.Format(Texts.ledgerEventFormat, r.eventName)).Append("\n\n");
            if (!string.IsNullOrEmpty(r.rumorText)) sb.Append(string.Format(Texts.ledgerRumorFormat, r.rumorName, r.rumorText)).Append("\n\n");
            if (string.IsNullOrEmpty(r.objectiveText)) sb.Append(Texts.ledgerNoObjective);
            else
            {
                sb.Append(string.Format(Texts.ledgerObjectiveFormat, r.objectiveText)).Append("\n");
                CampaignDirector director = game.CampaignDirector;
                DailyObjectiveDefinition objective = live && director != null ? director.TodayObjective : null;
                string reward = objective != null ? director.ObjectiveRewardText(objective) : string.Empty;
                if (r.objectiveDone) sb.Append(Colored(string.Format(Texts.ledgerObjectiveDone, reward).Replace(" ()", ""), gainColor));
                else if (live) sb.Append(string.Format(Texts.ledgerObjectivePending, reward));
                else sb.Append(Colored(Texts.ledgerObjectiveFailed, lossColor));
            }
            sb.Append("\n\n");
            sb.Append(string.Format(Texts.ledgerDayStatsFormat, r.sales, r.salesRevenue, Signed(r.salesMargin), r.purchases,
                r.purchasesSpent, r.bounties, r.fines, r.entitiesKilled, r.innocentsKilled, r.customersLost, r.rent + r.charges,
                r.startTrust, r.endTrust, r.startReputation, r.endReputation));
            sb.Append("\n\n").Append(Colored(string.Format(Texts.ledgerNetFormat, Signed(r.Net)), r.Net >= 0 ? gainColor : lossColor));
            return new Page
            {
                title = string.Format(Texts.ledgerDayTitleFormat, r.day),
                subtitle = live ? Texts.ledgerToday : r.seasonName,
                body = sb.ToString(),
            };
        }

        // ------------------------------------------------------------------ Clients

        private void BuildClients()
        {
            RunState state = game.State;
            GameConfig config = game.Config;

            // Clients ordinaires.
            CustomerTypeDefinition normal = config.traffic.normalCustomer;
            Sprite normalImage = config.characterLooks.Count > 0 && config.characterLooks[0] != null ? config.characterLooks[0].portrait
                : normal != null && normal.portraits.Count > 0 ? normal.portraits[0] : null;
            pages.Add(new Page
            {
                title = Texts.ledgerNormalTitle,
                subtitle = string.Format(Texts.ledgerInnocentsFormat, state.innocentsKilled),
                image = normalImage,
                body = Texts.ledgerNormalText,
            });

            // Habitués : connus après leur première visite.
            foreach (RegularCustomerDefinition regular in config.regulars)
            {
                if (regular == null) continue;
                int visits = RunState.CountOf(state.regularVisits, regular.Id);
                var notes = state.regularNotes.Where(n => n.Contains(regular.displayName)).ToList();
                bool met = visits > 0 || notes.Count > 0;
                if (!met)
                {
                    pages.Add(new Page { title = Texts.ledgerUnknownName, image = regular.portrait, silhouette = true, body = Texts.ledgerUnknownRegular });
                    continue;
                }
                string body = string.Join("\n\n", notes.Skip(Mathf.Max(0, notes.Count - 3)));
                if (state.deadRegularIds.Contains(regular.Id)) body = Colored(Texts.ledgerRegularGone, lossColor) + "\n\n" + body;
                pages.Add(new Page
                {
                    title = regular.displayName,
                    subtitle = string.Format(Texts.ledgerVisitsFormat, Mathf.Max(visits, notes.Count)),
                    image = regular.portrait,
                    body = body,
                });
            }

            // Créatures : connues une fois identifiées (abattues ou photographiées).
            foreach (CustomerTypeDefinition type in Creatures())
            {
                Sprite image = type.photoTrueForm != null ? type.photoTrueForm : type.portraits.Count > 0 ? type.portraits[0] : null;
                if (!state.knownCreatureIds.Contains(type.name))
                {
                    pages.Add(new Page { title = Texts.ledgerUnknownName, image = image, silhouette = true, body = Texts.ledgerUnknownCreature });
                    continue;
                }
                pages.Add(new Page
                {
                    title = type.bestiaryName,
                    subtitle = string.Format(Texts.ledgerKillsFormat, RunState.CountOf(state.killCounts, type.name)),
                    image = image,
                    body = BestiaryBody(type, state),
                });
            }

            // Boss : connus une fois vaincus.
            foreach (BossDefinition boss in Bosses())
            {
                int defeated = RunState.CountOf(state.killCounts, boss.name);
                pages.Add(defeated > 0
                    ? new Page { title = boss.displayName, subtitle = string.Format(Texts.ledgerBossDefeatedFormat, defeated), image = boss.portrait,
                        body = !string.IsNullOrEmpty(boss.ledgerText) ? boss.ledgerText : "« " + boss.defeatLine + " »" }
                    : new Page { title = Texts.ledgerUnknownName, image = boss.portrait, silhouette = true, body = Texts.ledgerUnknownBoss });
            }
        }

        /// <summary>Fiche du bestiaire : description, indices confirmés (seulement ceux déjà vus), danger, conduite à tenir.</summary>
        private string BestiaryBody(CustomerTypeDefinition type, RunState state)
        {
            var sb = new StringBuilder(type.bestiaryText);
            var seen = new List<string>();
            foreach (TellDefinition tell in type.tellPool)
            {
                if (tell != null && state.confirmedTells.Contains(type.name + "|" + tell.name)) seen.Add(tell.BestiaryText);
            }
            if (type.tellPool.Count > 0)
            {
                sb.Append("\n\n").Append(Texts.ledgerTellsHeader).Append(' ');
                sb.Append(seen.Count > 0 ? string.Join(", ", seen) + "." : Texts.ledgerNoTellsYet);
            }
            if (!string.IsNullOrEmpty(type.bestiaryDanger)) sb.Append("\n\n").Append(string.Format(Texts.ledgerDangerFormat, type.bestiaryDanger));
            if (!string.IsNullOrEmpty(type.bestiaryHowTo)) sb.Append("\n").Append(string.Format(Texts.ledgerHowToFormat, type.bestiaryHowTo));
            return sb.ToString();
        }

        private IEnumerable<CustomerTypeDefinition> Creatures()
        {
            var traffic = game.Config.traffic;
            var all = new List<CustomerTypeDefinition> { traffic.mimicCustomer, traffic.zombieCustomer };
            foreach (var extra in traffic.extraEntities) all.Add(extra?.type);
            all.Add(traffic.doubleCustomer);
            if (game.Config.campaign != null) all.Add(game.Config.campaign.peddler);
            return all.Where(t => t != null && !string.IsNullOrEmpty(t.bestiaryName)).Distinct();
        }

        private IEnumerable<BossDefinition> Bosses()
        {
            CampaignDefinition campaign = game.Config.campaign;
            if (campaign == null) return Enumerable.Empty<BossDefinition>();
            return campaign.months.Where(m => m != null && m.boss != null).Select(m => m.boss).Distinct();
        }

        // ------------------------------------------------------------------ Bilan

        private void BuildStats()
        {
            RunState state = game.State;
            var records = new List<DayRecord>(state.history);
            bool todayWritten = records.Any(r => r.day >= state.day);
            if (!todayWritten) records.Add(game.BuildDayRecord()); // la journée en cours compte aussi
            int sales = records.Sum(r => r.sales), revenue = records.Sum(r => r.salesRevenue), margin = records.Sum(r => r.salesMargin);
            int purchases = records.Sum(r => r.purchases), spent = records.Sum(r => r.purchasesSpent);
            int lost = records.Sum(r => r.customersLost);
            int daysHeld = Mathf.Max(0, state.day - 1);
            int withObjective = records.Count(r => !string.IsNullOrEmpty(r.objectiveText));
            int objectivesDone = records.Count(r => !string.IsNullOrEmpty(r.objectiveText) && r.objectiveDone);
            DayRecord best = records.Count > 0 ? records.OrderByDescending(r => r.Net).First() : null;
            string bestText = best != null && best.Net > 0 ? string.Format(Texts.ledgerBestDayFormat, best.day, best.Net) : Texts.ledgerNone;
            int letters = game.Config.campaign != null ? game.Config.campaign.letters.Count(l => l != null) : 0;
            pages.Add(new Page
            {
                title = Texts.ledgerStatsShopTitle,
                body = string.Format(Texts.ledgerStatsFormat, daysHeld, sales, revenue, Signed(margin), purchases, spent, lost,
                    objectivesDone, withObjective, bestText, state.foundLetterIds.Count, letters),
            });

            var hunt = new StringBuilder();
            hunt.Append(string.Format(Texts.ledgerHuntFormat, records.Sum(r => r.bounties), records.Sum(r => r.fines), state.innocentsKilled));
            bool any = false;
            foreach (CustomerTypeDefinition type in Creatures())
            {
                int kills = RunState.CountOf(state.killCounts, type.name);
                if (kills <= 0) continue;
                if (!any) hunt.Append("\n");
                any = true;
                hunt.Append(type.bestiaryName).Append(" : ").Append(kills).Append("\n");
            }
            foreach (BossDefinition boss in Bosses())
            {
                int kills = RunState.CountOf(state.killCounts, boss.name);
                if (kills <= 0) continue;
                if (!any) hunt.Append("\n");
                any = true;
                hunt.Append(boss.displayName).Append(" : ").Append(kills).Append("\n");
            }
            if (!any) hunt.Append("\n").Append(Texts.ledgerHuntEmpty);
            pages.Add(new Page { title = Texts.ledgerStatsHuntTitle, body = hunt.ToString() });
        }

        // ------------------------------------------------------------------ Lettres

        private void BuildLetters()
        {
            CampaignDefinition campaign = game.Config.campaign;
            if (campaign == null) return;
            foreach (LetterDefinition letter in campaign.letters.Where(l => l != null).OrderBy(l => l.order))
            {
                bool found = game.State.foundLetterIds.Contains(letter.Id);
                pages.Add(found
                    ? new Page { title = letter.title, body = letter.text }
                    : new Page { title = Texts.ledgerLetterLocked, body = Texts.ledgerLetterLockedText });
            }
        }

        // ------------------------------------------------------------------ Aide

        private void BuildHelp()
        {
            GameConfig config = game.Config;
            RunState state = game.State;
            int daysUntil = ShopServices.DaysUntilRent(state.day, config.economy);
            pages.Add(new Page
            {
                title = Texts.ledgerHelpNowTitle,
                body = string.Format(Texts.ledgerHelpNowFormat, ShopServices.RentAmount(state.day + daysUntil, config.economy, game.RentMultiplier),
                    daysUntil <= 0 ? Texts.ledgerRentTonight : string.Format(Texts.ledgerRentInDaysFormat, daysUntil),
                    ShopServices.DailyCharges(state.day, config.economy), state.trust, state.reputation),
            });
            if (Texts.ledgerHelpPages == null) return;
            foreach (HelpPage help in Texts.ledgerHelpPages)
            {
                if (help != null) pages.Add(new Page { title = help.title, body = help.body });
            }
        }

        // ------------------------------------------------------------------ Outils

        private static string Signed(int value) => value > 0 ? "+" + value : value.ToString();

        private static string Colored(string text, Color color) => "<color=#" + ColorUtility.ToHtmlStringRGB(color) + ">" + text + "</color>";
    }
}
