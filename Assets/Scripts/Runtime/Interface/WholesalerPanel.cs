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

        private readonly List<GameObject> rows = new List<GameObject>();
        private readonly List<ItemDefinition> rowItems = new List<ItemDefinition>();
        private RunState state;
        private GameConfig config;
        private ServiceScreen screen;

        public void Open(RunState runState, GameConfig gameConfig, ServiceScreen serviceScreen)
        {
            state = runState;
            config = gameConfig;
            screen = serviceScreen;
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
            Refresh();
        }

        /// <summary>Met l'objet dans le panier (payé en allant dormir).</summary>
        private void Buy(ItemDefinition item)
        {
            screen.AddToCart(new CartEntry
            {
                label = item.displayName, price = item.wholesalePrice, key = "item:" + item.Id,
                apply = () => StockService.BuyFromWholesaler(state, item, config.economy)
            });
        }

        /// <summary>Rafraîchit les lignes (stock actuel et quantité dans le panier).</summary>
        public void Refresh()
        {
            if (state == null) return;
            for (int i = 0; i < rows.Count; i++)
            {
                ItemDefinition item = rowItems[i];
                int inCart = screen != null ? screen.Cart.Count("item:" + item.Id) : 0;
                string label = string.Format(config.texts.wholesalerRowFormat, item.displayName, state.CountStock(item.Id));
                if (inCart > 0) label += string.Format(config.texts.inCartFormat, inCart);
                rows[i].transform.Find("Label").GetComponent<TMP_Text>().text = label;
                rows[i].transform.Find("BuyButton").GetComponentInChildren<TMP_Text>().text =
                    string.Format(config.texts.wholesalerBuyFormat, item.wholesalePrice);
            }
        }
    }
}
