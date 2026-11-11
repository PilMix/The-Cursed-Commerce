using System.Text;
using CursedCommerce.Controls;
using CursedCommerce.Core;
using CursedCommerce.Items;
using TMPro;
using UnityEngine;

namespace CursedCommerce.Interface
{
    /// <summary>
    /// Stock consultable en journée (touche I) : quantité par objet, prix payé moyen, demandes du jour.
    /// Le jeu continue pendant qu'il est ouvert.
    /// </summary>
    public class StockPanel : MonoBehaviour
    {
        [SerializeField] private GameController game;
        [SerializeField] private GameInput input;

        [Tooltip("Contenu du panneau (masqué / affiché).")]
        [SerializeField] private GameObject content;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text bodyText;
        [SerializeField] private TMP_Text hintText;

        [Tooltip("Rafraîchissement du contenu quand il est ouvert (secondes réelles).")]
        [Min(0.1f)] [SerializeField] private float refreshSeconds = 0.5f;

        private float timer;

        private void Start()
        {
            content.SetActive(false);
        }

        private void Update()
        {
            if (game.State == null) return;
            if (input.InventoryPressedThisFrame && !game.IsRunEnded && Time.timeScale > 0f) Toggle();
            if (!content.activeSelf) return;

            timer -= Time.deltaTime;
            if (timer > 0f) return;
            timer = refreshSeconds;
            Refresh();
        }

        public void Toggle()
        {
            content.SetActive(!content.activeSelf);
            timer = 0f;
        }

        private void Refresh()
        {
            var texts = game.Config.texts;
            titleText.text = texts.stockTitle;
            hintText.text = texts.stockHint;
            var body = new StringBuilder();
            foreach (ItemDefinition item in game.Config.itemCatalog.Items)
            {
                if (item == null) continue;
                int quantity = 0;
                int totalCost = 0;
                foreach (StockEntry entry in game.State.stock)
                {
                    if (entry.itemId != item.Id) continue;
                    quantity += entry.quantity;
                    totalCost += entry.totalCost;
                }
                int demand = game.Report.DemandFor(item.Id);
                if (quantity == 0 && demand == 0) continue;
                int averageCost = quantity > 0 ? Mathf.RoundToInt((float)totalCost / quantity) : 0;
                body.AppendLine(string.Format(texts.stockRowFormat, item.displayName, quantity, averageCost, demand));
            }
            bodyText.text = body.Length > 0 ? body.ToString() : texts.stockEmpty;
        }
    }
}
