using UnityEngine;

namespace CursedCommerce.Config
{
    /// <summary>
    /// Profil de difficulté. Pour changer de difficulté, glisser un autre profil dans GameConfig.
    /// </summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Settings + "Difficulté", fileName = "Difficulty_")]
    public class DifficultyProfile : ScriptableObject
    {
        [Tooltip("Nom affiché de la difficulté.")]
        public string displayName = "Normal";

        [Tooltip("Probabilité (%) qu'un client NORMAL montre un faux indice (sueur, tic…). " +
                 "0 en Normal : tout indice trahit un mimic.")]
        [Range(0, 100)] public int falseTellChancePercent;
    }
}
