using CursedCommerce.Customers;
using UnityEngine;

namespace CursedCommerce.Config
{
    /// <summary>Fréquentation de la boutique : nombre de clients par jour, effet de la réputation.</summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Settings + "Fréquentation", fileName = "Traffic")]
    public class TrafficConfig : ScriptableObject
    {
        [Header("Types de clients")]
        [Tooltip("Client normal (acheteur ou vendeur).")]
        public CustomerTypeDefinition normalCustomer;

        [Header("Nombre de clients par jour (réputation à 50)")]
        [Tooltip("Clients attendus le jour 1.")]
        [Min(0)] public int customersFirstDay = 12;

        [Tooltip("Clients attendus le dernier jour (progression linéaire entre les deux).")]
        [Min(0)] public int customersLastDay = 20;

        [Header("Effet de la réputation")]
        [Tooltip("Multiplicateur du nombre de clients à réputation 0.")]
        [Min(0f)] public float reputationMultiplierAt0 = 0.5f;

        [Tooltip("Multiplicateur du nombre de clients à réputation 100 (à 50 : moyenne des deux).")]
        [Min(0f)] public float reputationMultiplierAt100 = 1.5f;

        [Header("Arrivées")]
        [Tooltip("Variation aléatoire de l'intervalle entre deux arrivées (%). 30 → entre 70 % et 130 % de l'intervalle moyen.")]
        [Range(0, 90)] public int arrivalJitterPercent = 30;

        [Tooltip("Nombre maximum de clients présents en même temps dans la boutique.")]
        [Min(1)] public int maxCustomersInShop = 6;

        /// <summary>Nombre de clients prévus pour ce jour et cette réputation.</summary>
        public int CustomersForDay(int day, int daysToWin, int reputation)
        {
            float progress = daysToWin <= 1 ? 0f : Mathf.Clamp01((day - 1f) / (daysToWin - 1f));
            float baseCount = Mathf.Lerp(customersFirstDay, customersLastDay, progress);
            float multiplier = Mathf.Lerp(reputationMultiplierAt0, reputationMultiplierAt100, reputation / 100f);
            return Mathf.Max(0, Mathf.RoundToInt(baseCount * multiplier));
        }

        private void OnValidate()
        {
            if (normalCustomer == null) Debug.LogError($"[{name}] Type de client normal manquant.", this);
        }
    }
}
