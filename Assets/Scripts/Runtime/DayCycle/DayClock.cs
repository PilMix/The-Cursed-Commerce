using System;
using CursedCommerce.Config;
using UnityEngine;

namespace CursedCommerce.DayCycle
{
    /// <summary>Moments d'une journée (mécanique du jeu, pas du contenu).</summary>
    public enum DayPhase
    {
        /// <summary>Boutique ouverte le matin, le temps s'écoule.</summary>
        Morning,

        /// <summary>Midi passé : porte fermée, on attend que les derniers clients partent.</summary>
        MorningClosing,

        /// <summary>Pause de midi : le temps est arrêté, écran de pause.</summary>
        LunchBreak,

        /// <summary>Boutique ouverte l'après-midi, le temps s'écoule.</summary>
        Afternoon,

        /// <summary>Soir passé : porte fermée, on attend que les derniers clients partent.</summary>
        AfternoonClosing,

        /// <summary>Nuit : le temps est arrêté, écran de nuit.</summary>
        Night
    }

    /// <summary>
    /// Horloge d'une journée. Classe pure (sans MonoBehaviour) : on lui fournit le temps réel écoulé
    /// et l'information « la boutique est-elle vide ? », elle gère l'heure et les changements de moment.
    /// </summary>
    public class DayClock
    {
        private readonly DayScheduleConfig schedule;

        public DayClock(DayScheduleConfig schedule)
        {
            this.schedule = schedule ?? throw new ArgumentNullException(nameof(schedule));
        }

        /// <summary>Heure de jeu actuelle (ex. 10.5 = 10h30).</summary>
        public float Hour { get; private set; }

        public DayPhase Phase { get; private set; } = DayPhase.Night;

        /// <summary>La porte laisse-t-elle entrer de nouveaux clients ?</summary>
        public bool IsDoorOpen => Phase == DayPhase.Morning || Phase == DayPhase.Afternoon;

        /// <summary>Déclenché à chaque changement de moment.</summary>
        public event Action<DayPhase> PhaseChanged;

        /// <summary>Commence une journée : ouverture du matin.</summary>
        public void StartDay()
        {
            Hour = schedule.morningOpeningHour;
            SetPhase(DayPhase.Morning);
        }

        /// <summary>Fait avancer l'horloge de <paramref name="realSeconds"/> secondes réelles.</summary>
        public void Tick(float realSeconds, bool isShopEmpty)
        {
            switch (Phase)
            {
                case DayPhase.Morning:
                    Advance(realSeconds, schedule.morningClosingHour, DayPhase.MorningClosing);
                    break;
                case DayPhase.Afternoon:
                    Advance(realSeconds, schedule.afternoonClosingHour, DayPhase.AfternoonClosing);
                    break;
            }

            // La fermeture ne se termine qu'une fois la boutique vide.
            if (Phase == DayPhase.MorningClosing && isShopEmpty) SetPhase(DayPhase.LunchBreak);
            else if (Phase == DayPhase.AfternoonClosing && isShopEmpty) SetPhase(DayPhase.Night);
        }

        /// <summary>Fin de la pause de midi : réouverture de l'après-midi.</summary>
        public void ResumeAfternoon()
        {
            if (Phase != DayPhase.LunchBreak)
            {
                Debug.LogWarning($"DayClock : réouverture demandée hors de la pause (moment actuel : {Phase}).");
                return;
            }
            Hour = schedule.afternoonOpeningHour;
            SetPhase(DayPhase.Afternoon);
        }

        /// <summary>Heure affichée, arrondie au pas d'affichage (ex. 10h40).</summary>
        public void GetDisplayTime(out int hours, out int minutes)
        {
            int totalMinutes = Mathf.FloorToInt(Hour * 60f + 0.001f);
            int step = Mathf.Max(1, schedule.clockDisplayStepMinutes);
            totalMinutes -= totalMinutes % step;
            hours = totalMinutes / 60;
            minutes = totalMinutes % 60;
        }

        private void Advance(float realSeconds, int closingHour, DayPhase closingPhase)
        {
            Hour += realSeconds / schedule.realSecondsPerGameHour;
            if (Hour >= closingHour)
            {
                Hour = closingHour;
                SetPhase(closingPhase);
            }
        }

        private void SetPhase(DayPhase phase)
        {
            Phase = phase;
            PhaseChanged?.Invoke(phase);
        }
    }
}
