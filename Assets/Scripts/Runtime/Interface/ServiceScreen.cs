using System;
using CursedCommerce.Config;
using CursedCommerce.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CursedCommerce.Interface
{
    /// <summary>
    /// Écran de la pause de midi et de la nuit : munitions, soins, amélioration de l'arme,
    /// puis bouton pour continuer. (Le réassort du stock arrivera à l'étape 2.)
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

        [Header("Grossiste (nuit uniquement)")]
        [Tooltip("Panneau du grossiste, affiché à gauche la nuit.")]
        [SerializeField] private WholesalerPanel wholesaler;

        [Tooltip("Atelier (améliorations de boutique, réparations), affiché à droite la nuit.")]
        [SerializeField] private NightWorkshopPanel workshop;

        [Tooltip("Panneau principal, décalé à droite quand le grossiste est affiché.")]
        [SerializeField] private RectTransform mainPanel;

        [Tooltip("Décalage horizontal du panneau principal quand le grossiste est affiché (pixels de référence).")]
        [SerializeField] private float offsetWithWholesaler = 150f;

        private RunState state;
        private GameConfig config;
        private Action onContinue;

        private void Awake()
        {
            ammoButton.onClick.AddListener(() => Apply(ShopServices.BuyAmmo(state, config.weapon), null));
            healButton.onClick.AddListener(() => Apply(ShopServices.Heal(state, config.economy), config.texts.healthFull));
            upgradeButton.onClick.AddListener(() => Apply(ShopServices.UpgradeWeapon(state, config.weapon), config.texts.upgradeMaxed));
            continueButton.onClick.AddListener(() => onContinue?.Invoke());
            if (wholesaler != null) wholesaler.Purchased += RefreshLabels;
            if (workshop != null) workshop.Purchased += RefreshLabels;
        }

        /// <summary>Affiche l'écran avec son titre, ses infos et l'action du bouton « continuer ».</summary>
        public void Open(RunState runState, GameConfig gameConfig, string title, string info, string continueText,
            Action continueAction, bool showWholesaler = false)
        {
            if (wholesaler != null)
            {
                if (showWholesaler) wholesaler.Open(runState, gameConfig);
                else wholesaler.Hide();
            }
            if (workshop != null)
            {
                if (showWholesaler) workshop.Open(runState, gameConfig);
                else workshop.Hide();
            }
            if (mainPanel != null)
            {
                mainPanel.anchoredPosition = new Vector2(showWholesaler && wholesaler != null ? offsetWithWholesaler : 0f, 0f);
            }

            state = runState;
            config = gameConfig;
            onContinue = continueAction;
            titleText.text = title;
            infoText.text = info;
            continueLabel.text = continueText;
            feedbackText.text = string.Empty;
            RefreshLabels();
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        private void Apply(ServiceResult result, string notNeededMessage)
        {
            switch (result)
            {
                case ServiceResult.NotEnoughMoney: feedbackText.text = config.texts.notEnoughMoney; break;
                case ServiceResult.NotNeeded: feedbackText.text = notNeededMessage ?? string.Empty; break;
                default: feedbackText.text = string.Empty; break;
            }
            RefreshLabels();
        }

        private void RefreshLabels()
        {
            GameTexts texts = config.texts;
            ammoLabel.text = string.Format(texts.buyAmmoFormat, config.weapon.ammoBundleSize, config.weapon.ammoBundlePrice);
            healLabel.text = string.Format(texts.healFormat, config.economy.healAmount, config.economy.healPrice);

            WeaponUpgrade next = ShopServices.NextUpgrade(state, config.weapon);
            upgradeLabel.text = next != null ? string.Format(texts.weaponUpgradeFormat, next.label, next.price) : texts.upgradeMaxed;
            upgradeButton.interactable = next != null;
            healButton.interactable = state.health < state.maxHealth;
        }
    }
}
