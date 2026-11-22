using System;
using UnityEngine;

namespace CursedCommerce.Core
{
    /// <summary>
    /// Paramètres du joueur (page d'accueil > Paramètres), enregistrés sur le PC (PlayerPrefs),
    /// indépendants des sauvegardes de partie.
    /// </summary>
    public static class GameSettings
    {
        private const string MusicKey = "settings.musicVolume";
        private const string SfxKey = "settings.sfxVolume";
        private const string FullscreenKey = "settings.fullscreen";
        private const string TextSpeedKey = "settings.textSpeed";
        private const string InfiniteKey = "progress.infiniteUnlocked";
        private const string HintsKey = "settings.hints";

        /// <summary>Bulles de conseil à la première rencontre (créature, outil, événement, boss).</summary>
        public static bool ShowHints
        {
            get => PlayerPrefs.GetInt(HintsKey, 1) == 1;
            set
            {
                PlayerPrefs.SetInt(HintsKey, value ? 1 : 0);
                PlayerPrefs.Save();
                Changed?.Invoke();
            }
        }

        /// <summary>Mode infini débloqué (campagne terminée au moins une fois sur ce PC).</summary>
        public static bool InfiniteUnlocked
        {
            get => PlayerPrefs.GetInt(InfiniteKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(InfiniteKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>Déclenché quand un paramètre change (le système audio s'y abonne).</summary>
        public static event Action Changed;

        /// <summary>Volume de la musique, de 0 à 1.</summary>
        public static float MusicVolume
        {
            get => PlayerPrefs.GetFloat(MusicKey, 0.7f);
            set => Save(MusicKey, Mathf.Clamp01(value));
        }

        /// <summary>Volume des effets sonores, de 0 à 1.</summary>
        public static float SfxVolume
        {
            get => PlayerPrefs.GetFloat(SfxKey, 0.8f);
            set => Save(SfxKey, Mathf.Clamp01(value));
        }

        /// <summary>Vitesse d'écriture des dialogues : multiplicateur de 0,5 (lent) à 3 (rapide).</summary>
        public static float TextSpeed
        {
            get => PlayerPrefs.GetFloat(TextSpeedKey, 1f);
            set => Save(TextSpeedKey, Mathf.Clamp(value, 0.5f, 3f));
        }

        public static bool Fullscreen
        {
            get => PlayerPrefs.GetInt(FullscreenKey, 1) == 1;
            set
            {
                PlayerPrefs.SetInt(FullscreenKey, value ? 1 : 0);
                PlayerPrefs.Save();
                ApplyDisplay();
                Changed?.Invoke();
            }
        }

        /// <summary>Applique le mode d'affichage (plein écran ou fenêtré).</summary>
        public static void ApplyDisplay()
        {
            Screen.fullScreenMode = Fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
        }

        private static void Save(string key, float value)
        {
            PlayerPrefs.SetFloat(key, value);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }
    }
}
