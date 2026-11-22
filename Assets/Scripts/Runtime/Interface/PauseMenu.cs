using CursedCommerce.Config;
using CursedCommerce.Controls;
using CursedCommerce.Core;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CursedCommerce.Interface
{
    /// <summary>
    /// Menu pause (Échap) : arrête le temps (Time.timeScale = 0), propose Reprendre, Paramètres et Menu principal.
    /// </summary>
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] private GameController game;
        [SerializeField] private GameInput input;

        [Header("Panneaux")]
        [Tooltip("Fond + panneau du menu pause (masqué hors pause).")]
        [SerializeField] private GameObject root;
        [SerializeField] private GameObject mainPanel;
        [SerializeField] private GameObject settingsPanel;

        [Header("Panneau principal")]
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text warningText;
        [SerializeField] private Button resumeButton;
        [SerializeField] private TMP_Text resumeLabel;
        [SerializeField] private Button settingsButton;
        [SerializeField] private TMP_Text settingsLabel;
        [SerializeField] private Button menuButton;
        [SerializeField] private TMP_Text menuLabel;

        [Header("Panneau paramètres")]
        [SerializeField] private TMP_Text settingsTitle;
        [SerializeField] private TMP_Text musicLabel;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private TMP_Text sfxLabel;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private TMP_Text textSpeedLabel;
        [SerializeField] private Slider textSpeedSlider;
        [SerializeField] private TMP_Text fullscreenLabel;
        [SerializeField] private Toggle fullscreenToggle;

        [Tooltip("Case « Conseils » (bulles de première rencontre). Facultatif.")]
        [SerializeField] private TMP_Text hintsLabel;
        [SerializeField] private Toggle hintsToggle;
        [SerializeField] private Button settingsBackButton;
        [SerializeField] private TMP_Text settingsBackLabel;

        public bool IsPaused { get; private set; }

        private void Start()
        {
            GameTexts texts = game.Config.texts;
            titleText.text = texts.pauseTitle;
            warningText.text = texts.pauseQuitWarning;
            resumeLabel.text = texts.resume;
            settingsLabel.text = texts.settings;
            menuLabel.text = texts.backToMenu;
            settingsTitle.text = texts.settings;
            musicLabel.text = texts.musicVolume;
            sfxLabel.text = texts.sfxVolume;
            textSpeedLabel.text = texts.textSpeed;
            fullscreenLabel.text = texts.fullscreen;
            if (hintsLabel != null) hintsLabel.text = texts.hintsSetting;
            settingsBackLabel.text = texts.back;

            resumeButton.onClick.AddListener(Resume);
            settingsButton.onClick.AddListener(() => ShowSettings(true));
            settingsBackButton.onClick.AddListener(() => ShowSettings(false));
            menuButton.onClick.AddListener(BackToMenu);

            textSpeedSlider.minValue = 0.5f;
            textSpeedSlider.maxValue = 3f;
            musicSlider.onValueChanged.AddListener(v => GameSettings.MusicVolume = v);
            sfxSlider.onValueChanged.AddListener(v => GameSettings.SfxVolume = v);
            textSpeedSlider.onValueChanged.AddListener(v => GameSettings.TextSpeed = v);
            fullscreenToggle.onValueChanged.AddListener(v => GameSettings.Fullscreen = v);
            if (hintsToggle != null) hintsToggle.onValueChanged.AddListener(v => GameSettings.ShowHints = v);

            root.SetActive(false);
        }

        private void Update()
        {
            if (!input.PausePressedThisFrame) return;
            if (IsPaused) Resume();
            else if (!game.IsRunEnded) Pause();
        }

        public void Pause()
        {
            IsPaused = true;
            Time.timeScale = 0f;
            TooltipView.Hide();
            musicSlider.SetValueWithoutNotify(GameSettings.MusicVolume);
            sfxSlider.SetValueWithoutNotify(GameSettings.SfxVolume);
            textSpeedSlider.SetValueWithoutNotify(GameSettings.TextSpeed);
            fullscreenToggle.SetIsOnWithoutNotify(GameSettings.Fullscreen);
            if (hintsToggle != null) hintsToggle.SetIsOnWithoutNotify(GameSettings.ShowHints);
            ShowSettings(false);
            root.SetActive(true);
        }

        public void Resume()
        {
            IsPaused = false;
            Time.timeScale = 1f;
            root.SetActive(false);
        }

        private void ShowSettings(bool show)
        {
            mainPanel.SetActive(!show);
            settingsPanel.SetActive(show);
        }

        private void BackToMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(game.Config.mainMenuScene);
        }

        private void OnDestroy()
        {
            // Ne jamais laisser le jeu figé en changeant de scène.
            Time.timeScale = 1f;
        }
    }
}
