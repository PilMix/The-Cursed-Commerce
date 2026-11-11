using System;
using System.Collections.Generic;
using CursedCommerce.Core;

namespace CursedCommerce.Interface
{
    /// <summary>Un achat mis dans le panier (pause ou nuit) : payé seulement à la validation.</summary>
    public class CartEntry
    {
        public string label;
        public int price;

        /// <summary>Icône affichée dans la ligne du panier (facultative).</summary>
        public UnityEngine.Sprite icon;

        /// <summary>Clé de regroupement (ex. « upgrade:id ») : sert à limiter le nombre d'exemplaires.</summary>
        public string key;

        /// <summary>Achat réel, exécuté à la validation.</summary>
        public Func<ServiceResult> apply;
    }

    /// <summary>
    /// Panier des achats de la pause et de la nuit : on ajoute, on retire (en cas d'erreur de clic), on voit le total,
    /// et tout est payé d'un coup à la validation. Classe pure (testable).
    /// </summary>
    public class NightCart
    {
        private readonly List<CartEntry> entries = new List<CartEntry>();

        public IReadOnlyList<CartEntry> Entries => entries;

        public int Total
        {
            get
            {
                int total = 0;
                foreach (CartEntry entry in entries) total += entry.price;
                return total;
            }
        }

        public bool IsEmpty => entries.Count == 0;

        /// <summary>Déclenché à chaque ajout, retrait ou validation.</summary>
        public event Action Changed;

        /// <summary>Nombre d'entrées ayant cette clé.</summary>
        public int Count(string key)
        {
            int count = 0;
            foreach (CartEntry entry in entries) if (entry.key == key) count++;
            return count;
        }

        /// <summary>Ajoute un achat s'il reste assez d'argent (argent − total du panier) et si la limite le permet.</summary>
        public bool TryAdd(CartEntry entry, int money, int maxForKey = int.MaxValue)
        {
            if (entry == null || money - Total < entry.price) return false;
            if (!string.IsNullOrEmpty(entry.key) && Count(entry.key) >= maxForKey) return false;
            entries.Add(entry);
            Changed?.Invoke();
            return true;
        }

        public void RemoveAt(int index)
        {
            if (index < 0 || index >= entries.Count) return;
            entries.RemoveAt(index);
            Changed?.Invoke();
        }

        public void Clear()
        {
            if (entries.Count == 0) return;
            entries.Clear();
            Changed?.Invoke();
        }

        /// <summary>Paie tout le panier, dans l'ordre. Renvoie le nombre d'achats réussis.</summary>
        public int Checkout()
        {
            int done = 0;
            foreach (CartEntry entry in entries)
            {
                if (entry.apply != null && entry.apply() == ServiceResult.Done) done++;
            }
            entries.Clear();
            Changed?.Invoke();
            return done;
        }
    }
}
