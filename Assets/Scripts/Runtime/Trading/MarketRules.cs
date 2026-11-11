using System;
using System.Collections.Generic;
using CursedCommerce.Config;
using CursedCommerce.Core;
using CursedCommerce.Items;
using UnityEngine;

namespace CursedCommerce.Trading
{
    /// <summary>Règles pures du marché (testables) : tendances de la semaine et commandes de clients.</summary>
    public static class MarketRules
    {
        /// <summary>Numéro de la période de tendance d'un jour (1 = jours 1 à N).</summary>
        public static int TrendWeek(int day, MarketConfig market) => (Mathf.Max(1, day) - 1) / Mathf.Max(1, market.trendEveryDays) + 1;

        /// <summary>
        /// Recalcule les tendances si une nouvelle période commence. Renvoie true si elles ont changé
        /// (pour l'annoncer). Les objets sont tirés parmi ceux déjà disponibles ce jour-là.
        /// </summary>
        public static bool UpdateTrends(RunState state, MarketConfig market, ItemCatalog catalog, int day, Func<float> random01)
        {
            if (market == null || catalog == null) return false;
            if (day < market.trendsFromDay)
            {
                state.hotItemIds.Clear();
                state.coldItemIds.Clear();
                return false;
            }
            int week = TrendWeek(day, market);
            if (state.trendWeek == week) return false;
            state.trendWeek = week;
            state.hotItemIds.Clear();
            state.coldItemIds.Clear();

            var pool = new List<ItemDefinition>();
            foreach (ItemDefinition item in catalog.Items)
            {
                if (item != null && item.IsUnlocked(day)) pool.Add(item);
            }
            for (int i = 0; i < market.hotCount && pool.Count > 0; i++) state.hotItemIds.Add(Take(pool, random01).Id);
            for (int i = 0; i < market.coldCount && pool.Count > 0; i++) state.coldItemIds.Add(Take(pool, random01).Id);
            return true;
        }

        private static ItemDefinition Take(List<ItemDefinition> pool, Func<float> random01)
        {
            int index = Mathf.Min(pool.Count - 1, Mathf.FloorToInt(random01() * pool.Count));
            ItemDefinition item = pool[index];
            pool.RemoveAt(index);
            return item;
        }

        public static bool IsHot(RunState state, ItemDefinition item) => item != null && state.hotItemIds.Contains(item.Id);
        public static bool IsCold(RunState state, ItemDefinition item) => item != null && state.coldItemIds.Contains(item.Id);

        /// <summary>Multiplicateur de prix dû à la tendance (1 = normal).</summary>
        public static float PriceFactor(RunState state, MarketConfig market, ItemDefinition item)
        {
            if (market == null) return 1f;
            if (IsHot(state, item)) return 1f + market.hotPricePercent / 100f;
            if (IsCold(state, item)) return 1f - market.coldPricePercent / 100f;
            return 1f;
        }

        /// <summary>Multiplicateur de la demande dû à la tendance (1 = normal).</summary>
        public static float DemandFactor(RunState state, MarketConfig market, ItemDefinition item)
        {
            if (market == null) return 1f;
            if (IsHot(state, item)) return market.hotDemandMultiplier;
            if (IsCold(state, item)) return market.coldDemandMultiplier;
            return 1f;
        }

        /// <summary>Cote du jour (cote de l'objet × tendance).</summary>
        public static int TrendPrice(RunState state, MarketConfig market, ItemDefinition item)
        {
            return Mathf.Max(1, Mathf.RoundToInt(item.basePrice * PriceFactor(state, market, item)));
        }

        /// <summary>Objets maudits en stock : nombre d'exemplaires et prix total proposé par Givre & Fils.</summary>
        public static int RivalOffer(RunState state, ItemCatalog catalog, int pricePercent, out int units)
        {
            units = 0;
            int total = 0;
            foreach (StockEntry entry in state.stock)
            {
                ItemConditionDefinition condition = catalog.FindCondition(entry.conditionId);
                ItemDefinition item = catalog.FindItem(entry.itemId);
                if (condition == null || item == null || !condition.isCursed || condition.isLivingMimic) continue;
                units += entry.quantity;
                total += Mathf.RoundToInt(item.basePrice * pricePercent / 100f) * entry.quantity;
            }
            return total;
        }

        /// <summary>Vend tous les objets maudits à Givre & Fils. Renvoie l'argent gagné.</summary>
        public static int SellCursedToRival(RunState state, ItemCatalog catalog, int pricePercent)
        {
            int total = RivalOffer(state, catalog, pricePercent, out int units);
            if (units == 0) return 0;
            state.stock.RemoveAll(entry =>
            {
                ItemConditionDefinition condition = catalog.FindCondition(entry.conditionId);
                return condition != null && condition.isCursed && !condition.isLivingMimic;
            });
            state.AddMoney(total);
            state.soldToRival += units;
            return total;
        }

        /// <summary>Peut-on encore prendre une commande ?</summary>
        public static bool CanTakeOrder(RunState state, MarketConfig market) => market != null && state.orders.Count < market.maxPendingOrders;

        /// <summary>Crée une commande : le client reviendra dans quelques jours, au prix promis.</summary>
        public static CustomerOrder PlaceOrder(RunState state, MarketConfig market, ItemDefinition item, int day, float random01)
        {
            int delay = Mathf.RoundToInt(Mathf.Lerp(market.orderDelayDays.x, market.orderDelayDays.y, random01));
            var order = new CustomerOrder
            {
                itemId = item.Id,
                dueDay = day + Mathf.Max(1, delay),
                price = Mathf.RoundToInt(TrendPrice(state, market, item) * (1f + market.orderPriceBonusPercent / 100f))
            };
            state.orders.Add(order);
            return order;
        }

        /// <summary>Retire et renvoie les commandes dont le client vient aujourd'hui (et oublie celles dépassées).</summary>
        public static List<CustomerOrder> TakeDueOrders(RunState state, int day)
        {
            var due = new List<CustomerOrder>();
            for (int i = state.orders.Count - 1; i >= 0; i--)
            {
                CustomerOrder order = state.orders[i];
                if (order.dueDay > day) continue;
                if (order.dueDay == day) due.Add(order);
                state.orders.RemoveAt(i);
            }
            return due;
        }
    }
}
