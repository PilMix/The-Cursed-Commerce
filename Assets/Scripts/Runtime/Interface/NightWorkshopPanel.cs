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

        /// <summary>Déclenché après chaque achat (pour rafraîchir l'argent affiché ailleurs).</summary>
        public event Action Purchased;

        private readonly List<GameObject> rows = new List<GameObject>();
        private RunState state;
        private GameConfig config;

        public void Open(RunState runState, GameConfig gameConfig)
        {
            state = runState;
            config = gameConfig;
            titleText.text = config.texts.workshopTitle;
            feedbackText.text = string.Empty;
            rowTemplate.SetActive(false);
            Rebuild();
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);

        private void Rebuild()
        {
            foreach (GameObject row in rows) Destroy(row);
            rows.Clear();
            GameTexts texts = config.texts;

            AddRow(texts.workshopUpgradesHeader, null, null);
            foreach (ShopUpgradeDefinition upgrade in config.shopUpgrades)
            {
                if (upgrade == null || state.day < upgrade.minDay) continue;
                if (UpgradeRules.Owns(state, upgrade))
                {
                    AddRow(string.Format(texts.upgradeOwnedFormat, upgrade.displayName), null, null);
                    continue;
                }
                ShopUpgradeDefinition captured = upgrade;
                AddRow(string.Format(texts.upgradeRowFormat, upgrade.displayName, upgrade.description),
                    string.Format(texts.upgradeBuyFormat, upgrade.price), () => Apply(UpgradeRules.Buy(state, captured)));
            }

            ShopUpgradeDefinition polaroid = UpgradeRules.Owned(state, config.shopUpgrades, ShopUpgradeKind.Polaroid);
            if (polaroid != null)
            {
                AddRow(string.Format(texts.filmRowFormat, polaroid.filmPackSize, state.films),
                    string.Format(texts.upgradeBuyFormat, polaroid.filmPackPrice), () => Apply(UpgradeRules.BuyFilms(state, polaroid)));
            }

            // Givre & Fils : rachat des objets maudits (argent facile… qui pèse sur la fin de l'histoire).
            Campaign.CampaignDefinition campaign = config.campaign;
            if (campaign != null && state.day >= campaign.rivalFromDay)
            {
                int offer = Trading.MarketRules.RivalOffer(state, config.itemCatalog, campaign.rivalPricePercent, out int units);
                if (units > 0)
                {
                    AddRow(texts.rivalHeader, null, null);
                    AddRow(string.Format(texts.rivalOfferFormat, units, offer), string.Format(texts.rivalButtonFormat, offer),
                        () => { Trading.MarketRules.SellCursedToRival(state, config.itemCatalog, campaign.rivalPricePercent); Apply(ServiceResult.Done); });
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
                AddRow(string.Format(texts.repairRowFormat, item.displayName, condition.displayName, entry.quantity),
                    string.Format(texts.repairButtonFormat, UpgradeRules.RepairCost(item, condition)),
                    () => Apply(UpgradeRules.Repair(state, item, condition)));
            }
            if (repairs == 0) AddRow(texts.noRepairs, null, null);
        }

        private void AddRow(string label, string buttonText, Action action)
        {
            GameObject row = Instantiate(rowTemplate, rowsRoot);
            row.SetActive(true);
            row.transform.Find("Label").GetComponent<TMP_Text>().text = label;
            Transform button = row.transform.Find("BuyButton");
            button.gameObject.SetActive(action != null);
            if (action != null)
            {
                button.GetComponentInChildren<TMP_Text>().text = buttonText;
                button.GetComponent<Button>().onClick.AddListener(() => action());
            }
            rows.Add(row);
        }

        private void Apply(ServiceResult result)
        {
            feedbackText.text = result == ServiceResult.NotEnoughMoney ? config.texts.notEnoughMoney : string.Empty;
            if (result != ServiceResult.Done) return;
            Rebuild();
            Purchased?.Invoke();
        }
    }
}
