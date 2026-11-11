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

        public void Refresh(RunState state, DayClock clock, GameTexts texts)
        {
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
