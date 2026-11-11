using System.Collections.Generic;
using CursedCommerce.Config;
using CursedCommerce.Core;
using CursedCommerce.Items;
using CursedCommerce.Trading;
using CursedCommerce.Upgrades;
using NUnit.Framework;
using UnityEngine;

namespace CursedCommerce.Tests
{
    public class MarketAndUpgradeTests
    {
        private static RunState NewState(int money = 1000)
        {
            return new RunState { day = 1, money = money, health = 100, maxHealth = 100 };
        }

        [Test]
        public void Upgrades_AreBoughtOnce_AndArmorReducesDamage()
        {
            var state = NewState(500);
            var armor = ScriptableObject.CreateInstance<ShopUpgradeDefinition>();
            armor.SetIdForTests("armor");
            armor.kind = ShopUpgradeKind.ArmoredCounter;
            armor.price = 300;
            armor.damageReductionPercent = 25;

            Assert.AreEqual(ServiceResult.Done, UpgradeRules.Buy(state, armor));
            Assert.AreEqual(200, state.money);
            Assert.AreEqual(ServiceResult.NotNeeded, UpgradeRules.Buy(state, armor));
            Assert.AreEqual(armor, UpgradeRules.Owned(state, new List<ShopUpgradeDefinition> { armor }, ShopUpgradeKind.ArmoredCounter));
            Assert.AreEqual(15, UpgradeRules.ReducedDamage(20, armor));
            Assert.AreEqual(1, UpgradeRules.ReducedDamage(1, armor));
            Object.DestroyImmediate(armor);
        }

        [Test]
        public void Repair_TurnsDamagedIntoAuthentic_AndAddsCost()
        {
            var state = NewState(100);
            var item = ScriptableObject.CreateInstance<ItemDefinition>();
            item.SetIdForTests("watch");
            item.basePrice = 100;
            var authentic = ScriptableObject.CreateInstance<ItemConditionDefinition>();
            authentic.SetIdForTests("ok");
            var damaged = ScriptableObject.CreateInstance<ItemConditionDefinition>();
            damaged.SetIdForTests("damaged");
            damaged.repairedCondition = authentic;
            damaged.repairCostPercent = 30;
            state.AddStock(item.Id, damaged.Id, 1, 40);

            Assert.AreEqual(ServiceResult.Done, UpgradeRules.Repair(state, item, damaged));
            Assert.AreEqual(70, state.money);
            Assert.AreEqual(70, state.StockUnitCost(item.Id, authentic.Id));
            Assert.AreEqual(0, state.StockUnitCost(item.Id, damaged.Id));
            Object.DestroyImmediate(item);
            Object.DestroyImmediate(authentic);
            Object.DestroyImmediate(damaged);
        }

        [Test]
        public void Orders_ComeBackOnTheirDay()
        {
            var state = NewState();
            var market = ScriptableObject.CreateInstance<MarketConfig>();
            market.orderDelayDays = new Vector2Int(2, 2);
            market.orderPriceBonusPercent = 20;
            var item = ScriptableObject.CreateInstance<ItemDefinition>();
            item.SetIdForTests("radio");
            item.basePrice = 100;

            CustomerOrder order = MarketRules.PlaceOrder(state, market, item, 5, 0f);
            Assert.AreEqual(7, order.dueDay);
            Assert.AreEqual(120, order.price);
            Assert.AreEqual(0, MarketRules.TakeDueOrders(state, 6).Count);
            Assert.AreEqual(1, MarketRules.TakeDueOrders(state, 7).Count);
            Assert.AreEqual(0, state.orders.Count);
            Object.DestroyImmediate(market);
            Object.DestroyImmediate(item);
        }

        [Test]
        public void Trends_ChangePrices()
        {
            var state = NewState();
            var market = ScriptableObject.CreateInstance<MarketConfig>();
            var item = ScriptableObject.CreateInstance<ItemDefinition>();
            item.SetIdForTests("ring");
            item.basePrice = 100;
            state.hotItemIds.Add("ring");
            Assert.AreEqual(125, MarketRules.TrendPrice(state, market, item));
            state.hotItemIds.Clear();
            state.coldItemIds.Add("ring");
            Assert.AreEqual(80, MarketRules.TrendPrice(state, market, item));
            Assert.AreEqual(2, MarketRules.TrendWeek(8, market));
            Object.DestroyImmediate(market);
            Object.DestroyImmediate(item);
        }

        [Test]
        public void WeaponUpgrades_GrowMagazineAndBossStrike()
        {
            var state = NewState();
            var weapon = ScriptableObject.CreateInstance<WeaponConfig>();
            weapon.magazineSize = 6;
            weapon.upgrades = new List<WeaponUpgrade> { new WeaponUpgrade { magazineBonus = 2, bossStrikeBonusPercent = 15 } };
            Assert.AreEqual(6, ShopServices.MagazineSize(state, weapon));
            state.weaponLevel = 1;
            Assert.AreEqual(8, ShopServices.MagazineSize(state, weapon));
            Assert.AreEqual(1.15f, ShopServices.BossStrikeMultiplier(state, weapon), 0.001f);
            Object.DestroyImmediate(weapon);
        }
    }
}
