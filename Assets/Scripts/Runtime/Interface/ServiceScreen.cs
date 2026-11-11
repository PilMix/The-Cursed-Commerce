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
    /// Écran de la pause de midi et de la nuit : munitions, soins, amélioration de l'arme, grossiste et atelier (la nuit).
    /// Tous les achats passent par un **panier** : on ajoute, on retire en cas d'erreur, on voit le total
    /// (« Argent : 400 € → 310 € »), et tout est payé en continuant (« Dormir »).
    /// </summary>
    public class ServiceScreen : MonoBehaviour
    {
        [Header("Textes")]
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text infoText;
        [SerializeField] private TMP_Text feedbackText;

        [Header("Boutons")]
        [SerializeField] private Button ammoButton;
        [SerializeField] private TMP_Text ammoLabel;
        [SerializeField] private Button healButton;
        [SerializeField] private TMP_Text healLabel;
        [SerializeField] private Button upgradeButton;
        [SerializeField] private TMP_Text upgradeLabel;
        [SerializeField] private Button continueButton;
        [SerializeField] private TMP_Text continueLabel;

        [Header("Panier")]
        [SerializeField] private TMP_Text cartTitle;
        [SerializeField] private Transform cartRows;
        [Tooltip("Ligne modèle (désactivée) : un texte « Label » et un bouton « RemoveButton ».")]
        [SerializeField] private GameObject cartRowTemplate;
        [SerializeField] private TMP_Text cartTotalText;

        [Header("Grossiste (nuit uniquement)")]
        [Tooltip("Panneau du grossiste, affiché à gauche la nuit.")]
        [SerializeField] private WholesalerPanel wholesaler;

        [Tooltip("Atelier (améliorations de boutique, réparations), affiché à droite la nuit.")]
        [SerializeField] private NightWorkshopPanel workshop;

        [Tooltip("Panneau principal, décalé à droite quand le grossiste est affiché.")]
        [SerializeField] private RectTransform mainPanel;

        [Tooltip("Décalage horizontal du panneau principal quand le grossiste est affiché (pixels de référence).")]
        [SerializeField] private float offsetWithWholesaler = 150f;

        private readonly List<GameObject> cartRowObjects = new List<GameObject>();
        private RunState state;
        private GameConfig config;
        private Action onContinue;
        private string continueText;

        /// <summary>Panier en cours.</summary>
        public NightCart Cart { get; } = new NightCart();

        private void Awake()
        {
            ammoButton.onClick.AddListener(() => AddToCart(new CartEntry
            {
                label = string.Format(config.texts.cartAmmoFormat, config.weapon.ammoBundleSize),
                price = config.weapon.ammoBundlePrice, key = "ammo",
                apply = () => ShopServices.BuyAmmo(state, config.weapon)
            }));
            healButton.onClick.AddListener(() =>
            {
                int missing = state.maxHealth - state.health;
                int max = Mathf.CeilToInt(missing / (float)Mathf.Max(1, config.economy.healAmount));
                AddToCart(new CartEntry
                {
                    label = string.Format(config.texts.cartHealFormat, config.economy.healAmount),
                    price = config.economy.healPrice, key = "heal",
                    apply = () => ShopServices.Heal(state, config.economy)
                }, max, config.texts.healthFull);
            });
            upgradeButton.onClick.AddListener(() =>
            {
                WeaponUpgrade next = ShopServices.NextUpgrade(state, config.weapon);
                if (next == null) return;
                AddToCart(new CartEntry
                {
                    label = next.label, price = next.price, key = "weapon",
                    apply = () => ShopServices.UpgradeWeapon(state, config.weapon)
                }, 1);
            });
            continueButton.onClick.AddListener(() =>
            {
                if (!Cart.IsEmpty) Cart.Checkout();
                onContinue?.Invoke();
            });
            Cart.Changed += RefreshAll;
            if (cartRowTemplate != null) cartRowTemplate.SetActive(false);
        }

        /// <summary>
        /// Ajoute un achat au panier (s'il reste assez d'argent et que la limite n'est pas atteinte).
        /// Utilisé aussi par le grossiste et l'atelier.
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

        /// <summary>Affiche l'écran avec son titre, ses infos et l'action du bouton « continuer ».</summary>
        public void Open(RunState runState, GameConfig gameConfig, string title, string info, string continueLabelText,
            Action continueAction, bool showWholesaler = false)
        {
            state = runState;
            config = gameConfig;
            Cart.Clear();
            if (wholesaler != null)
            {
                if (showWholesaler) wholesaler.Open(runState, gameConfig, this);
                else wholesaler.Hide();
            }
            if (workshop != null)
            {
                if (showWholesaler) workshop.Open(runState, gameConfig, this);
                else workshop.Hide();
            }
            if (mainPanel != null)
            {
                mainPanel.anchoredPosition = new Vector2(showWholesaler && wholesaler != null ? offsetWithWholesaler : 0f, 0f);
            }

            onContinue = continueAction;
            continueText = continueLabelText;
            titleText.text = title;
            infoText.text = info;
            feedbackText.text = string.Empty;
            RefreshAll();
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            Cart.Clear();
            gameObject.SetActive(false);
        }

        private void RefreshAll()
        {
            if (state == null || config == null) return;
            RefreshLabels();
            RefreshCart();
            if (wholesaler != null && wholesaler.isActiveAndEnabled) wholesaler.Refresh();
            if (workshop != null && workshop.isActiveAndEnabled) workshop.Refresh();
        }

        private void RefreshLabels()
        {
            GameTexts texts = config.texts;
            ammoLabel.text = string.Format(texts.buyAmmoFormat, config.weapon.ammoBundleSize, config.weapon.ammoBundlePrice);
            healLabel.text = string.Format(texts.healFormat, config.economy.healAmount, config.economy.healPrice);

            WeaponUpgrade next = ShopServices.NextUpgrade(state, config.weapon);
            upgradeLabel.text = next != null ? string.Format(texts.weaponUpgradeFormat, next.label, next.price) : texts.upgradeMaxed;
            upgradeButton.interactable = next != null && Cart.Count("weapon") == 0;
            healButton.interactable = state.health < state.maxHealth;
            continueLabel.text = Cart.IsEmpty ? continueText : string.Format(texts.payAndContinueFormat, Cart.Total, continueText);
        }

        private void RefreshCart()
        {
            GameTexts texts = config.texts;
            if (cartTitle != null) cartTitle.text = texts.cartTitle;
            foreach (GameObject row in cartRowObjects) Destroy(row);
            cartRowObjects.Clear();
            if (cartRows != null && cartRowTemplate != null)
            {
                for (int i = 0; i < Cart.Entries.Count; i++)
                {
                    CartEntry entry = Cart.Entries[i];
                    GameObject row = Instantiate(cartRowTemplate, cartRows);
                    row.SetActive(true);
                    row.transform.Find("Label").GetComponent<TMP_Text>().text = string.Format(texts.cartRowFormat, entry.label, entry.price);
                    int index = i;
                    row.transform.Find("RemoveButton").GetComponent<Button>().onClick.AddListener(() => Cart.RemoveAt(index));
                    cartRowObjects.Add(row);
                }
            }
            if (cartTotalText != null)
            {
                cartTotalText.text = Cart.IsEmpty
                    ? texts.cartEmpty
                    : string.Format(texts.cartTotalFormat, state.money, state.money - Cart.Total, Cart.Total);
            }
        }
    }
}
