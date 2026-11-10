using UnityEngine;

namespace CursedCommerce.Config
{
    /// <summary>
    /// Point d'entrée de tous les réglages : les scènes ne référencent que cet asset,
    /// qui pointe vers les réglages détaillés (journée, économie, arme, textes).
    /// </summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Settings + "Configuration du jeu", fileName = "GameConfig", order = 0)]
    public class GameConfig : ScriptableObject
    {
        [Header("Réglages détaillés")]
        [Tooltip("Horaires et rythme d'une journée.")]
        public DayScheduleConfig daySchedule;

        [Tooltip("Argent, loyer, confiance, réputation, santé.")]
        public EconomyConfig economy;

        [Tooltip("Munitions, rechargement, dégâts, améliorations.")]
        public WeaponConfig weapon;

        [Tooltip("Tous les textes de l'interface.")]
        public GameTexts texts;

        [Header("Scènes (noms exacts, présentes dans les Build Profiles)")]
        [Tooltip("Scène du menu principal.")]
        public string mainMenuScene = "MainMenu";

        [Tooltip("Scène de jeu (boutique + vue vendeur).")]
        public string gameScene = "Game";

        private void OnValidate()
        {
            if (daySchedule == null) Debug.LogError($"[{name}] Réglages de journée manquants.", this);
            if (economy == null) Debug.LogError($"[{name}] Réglages d'économie manquants.", this);
            if (weapon == null) Debug.LogError($"[{name}] Réglages d'arme manquants.", this);
            if (texts == null) Debug.LogError($"[{name}] Textes de l'interface manquants.", this);
        }
    }
}
