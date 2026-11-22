using UnityEngine;
using CursedCommerce.Config;

namespace CursedCommerce.Core
{
    /// <summary>Résultat d'un achat de service (munitions, soin, amélioration).</summary>
    public enum ServiceResult
    {
        Done,
        NotEnoughMoney,
        NotNeeded
    }

    /// <summary>
    /// Règles des achats de la pause et de la nuit, et du loyer.
    /// Fonctions pures : les valeurs viennent des réglages, l'état est modifié en place.
    /// </summary>
    public static class ShopServices
    {
        public static ServiceResult BuyAmmo(RunState state, WeaponConfig weapon)
        {
            if (!state.TrySpend(weapon.ammoBundlePrice)) return ServiceResult.NotEnoughMoney;
            state.reserveAmmo += weapon.ammoBundleSize;
            return ServiceResult.Done;
        }

        public static ServiceResult Heal(RunState state, EconomyConfig economy)
        {
            if (state.health >= state.maxHealth) return ServiceResult.NotNeeded;
            if (!state.TrySpend(economy.healPrice)) return ServiceResult.NotEnoughMoney;
            state.Heal(economy.healAmount);
            return ServiceResult.Done;
        }

        /// <summary>Prochain palier d'amélioration, ou null si l'arme est au maximum.</summary>
        public static WeaponUpgrade NextUpgrade(RunState state, WeaponConfig weapon)
        {
            return state.weaponLevel < weapon.upgrades.Count ? weapon.upgrades[state.weaponLevel] : null;
        }

        public static ServiceResult UpgradeWeapon(RunState state, WeaponConfig weapon)
        {
            WeaponUpgrade next = NextUpgrade(state, weapon);
            if (next == null) return ServiceResult.NotNeeded;
            if (!state.TrySpend(next.price)) return ServiceResult.NotEnoughMoney;
            state.weaponLevel++;
            return ServiceResult.Done;
        }

        /// <summary>Dégâts actuels d'un tir (base + paliers achetés).</summary>
        public static int CurrentDamage(RunState state, WeaponConfig weapon)
        {
            int damage = weapon.baseDamage;
            for (int i = 0; i < state.weaponLevel && i < weapon.upgrades.Count; i++)
            {
                damage += weapon.upgrades[i].damageBonus;
            }
            return damage;
        }

        /// <summary>Taille du barillet (base + paliers achetés).</summary>
        public static int MagazineSize(RunState state, WeaponConfig weapon)
        {
            int size = weapon.magazineSize;
            for (int i = 0; i < state.weaponLevel && i < weapon.upgrades.Count; i++) size += weapon.upgrades[i].magazineBonus;
            return size;
        }

        /// <summary>Multiplicateur des frappes contre les boss (1 = sans amélioration).</summary>
        public static float BossStrikeMultiplier(RunState state, WeaponConfig weapon)
        {
            int bonus = 0;
            for (int i = 0; i < state.weaponLevel && i < weapon.upgrades.Count; i++) bonus += weapon.upgrades[i].bossStrikeBonusPercent;
            return 1f + bonus / 100f;
        }

        /// <summary>Charges du soir : base + hausse par mois écoulé.</summary>
        public static int DailyCharges(int day, EconomyConfig economy)
        {
            return economy.dailyCharges + (MonthOf(day, economy) - 1) * economy.dailyChargesIncreasePerMonth;
        }

        /// <summary>Le loyer est-il dû la nuit de ce jour ?</summary>
        public static bool IsRentDue(int day, EconomyConfig economy)
        {
            return day % economy.rentIntervalDays == 0;
        }

        /// <summary>Nombre de jours avant la prochaine nuit de loyer (0 = ce soir).</summary>
        public static int DaysUntilRent(int day, EconomyConfig economy)
        {
            int remainder = day % economy.rentIntervalDays;
            return remainder == 0 ? 0 : economy.rentIntervalDays - remainder;
        }

        /// <summary>
        /// Prélève le loyer s'il est dû ce soir. Renvoie false si l'argent ne suffit pas (faillite) :
        /// l'argent n'est alors pas modifié.
        /// </summary>
        public static bool TryPayRentIfDue(RunState state, EconomyConfig economy, out bool wasDue, float rentMultiplier = 1f)
        {
            wasDue = IsRentDue(state.day, economy);
            if (!wasDue) return true;
            return state.TrySpend(RentAmount(state.day, economy, rentMultiplier));
        }

        /// <summary>Mois de jeu (1 = premier mois) correspondant à ce jour.</summary>
        public static int MonthOf(int day, EconomyConfig economy)
        {
            return (Mathf.Max(1, day) - 1) / Mathf.Max(1, economy.daysPerMonth) + 1;
        }

        /// <summary>Semaine du mois (1 = première) : une semaine dure « Loyer > tous les N jours ».</summary>
        public static int WeekInMonth(int day, EconomyConfig economy)
        {
            int dayInMonth = (Mathf.Max(1, day) - 1) % Mathf.Max(1, economy.daysPerMonth);
            return dayInMonth / Mathf.Max(1, economy.rentIntervalDays) + 1;
        }

        /// <summary>Loyer en vigueur ce jour-là : loyer de base + hausse par mois écoulé.</summary>
        public static int RentAmount(int day, EconomyConfig economy, float rentMultiplier = 1f)
        {
            int rent = economy.rentAmount + (MonthOf(day, economy) - 1) * economy.rentIncreasePerMonth;
            return Mathf.RoundToInt(rent * rentMultiplier / 5f) * 5; // arrondi à 5 €
        }
    }
}
