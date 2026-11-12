using CursedCommerce.Config;
using CursedCommerce.Core;
using CursedCommerce.DayCycle;
using TMPro;
using UnityEngine;

namespace CursedCommerce.Interface
{
    /// <summary>Barre d'infos en haut de l'écran : jour, heure, argent, confiance, réputation, PV, balles.</summary>
    public class HudView : MonoBehaviour
    {
        [Header("Champs de texte")]
        [SerializeField] private TMP_Text dayText;
        [SerializeField] private TMP_Text clockText;
        [SerializeField] private TMP_Text phaseText;
        [SerializeField] private TMP_Text moneyText;
        [SerializeField] private TMP_Text trustText;
        [SerializeField] private TMP_Text reputationText;
        [SerializeField] private TMP_Text healthText;
        [SerializeField] private TMP_Text ammoText;

        [Header("Messages d'événement")]
        [Tooltip("Texte des messages temporaires (amende, prime, attaque…).")]
        [SerializeField] private TMP_Text messageText;

        [Tooltip("Durée d'affichage d'un message (secondes réelles).")]
        [Min(0.5f)] [SerializeField] private float messageSeconds = 2.5f;

        [Tooltip("Voile rouge qui clignote quand le vendeur est blessé.")]
        [SerializeField] private UnityEngine.UI.Image damageFlash;

        [Tooltip("Durée du voile rouge (secondes réelles).")]
        [Min(0.05f)] [SerializeField] private float damageFlashSeconds = 0.35f;

        private float messageTimer;
        private float flashTimer;
        private readonly System.Collections.Generic.Queue<string> pendingMessages = new System.Collections.Generic.Queue<string>();

        /// <summary>
        /// Affiche un message temporaire au centre haut de l'écran. Si un message est déjà affiché,
        /// le nouveau attend son tour (file d'attente).
        /// </summary>
        public void ShowMessage(string text)
        {
            if (messageText == null || string.IsNullOrEmpty(text)) return;
            if (messageTimer > 0f) pendingMessages.Enqueue(text);
            else Display(text);
        }

        private void Display(string text)
        {
            messageText.text = text;
            messageText.gameObject.SetActive(true);
            messageTimer = messageSeconds;
        }

        /// <summary>Fait clignoter l'écran en rouge (vendeur blessé).</summary>
        public void FlashDamage()
        {
            flashTimer = damageFlashSeconds;
        }

        private void Update()
        {
            if (messageText != null && messageTimer > 0f)
            {
                messageTimer -= Time.deltaTime;
                if (messageTimer <= 0f)
                {
                    if (pendingMessages.Count > 0) Display(pendingMessages.Dequeue());
                    else messageText.gameObject.SetActive(false);
                }
            }
            if (damageFlash != null)
            {
                flashTimer = Mathf.Max(0f, flashTimer - Time.deltaTime);
                Color color = damageFlash.color;
                color.a = 0.45f * flashTimer / damageFlashSeconds;
                damageFlash.color = color;
                damageFlash.enabled = color.a > 0f;
            }
        }

        /// <summary>Nom du mois en cours (affiché à côté du jour), ou vide.</summary>
        public string SeasonName { get; set; }

        /// <summary>Met à jour l'affichage à partir de l'état de la partie.</summary>
        [Header("Infobulles des icônes (au survol)")]
        [SerializeField] private HoverTooltip dayTip;
        [SerializeField] private HoverTooltip clockTip;
        [SerializeField] private HoverTooltip phaseTip;
        [SerializeField] private HoverTooltip moneyTip;
        [SerializeField] private HoverTooltip trustTip;
        [SerializeField] private HoverTooltip reputationTip;
        [SerializeField] private HoverTooltip healthTip;
        [SerializeField] private HoverTooltip ammoTip;
        private bool tipsSet;

        private static void SetTip(HoverTooltip tip, string text) { if (tip != null) tip.text = text; }

        [Header("Objectif du jour et variations")]
        [Tooltip("Texte de l'objectif du jour (sous la barre du haut).")]
        [SerializeField] private TMP_Text objectiveText;

        [Tooltip("Durée d'affichage d'une variation (+12 €, -1…), en secondes réelles.")]
        [Min(0.2f)] [SerializeField] private float deltaSeconds = 1.8f;

        private readonly TMP_Text[] deltaTexts = new TMP_Text[3];
        private readonly float[] deltaTimers = new float[3];
        private readonly int[] lastValues = { int.MinValue, int.MinValue, int.MinValue };

        [Tooltip("Vues : l'objectif est masqué en vue vendeur (il passerait derrière les commandes).")]
        [SerializeField] private Views.ViewManager viewManager;

        [Tooltip("Fond des messages temporaires (décalé vers le bas quand la bulle du tutoriel est affichée).")]
        [SerializeField] private RectTransform messagePlate;

        [Tooltip("Décalage horizontal des messages en vue vendeur (pixels de référence), pour ne pas couvrir les commandes.")]
        [SerializeField] private float counterMessageShift = 112f;

        private Vector2 messageBase = new Vector2(float.NaN, float.NaN);
        private float messageOffset;

