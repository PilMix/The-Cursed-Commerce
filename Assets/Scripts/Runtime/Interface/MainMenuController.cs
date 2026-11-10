using System.Collections.Generic;
using CursedCommerce.Config;
using CursedCommerce.Core;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CursedCommerce.Interface
{
    /// <summary>
    /// Page d'accueil : Continuer, Nouvelle partie (choix de la difficulté), Paramètres, Quitter.
    /// Trois panneaux : principal, difficulté, paramètres.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [Tooltip("Configuration du jeu (textes, difficultés, nom des scènes).")]
        [SerializeField] private GameConfig config;

        [Header("Panneau principal")]
        [SerializeField] private GameObject mainPanel;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private Button continueButton;
        [SerializeField] private TMP_Text continueLabel;
        [SerializeField] private Button newGameButton;
        [SerializeField] private TMP_Text newGameLabel;
        [SerializeField] private Button settingsButton;
        [SerializeField] private TMP_Text settingsLabel;
        [SerializeField] private Button quitButton;
        [SerializeField] private TMP_Text quitLabel;

        [Header("Panneau difficulté")]
        [SerializeField] private GameObject difficultyPanel;
        [SerializeField] private TMP_Text difficultyTitle;
        [SerializeField] private TMP_Text overwriteWarning;
        [Tooltip("Conteneur des boutons de difficulté (un par profil de GameConfig).")]
        [SerializeField] private Transform difficultyList;
        [Tooltip("Modèle (désactivé) : un bouton avec un texte « Label » et un texte « Description » à côté.")]
        [SerializeField] private GameObject difficultyTemplate;
        [SerializeField] private Button difficultyBackButton;
        [SerializeField] private TMP_Text difficultyBackLabel;

        [Header("Panneau paramètres")]
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private TMP_Text settingsTitle;
        [SerializeField] private TMP_Text musicLabel;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private TMP_Text sfxLabel;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private TMP_Text textSpeedLabel;
        [SerializeField] private Slider textSpeedSlider;
        [SerializeField] private TMP_Text fullscreenLabel;
        [SerializeField] private Toggle fullscreenToggle;
        [SerializeField] private Button settingsBackButton;
        [SerializeField] private TMP_Text settingsBackLabel;

        private readonly List<GameObject> difficultyRows = new List<GameObject>();

        private void Start()
        {
            GameSettings.ApplyDisplay();
            AudioManager.Music(a => a.menuMusic);
            GameTexts texts = config.texts;

            titleText.text = texts.gameTitle;
            newGameLabel.text = texts.newGame;
            settingsLabel.text = texts.settings;
            quitLabel.text = texts.quit;
            difficultyTitle.text = texts.chooseDifficulty;
            difficultyBackLabel.text = texts.back;
            settingsTitle.text = texts.settings;
            settingsBackLabel.text = texts.back;
            musicLabel.text = texts.musicVolume;
            sfxLabel.text = texts.sfxVolume;
            textSpeedLabel.text = texts.textSpeed;
            fullscreenLabel.text = texts.fullscreen;

            bool hasSave = SaveSystem.TryLoad(out RunState saved);
            continueButton.gameObject.SetActive(hasSave);
            if (hasSave)
            {
                DifficultyProfile savedDifficulty = config.FindDifficulty(saved.difficultyId);
                continueLabel.text = string.Format(texts.continueFormat, saved.day)
                                     + (savedDifficulty != null ? " — " + savedDifficulty.displayName : string.Empty);
            }
            overwriteWarning.text = hasSave ? texts.overwriteWarning : string.Empty;

            continueButton.onClick.AddListener(() =>
            {
                GameSession.RequestContinue();
                SceneManager.LoadScene(config.gameScene);
            });
            newGameButton.onClick.AddListener(() => Show(difficultyPanel));
            settingsButton.onClick.AddListener(() => Show(settingsPanel));
            quitButton.onClick.AddListener(Quit);
            difficultyBackButton.onClick.AddListener(() => Show(mainPanel));
            settingsBackButton.onClick.AddListener(() => Show(mainPanel));

            BuildDifficultyButtons();
            SetupSettings();
            Show(mainPanel);
        }

        private void Show(GameObject panel)
        {
            mainPanel.SetActive(panel == mainPanel);
            difficultyPanel.SetActive(panel == difficultyPanel);
            settingsPanel.SetActive(panel == settingsPanel);
        }

        private void BuildDifficultyButtons()
        {
            foreach (GameObject row in difficultyRows) Destroy(row);
            difficultyRows.Clear();
            difficultyTemplate.SetActive(false);

            foreach (DifficultyProfile profile in config.difficulties)
            {
                if (profile == null) continue;
                GameObject row = Instantiate(difficultyTemplate, difficultyList);
                row.name = "Difficulty_" + profile.displayName;
                row.SetActive(true);
                row.transform.Find("Button/Label").GetComponent<TMP_Text>().text = profile.displayName;
                row.transform.Find("Description").GetComponent<TMP_Text>().text = profile.description;
                DifficultyProfile captured = profile;
                row.transform.Find("Button").GetComponent<Button>().onClick.AddListener(() =>
                {
                    GameSession.RequestNewGame(captured);
                    SceneManager.LoadScene(config.gameScene);
                });
                difficultyRows.Add(row);
            }
        }

        private void SetupSettings()
        {
            musicSlider.SetValueWithoutNotify(GameSettings.MusicVolume);
            sfxSlider.SetValueWithoutNotify(GameSettings.SfxVolume);
            textSpeedSlider.minValue = 0.5f;
            textSpeedSlider.maxValue = 3f;
            textSpeedSlider.SetValueWithoutNotify(GameSettings.TextSpeed);
            fullscreenToggle.SetIsOnWithoutNotify(GameSettings.Fullscreen);

            musicSlider.onValueChanged.AddListener(v => GameSettings.MusicVolume = v);
            sfxSlider.onValueChanged.AddListener(v => GameSettings.SfxVolume = v);
            textSpeedSlider.onValueChanged.AddListener(v => GameSettings.TextSpeed = v);
            fullscreenToggle.onValueChanged.AddListener(v => GameSettings.Fullscreen = v);
        }

        private static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
