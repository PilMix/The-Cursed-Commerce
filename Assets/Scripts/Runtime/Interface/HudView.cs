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

        /// <summary>Met à jour l'affichage à partir de l'état de la partie.</summary>
        public void Refresh(RunState state, DayClock clock, GameTexts texts)
        {
            clock.GetDisplayTime(out int hours, out int minutes);
            Set(dayText, string.Format(texts.dayFormat, state.day));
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
