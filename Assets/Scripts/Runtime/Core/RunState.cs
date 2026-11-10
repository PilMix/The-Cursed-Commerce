using System;
using System.Collections.Generic;
using CursedCommerce.Config;
using CursedCommerce.Items;
using UnityEngine;

namespace CursedCommerce.Core
{
    /// <summary>Origine des dégâts subis par le vendeur (détermine l'écran de fin en cas de mort).</summary>
    public enum DamageSource
    {
        /// <summary>Attaque hors vente (zombie qui atteint le comptoir…) → « YOU DIED ».</summary>
        Attack,

        /// <summary>Attaque déclenchée par une transaction avec un mimic → « COMMISSION FAILED ».</summary>
        Commission
    }

    /// <summary>Les différentes façons de terminer une partie ou une journée.</summary>
    public enum RunEnding
    {
        NoMoneyLeft,
        Died,
        CommissionFailed,
        ShopDeserted,
        Victory
    }

    /// <summary>Ligne de stock : un objet, un état, une quantité (identifiants stables des assets).</summary>
    [Serializable]
    public class StockEntry
    {
        public string itemId;
        public string conditionId;
        public int quantity;
    }

    /// <summary>
    /// État d'une partie en cours : tout ce qui est sauvegardé au début de chaque journée.
    /// Classe de données pure (sans MonoBehaviour) pour être testable et sérialisable en JSON.
    /// </summary>
    [Serializable]
    public class RunState
    {
        public int day;
        public int money;
        public int trust;
        public int reputation;
        public int health;
        public int maxHealth;
        public int loadedAmmo;
        public int reserveAmmo;
        public int weaponLevel;
        public List<StockEntry> stock = new List<StockEntry>();

        /// <summary>Origine des derniers dégâts subis (non sauvegardé).</summary>
        [NonSerialized] public DamageSource lastDamageSource;

        /// <summary>Nouvelle partie au jour 1, d'après les réglages.</summary>
        public static RunState CreateNew(EconomyConfig economy, WeaponConfig weapon)
        {
            var state = new RunState
            {
                day = 1,
                money = economy.startingMoney,
                trust = economy.startingTrust,
                reputation = economy.startingReputation,
                health = economy.maxHealth,
                maxHealth = economy.maxHealth,
                loadedAmmo = weapon.magazineSize,
                reserveAmmo = weapon.startingReserveAmmo,
                weaponLevel = 0
            };

            if (economy.standardCondition != null)
            {
                foreach (ItemStack stack in economy.startingStock)
                {
                    if (stack.item != null) state.AddStock(stack.item.Id, economy.standardCondition.Id, stack.quantity);
                }
            }
            return state;
        }

        // ------------------------------------------------------------ Stock

        /// <summary>Ajoute des exemplaires d'un objet dans un état donné.</summary>
        public void AddStock(string itemId, string conditionId, int quantity)
        {
            if (quantity <= 0) return;
            foreach (StockEntry entry in stock)
            {
                if (entry.itemId == itemId && entry.conditionId == conditionId)
                {
                    entry.quantity += quantity;
                    return;
                }
            }
            stock.Add(new StockEntry { itemId = itemId, conditionId = conditionId, quantity = quantity });
        }

        /// <summary>Retire un exemplaire. Renvoie false s'il n'y en a pas.</summary>
        public bool RemoveStock(string itemId, string conditionId)
        {
            for (int i = 0; i < stock.Count; i++)
            {
                StockEntry entry = stock[i];
                if (entry.itemId != itemId || entry.conditionId != conditionId) continue;
                entry.quantity--;
                if (entry.quantity <= 0) stock.RemoveAt(i);
                return true;
            }
            return false;
        }

        /// <summary>Nombre d'exemplaires d'un objet, tous états confondus.</summary>
        public int CountStock(string itemId)
        {
            int count = 0;
            foreach (StockEntry entry in stock)
            {
                if (entry.itemId == itemId) count += entry.quantity;
            }
            return count;
        }

        public bool IsDead => health <= 0;

        /// <summary>Dépense si l'argent suffit. Renvoie false (sans rien changer) sinon.</summary>
        public bool TrySpend(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            if (money < amount) return false;
            money -= amount;
            return true;
        }

        /// <summary>Ajoute de l'argent (ou en retire si négatif, ex. amende : peut passer sous zéro).</summary>
        public void AddMoney(int amount)
        {
            money += amount;
        }

        public void ChangeTrust(int delta)
        {
            trust = Mathf.Clamp(trust + delta, 0, 100);
        }

        public void ChangeReputation(int delta)
        {
            reputation = Mathf.Clamp(reputation + delta, 0, 100);
        }

        public void TakeDamage(int amount, DamageSource source)
        {
            if (amount <= 0) return;
            health = Mathf.Max(0, health - amount);
            lastDamageSource = source;
        }

        public void Heal(int amount)
        {
            if (amount <= 0) return;
            health = Mathf.Min(maxHealth, health + amount);
        }

        /// <summary>Copie indépendante (pour sauvegarder un instantané).</summary>
        public RunState Clone()
        {
            return JsonUtility.FromJson<RunState>(JsonUtility.ToJson(this));
        }
    }
}
