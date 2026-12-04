using CursedCommerce.Config;
using CursedCommerce.Core;
using CursedCommerce.Customers;
using UnityEngine;

namespace CursedCommerce.Combat
{
    /// <summary>Règles pures du tir et des entités (testables) : munitions, conséquences d'un tir mortel, tirages.</summary>
    public static class CombatRules
    {
        /// <summary>Consomme une balle du barillet. Renvoie false si le barillet est vide.</summary>
        public static bool TryConsumeBullet(RunState state)
        {
            if (state.loadedAmmo <= 0) return false;
            state.loadedAmmo--;
            return true;
        }

        /// <summary>Peut-on recharger (barillet incomplet et balles en réserve) ?</summary>
        public static bool CanReload(RunState state, WeaponConfig weapon)
        {
            return state.loadedAmmo < ShopServices.MagazineSize(state, weapon) && state.reserveAmmo > 0;
        }

        /// <summary>Remplit le barillet depuis la réserve.</summary>
        public static void Reload(RunState state, WeaponConfig weapon)
        {
            int moved = Mathf.Min(ShopServices.MagazineSize(state, weapon) - state.loadedAmmo, state.reserveAmmo);
            if (moved <= 0) return;
            state.loadedAmmo += moved;
            state.reserveAmmo -= moved;
        }

        /// <summary>Applique les conséquences d'un client abattu (prime ou amende, confiance, réputation).</summary>
        public static void ApplyKill(RunState state, CustomerTypeDefinition type, float bountyMultiplier = 1f)
        {
            state.AddMoney(KillMoney(type, bountyMultiplier));
            state.ChangeTrust(type.trustOnKill);
            state.ChangeReputation(type.reputationOnKill);
        }

        /// <summary>Argent d'un tir mortel : les primes (positives) sont multipliées (nuit sanglante), pas les amendes.</summary>
        public static int KillMoney(CustomerTypeDefinition type, float bountyMultiplier)
        {
            return type.moneyOnKill > 0 ? Mathf.RoundToInt(type.moneyOnKill * bountyMultiplier) : type.moneyOnKill;
        }

        /// <summary>Choisit le type d'une arrivée selon les parts du jour (valeur aléatoire entre 0 et 1).</summary>
        /// <paramref name="zombieBonusPercent"/> : zombies abattus aujourd'hui ;
        /// <paramref name="entityBonusPercent"/> : objets maudits gardés la nuit (réparti à moitié zombies, moitié mimics).
        public static CustomerTypeDefinition PickArrivalType(TrafficConfig traffic, int day, int daysToWin, float random01,
            float zombieBonusPercent = 0f, float entityBonusPercent = 0f, float entityMultiplier = 1f, int delayDays = 0,
            System.Func<CustomerTypeDefinition, float> typeBonusPercent = null)
        {
            // Bonus propre à une créature (rumeur du jour…), en points de %.
            float Bonus(CustomerTypeDefinition type) => typeBonusPercent != null && type != null ? typeBonusPercent(type) : 0f;
            float roll = random01 * 100f;
            bool zombiesHere = traffic.zombieCustomer != null && day >= traffic.zombieFromDay + delayDays;
            bool mimicsHere = traffic.mimicCustomer != null && day >= traffic.mimicFromDay + delayDays;
            float zombie = zombiesHere ? Mathf.Max(0f, (traffic.ZombiePercent(day, daysToWin) + zombieBonusPercent + entityBonusPercent / 2f
                + Bonus(traffic.zombieCustomer)) * entityMultiplier) : 0f;
            if (roll < zombie) return traffic.zombieCustomer;
            float mimic = mimicsHere ? Mathf.Max(0f, (traffic.MimicPercent(day, daysToWin) + entityBonusPercent / 2f
                + Bonus(traffic.mimicCustomer)) * entityMultiplier) : 0f;
            if (roll < zombie + mimic) return traffic.mimicCustomer;
            float total = zombie + mimic;
            foreach (ExtraEntity extra in traffic.extraEntities)
            {
                float percent = traffic.ExtraPercent(extra, day, daysToWin, delayDays);
                if (percent > 0f) percent = Mathf.Max(0f, percent + Bonus(extra.type));
                total += percent * entityMultiplier;
                if (roll < total) return extra.type;
            }
            return traffic.normalCustomer;
        }

        /// <summary>Tirage d'un pourcentage (valeur aléatoire entre 0 et 1). 0 % ne réussit jamais.</summary>
        public static bool Roll(int percent, float random01)
        {
            return random01 * 100f < percent;
        }
    }
}
