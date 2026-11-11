using System;
using System.Collections.Generic;
using CursedCommerce.Config;
using CursedCommerce.Core;
using CursedCommerce.Items;
using CursedCommerce.Upgrades;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CursedCommerce.Interface
{
    /// <summary>
    /// Atelier de nuit (à droite de l'écran de nuit) : améliorations de boutique à acheter, et réparation des objets
    /// abîmés du stock. Mêmes lignes que le grossiste : un texte « Label » et un bouton « BuyButton ».
    /// </summary>
    public class NightWorkshopPanel : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private Transform rowsRoot;

        [Tooltip("Ligne modèle (désactivée) : un texte « Label » et un bouton « BuyButton » avec son texte.")]
        [SerializeField] private GameObject rowTemplate;

        [SerializeField] private TMP_Text feedbackText;

        private readonly List<GameObject> rows = new List<GameObject>();
        private RunState state;
        private GameConfig config;
        private ServiceScreen screen;

        public void Open(RunState runState, GameConfig gameConfig, ServiceScreen serviceScreen)
        {
            state = runState;
            config = gameConfig;
            screen = serviceScreen;
            titleText.text = config.texts.workshopTitle;
            feedbackText.text = string.Empty;
            rowTemplate.SetActive(false);
            Refresh();
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);

        private int InCart(string key) => screen != null ? screen.Cart.Count(key) : 0;

        /// <summary>Reconstruit les lignes (achats faits, panier, objets réparables).</summary>
        public void Refresh()
        {
            if (state == null) return;
            foreach (GameObject row in rows) Destroy(row);
            rows.Clear();
            GameTexts texts = config.texts;

            AddRow(texts.workshopUpgradesHeader, null, null);
            foreach (ShopUpgradeDefinition upgrade in config.shopUpgrades)
            {
                if (upgrade == null) continue;
                if (state.day < upgrade.minDay)
                {
                    // Pas encore disponible : cadenas + semaine (et mois) où elle apparaîtra.
                    int week = (upgrade.minDay - 1) / 7 + 1;
                    int month = (upgrade.minDay - 1) / Mathf.Max(1, config.economy.daysPerMonth) + 1;
                    AddRow(string.Format(texts.upgradeLockedFormat, upgrade.displayName, week, month, upgrade.minDay), null, null, true);
                    continue;
                }
                if (UpgradeRules.Owns(state, upgrade))
                {
                    AddRow(string.Format(texts.upgradeOwnedFormat, upgrade.displayName), null, null);
                    continue;
                }
                string key = "upgrade:" + upgrade.Id;
                ShopUpgradeDefinition captured = upgrade;
                if (InCart(key) > 0)
                {
                    AddRow(string.Format(texts.upgradeRowFormat, upgrade.displayName, upgrade.description) + texts.inCartTag, null, null);
                    continue;
                }
                AddRow(string.Format(texts.upgradeRowFormat, upgrade.displayName, upgrade.description),
                    string.Format(texts.upgradeBuyFormat, upgrade.price),
                    () => screen.AddToCart(new CartEntry
                    {
                        label = captured.displayName, price = captured.price, key = key,
                        apply = () => UpgradeRules.Buy(state, captured)
                    }, 1));
            }

            ShopUpgradeDefinition polaroid = UpgradeRules.Owned(state, config.shopUpgrades, ShopUpgradeKind.Polaroid);
            if (polaroid != null)
            {
                string label = string.Format(texts.filmRowFormat, polaroid.filmPackSize, state.films);
                int films = InCart("films");
                if (films > 0) label += string.Format(texts.inCartFormat, films);
                AddRow(label, string.Format(texts.upgradeBuyFormat, polaroid.filmPackPrice),
                    () => screen.AddToCart(new CartEntry
                    {
                        label = string.Format(texts.cartFilmFormat, polaroid.filmPackSize), price = polaroid.filmPackPrice, key = "films",
                        apply = () => UpgradeRules.BuyFilms(state, polaroid)
                    }));
            }

            // Givre & Fils : rachat des objets maudits (vente immédiate, hors panier : on reçoit de l'argent).
            Campaign.CampaignDefinition campaign = config.campaign;
            if (campaign != null && state.day >= campaign.rivalFromDay)
            {
                int offer = Trading.MarketRules.RivalOffer(state, config.itemCatalog, campaign.rivalPricePercent, out int units);
                if (units > 0)
                {
                    AddRow(texts.rivalHeader, null, null);
                    AddRow(string.Format(texts.rivalOfferFormat, units, offer), string.Format(texts.rivalButtonFormat, offer), () =>
                    {
                        Trading.MarketRules.SellCursedToRival(state, config.itemCatalog, campaign.rivalPricePercent);
                        screen.Cart.Clear();
                        Refresh();
                    });
                }
            }

            AddRow(texts.workshopRepairsHeader, null, null);
            int repairs = 0;
            foreach (StockEntry entry in new List<StockEntry>(state.stock))
            {
                ItemDefinition item = config.itemCatalog.FindItem(entry.itemId);
                ItemConditionDefinition condition = config.itemCatalog.FindCondition(entry.conditionId);
                if (item == null || condition == null || condition.repairedCondition == null) continue;
                repairs++;
                string key = "repair:" + item.Id + ":" + condition.Id;
                string label = string.Format(texts.repairRowFormat, item.displayName, condition.displayName, entry.quantity);
                int queued = InCart(key);
                if (queued > 0) label += string.Format(texts.inCartFormat, queued);
                int quantity = entry.quantity;
                AddRow(label, string.Format(texts.repairButtonFormat, UpgradeRules.RepairCost(item, condition)),
                    () => screen.AddToCart(new CartEntry
                    {
                        label = string.Format(texts.cartRepairFormat, item.displayName), price = UpgradeRules.RepairCost(item, condition), key = key,
                        apply = () => UpgradeRules.Repair(state, item, condition)
                    }, quantity));
            }
            if (repairs == 0) AddRow(texts.noRepairs, null, null);
        }

        private void AddRow(string label, string buttonText, Action action, bool locked = false)
        {
            GameObject row = Instantiate(rowTemplate, rowsRoot);
            row.SetActive(true);
            TMP_Text text = row.transform.Find("Label").GetComponent<TMP_Text>();
            text.text = label;
            if (locked) text.color = new Color(0.6f, 0.6f, 0.6f);
            Transform lockIcon = row.transform.Find("Lock");
            if (lockIcon != null) lockIcon.gameObject.SetActive(locked);
            Transform button = row.transform.Find("BuyButton");
            button.gameObject.SetActive(action != null);
            if (action != null)
            {
                button.GetComponentInChildren<TMP_Text>().text = buttonText;
                button.GetComponent<Button>().onClick.AddListener(() => action());
            }
            rows.Add(row);
        }
    }
}
