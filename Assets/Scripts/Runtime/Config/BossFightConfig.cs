using UnityEngine;

namespace CursedCommerce.Config
{
    /// <summary>Réglages communs à tous les combats de boss (arrivée, boîte d'esquive, jauge de frappe).</summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Settings + "Combat de boss", fileName = "BossFight")]
    public class BossFightConfig : ScriptableObject
    {
        [Header("Arrivée")]
        [Tooltip("Un boss vient tous les N jours (7 = le soir du dernier jour de chaque semaine).")]
        [Range(2, 30)] public int bossEveryDays = 7;

        [Tooltip("Heure de jeu à laquelle le boss entre dans la boutique (avant la fermeture du soir).")]
        [Range(8f, 20f)] public float arrivalHour = 19f;

        [Header("Esquive")]
        [Tooltip("Taille de la boîte où l'on bouge le cœur, en pixels d'écran (référence 640×360).")]
        public Vector2 boxSize = new Vector2(220f, 110f);

        [Tooltip("Vitesse du cœur, en pixels d'écran par seconde.")]
        [Min(10f)] public float heartSpeed = 120f;

        [Tooltip("Taille du cœur, en pixels d'écran.")]
        [Range(4f, 24f)] public float heartSize = 10f;

        [Tooltip("Réduction des zones de collision (1 = taille réelle ; 0,7 = plus permissif).")]
        [Range(0.3f, 1f)] public float hitboxScale = 0.7f;

        [Tooltip("Invincibilité après avoir été touché, en secondes réelles (le cœur clignote).")]
        [Range(0f, 3f)] public float invulnerabilitySeconds = 1f;

        [Tooltip("Temps maximum, après la fin d'une vague, pour que les derniers projectiles sortent (secondes).")]
        [Range(0f, 5f)] public float maxDrainSeconds = 2f;

        [Header("Frappe (jauge de timing)")]
        [Tooltip("Temps que met le curseur pour traverser la jauge, en secondes réelles (plus court = plus dur).")]
        [Range(0.3f, 4f)] public float gaugeCrossSeconds = 1.3f;

        [Tooltip("Zone ratée aux bords de la jauge, en % de précision (0 = toujours au moins les dégâts min).")]
        [Range(0, 90)] public int missZonePercent = 15;

        [Tooltip("Temps d'affichage du résultat d'une frappe avant la vague suivante, en secondes réelles.")]
        [Range(0.2f, 3f)] public float attackResultSeconds = 1f;

        [Header("Images")]
        [Tooltip("Sprite du cœur (vide = carré).")]
        public Sprite heartSprite;

        [Tooltip("Sprite par défaut des projectiles.")]
        public Sprite defaultProjectileSprite;
    }
}
