using CursedCommerce.Combat;
using CursedCommerce.Config;
using CursedCommerce.Core;
using CursedCommerce.Customers;
using NUnit.Framework;
using UnityEngine;

namespace CursedCommerce.Tests
{
    public class ProgressionTests
    {
        [Test]
        public void Creatures_OnlyAppearFromTheirFirstDay_ShiftedByDifficulty()
        {
            var traffic = ScriptableObject.CreateInstance<TrafficConfig>();
            traffic.normalCustomer = ScriptableObject.CreateInstance<CustomerTypeDefinition>();
            traffic.zombieCustomer = ScriptableObject.CreateInstance<CustomerTypeDefinition>();
            traffic.mimicCustomer = ScriptableObject.CreateInstance<CustomerTypeDefinition>();
            traffic.zombieFromDay = 4;
            traffic.mimicFromDay = 2;
            traffic.zombiePercentFirstDay = traffic.zombiePercentLastDay = 50;
            traffic.mimicPercentFirstDay = traffic.mimicPercentLastDay = 50;

            // Jour 1 : que des clients normaux.
            Assert.AreEqual(traffic.normalCustomer, CombatRules.PickArrivalType(traffic, 1, 84, 0f));
            // Jour 2 : les mimics arrivent, pas encore les zombies.
            Assert.AreEqual(traffic.mimicCustomer, CombatRules.PickArrivalType(traffic, 2, 84, 0f));
            // Jour 4 : les zombies… sauf avec 3 jours de décalage (Facile).
            Assert.AreEqual(traffic.zombieCustomer, CombatRules.PickArrivalType(traffic, 4, 84, 0f));
            Assert.AreEqual(traffic.mimicCustomer, CombatRules.PickArrivalType(traffic, 5, 84, 0f, 0f, 0f, 1f, 3));

            Object.DestroyImmediate(traffic.normalCustomer);
            Object.DestroyImmediate(traffic.zombieCustomer);
            Object.DestroyImmediate(traffic.mimicCustomer);
            Object.DestroyImmediate(traffic);
        }

        [Test]
        public void Rent_FollowsDifficulty_RoundedTo5()
        {
            var economy = ScriptableObject.CreateInstance<EconomyConfig>();
            economy.rentAmount = 250;
            economy.rentIncreasePerMonth = 100;
            economy.daysPerMonth = 14;
            Assert.AreEqual(250, ShopServices.RentAmount(7, economy));
            Assert.AreEqual(190, ShopServices.RentAmount(7, economy, 0.75f));   // 187,5 → 190
            Assert.AreEqual(420, ShopServices.RentAmount(21, economy, 1.2f));   // 350 × 1,2
            Object.DestroyImmediate(economy);
        }
    }
}
