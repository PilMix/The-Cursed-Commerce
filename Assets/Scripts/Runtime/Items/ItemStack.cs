using System;
using UnityEngine;

namespace CursedCommerce.Items
{
    /// <summary>Un objet et une quantité (stock de départ…).</summary>
    [Serializable]
    public class ItemStack
    {
        [Tooltip("Objet.")]
        public ItemDefinition item;

        [Tooltip("Nombre d'exemplaires.")]
        [Min(0)] public int quantity = 1;
    }
}
