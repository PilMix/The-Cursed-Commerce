using System.Collections.Generic;
using CursedCommerce.Config;
using UnityEngine;

namespace CursedCommerce.Items
{
    /// <summary>
    /// Liste de tous les objets du jeu. Elle se remplit TOUTE SEULE avec les assets ItemDefinition du projet
    /// (à chaque ajout / suppression, ou avec le bouton « Rafraîchir » de l'Inspector) : ne pas l'éditer à la main.
    /// </summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Root + "Catalogue d'objets", fileName = "ItemCatalog")]
    public class ItemCatalog : ScriptableObject
    {
        [Tooltip("Rempli automatiquement. Ajoute un objet avec Create > Cursed Commerce > Item.")]
        [SerializeField] private List<ItemDefinition> items = new List<ItemDefinition>();

        public IReadOnlyList<ItemDefinition> Items => items;

        public ItemDefinition FindItem(string id)
        {
            foreach (ItemDefinition item in items)
            {
                if (item != null && item.Id == id) return item;
            }
            return null;
        }

        /// <summary>Retrouve un état par son identifiant parmi les états utilisés par les objets.</summary>
        public ItemConditionDefinition FindCondition(string id)
        {
            foreach (ItemDefinition item in items)
            {
                if (item == null) continue;
                foreach (ItemConditionOption option in item.conditions)
                {
                    if (option.condition != null && option.condition.Id == id) return option.condition;
                }
            }
            return null;
        }

        /// <summary>Tire un objet débloqué au hasard, pondéré par demande (acheteurs) ou apport (vendeurs).</summary>
        public ItemDefinition PickWeighted(int day, bool forSeller, float random01) => PickWeighted(day, forSeller, random01, null);

        /// <summary>Tirage pondéré, avec un multiplicateur de poids par objet (tendances du marché).</summary>
        public ItemDefinition PickWeighted(int day, bool forSeller, float random01, System.Func<ItemDefinition, float> weightFactor)
        {
            float total = 0f;
            foreach (ItemDefinition item in items)
            {
                if (item != null && item.IsUnlocked(day)) total += Weight(item, forSeller) * (weightFactor != null ? weightFactor(item) : 1f);
            }
            if (total <= 0f) return null;

            float roll = random01 * total;
            ItemDefinition last = null;
            foreach (ItemDefinition item in items)
            {
                if (item == null || !item.IsUnlocked(day)) continue;
                float weight = Weight(item, forSeller) * (weightFactor != null ? weightFactor(item) : 1f);
                if (weight <= 0f) continue;
                last = item;
                roll -= weight;
                if (roll < 0f) return item;
            }
            return last;
        }

        private static float Weight(ItemDefinition item, bool forSeller) => forSeller ? item.supplyWeight : item.demandWeight;

        /// <summary>Remplace le contenu (utilisé par l'éditeur et les tests).</summary>
        public void SetItems(IEnumerable<ItemDefinition> newItems)
        {
            items = new List<ItemDefinition>(newItems);
        }
    }
}
