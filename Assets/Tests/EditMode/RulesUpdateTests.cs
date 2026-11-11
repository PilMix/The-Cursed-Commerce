using CursedCommerce.Combat;
using CursedCommerce.Config;
using CursedCommerce.Core;
using CursedCommerce.Customers;
using CursedCommerce.Items;
using CursedCommerce.Trading;
using NUnit.Framework;
using UnityEngine;

namespace CursedCommerce.Tests
{
    /// <summary>Règles modifiées après les questions du 2026-11-10 : loyer mensuel, objets maudits, entités.</summary>
    public class RulesUpdateTests
    {
        [Test]
        public void Rent_IncreasesEachMonth()
        {
            var economy = ScriptableObject.CreateInstance<EconomyConfig>();
            economy.rentAmount = 250;
            economy.rentIncreasePerMonth = 100;
            economy.daysPerMonth = 30;
            Assert.AreEqual(1, ShopServices.MonthOf(30, economy));
            Assert.AreEqual(2, ShopServices.MonthOf(31, economy));
            Assert.AreEqual(250, ShopServices.RentAmount(28, economy));
            Assert.AreEqual(350, ShopServices.RentAmount(35, economy));
            Assert.AreEqual(450, ShopServices.RentAmount(63, economy));
            Object.DestroyImmediate(economy);
        }

        [Test]
        public void CursedStock_AttractsEntitiesNextDay()
        {
            var economy = ScriptableObject.CreateInstance<EconomyConfig>();
            var weapon = ScriptableObject.CreateInstance<WeaponConfig>();
            var cursed = ScriptableObject.CreateInstance<ItemConditionDefinition>();
            cursed.SetIdForTests("cursed");
            cursed.isCursed = true;
            cursed.entityPercentBonusPerUnit = 5;
            var item = ScriptableObject.CreateInstance<ItemDefinition>();
            item.SetIdForTests("mirror");
            item.conditions.Add(new ItemConditionOption { condition = cursed, chancePercent = 100 });
            var catalog = ScriptableObject.CreateInstance<ItemCatalog>();
            catalog.SetItems(new[] { item });

            var state = RunState.CreateNew(economy, weapon);
            state.AddStock("mirror", "cursed", 2);
            Assert.AreEqual(10, StockService.CursedEntityBonus(state, catalog));

            Object.DestroyImmediate(economy);
            Object.DestroyImmediate(weapon);
            Object.DestroyImmediate(cursed);
            Object.DestroyImmediate(item);
            Object.DestroyImmediate(catalog);
        }

        [Test]
        public void SaveSlots_AreIndependent()
        {
            string previous = SaveSystem.Directory;
            int previousSlot = SaveSystem.CurrentSlot;
            SaveSystem.Directory = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "CursedCommerceSlotTests");
            try
            {
                var economy = ScriptableObject.CreateInstance<EconomyConfig>();
                var weapon = ScriptableObject.CreateInstance<WeaponConfig>();
                var state = RunState.CreateNew(economy, weapon);
                SaveSystem.CurrentSlot = 2;
                state.day = 7;
                SaveSystem.Save(state);
                SaveSystem.CurrentSlot = 4;
                state.day = 12;
                SaveSystem.Save(state);

                Assert.IsTrue(SaveSystem.TryLoadSlot(2, out RunState two));
                Assert.IsTrue(SaveSystem.TryLoadSlot(4, out RunState four));
                Assert.AreEqual(7, two.day);
                Assert.AreEqual(12, four.day);
                Assert.IsFalse(SaveSystem.HasSaveIn(1));
                Object.DestroyImmediate(economy);
                Object.DestroyImmediate(weapon);
            }
            finally
            {
                for (int slot = 1; slot <= SaveSystem.SlotCount; slot++) SaveSystem.DeleteSlot(slot);
                SaveSystem.Directory = previous;
                SaveSystem.CurrentSlot = previousSlot;
            }
        }

        [Test]
        public void EntityBonus_IsSplitBetweenZombiesAndMimics()
        {
            var traffic = ScriptableObject.CreateInstance<TrafficConfig>();
            traffic.zombieFromDay = 1; traffic.mimicFromDay = 1;
            var normal = ScriptableObject.CreateInstance<CustomerTypeDefinition>();
            var zombie = ScriptableObject.CreateInstance<CustomerTypeDefinition>();
            var mimic = ScriptableObject.CreateInstance<CustomerTypeDefinition>();
            traffic.normalCustomer = normal;
            traffic.zombieCustomer = zombie;
            traffic.mimicCustomer = mimic;
            traffic.zombiePercentFirstDay = 10;
            traffic.mimicPercentFirstDay = 10;

            // Sans bonus : 0,22 → client normal ; avec +20 % (+10 zombies, +10 mimics) : zombies 0–20, mimics 20–40.
            Assert.AreEqual(normal, CombatRules.PickArrivalType(traffic, 1, 30, 0.22f));
            Assert.AreEqual(mimic, CombatRules.PickArrivalType(traffic, 1, 30, 0.22f, 0f, 20f));
            Assert.AreEqual(zombie, CombatRules.PickArrivalType(traffic, 1, 30, 0.14f, 0f, 20f));

            Object.DestroyImmediate(traffic);
            Object.DestroyImmediate(normal);
            Object.DestroyImmediate(zombie);
            Object.DestroyImmediate(mimic);
        }
    }
}
