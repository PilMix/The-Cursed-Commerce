using System;
using CursedCommerce.Config;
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

        /// <summary>Origine des derniers dégâts subis (non sauvegardé).</summary>
        [NonSerialized] public DamageSource lastDamageSource;

        /// <summary>Nouvelle partie au jour 1, d'après les réglages.</summary>
        public static RunState CreateNew(EconomyConfig economy, WeaponConfig weapon)
        {
            return new RunState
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
