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
    /// Page d'accueil : Continuer (dernier emplacement joué), Jouer (choix d'un des emplacements de sauvegarde),
    /// Paramètres, Quitter. Panneaux : principal, emplacements, difficulté (nouvelle partie), paramètres.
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

        [Header("Panneau des emplacements de sauvegarde")]
        [SerializeField] private GameObject slotsPanel;
        [SerializeField] private TMP_Text slotsTitle;
        [Tooltip("Conteneur des lignes d'emplacement.")]
        [SerializeField] private Transform slotList;
        [Tooltip("Modèle (désactivé) : un texte « Label », un bouton « ContinueButton » et un bouton « NewButton » (avec textes).")]
        [SerializeField] private GameObject slotTemplate;
        [SerializeField] private Button slotsBackButton;
        [SerializeField] private TMP_Text slotsBackLabel;

        [Header("Panneau difficulté")]
        [SerializeField] private GameObject difficultyPanel;
        [SerializeField] private TMP_Text difficultyTitle;
        [SerializeField] private TMP_Text overwriteWarning;
        [Tooltip("Conteneur des boutons de difficulté (un par profil de GameConfig).")]
        [SerializeField] private Transform difficultyList;
        [Tooltip("Modèle (désactivé) : un bouton avec un texte « Label » et un texte « Description » à côté.")]
        [SerializeField] private GameObject difficultyTemplate;
        [Tooltip("Case « Mode infini » (visible seulement une fois la campagne terminée).")]
        [SerializeField] private Toggle infiniteToggle;
        [SerializeField] private TMP_Text infiniteLabel;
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

        private readonly List<GameObject> generatedRows = new List<GameObject>();
        private readonly List<GameObject> slotRows = new List<GameObject>();
        private int selectedSlot = 1;

        private GameTexts Texts => config.texts;

        private void Start()
        {
            GameSettings.ApplyDisplay();
            AudioManager.Music(a => a.menuMusic);

            titleText.text = Texts.gameTitle;
            newGameLabel.text = Texts.play;
            settingsLabel.text = Texts.settings;
            quitLabel.text = Texts.quit;
            slotsTitle.text = Texts.slotsTitle;
            slotsBackLabel.text = Texts.back;
            difficultyTitle.text = Texts.chooseDifficulty;
            difficultyBackLabel.text = Texts.back;
            settingsTitle.text = Texts.settings;
            settingsBackLabel.text = Texts.back;
            musicLabel.text = Texts.musicVolume;
            sfxLabel.text = Texts.sfxVolume;
            textSpeedLabel.text = Texts.textSpeed;
            fullscreenLabel.text = Texts.fullscreen;

            // « Continuer » reprend le dernier emplacement joué, s'il contient une partie.
            int lastSlot = SaveSystem.LastPlayedSlot;
            bool hasSave = SaveSystem.TryLoadSlot(lastSlot, out RunState saved);
            continueButton.gameObject.SetActive(hasSave);
            if (hasSave) continueLabel.text = string.Format(Texts.continueFormat, saved.day) + DifficultySuffix(saved);
            continueButton.onClick.AddListener(() => Continue(lastSlot));

            newGameButton.onClick.AddListener(() => Show(slotsPanel));
            settingsButton.onClick.AddListener(() => Show(settingsPanel));
            quitButton.onClick.AddListener(Quit);
            slotsBackButton.onClick.AddListener(() => Show(mainPanel));
            difficultyBackButton.onClick.AddListener(() => Show(slotsPanel));
            settingsBackButton.onClick.AddListener(() => Show(mainPanel));

            if (infiniteToggle != null)
            {
                infiniteToggle.transform.parent.gameObject.SetActive(GameSettings.InfiniteUnlocked);
                infiniteToggle.SetIsOnWithoutNotify(false);
                infiniteLabel.text = Texts.infiniteMode + " — " + Texts.infiniteDescription;
            }

            BuildSlotRows();
            BuildDifficultyButtons();
            SetupSettings();
            Show(mainPanel);
        }

        private string DifficultySuffix(RunState state)
        {
            DifficultyProfile difficulty = config.FindDifficulty(state.difficultyId);
            return difficulty != null ? " — " + difficulty.displayName : string.Empty;
        }

        private void Show(GameObject panel)
        {
            mainPanel.SetActive(panel == mainPanel);
            slotsPanel.SetActive(panel == slotsPanel);
            difficultyPanel.SetActive(panel == difficultyPanel);
            settingsPanel.SetActive(panel == settingsPanel);
        }

        private void Continue(int slot)
        {
            GameSession.RequestContinue(slot);
            SceneManager.LoadScene(config.gameScene);
        }

        private void BuildSlotRows()
        {
            foreach (GameObject row in slotRows) Destroy(row);
            slotRows.Clear();
            slotTemplate.SetActive(false);

            for (int slot = 1; slot <= SaveSystem.SlotCount; slot++)
            {
                GameObject row = Instantiate(slotTemplate, slotList);
                row.name = "Slot_" + slot;
                row.SetActive(true);
                bool filled = SaveSystem.TryLoadSlot(slot, out RunState saved);
                DifficultyProfile difficulty = filled ? config.FindDifficulty(saved.difficultyId) : null;
                row.transform.Find("Label").GetComponent<TMP_Text>().text = filled
                    ? string.Format(Texts.slotFormat, slot, saved.day, difficulty != null ? difficulty.displayName : "?")
                    : string.Format(Texts.slotEmptyFormat, slot);

                Transform continueButton = row.transform.Find("ContinueButton");
                continueButton.gameObject.SetActive(filled);
                continueButton.GetComponentInChildren<TMP_Text>().text = Texts.slotContinue;
                Transform newButton = row.transform.Find("NewButton");
                newButton.GetComponentInChildren<TMP_Text>().text = Texts.newGame;

                int captured = slot;
                continueButton.GetComponent<Button>().onClick.AddListener(() => Continue(captured));
                newButton.GetComponent<Button>().onClick.AddListener(() =>
                {
                    selectedSlot = captured;
                    overwriteWarning.text = SaveSystem.HasSaveIn(captured) ? Texts.overwriteWarning : string.Empty;
                    Show(difficultyPanel);
                });
                slotRows.Add(row);
            }
        }

        private void BuildDifficultyButtons()
        {
            foreach (GameObject row in generatedRows) Destroy(row);
            generatedRows.Clear();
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
                    bool infinite = infiniteToggle != null && GameSettings.InfiniteUnlocked && infiniteToggle.isOn;
                    GameSession.RequestNewGame(captured, selectedSlot, infinite);
                    SceneManager.LoadScene(config.gameScene);
                });
                generatedRows.Add(row);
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
