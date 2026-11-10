using System;
using System.Collections.Generic;
using CursedCommerce.Config;
using CursedCommerce.Core;
using CursedCommerce.Items;
using CursedCommerce.Trading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CursedCommerce.Interface
{
    /// <summary>Panneau du grossiste (la nuit) : une ligne par objet disponible, avec le stock et un bouton d'achat.</summary>
    public class WholesalerPanel : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleText;

        [Tooltip("Conteneur des lignes (une par objet).")]
        [SerializeField] private Transform rowsRoot;

        [Tooltip("Ligne modèle (désactivée) : un texte « Label » et un bouton « BuyButton » avec son texte.")]
        [SerializeField] private GameObject rowTemplate;

        [SerializeField] private TMP_Text feedbackText;

        /// <summary>Déclenché après chaque achat réussi (pour rafraîchir le reste de l'écran).</summary>
        public event Action Purchased;

        private readonly List<GameObject> rows = new List<GameObject>();
        private readonly List<ItemDefinition> rowItems = new List<ItemDefinition>();
        private RunState state;
        private GameConfig config;

        public void Open(RunState runState, GameConfig gameConfig)
        {
            state = runState;
            config = gameConfig;
            titleText.text = config.texts.wholesalerTitle;
            feedbackText.text = string.Empty;
            rowTemplate.SetActive(false);
            BuildRows();
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);

        private void BuildRows()
        {
            foreach (GameObject row in rows) Destroy(row);
            rows.Clear();
            rowItems.Clear();

            foreach (ItemDefinition item in config.itemCatalog.Items)
            {
                if (item == null || !item.soldByWholesaler || !item.IsUnlocked(state.day)) continue;
                GameObject row = Instantiate(rowTemplate, rowsRoot);
                row.name = "Row_" + item.displayName;
                row.SetActive(true);
                ItemDefinition captured = item;
                row.transform.Find("BuyButton").GetComponent<Button>().onClick.AddListener(() => Buy(captured));
                rows.Add(row);
                rowItems.Add(item);
            }
            RefreshRows();
        }

        private void Buy(ItemDefinition item)
        {
            ServiceResult result = StockService.BuyFromWholesaler(state, item, config.economy);
            feedbackText.text = result == ServiceResult.NotEnoughMoney ? config.texts.notEnoughMoney : string.Empty;
            RefreshRows();
            if (result == ServiceResult.Done) Purchased?.Invoke();
        }

        private void RefreshRows()
        {
            for (int i = 0; i < rows.Count; i++)
            {
                ItemDefinition item = rowItems[i];
                rows[i].transform.Find("Label").GetComponent<TMP_Text>().text =
                    string.Format(config.texts.wholesalerRowFormat, item.displayName, state.CountStock(item.Id));
                rows[i].transform.Find("BuyButton").GetComponentInChildren<TMP_Text>().text =
                    string.Format(config.texts.wholesalerBuyFormat, item.wholesalePrice);
            }
        }
    }
}
