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
    }
}
