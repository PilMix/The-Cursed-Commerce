using System.Collections.Generic;
using CursedCommerce.Core;
using CursedCommerce.Customers;
using CursedCommerce.Upgrades;
using CursedCommerce.Views;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CursedCommerce.Visuals
{
    /// <summary>
    /// Interrupteur (amélioration) : une fois par jour, le vendeur éteint la lumière quelques secondes. Dans le noir,
    /// seuls les yeux rouges des entités brillent : on sait combien il y en a, pas lesquelles.
    /// Le noir est un écran d'interface (au-dessus de la boutique, sous le HUD) ; les yeux sont des images d'interface
    /// qui suivent la tête des entités.
    /// </summary>
    public class LightsOutController : MonoBehaviour
    {
        [SerializeField] private GameController game;
        [SerializeField] private CustomerManager customers;
        [SerializeField] private ViewManager viewManager;

        [Tooltip("Bouton « Éteindre la lumière » (vue boutique).")]
        [SerializeField] private Button button;
        [SerializeField] private TMP_Text label;

        [Tooltip("Image noire plein écran (cachée hors du noir).")]
        [SerializeField] private Image darkness;

        [Tooltip("Modèle (désactivé) d'une paire d'yeux rouges, enfant de l'image noire.")]
        [SerializeField] private Image eyesTemplate;

        [Tooltip("Hauteur des yeux au-dessus des pieds du personnage (unités).")]
        [SerializeField] private float eyesHeight = 3.1f;

        private readonly List<Image> eyes = new List<Image>();
        private float timeLeft;

        public bool IsDark => timeLeft > 0f;

        private void Start()
        {
            button.onClick.AddListener(TurnOff);
            darkness.gameObject.SetActive(false);
            eyesTemplate.gameObject.SetActive(false);
        }

        private void TurnOff()
        {
            ShopUpgradeDefinition upgrade = game.OwnedUpgrade(ShopUpgradeKind.LightSwitch);
            if (upgrade == null || IsDark) return;
            if (game.State.lightsOutDay == game.State.day)
            {
                game.ShowMessage(game.Config.texts.lightsOutUsed);
                return;
            }
            game.State.lightsOutDay = game.State.day;
            timeLeft = upgrade.lightsOutSeconds;
            CursedCommerce.Core.AudioManager.Play(a => a.lightSwitch);
            if (upgrade.redEyesSprite != null) eyesTemplate.sprite = upgrade.redEyesSprite;
            darkness.gameObject.SetActive(true);
        }

        private void Update()
        {
            ShopUpgradeDefinition owned = game.State != null ? game.OwnedUpgrade(ShopUpgradeKind.LightSwitch) : null;
            bool inShop = viewManager.CurrentView == ViewId.Shop;
            bool showButton = owned != null && game.IsShopActive && inShop && (IsDark || game.State.lightsOutDay != game.State.day);
            if (button.gameObject.activeSelf != showButton) button.gameObject.SetActive(showButton);

            if (!IsDark) return;
            if (Time.timeScale > 0f) timeLeft -= Time.deltaTime;
            label.text = string.Format(game.Config.texts.lightsOutActiveFormat, Mathf.CeilToInt(timeLeft));
            darkness.enabled = inShop; // le noir ne concerne que la vue boutique
            PlaceEyes(inShop);
            if (timeLeft <= 0f) TurnOn();
        }

        /// <summary>Une paire d'yeux rouges sur chaque entité présente (y compris celles qui entrent pendant le noir).</summary>
        private void PlaceEyes(bool visible)
        {
            Camera cam = viewManager.TargetCamera;
            int used = 0;
            if (visible && cam != null)
            {
                foreach (Customer customer in customers.Inside)
                {
                    if (!customer.Type.isEntity && customer.Boss == null) continue;
                    if (used >= eyes.Count)
                    {
                        Image image = Instantiate(eyesTemplate, eyesTemplate.transform.parent);
                        image.name = "Eyes";
                        eyes.Add(image);
                    }
                    Image pair = eyes[used++];
                    pair.gameObject.SetActive(true);
                    pair.transform.position = cam.WorldToScreenPoint(customer.transform.position + Vector3.up * eyesHeight);
                }
            }
            for (int i = used; i < eyes.Count; i++) eyes[i].gameObject.SetActive(false);
        }

        private void TurnOn()
        {
            if (timeLeft > 0f || darkness.gameObject.activeSelf) CursedCommerce.Core.AudioManager.Play(a => a.lightSwitch);
            timeLeft = 0f;
            PlaceEyes(false);
            darkness.gameObject.SetActive(false);
            label.text = game.Config.texts.lightsOutButton;
        }

        private void OnDisable()
        {
            if (IsDark) TurnOn();
        }
    }
}
