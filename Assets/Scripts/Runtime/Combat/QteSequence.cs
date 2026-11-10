using UnityEngine;

namespace CursedCommerce.Combat
{
    /// <summary>
    /// Déroulé d'une suite de QTE (classe pure, testable) : fenêtres de temps qui raccourcissent,
    /// réussites / échecs, dégâts par échec.
    /// </summary>
    public class QteSequence
    {
        public int Count { get; }
        public int Index { get; private set; }
        public int Successes { get; private set; }
        public int Failures { get; private set; }
        public int DamagePerFailure { get; }

        /// <summary>Durée de la fenêtre du QTE en cours (secondes).</summary>
        public float CurrentWindow { get; private set; }

        /// <summary>Temps restant pour le QTE en cours (secondes).</summary>
        public float TimeLeft { get; private set; }

        public bool IsFinished => Index >= Count;
        public bool AllSucceeded => IsFinished && Failures == 0;

        private readonly float speedup;

        public QteSequence(int count, float firstWindowSeconds, float speedupFactor, int totalDamage)
        {
            Count = Mathf.Max(1, count);
            speedup = Mathf.Clamp(speedupFactor, 0.05f, 1f);
            CurrentWindow = Mathf.Max(0.1f, firstWindowSeconds);
            TimeLeft = CurrentWindow;
            DamagePerFailure = Mathf.CeilToInt(Mathf.Max(0, totalDamage) / (float)Count);
        }

        /// <summary>Fait passer le temps. Renvoie true si le QTE en cours vient d'expirer (échec).</summary>
        public bool Tick(float seconds)
        {
            if (IsFinished) return false;
            TimeLeft -= seconds;
            if (TimeLeft > 0f) return false;
            Resolve(false);
            return true;
        }

        /// <summary>Le joueur a appuyé : bonne touche ou non.</summary>
        public void Resolve(bool success)
        {
            if (IsFinished) return;
            if (success) Successes++;
            else Failures++;
            Index++;
            CurrentWindow *= speedup;
            TimeLeft = CurrentWindow;
        }
    }
}
