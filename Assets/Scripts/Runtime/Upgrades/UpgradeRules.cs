using System.Collections.Generic;
using CursedCommerce.Core;
using CursedCommerce.Items;
using UnityEngine;

namespace CursedCommerce.Upgrades
{
    /// <summary>Règles pures des améliorations de boutique et de la réparation d'objets (testables).</summary>
    public static class UpgradeRules
    {
        public static bool Owns(RunState state, ShopUpgradeDefinition upgrade)
        {
            return upgrade != null && state.upgradeIds.Contains(upgrade.Id);
        }

        /// <summary>Amélioration possédée de cet effet (la première trouvée), ou null.</summary>
        public static ShopUpgradeDefinition Owned(RunState state, IEnumerable<ShopUpgradeDefinition> all, ShopUpgradeKind kind)
        {
            if (state == null || all == null) return null;
            foreach (ShopUpgradeDefinition upgrade in all)
            {
                if (upgrade != null && upgrade.kind == kind && Owns(state, upgrade)) return upgrade;
            }
            return null;
        }

        public static ServiceResult Buy(RunState state, ShopUpgradeDefinition upgrade)
        {
            if (upgrade == null || Owns(state, upgrade)) return ServiceResult.NotNeeded;
            if (!state.TrySpend(upgrade.price)) return ServiceResult.NotEnoughMoney;
            state.upgradeIds.Add(upgrade.Id);
            if (upgrade.kind == ShopUpgradeKind.Polaroid) state.films += upgrade.filmsIncluded;
            return ServiceResult.Done;
        }

        /// <summary>
        /// Amélioration qui débloque cet outil (ou null s'il est disponible d'office).
        /// </summary>
        public static ShopUpgradeDefinition UnlockFor(IEnumerable<ShopUpgradeDefinition> all, ExaminationToolDefinition tool)
        {
            if (all == null || tool == null) return null;
            foreach (ShopUpgradeDefinition upgrade in all)
            {
                if (upgrade != null && upgrade.kind == ShopUpgradeKind.UnlockTool && upgrade.unlockedTool == tool) return upgrade;
            }
            return null;
        }

        /// <summary>L'outil est-il utilisable (pas de déblocage requis, ou déjà acheté) ?</summary>
        public static bool IsToolUnlocked(RunState state, IEnumerable<ShopUpgradeDefinition> all, ExaminationToolDefinition tool)
        {
            ShopUpgradeDefinition unlock = UnlockFor(all, tool);
            return unlock == null || Owns(state, unlock);
        }

        /// <summary>Achète un paquet de pellicules pour le Polaroid.</summary>
        public static ServiceResult BuyFilms(RunState state, ShopUpgradeDefinition polaroid)
        {
            if (polaroid == null || !Owns(state, polaroid)) return ServiceResult.NotNeeded;
            if (!state.TrySpend(polaroid.filmPackPrice)) return ServiceResult.NotEnoughMoney;
            state.films += polaroid.filmPackSize;
            return ServiceResult.Done;
        }

        /// <summary>Dégâts réellement reçus, après la réduction du comptoir blindé (au moins 1).</summary>
        public static int ReducedDamage(int amount, ShopUpgradeDefinition armor)
        {
            if (amount <= 0) return 0;
            if (armor == null) return amount;
            return Mathf.Max(1, Mathf.RoundToInt(amount * (1f - armor.damageReductionPercent / 100f)));
        }

        /// <summary>Prix de la réparation d'un exemplaire (en % de la cote de l'objet).</summary>
        public static int RepairCost(ItemDefinition item, ItemConditionDefinition condition)
        {
            if (item == null || condition == null || condition.repairedCondition == null) return 0;
            return Mathf.Max(1, Mathf.RoundToInt(item.basePrice * condition.repairCostPercent / 100f));
        }

        /// <summary>Répare un exemplaire : il passe à l'état réparé ; le coût s'ajoute à son prix d'achat.</summary>
        public static ServiceResult Repair(RunState state, ItemDefinition item, ItemConditionDefinition condition)
        {
            if (item == null || condition == null || condition.repairedCondition == null) return ServiceResult.NotNeeded;
            int unitCost = state.StockUnitCost(item.Id, condition.Id);
            if (!HasStock(state, item, condition)) return ServiceResult.NotNeeded;
            int cost = RepairCost(item, condition);
            if (!state.TrySpend(cost)) return ServiceResult.NotEnoughMoney;
            state.RemoveStock(item.Id, condition.Id);
            state.AddStock(item.Id, condition.repairedCondition.Id, 1, unitCost + cost);
            return ServiceResult.Done;
        }

        private static bool HasStock(RunState state, ItemDefinition item, ItemConditionDefinition condition)
        {
            foreach (StockEntry entry in state.stock)
            {
                if (entry.itemId == item.Id && entry.conditionId == condition.Id && entry.quantity > 0) return true;
            }
            return false;
        }
    }
}
