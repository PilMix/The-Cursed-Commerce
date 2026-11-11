using System;
using System.Collections.Generic;
using CursedCommerce.Config;
using CursedCommerce.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CursedCommerce.Interface
{
    /// <summary>
    /// Écran plein (fond opaque) de la pause de midi et de la nuit. À gauche (≈ 65 %) la boutique en onglets
    /// — Services, Grossiste, Atelier (la nuit seulement) — sous forme de cartes avec icône ; à droite (≈ 35 %)
    /// le panier : lignes retirables, total, argent avant / après, et le bouton qui paie tout puis continue.
    /// </summary>
    public class ServiceScreen : MonoBehaviour
    {
        private enum Tab { Services, Wholesaler, Workshop }

        [Header("En-tête")]
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text infoText;

        [Header("Onglets (Services, Grossiste, Atelier)")]
        [SerializeField] private Button[] tabButtons = new Button[3];
        [SerializeField] private TMP_Text[] tabLabels = new TMP_Text[3];

        [Tooltip("Couleur de l'onglet ouvert.")]
        [SerializeField] private Color tabActiveColor = new Color(0.55f, 0.38f, 0.2f);

        [Tooltip("Couleur des autres onglets.")]
        [SerializeField] private Color tabIdleColor = new Color(0.22f, 0.16f, 0.12f);

        [Header("Cartes")]
        [Tooltip("Contenu défilant de la boutique (VerticalLayoutGroup).")]
        [SerializeField] private RectTransform content;
        [SerializeField] private ScrollRect scroll;

        [Tooltip("Modèles désactivés : titre de section, grille, carte (enfants Icon, Title, Desc, Badge, Button/Label, Lock/LockText).")]
        [SerializeField] private GameObject headerTemplate;
        [SerializeField] private GameObject gridTemplate;
        [SerializeField] private GameObject cardTemplate;

        [Tooltip("Icônes des services (munitions, soins, arme, pellicules, réparation, Givre & Fils).")]
        [SerializeField] private ShopIcons icons = new ShopIcons();

        [Header("Panier")]
        [SerializeField] private TMP_Text cartTitle;
        [SerializeField] private Transform cartRows;

        [Tooltip("Ligne modèle (désactivée) : Icon, Label, Price, RemoveButton.")]
        [SerializeField] private GameObject cartRowTemplate;
        [SerializeField] private TMP_Text cartEmptyText;
        [SerializeField] private TMP_Text cartTotalText;
        [SerializeField] private TMP_Text cartMoneyText;
        [SerializeField] private TMP_Text feedbackText;
        [SerializeField] private Button continueButton;
        [SerializeField] private TMP_Text continueLabel;

        private readonly List<GameObject> spawned = new List<GameObject>();
        private readonly List<GameObject> cartRowObjects = new List<GameObject>();
        private RunState state;
        private GameConfig config;
        private Action onContinue;
        private string continueText;
        private bool nightShop;
        private Tab tab = Tab.Services;

        /// <summary>Panier en cours.</summary>
        public NightCart Cart { get; } = new NightCart();

        private void Awake()
        {
            for (int i = 0; i < tabButtons.Length; i++)
            {
                Tab t = (Tab)i;
                if (tabButtons[i] != null) tabButtons[i].onClick.AddListener(() => SelectTab(t));
            }
            continueButton.onClick.AddListener(() =>
            {
                if (!Cart.IsEmpty) Cart.Checkout();
                onContinue?.Invoke();
            });
            Cart.Changed += Refresh;
            foreach (GameObject template in new[] { headerTemplate, gridTemplate, cardTemplate, cartRowTemplate })
            {
                if (template != null) template.SetActive(false);
            }
        }

        /// <summary>
        /// Ajoute un achat au panier (s'il reste assez d'argent et que la limite n'est pas atteinte).
        /// </summary>
        public bool AddToCart(CartEntry entry, int maxForKey = int.MaxValue, string limitMessage = null)
        {
            if (Cart.TryAdd(entry, state.money, maxForKey))
            {
                feedbackText.text = string.Empty;
                return true;
            }
            bool limit = !string.IsNullOrEmpty(entry.key) && Cart.Count(entry.key) >= maxForKey;
            feedbackText.text = limit ? (limitMessage ?? config.texts.cartLimit) : config.texts.cartNoMoney;
            return false;
        }

        /// <summary>Affiche l'écran. <paramref name="showWholesaler"/> = nuit (onglets Grossiste et Atelier).</summary>
        public void Open(RunState runState, GameConfig gameConfig, string title, string info, string continueLabelText,
            Action continueAction, bool showWholesaler = false)
        {
            state = runState;
            config = gameConfig;
            nightShop = showWholesaler;
            onContinue = continueAction;
            continueText = continueLabelText;
            titleText.text = title;
            infoText.text = info;
            feedbackText.text = string.Empty;

            GameTexts texts = config.texts;
            string[] names = { texts.tabServices, texts.tabWholesaler, texts.tabWorkshop };
            for (int i = 0; i < tabButtons.Length; i++)
            {
                if (tabLabels[i] != null) tabLabels[i].text = names[i];
                if (tabButtons[i] != null) tabButtons[i].gameObject.SetActive(i == 0 || nightShop);
            }
            tab = nightShop ? Tab.Wholesaler : Tab.Services;
            gameObject.SetActive(true);
            Cart.Clear();
            Refresh();
            ScrollToTop();
        }

        public void Hide()
        {
            Cart.Clear();
            gameObject.SetActive(false);
        }

        private void SelectTab(Tab newTab)
        {
            tab = newTab;
            feedbackText.text = string.Empty;
            Refresh();
            ScrollToTop();
        }

        private void ScrollToTop()
        {
            if (scroll != null) scroll.verticalNormalizedPosition = 1f;
        }

        /// <summary>Reconstruit les cartes et le panier (après chaque ajout, retrait ou vente).</summary>
        public void Refresh()
        {
            if (state == null || config == null || !gameObject.activeInHierarchy) return;
            RefreshTabs();
            RefreshCards();
            RefreshCart();
        }

        private void RefreshTabs()
        {
            for (int i = 0; i < tabButtons.Length; i++)
            {
                if (tabButtons[i] == null) continue;
                var image = tabButtons[i].GetComponent<Image>();
                if (image != null) image.color = (int)tab == i ? tabActiveColor : tabIdleColor;
            }
        }

        private void RefreshCards()
        {
            float scrollPos = scroll != null ? scroll.verticalNormalizedPosition : 1f;
            foreach (GameObject go in spawned) Destroy(go);
            spawned.Clear();

            List<ShopOffer> offers;
            switch (tab)
            {
                case Tab.Wholesaler: offers = NightShopOffers.Wholesaler(state, config, this); break;
                case Tab.Workshop: offers = NightShopOffers.Workshop(state, config, this, icons); break;
                default: offers = NightShopOffers.Services(state, config, this, icons); break;
            }

            Transform grid = null;
            foreach (ShopOffer offer in offers)
            {
                if (offer.isHeader)
                {
                    GameObject header = Spawn(headerTemplate, content);
                    header.GetComponentInChildren<TMP_Text>().text = offer.title;
                    grid = null;
                    continue;
                }
                if (grid == null)
                {
                    grid = Spawn(gridTemplate, content).transform;
                    FitGrid(grid.GetComponent<GridLayoutGroup>());
                }
                BuildCard(Instantiate(cardTemplate, grid), offer);
            }
            if (scroll != null)
            {
                Canvas.ForceUpdateCanvases();
                scroll.verticalNormalizedPosition = scrollPos;
            }
        }

        /// <summary>Deux cartes par ligne, quelle que soit la largeur de l'écran.</summary>
        private void FitGrid(GridLayoutGroup grid)
        {
            if (grid == null) return;
            var layout = content.GetComponent<VerticalLayoutGroup>();
            float padding = layout != null ? layout.padding.horizontal : 0f;
            float width = ((RectTransform)content.parent).rect.width - padding;
            int columns = Mathf.Max(1, grid.constraintCount);
            float cell = (width - grid.spacing.x * (columns - 1)) / columns;
            if (cell > 40f) grid.cellSize = new Vector2(cell, grid.cellSize.y);
        }

        private GameObject Spawn(GameObject template, Transform parent)
        {
            GameObject go = Instantiate(template, parent);
            go.SetActive(true);
            spawned.Add(go);
            return go;
        }

        private static void BuildCard(GameObject card, ShopOffer offer)
        {
            card.SetActive(true);
            Transform t = card.transform;
            var icon = t.Find("Icon").GetComponent<Image>();
            icon.sprite = offer.icon;
            icon.enabled = offer.icon != null;
            t.Find("Title").GetComponent<TMP_Text>().text = offer.title;
            t.Find("Desc").GetComponent<TMP_Text>().text = offer.description ?? string.Empty;
            t.Find("Badge").GetComponent<TMP_Text>().text = offer.badge ?? string.Empty;

            Transform button = t.Find("Button");
            bool hasButton = !offer.locked && !string.IsNullOrEmpty(offer.buttonText);
            button.gameObject.SetActive(hasButton);
            if (hasButton)
            {
                button.GetComponentInChildren<TMP_Text>().text = offer.buttonText;
                var b = button.GetComponent<Button>();
                b.interactable = offer.onClick != null;
                if (offer.onClick != null) b.onClick.AddListener(() => offer.onClick());
            }

            Transform lockObject = t.Find("Lock");
            lockObject.gameObject.SetActive(offer.locked);
            if (offer.locked) lockObject.GetComponentInChildren<TMP_Text>().text = offer.lockText;

            var group = card.GetComponent<CanvasGroup>();
            if (group != null) group.alpha = offer.locked ? 0.55f : offer.dimmed ? 0.7f : 1f;
        }

        private void RefreshCart()
        {
            GameTexts texts = config.texts;
            cartTitle.text = texts.cartTitle;
            foreach (GameObject row in cartRowObjects) Destroy(row);
            cartRowObjects.Clear();
            for (int i = 0; i < Cart.Entries.Count; i++)
            {
                CartEntry entry = Cart.Entries[i];
                GameObject row = Instantiate(cartRowTemplate, cartRows);
                row.SetActive(true);
                var icon = row.transform.Find("Icon").GetComponent<Image>();
                icon.sprite = entry.icon;
                icon.enabled = entry.icon != null;
                row.transform.Find("Label").GetComponent<TMP_Text>().text = entry.label;
                row.transform.Find("Price").GetComponent<TMP_Text>().text = "-" + string.Format(texts.cardPriceFormat, entry.price);
                int index = i;
                row.transform.Find("RemoveButton").GetComponent<Button>().onClick.AddListener(() => Cart.RemoveAt(index));
                cartRowObjects.Add(row);
            }
            cartEmptyText.gameObject.SetActive(Cart.IsEmpty);
            cartEmptyText.text = texts.cartEmpty;
            cartTotalText.text = string.Format(texts.cartTotalOnlyFormat, Cart.Total);
            cartMoneyText.text = string.Format(texts.cartMoneyFormat, state.money, state.money - Cart.Total);
            continueLabel.text = Cart.IsEmpty ? continueText : string.Format(texts.payAndContinueFormat, Cart.Total, continueText);
        }
    }
}
