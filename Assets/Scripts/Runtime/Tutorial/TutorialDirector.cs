using System.Collections.Generic;
using CursedCommerce.Config;
using CursedCommerce.Core;
using CursedCommerce.Customers;
using CursedCommerce.Interface;
using CursedCommerce.Trading;
using CursedCommerce.Views;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CursedCommerce.Tutorial
{
    /// <summary>
    /// Déroule le tutoriel du jour 1 d'une nouvelle partie : bulle d'aide, visiteurs préparés, attente des actions
    /// du joueur. L'horloge reste arrêtée jusqu'à la fin (ou « Passer le tutoriel »).
    /// Montre aussi les conseils de première rencontre (créature au comptoir, outil acheté, premier événement,
    /// premier boss, premier loyer) dans la même bulle, une seule fois chacun, horloge arrêtée le temps de lire.
    /// </summary>
    public class TutorialDirector : MonoBehaviour
    {
        [Header("Références")]
        [SerializeField] private GameController game;
        [SerializeField] private CustomerManager customers;
        [SerializeField] private CounterService counter;
        [SerializeField] private ViewManager viewManager;

        [Header("Bulle d'aide")]
        [SerializeField] private GameObject bubble;
        [SerializeField] private TMP_Text messageText;
        [SerializeField] private Button okButton;
        [SerializeField] private TMP_Text okLabel;
        [SerializeField] private Button skipButton;
        [SerializeField] private TMP_Text skipLabel;

        [Tooltip("Étiquette en haut de la bulle (« TUTORIEL » / « CONSEIL »). Facultatif.")]
        [SerializeField] private TMP_Text titleLabel;

        [Tooltip("Texte de l'étiquette pendant un conseil de première rencontre.")]
        [SerializeField] private string hintTitle = "CONSEIL";

        [Tooltip("Texte de l'étiquette pendant le tutoriel.")]
        [SerializeField] private string tutorialTitle = "TUTORIEL";

        [Tooltip("HUD : ses messages passent sous la bulle pendant le tutoriel.")]
        [SerializeField] private HudView hud;

        [Tooltip("Décalage des messages vers le bas pendant le tutoriel (pixels de référence).")]
        [SerializeField] private float messageOffset = 78f;

        private void ShowBubble(bool show)
        {
            bubble.SetActive(show);
            if (hud != null)
            {
                hud.MessageOffset = show ? messageOffset : 0f;
                hud.HideObjective = show;
            }
        }

        private struct Hint
        {
            public string id;
            public string text;
        }

        private readonly Queue<Hint> hints = new Queue<Hint>();
        private bool showingHint;
        private bool clockWasPaused;

        private TutorialDefinition tutorial;
        private int stepIndex = -1;
        private Customer visitor;
        private bool running;

        public bool IsRunning => running;

        private void Start()
        {
            ShowBubble(false);
            okButton.onClick.AddListener(() =>
            {
                if (showingHint) CloseHint();
                else if (CurrentStep != null && CurrentStep.waitFor == TutorialTrigger.ClickOk) NextStep();
            });
            skipButton.onClick.AddListener(() =>
            {
                if (!showingHint)
                {
                    Finish();
                    return;
                }
                GameSettings.ShowHints = false; // réactivable dans les paramètres
                hints.Clear();
                CloseHint();
            });
            okLabel.text = game.Config.texts.tutorialOk;
            skipLabel.text = game.Config.texts.tutorialSkip;
            game.DayStarted += OnDayStarted;
            if (game.State != null) OnDayStarted();
        }

        private void OnDestroy()
        {
            if (game != null) game.DayStarted -= OnDayStarted;
        }

        private TutorialStep CurrentStep => tutorial != null && stepIndex >= 0 && stepIndex < tutorial.steps.Count ? tutorial.steps[stepIndex] : null;

        private void OnDayStarted()
        {
            if (running) return;
            QueueMorningHints();
            tutorial = game.Config.tutorial;
            if (tutorial == null || tutorial.steps.Count == 0 || game.State.day != 1 || game.State.tutorialDone) return;
            running = true;
            game.ClockPaused = true;
            SetTitle(tutorialTitle);
            skipLabel.text = game.Config.texts.tutorialSkip;
            ShowBubble(true);
            stepIndex = -1;
            NextStep();
        }

        // ------------------------------------------------------------ Conseils de première rencontre

        /// <summary>Ajoute un conseil à montrer dès que possible (une seule fois par partie, si les conseils sont activés).</summary>
        public void ShowHint(string id, string text)
        {
            if (string.IsNullOrEmpty(text) || game.State == null || !GameSettings.ShowHints) return;
            if (game.State.seenHintIds.Contains(id)) return;
            foreach (Hint queued in hints)
            {
                if (queued.id == id) return;
            }
            hints.Enqueue(new Hint { id = id, text = text });
        }

        /// <summary>Le matin : outils achetés, premier événement, premier boss, premier loyer.</summary>
        private void QueueMorningHints()
        {
            GameConfig config = game.Config;
            RunState state = game.State;
            foreach (Upgrades.ShopUpgradeDefinition upgrade in config.shopUpgrades)
            {
                if (upgrade != null && state.upgradeIds.Contains(upgrade.Id)) ShowHint("upgrade:" + upgrade.Id, upgrade.firstUseHint);
            }
            Campaign.CampaignDirector campaign = game.CampaignDirector;
            if (campaign != null && campaign.TodayEvent != null) ShowHint("event:" + campaign.TodayEvent.kind, campaign.TodayEvent.firstTimeHint);
            if (campaign != null && campaign.TodayRumor != null) ShowHint("rumor", config.texts.rumorFirstHint);
            if (campaign != null && campaign.TodayBoss != null) ShowHint("boss", config.texts.bossFirstHint);
            if (ShopServices.IsRentDue(state.day, config.economy)) ShowHint("rent", config.texts.rentFirstHint);
        }

        /// <summary>Créature au comptoir, en vue vendeur : son conseil de première rencontre.</summary>
        private void CheckCounterHint()
        {
            if (viewManager.CurrentView != ViewId.Counter) return;
            Customer current = counter.CurrentCustomer;
            if (current == null || current.Boss != null || current.Type == null) return;
            ShowHint("type:" + current.Type.name, current.Type.firstEncounterHint);
        }

        private bool CanShowHint => game.State != null && !game.IsRunEnded && !game.InCombat && Time.timeScale > 0f
                                    && (game.Clock.IsDoorOpen || viewManager.CurrentView == ViewId.Counter);

        private void ShowNextHint()
        {
            Hint hint = hints.Dequeue();
            if (game.State.seenHintIds.Contains(hint.id)) return;
            game.State.seenHintIds.Add(hint.id);
            showingHint = true;
            clockWasPaused = game.ClockPaused;
            game.ClockPaused = true;
            SetTitle(hintTitle);
            skipLabel.text = game.Config.texts.hintsOff;
            okButton.gameObject.SetActive(true);
            var typewriter = messageText.GetComponent<TypewriterText>();
            if (typewriter != null) typewriter.Play(hint.text);
            else messageText.text = hint.text;
            ShowBubble(true);
        }

        private void CloseHint()
        {
            showingHint = false;
            ShowBubble(false);
            game.ClockPaused = clockWasPaused;
        }

        private void SetTitle(string title)
        {
            if (titleLabel != null) titleLabel.text = title;
        }

        private void NextStep()
        {
            stepIndex++;
            TutorialStep step = CurrentStep;
            if (step == null)
            {
                Finish();
                return;
            }

            var typewriter = messageText.GetComponent<TypewriterText>();
            if (typewriter != null) typewriter.Play(step.message);
            else messageText.text = step.message;
            okButton.gameObject.SetActive(step.waitFor == TutorialTrigger.ClickOk);

            if (step.spawnVisitor)
            {
                TutorialVisitor v = step.visitor;
                visitor = customers.SpawnScripted(v.type, v.item, v.sells, v.condition, v.personality, v.tells, v.noTalkAttack);
            }
        }

        private void Update()
        {
            if (!running)
            {
                if (showingHint)
                {
                    if (game.IsRunEnded || game.InCombat) CloseHint(); // un combat ou une fin passe avant
                    return;
                }
                if (game.State == null) return;
                CheckCounterHint();
                if (hints.Count > 0 && CanShowHint) ShowNextHint();
                return;
            }
            if (game.IsRunEnded)
            {
                running = false;
                ShowBubble(false);
                return;
            }

            TutorialStep step = CurrentStep;
            if (step == null) return;

            // Le joueur est allé plus vite que le tutoriel (ex. il a conclu la vente avant d'examiner) : le visiteur
            // est parti, l'étape ne peut plus se terminer → on passe directement à la suite après son départ.
            bool visitorGone = visitor == null || visitor.IsDead || visitor.State == CustomerState.Leaving;
            bool needsVisitor = step.waitFor == TutorialTrigger.CounterViewOpened || step.waitFor == TutorialTrigger.ExamineModeOpened
                                || (step.waitFor == TutorialTrigger.CustomerAtCounter && !step.spawnVisitor);
            if (needsVisitor && visitorGone && !game.InCombat)
            {
                SkipPastVisitor();
                return;
            }

            bool done;
            switch (step.waitFor)
            {
                case TutorialTrigger.CustomerAtCounter:
                    done = counter.CurrentCustomer != null && (visitor == null || counter.CurrentCustomer == visitor);
                    break;
                case TutorialTrigger.CounterViewOpened:
                    done = viewManager.CurrentView == ViewId.Counter;
                    break;
                case TutorialTrigger.ExamineModeOpened:
                    done = counter.IsExamining;
                    break;
                case TutorialTrigger.CustomerGone:
                    done = visitor == null || visitor.IsDead || visitor.State == CustomerState.Leaving;
                    break;
                default:
                    done = false;
                    break;
            }
            if (done && !game.InCombat) NextStep();
        }

        /// <summary>Saute les étapes du visiteur parti, jusqu'à celle qui attendait son départ (incluse).</summary>
        private void SkipPastVisitor()
        {
            int i = stepIndex;
            while (i < tutorial.steps.Count && tutorial.steps[i].waitFor != TutorialTrigger.CustomerGone) i++;
            if (i >= tutorial.steps.Count)
            {
                Finish();
                return;
            }
            stepIndex = i;
            game.ShowMessage(game.Config.texts.tutorialSkippedAhead);
            NextStep();
        }

        /// <summary>Fin (ou abandon) du tutoriel : la journée reprend normalement.</summary>
        private void Finish()
        {
            running = false;
            stepIndex = -1;
            ShowBubble(false);
            game.ClockPaused = false;
            if (game.State != null) game.State.tutorialDone = true;
        }
    }
}
