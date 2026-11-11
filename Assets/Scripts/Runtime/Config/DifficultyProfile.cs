using CursedCommerce.Items;
using UnityEngine;

namespace CursedCommerce.Config
{
    /// <summary>
    /// Profil de difficulté, choisi au lancement d'une nouvelle partie (page d'accueil) et gardé dans la sauvegarde.
    /// Les profils proposés sont listés dans GameConfig.
    /// </summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Settings + "Difficulté", fileName = "Difficulty_")]
    public class DifficultyProfile : ContentDefinition
    {
        [Tooltip("Nom affiché de la difficulté.")]
        public string displayName = "Normal";

        [Tooltip("Explication affichée sous le bouton, sur la page d'accueil.")]
        [TextArea(1, 3)] public string description = "";

        [Tooltip("Probabilité (%) qu'un client NORMAL montre un faux indice (sueur, tic…). " +
                 "0 en Normal : tout indice trahit un mimic.")]
        [Range(0, 100)] public int falseTellChancePercent;

        [Header("Économie")]
        [Tooltip("Multiplicateur de l'argent de départ.")]
        [Range(0.2f, 3f)] public float startingMoneyMultiplier = 1f;

        [Tooltip("Multiplicateur du loyer.")]
        [Range(0.2f, 3f)] public float rentMultiplier = 1f;

        [Header("Créatures")]
        [Tooltip("Multiplicateur de la part de créatures parmi les clients.")]
        [Range(0f, 3f)] public float entityPercentMultiplier = 1f;

        [Tooltip("Jours de décalage de l'arrivée de chaque nouvelle créature (+3 = elles arrivent 3 jours plus tard).")]
        [Range(-10, 20)] public int creatureDelayDays;

        [Tooltip("Multiplicateur du temps avant que les indices de visage apparaissent au comptoir (0,5 = deux fois plus vite).")]
        [Range(0.2f, 3f)] public float tellRevealMultiplier = 1f;

        [Header("Combats")]
        [Tooltip("Multiplicateur des dégâts reçus par le vendeur.")]
        [Range(0.2f, 3f)] public float damageTakenMultiplier = 1f;

        [Tooltip("Multiplicateur du temps pour cliquer les cibles des QTE (1,4 = 40 % de temps en plus).")]
        [Range(0.3f, 3f)] public float qteTimeMultiplier = 1f;

        [Tooltip("Multiplicateur des PV des boss.")]
        [Range(0.2f, 3f)] public float bossHealthMultiplier = 1f;
    }
}
