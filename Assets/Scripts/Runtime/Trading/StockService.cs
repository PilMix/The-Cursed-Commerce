using CursedCommerce.Config;
using CursedCommerce.Core;
using CursedCommerce.Items;

namespace CursedCommerce.Trading
{
    /// <summary>Règles du stock qui ont besoin du catalogue : vente, rachat, grossiste, malédictions.</summary>
    public static class StockService
    {
        /// <summary>
        /// Exemplaire qui part quand on vend cet objet : l'état au plus petit « ordre de vente » en premier
        /// (authentique avant abîmé, avant faux…). Null si l'objet n'est pas en stock.
        /// </summary>
        public static ItemConditionDefinition PickConditionToSell(RunState state, ItemDefinition item, ItemCatalog catalog)
        {
            ItemConditionDefinition best = null;
            foreach (StockEntry entry in state.stock)
            {
                if (entry.itemId != item.Id || entry.quantity <= 0) continue;
                ItemConditionDefinition condition = catalog.FindCondition(entry.conditionId);
                if (condition == null) continue;
                if (best == null || condition.saleOrder < best.saleOrder) best = condition;
            }
            return best;
        }

        /// <summary>Achat d'un exemplaire au grossiste.</summary>
        public static ServiceResult BuyFromWholesaler(RunState state, ItemDefinition item, EconomyConfig economy)
        {
            if (!item.soldByWholesaler || !item.IsUnlocked(state.day) || economy.standardCondition == null) return ServiceResult.NotNeeded;
            if (!state.TrySpend(item.wholesalePrice)) return ServiceResult.NotEnoughMoney;
            state.AddStock(item.Id, economy.standardCondition.Id, 1, item.wholesalePrice);
            return ServiceResult.Done;
        }

        /// <summary>PV perdus cette nuit à cause des exemplaires maudits en stock.</summary>
        public static int NightCurseDamage(RunState state, ItemCatalog catalog)
        {
            int damage = 0;
            foreach (StockEntry entry in state.stock)
            {
                ItemConditionDefinition condition = catalog.FindCondition(entry.conditionId);
                if (condition != null && condition.isCursed) damage += condition.nightDamageWhileInStock * entry.quantity;
            }
            return damage;
        }

        /// <summary>Points de % d'entités en plus le lendemain, attirées par les exemplaires maudits en stock.</summary>
        public static int CursedEntityBonus(RunState state, ItemCatalog catalog)
        {
            int bonus = 0;
            foreach (StockEntry entry in state.stock)
            {
                ItemConditionDefinition condition = catalog.FindCondition(entry.conditionId);
                if (condition != null && condition.isCursed) bonus += condition.entityPercentBonusPerUnit * entry.quantity;
            }
            return bonus;
        }

        /// <summary>
        /// Applique les effets d'une vente conclue à un acheteur : argent, stock, confiance, réputation.
        /// </summary>
        public static void ApplySale(RunState state, ItemDefinition item, ItemConditionDefinition condition, int price,
            NegotiationConfig rules, bool customerSatisfied = true)
        {
            state.RemoveStock(item.Id, condition.Id);
            state.AddMoney(price);

            float pricePercent = 100f * price / item.basePrice;
            if (pricePercent <= rules.fairPricePercent) state.ChangeTrust(rules.trustGainFairSale);
            else if (pricePercent > rules.overpricedPercent) state.ChangeTrust(-rules.trustLossOverpriced);

            state.ChangeTrust(-condition.trustPenaltyOnSale);
            state.ChangeReputation((customerSatisfied ? rules.reputationGainSatisfied : 0) - condition.reputationPenaltyOnSale);
        }

        /// <summary>Applique les effets d'un rachat conclu à un client vendeur. Renvoie false si l'argent manque.</summary>
        public static bool ApplyPurchase(RunState state, ItemDefinition item, ItemConditionDefinition condition, int price,
            NegotiationConfig rules, bool customerSatisfied = true)
        {
            if (!state.TrySpend(price)) return false;
            state.AddStock(item.Id, condition.Id, 1, price);
            if (customerSatisfied) state.ChangeReputation(rules.reputationGainSatisfied);
            return true;
        }
    }
}
