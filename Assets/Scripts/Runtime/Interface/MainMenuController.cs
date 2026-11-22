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
    /// Page d'accueil : Charger une sauvegarde, Nouvelle partie, Paramètres, Quitter. Les deux premiers ouvrent le
    /// panneau des emplacements : on clique sur un emplacement (il grossit un peu, mis en avant), puis Charger ou
    /// Commencer ici (→ choix de la difficulté).
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [Tooltip("Configuration du jeu (textes, difficultés, nom des scènes).")]
        [SerializeField] private GameConfig config;

        [Header("Panneau principal")]
        [SerializeField] private GameObject mainPanel;
        [SerializeField] private TMP_Text titleText;

        [Tooltip("Enseigne du jeu, visible seulement sur le panneau principal.")]
        [SerializeField] private GameObject logo;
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
        [Tooltip("Modèle (désactivé) : un bouton (toute la ligne) avec un texte « Label » et une image « Highlight ».")]
        [SerializeField] private GameObject slotTemplate;

        [Tooltip("Bouton d'action sous la liste : Charger / Commencer ici.")]
        [SerializeField] private Button slotActionButton;
        [SerializeField] private TMP_Text slotActionLabel;

        [Tooltip("Agrandissement de l'emplacement sélectionné (1,07 = +7 %).")]
        [SerializeField] private float selectedScale = 1.07f;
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

        [Tooltip("Case « Conseils » (bulles de première rencontre). Facultatif.")]
        [SerializeField] private TMP_Text hintsLabel;
        [SerializeField] private Toggle hintsToggle;
        [SerializeField] private Button settingsBackButton;
        [SerializeField] private TMP_Text settingsBackLabel;

        private readonly List<GameObject> generatedRows = new List<GameObject>();
        private readonly List<GameObject> slotRows = new List<GameObject>();
        private int selectedSlot = 1;
        private bool loadMode;
        private bool hasAnySave;

        private GameTexts Texts => config.texts;

        private void Start()
        {
            GameSettings.ApplyDisplay();
            AudioManager.Music(a => a.menuMusic);

            titleText.text = Texts.gameTitle;
            newGameLabel.text = Texts.newGame;
            continueLabel.text = Texts.loadGame;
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
            if (hintsLabel != null) hintsLabel.text = Texts.hintsSetting;

            // « Charger une sauvegarde » : seulement s'il existe au moins une partie.
            for (int slot = 1; slot <= SaveSystem.SlotCount; slot++) hasAnySave |= SaveSystem.HasSaveIn(slot);
            continueButton.interactable = hasAnySave;
            continueButton.onClick.AddListener(() => OpenSlots(true));
            newGameButton.onClick.AddListener(() => OpenSlots(false));
            slotActionButton.onClick.AddListener(SlotAction);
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

        private void OpenSlots(bool load)
        {
            loadMode = load;
            slotsTitle.text = load ? Texts.loadTitle : Texts.newGameTitle;
            selectedSlot = SaveSystem.LastPlayedSlot;
            if (load && !SaveSystem.HasSaveIn(selectedSlot))
            {
                for (int slot = 1; slot <= SaveSystem.SlotCount; slot++)
                {
                    if (SaveSystem.HasSaveIn(slot)) { selectedSlot = slot; break; }
                }
            }
            Show(slotsPanel);
            RefreshSlotSelection(true);
        }

        private void SelectSlot(int slot)
        {
            selectedSlot = slot;
            RefreshSlotSelection(false);
        }

        private bool IsSelectable(int slot) => !loadMode || SaveSystem.HasSaveIn(slot);

        private void RefreshSlotSelection(bool instant)
        {
            for (int i = 0; i < slotRows.Count; i++)
            {
                int slot = i + 1;
                bool selected = slot == selectedSlot && IsSelectable(slot);
                slotRows[i].GetComponent<Button>().interactable = IsSelectable(slot);
                Transform highlight = slotRows[i].transform.Find("Highlight");
                if (highlight != null) highlight.gameObject.SetActive(selected);
                if (instant) slotRows[i].transform.localScale = Vector3.one * (selected ? selectedScale : 1f);
            }
            slotActionButton.interactable = IsSelectable(selectedSlot);
            slotActionLabel.text = loadMode ? Texts.loadSelected : Texts.startInSlot;
        }

        private void SlotAction()
        {
            if (loadMode)
            {
                if (SaveSystem.HasSaveIn(selectedSlot)) Continue(selectedSlot);
                return;
            }
            overwriteWarning.text = SaveSystem.HasSaveIn(selectedSlot) ? Texts.overwriteWarning : string.Empty;
            Show(difficultyPanel);
        }

        private void Update()
        {
            // Petit effet de zoom : l'emplacement sélectionné grossit doucement.
            for (int i = 0; i < slotRows.Count; i++)
            {
                bool selected = i + 1 == selectedSlot && IsSelectable(i + 1);
                Transform row = slotRows[i].transform;
                float scale = Mathf.MoveTowards(row.localScale.x, selected ? selectedScale : 1f, Time.unscaledDeltaTime * 0.6f);
                row.localScale = new Vector3(scale, scale, 1f);
            }
        }

        private void Show(GameObject panel)
        {
            mainPanel.SetActive(panel == mainPanel);
            if (logo != null) logo.SetActive(panel == mainPanel);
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

                int captured = slot;
                row.GetComponent<Button>().onClick.AddListener(() => SelectSlot(captured));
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
            if (hintsToggle != null) hintsToggle.SetIsOnWithoutNotify(GameSettings.ShowHints);

            musicSlider.onValueChanged.AddListener(v => GameSettings.MusicVolume = v);
            sfxSlider.onValueChanged.AddListener(v => GameSettings.SfxVolume = v);
            textSpeedSlider.onValueChanged.AddListener(v => GameSettings.TextSpeed = v);
            fullscreenToggle.onValueChanged.AddListener(v => GameSettings.Fullscreen = v);
            if (hintsToggle != null) hintsToggle.onValueChanged.AddListener(v => GameSettings.ShowHints = v);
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