        /// <summary>Décalage vers le bas des messages (pixels de référence), ex. sous la bulle du tutoriel.</summary>
        public float MessageOffset
        {
            set { messageOffset = value; PlaceMessage(); }
        }

        private void PlaceMessage()
        {
            if (messagePlate == null) return;
            if (float.IsNaN(messageBase.x)) messageBase = messagePlate.anchoredPosition;
            bool counter = viewManager != null && viewManager.CurrentView == Views.ViewId.Counter;
            float offset = messageOffset;
            // Objectif affiché en haut à gauche : les messages passent juste en dessous pour ne pas le chevaucher.
            if (objectiveText != null && objectiveText.gameObject.activeInHierarchy
                && objectiveText.transform.parent is RectTransform objectivePlate)
            {
                float objectiveBottom = objectivePlate.anchoredPosition.y - objectivePlate.rect.height - 3f;
                offset = Mathf.Max(offset, messageBase.y - objectiveBottom);
            }
            messagePlate.anchoredPosition = messageBase + new Vector2(counter ? counterMessageShift : 0f, -offset);
        }

        /// <summary>Objectif masqué (ex. pendant la bulle du tutoriel, pour ne pas se chevaucher).</summary>
        public bool HideObjective { get; set; }

        /// <summary>Texte de l'objectif du jour (null = aucun).</summary>
        public string ObjectiveLine { get; set; }

        /// <summary>Petite variation flottante sous un compteur (argent, confiance, réputation).</summary>
        private void ShowDelta(int index, TMP_Text anchor, int value)
        {
            if (anchor == null) return;
            if (lastValues[index] != int.MinValue && value != lastValues[index])
            {
                if (deltaTexts[index] == null)
                {
                    deltaTexts[index] = Instantiate(anchor, anchor.transform.parent);
                    deltaTexts[index].name = "Delta";
                    var rect = (RectTransform)deltaTexts[index].transform;
                    rect.anchoredPosition += new Vector2(0f, -14f);
                    deltaTexts[index].raycastTarget = false;
                }
                int delta = value - lastValues[index];
                deltaTexts[index].text = (delta > 0 ? "+" : "") + delta;
                deltaTexts[index].color = delta > 0 ? new Color(0.45f, 0.9f, 0.45f) : new Color(1f, 0.45f, 0.45f);
                deltaTexts[index].gameObject.SetActive(true);
                deltaTimers[index] = deltaSeconds;
            }
            lastValues[index] = value;
            if (deltaTexts[index] != null && deltaTimers[index] > 0f)
            {
                deltaTimers[index] -= Time.unscaledDeltaTime;
                if (deltaTimers[index] <= 0f) deltaTexts[index].gameObject.SetActive(false);
            }
        }

        public void Refresh(RunState state, DayClock clock, GameTexts texts)
        {
            PlaceMessage();
            ShowDelta(0, moneyText, state.money);
            ShowDelta(1, trustText, state.trust);
            ShowDelta(2, reputationText, state.reputation);
            if (objectiveText != null)
            {
                bool show = !string.IsNullOrEmpty(ObjectiveLine) && !HideObjective
                            && (viewManager == null || viewManager.CurrentView != Views.ViewId.Counter);
                if (objectiveText.gameObject.activeSelf != show) objectiveText.gameObject.SetActive(show);
                if (show) objectiveText.text = ObjectiveLine;
            }
            if (!tipsSet)
            {
                SetTip(dayTip, texts.tipDay); SetTip(clockTip, texts.tipClock); SetTip(phaseTip, texts.tipPhase);
                SetTip(moneyTip, texts.tipMoney); SetTip(trustTip, texts.tipTrust); SetTip(reputationTip, texts.tipReputation);
                SetTip(healthTip, texts.tipHealth); SetTip(ammoTip, texts.tipAmmo);
                tipsSet = true;
            }
            clock.GetDisplayTime(out int hours, out int minutes);
            Set(dayText, string.IsNullOrEmpty(SeasonName)
                ? string.Format(texts.dayFormat, state.day)
                : string.Format(texts.dayWithSeasonFormat, state.day, SeasonName));
            Set(clockText, string.Format(texts.clockFormat, hours, minutes));
            Set(phaseText, PhaseName(clock.Phase, texts));
            Set(moneyText, string.Format(texts.moneyFormat, state.money));
            Set(trustText, string.Format(texts.trustFormat, state.trust));
            Set(reputationText, string.Format(texts.reputationFormat, state.reputation));
            Set(healthText, string.Format(texts.healthFormat, state.health, state.maxHealth));
            Set(ammoText, string.Format(texts.ammoFormat, state.loadedAmmo, state.reserveAmmo));
        }

        public static string PhaseName(DayPhase phase, GameTexts texts)
        {
            switch (phase)
            {
                case DayPhase.Morning: return texts.phaseMorning;
                case DayPhase.Afternoon: return texts.phaseAfternoon;
                case DayPhase.MorningClosing:
                case DayPhase.AfternoonClosing: return texts.phaseClosing;
                case DayPhase.LunchBreak: return texts.phaseLunchBreak;
                default: return texts.phaseNight;
            }
        }

        private static void Set(TMP_Text field, string value)
        {
            if (field != null && field.text != value) field.text = value;
        }
    }
}
