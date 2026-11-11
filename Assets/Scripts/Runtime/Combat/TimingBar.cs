using UnityEngine;

namespace CursedCommerce.Combat
{
    /// <summary>
    /// Barre de timing d'un coup de combat (façon Undertale) : un curseur va et vient sur la barre, le joueur doit
    /// l'arrêter (Espace ou clic) dans la zone colorée. Classe pure (testable) ; positions de 0 à 1.
    /// </summary>
    public class TimingBar
    {
        /// <summary>Centre de la zone à viser (0..1).</summary>
        public float ZoneCenter { get; }

        /// <summary>Largeur de la zone (0..1).</summary>
        public float ZoneWidth { get; }

        /// <summary>Durée d'un aller du curseur (secondes).</summary>
        public float SweepSeconds { get; }

        /// <summary>Position actuelle du curseur (0..1).</summary>
        public float Cursor { get; private set; }

        private float elapsed;

        public TimingBar(float zoneCenter, float zoneWidth, float sweepSeconds)
        {
            ZoneWidth = Mathf.Clamp(zoneWidth, 0.01f, 1f);
            ZoneCenter = Mathf.Clamp(zoneCenter, ZoneWidth / 2f, 1f - ZoneWidth / 2f);
            SweepSeconds = Mathf.Max(0.05f, sweepSeconds);
        }

        /// <summary>Fait avancer le curseur (aller-retour continu).</summary>
        public void Tick(float seconds)
        {
            elapsed += seconds;
            Cursor = Mathf.PingPong(elapsed / SweepSeconds, 1f);
        }

        /// <summary>Le curseur est-il dans la zone ?</summary>
        public bool IsInZone => Mathf.Abs(Cursor - ZoneCenter) <= ZoneWidth / 2f;
    }
}
