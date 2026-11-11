using CursedCommerce.Combat;
using CursedCommerce.Config;
using CursedCommerce.Core;
using CursedCommerce.Customers;
using NUnit.Framework;
using UnityEngine;

namespace CursedCommerce.Tests
{
    public class CombatTests
    {
        private EconomyConfig economy;
        private WeaponConfig weapon;
        private TrafficConfig traffic;
        private CustomerTypeDefinition normal;
        private CustomerTypeDefinition zombie;
        private CustomerTypeDefinition mimic;

        [SetUp]
        public void SetUp()
        {
            economy = ScriptableObject.CreateInstance<EconomyConfig>();
            weapon = ScriptableObject.CreateInstance<WeaponConfig>();
            traffic = ScriptableObject.CreateInstance<TrafficConfig>();
            traffic.zombieFromDay = 1; traffic.mimicFromDay = 1; // arrivée progressive désactivée pour ces tests
            normal = ScriptableObject.CreateInstance<CustomerTypeDefinition>();
            zombie = ScriptableObject.CreateInstance<CustomerTypeDefinition>();
            mimic = ScriptableObject.CreateInstance<CustomerTypeDefinition>();
            traffic.normalCustomer = normal;
            traffic.zombieCustomer = zombie;
            traffic.mimicCustomer = mimic;
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(economy);
            Object.DestroyImmediate(weapon);
            Object.DestroyImmediate(traffic);
            Object.DestroyImmediate(normal);
            Object.DestroyImmediate(zombie);
            Object.DestroyImmediate(mimic);
        }

        [Test]
        public void Bullets_AreConsumedThenReloadedFromReserve()
        {
            var state = RunState.CreateNew(economy, weapon); // 6 + 12
            for (int i = 0; i < 6; i++) Assert.IsTrue(CombatRules.TryConsumeBullet(state));
            Assert.IsFalse(CombatRules.TryConsumeBullet(state));
            Assert.IsTrue(CombatRules.CanReload(state, weapon));
            CombatRules.Reload(state, weapon);
            Assert.AreEqual(6, state.loadedAmmo);
            Assert.AreEqual(6, state.reserveAmmo);
        }

        [Test]
        public void Reload_IsPartialWhenReserveIsLow()
        {
            var state = RunState.CreateNew(economy, weapon);
            state.loadedAmmo = 1;
            state.reserveAmmo = 2;
            CombatRules.Reload(state, weapon);
            Assert.AreEqual(3, state.loadedAmmo);
            Assert.AreEqual(0, state.reserveAmmo);
            Assert.IsFalse(CombatRules.CanReload(state, weapon));
        }

        [Test]
        public void KillingNormalCustomer_FinesAndHurtsReputation()
        {
            normal.moneyOnKill = -150;
            normal.trustOnKill = -10;
            normal.reputationOnKill = -15;
            var state = RunState.CreateNew(economy, weapon);
            state.money = 100;
            CombatRules.ApplyKill(state, normal);
            Assert.AreEqual(-50, state.money); // une amende peut mettre dans le rouge
            Assert.AreEqual(economy.startingTrust - 10, state.trust);
            Assert.AreEqual(economy.startingReputation - 15, state.reputation);
        }

        [Test]
        public void ArrivalType_FollowsDailyShares()
        {
            traffic.zombiePercentFirstDay = 10;
            traffic.mimicPercentFirstDay = 10;
            Assert.AreEqual(zombie, CombatRules.PickArrivalType(traffic, 1, 30, 0.05f));
            Assert.AreEqual(mimic, CombatRules.PickArrivalType(traffic, 1, 30, 0.15f));
            Assert.AreEqual(normal, CombatRules.PickArrivalType(traffic, 1, 30, 0.5f));
        }

        [Test]
        public void Tells_GetFewerOverTheMonth()
        {
            mimic.tellCount = new Vector2Int(2, 3);
            mimic.tellCountLastDay = new Vector2Int(1, 1);
            Assert.AreEqual(2, mimic.RollTellCount(0f, 0f));
            Assert.AreEqual(3, mimic.RollTellCount(0f, 1f));
            Assert.AreEqual(1, mimic.RollTellCount(1f, 0f));
            Assert.AreEqual(1, mimic.RollTellCount(1f, 1f));
        }

        [Test]
        public void KilledZombies_RaiseZombieShare()
        {
            traffic.zombiePercentFirstDay = 10;
            traffic.mimicPercentFirstDay = 0;
            Assert.AreEqual(normal, CombatRules.PickArrivalType(traffic, 1, 30, 0.15f));
            Assert.AreEqual(zombie, CombatRules.PickArrivalType(traffic, 1, 30, 0.15f, 10f));
        }

        [Test]
        public void WaveSize_GrowsOverTheMonth()
        {
            traffic.waveSizeFirstDay = new Vector2Int(2, 3);
            traffic.waveSizeLastDay = new Vector2Int(3, 5);
            Assert.AreEqual(2, traffic.WaveSize(1, 30, 0f));
            Assert.AreEqual(5, traffic.WaveSize(30, 30, 1f));
        }
    }
}
