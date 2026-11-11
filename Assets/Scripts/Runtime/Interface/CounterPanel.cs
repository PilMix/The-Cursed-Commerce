using System;
using System.Collections.Generic;
using CursedCommerce.Items;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CursedCommerce.Interface
{
    /// <summary>
    /// Interface de la vue vendeur : réplique du client, modes PARLER / EXAMINER, prix, boutons d'action,
    /// outils d'examen. Simple affichage : les décisions sont prises par CounterService via les callbacks.
    /// </summary>
    public class CounterPanel : MonoBehaviour
    {
        [Header("Réplique du client")]
        [SerializeField] private TMP_Text dialogueText;

        [Header("Modes")]
        [SerializeField] private Button talkModeButton;
        [SerializeField] private TMP_Text talkModeLabel;
        [SerializeField] private Button examineModeButton;
        [SerializeField] private TMP_Text examineModeLabel;
        [SerializeField] private GameObject talkGroup;
        [SerializeField] private GameObject examineGroup;

        [Header("PARLER")]
        [SerializeField] private TMP_Text itemInfoText;
        [SerializeField] private TMP_Text priceText;

        [Tooltip("Marge estimée de la transaction (vert = gain, rouge = perte).")]
        [SerializeField] private TMP_Text marginText;

        [SerializeField] private Color gainColor = new Color(0.35f, 0.9f, 0.4f);
        [SerializeField] private Color lossColor = new Color(0.95f, 0.3f, 0.3f);
        [SerializeField] private Button priceMinusLarge;
        [SerializeField] private TMP_Text priceMinusLargeLabel;
        [SerializeField] private Button priceMinusSmall;
        [SerializeField] private TMP_Text priceMinusSmallLabel;
        [SerializeField] private Button pricePlusSmall;
        [SerializeField] private TMP_Text pricePlusSmallLabel;
        [SerializeField] private Button pricePlusLarge;
        [SerializeField] private TMP_Text pricePlusLargeLabel;
        [SerializeField] private Button proposeButton;
        [SerializeField] private TMP_Text proposeLabel;
        [SerializeField] private Button acceptCounterButton;
        [SerializeField] private TMP_Text acceptCounterLabel;
        [SerializeField] private Button dismissButton;
        [SerializeField] private TMP_Text dismissLabel;
        [SerializeField] private TMP_Text feedbackText;

        [Header("Tir")]
        [SerializeField] private Button shootButton;
        [SerializeField] private TMP_Text shootLabel;

        [Header("Retour")]
        [SerializeField] private Button backButton;
        [SerializeField] private TMP_Text backLabel;

        [Header("EXAMINER")]
        [Tooltip("Rangée qui accueille un bouton par outil.")]
        [SerializeField] private Transform toolRow;

        [Tooltip("Bouton modèle (désactivé) copié pour chaque outil.")]
        [SerializeField] private Button toolButtonTemplate;

        [SerializeField] private TMP_Text cluesText;

        // Callbacks branchés par CounterService.
        public Action<int> PriceChangeRequested;
        public Action ProposeRequested;
        public Action AcceptCounterRequested;
        public Action DismissRequested;
        public Action<bool> ExamineModeRequested;
        public Action<ExaminationToolDefinition> ToolSelected;
        public Action BackRequested;
        public Action ShootRequested;

        private int smallStep = 1;
        private int largeStep = 10;
        private readonly List<Button> toolButtons = new List<Button>();

        private void Awake()
        {
            priceMinusLarge.onClick.AddListener(() => PriceChangeRequested?.Invoke(-largeStep));
            priceMinusSmall.onClick.AddListener(() => PriceChangeRequested?.Invoke(-smallStep));
            pricePlusSmall.onClick.AddListener(() => PriceChangeRequested?.Invoke(smallStep));
            pricePlusLarge.onClick.AddListener(() => PriceChangeRequested?.Invoke(largeStep));
            proposeButton.onClick.AddListener(() => ProposeRequested?.Invoke());
            acceptCounterButton.onClick.AddListener(() => AcceptCounterRequested?.Invoke());
            dismissButton.onClick.AddListener(() => DismissRequested?.Invoke());
            talkModeButton.onClick.AddListener(() => ExamineModeRequested?.Invoke(false));
            examineModeButton.onClick.AddListener(() => ExamineModeRequested?.Invoke(true));
            backButton.onClick.AddListener(() => BackRequested?.Invoke());
            shootButton.onClick.AddListener(() => ShootRequested?.Invoke());
            toolButtonTemplate.gameObject.SetActive(false);
        }

        public void Configure(string talkLabel, string examineLabel, string backText, string shootText, int priceStepSmall, int priceStepLarge)
        {
            backLabel.text = backText;
            shootLabel.text = shootText;
            talkModeLabel.text = talkLabel;
            examineModeLabel.text = examineLabel;
            smallStep = priceStepSmall;
            largeStep = priceStepLarge;
            priceMinusLargeLabel.text = "-" + largeStep;
            priceMinusSmallLabel.text = "-" + smallStep;
            pricePlusSmallLabel.text = "+" + smallStep;
            pricePlusLargeLabel.text = "+" + largeStep;
        }

        private readonly Dictionary<ExaminationToolDefinition, Button> toolButtonByTool = new Dictionary<ExaminationToolDefinition, Button>();

        [Tooltip("Petit cadenas affiché sur un outil pas encore débloqué.")]
        [SerializeField] private Sprite lockIcon;

        [Tooltip("Texte du thermomètre (amélioration), caché sans elle.")]
        [SerializeField] private TMP_Text thermometerText;

        public void SetThermometer(string text, bool visible)
        {
            if (thermometerText == null) return;
            if (thermometerText.gameObject.activeSelf != visible) thermometerText.gameObject.SetActive(visible);
            if (visible) thermometerText.text = text;
        }

        /// <summary>Outil disponible ou verrouillé (grisé, cadenas, explication au survol).</summary>
        public void SetToolState(ExaminationToolDefinition tool, bool unlocked, string lockedHint)
        {
            if (tool == null || !toolButtonByTool.TryGetValue(tool, out Button button)) return;
            button.interactable = unlocked;
            Transform lockTransform = button.transform.Find("Lock");
            if (lockTransform == null && lockIcon != null)
            {
                var go = new GameObject("Lock", typeof(RectTransform), typeof(Image));
                go.transform.SetParent(button.transform, false);
                var rect = (RectTransform)go.transform;
                rect.anchorMin = rect.anchorMax = new Vector2(0f, 0.5f);
                rect.sizeDelta = new Vector2(10f, 10f);
                rect.anchoredPosition = new Vector2(8f, 0f);
                var image = go.GetComponent<Image>();
                image.sprite = lockIcon;
                image.raycastTarget = false;
                lockTransform = go.transform;
            }
            if (lockTransform != null) lockTransform.gameObject.SetActive(!unlocked);
            var tip = button.GetComponent<HoverTooltip>();
            if (tip == null) tip = button.gameObject.AddComponent<HoverTooltip>();
            tip.text = unlocked ? string.Empty : lockedHint;
        }

        /// <summary>Crée un bouton par outil d'examen.</summary>
        public void BuildTools(IEnumerable<ExaminationToolDefinition> tools)
        {
            foreach (Button button in toolButtons) Destroy(button.gameObject);
            toolButtons.Clear();
            toolButtonByTool.Clear();
            foreach (ExaminationToolDefinition tool in tools)
            {
                if (tool == null) continue;
                Button button = Instantiate(toolButtonTemplate, toolRow);
                button.gameObject.SetActive(true);
                button.name = "Tool_" + tool.displayName;
                button.GetComponentInChildren<TMP_Text>().text = tool.displayName;
                ExaminationToolDefinition captured = tool;
                button.onClick.AddListener(() => ToolSelected?.Invoke(captured));
                toolButtons.Add(button);
                toolButtonByTool[tool] = button;
            }
        }

        /// <summary>Réplique du client, écrite lettre par lettre si un TypewriterText est présent.</summary>
        public void SetDialogue(string text)
        {
            var typewriter = dialogueText.GetComponent<TypewriterText>();
            if (typewriter != null) typewriter.Play(text);
            else dialogueText.text = text;
        }
        public void SetItemInfo(string text) => itemInfoText.text = text;
        public void SetPrice(string text) => priceText.text = text;

        /// <summary>Affiche la marge (vert si &gt; 0, rouge si &lt; 0). Format : « {0} € » avec {0} signé.</summary>
        public void SetMargin(int margin, string format, bool visible)
        {
            if (marginText == null) return;
            marginText.gameObject.SetActive(visible);
            if (!visible) return;
            string signed = margin > 0 ? "+" + margin : margin.ToString();
            marginText.text = string.Format(format, signed);
            marginText.color = margin >= 0 ? gainColor : lossColor;
        }
        public void SetFeedback(string text) => feedbackText.text = text;
        public void SetClues(string text) => cluesText.text = text;

        /// <summary>Affiche le mode PARLER ou EXAMINER.</summary>
        public void ShowMode(bool examine, bool examineAvailable)
        {
            talkGroup.SetActive(!examine);
            examineGroup.SetActive(examine);
            talkModeButton.interactable = examine;
            examineModeButton.interactable = !examine && examineAvailable;
        }

        /// <summary>Active / désactive les commandes de négociation.</summary>
        public void SetTalkControls(bool canNegotiate, string proposeText, string acceptCounterText, bool canDismiss, string dismissText)
        {
            priceMinusLarge.interactable = canNegotiate;
            priceMinusSmall.interactable = canNegotiate;
            pricePlusSmall.interactable = canNegotiate;
            pricePlusLarge.interactable = canNegotiate;
            proposeButton.gameObject.SetActive(canNegotiate);
            proposeLabel.text = proposeText;
            bool hasCounter = !string.IsNullOrEmpty(acceptCounterText);
            acceptCounterButton.gameObject.SetActive(hasCounter);
            if (hasCounter) acceptCounterLabel.text = acceptCounterText;
            dismissButton.gameObject.SetActive(canDismiss);
            dismissLabel.text = dismissText;
        }

        public void SetVisible(bool visible) => gameObject.SetActive(visible);

        [Header("Humeur du client")]
        [Tooltip("Groupe de la barre d'humeur (affiché seulement pendant une négociation).")]
        [SerializeField] private GameObject moodGroup;

        [Tooltip("Remplissage de la barre : sa hauteur suit l'humeur (pivot en bas).")]
        [SerializeField] private RectTransform moodFill;

        [SerializeField] private Image moodFillImage;
        [SerializeField] private Color unhappyColor = new Color(0.9f, 0.25f, 0.2f);
        [SerializeField] private Color happyColor = new Color(0.3f, 0.85f, 0.35f);

        /// <summary>Humeur du client entre 0 (mécontent) et 1 (content).</summary>
        public void SetMood(float mood01, bool visible)
        {
            if (moodGroup == null) return;
            if (moodGroup.activeSelf != visible) moodGroup.SetActive(visible);
            if (!visible) return;
            mood01 = Mathf.Clamp01(mood01);
            moodFill.localScale = new Vector3(1f, mood01, 1f);
            moodFillImage.color = Color.Lerp(unhappyColor, happyColor, mood01);
        }

        /// <summary>Le bouton TIRER n'est utilisable que face à un client.</summary>
        public void SetShootAvailable(bool available) => shootButton.interactable = available;
    }
}
