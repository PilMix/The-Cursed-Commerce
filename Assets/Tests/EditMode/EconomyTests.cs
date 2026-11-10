using System.IO;
using CursedCommerce.Config;
using CursedCommerce.Core;
using NUnit.Framework;
using UnityEngine;

namespace CursedCommerce.Tests
{
    public class EconomyTests
    {
        private EconomyConfig economy;
        private WeaponConfig weapon;

        [SetUp]
        public void SetUp()
        {
            economy = ScriptableObject.CreateInstance<EconomyConfig>();
            weapon = ScriptableObject.CreateInstance<WeaponConfig>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(economy);
            Object.DestroyImmediate(weapon);
        }

        [Test]
        public void NewRun_UsesStartingValues()
        {
            var state = RunState.CreateNew(economy, weapon);
            Assert.AreEqual(1, state.day);
            Assert.AreEqual(economy.startingMoney, state.money);
            Assert.AreEqual(economy.maxHealth, state.health);
            Assert.AreEqual(weapon.magazineSize, state.loadedAmmo);
        }

        [Test]
        public void TrySpend_FailsWithoutChangingMoney()
        {
            var state = RunState.CreateNew(economy, weapon);
            state.money = 10;
            Assert.IsFalse(state.TrySpend(11));
            Assert.AreEqual(10, state.money);
            Assert.IsTrue(state.TrySpend(10));
            Assert.AreEqual(0, state.money);
        }

        [Test]
        public void TrustAndReputation_AreClampedBetween0And100()
        {
            var state = RunState.CreateNew(economy, weapon);
            state.ChangeTrust(500);
            state.ChangeReputation(-500);
            Assert.AreEqual(100, state.trust);
            Assert.AreEqual(0, state.reputation);
        }

        [Test]
        public void Damage_RecordsSourceAndClampsAtZero()
        {
            var state = RunState.CreateNew(economy, weapon);
            state.TakeDamage(1000, DamageSource.Commission);
            Assert.AreEqual(0, state.health);
            Assert.IsTrue(state.IsDead);
            Assert.AreEqual(DamageSource.Commission, state.lastDamageSource);
        }

        [Test]
        public void Heal_IsRefusedAtFullHealth_AndCapped()
        {
            var state = RunState.CreateNew(economy, weapon);
            int money = state.money;
            Assert.AreEqual(ServiceResult.NotNeeded, ShopServices.Heal(state, economy));
            Assert.AreEqual(money, state.money);

            state.health = state.maxHealth - 5;
            Assert.AreEqual(ServiceResult.Done, ShopServices.Heal(state, economy));
            Assert.AreEqual(state.maxHealth, state.health);
            Assert.AreEqual(money - economy.healPrice, state.money);
        }

        [Test]
        public void BuyAmmo_AddsBundleToReserve()
        {
            var state = RunState.CreateNew(economy, weapon);
            int reserve = state.reserveAmmo;
            Assert.AreEqual(ServiceResult.Done, ShopServices.BuyAmmo(state, weapon));
            Assert.AreEqual(reserve + weapon.ammoBundleSize, state.reserveAmmo);

            state.money = 0;
            Assert.AreEqual(ServiceResult.NotEnoughMoney, ShopServices.BuyAmmo(state, weapon));
        }

        [Test]
        public void Upgrades_IncreaseDamageUntilMaxed()
        {
            var state = RunState.CreateNew(economy, weapon);
            state.money = 10000;
            Assert.AreEqual(weapon.baseDamage, ShopServices.CurrentDamage(state, weapon));
            Assert.AreEqual(ServiceResult.Done, ShopServices.UpgradeWeapon(state, weapon));
            Assert.AreEqual(weapon.baseDamage + weapon.upgrades[0].damageBonus, ShopServices.CurrentDamage(state, weapon));
            Assert.AreEqual(ServiceResult.NotNeeded, ShopServices.UpgradeWeapon(state, weapon));
        }

        [Test]
        public void Rent_IsDueEveryIntervalDays()
        {
            economy.rentIntervalDays = 7;
            Assert.IsFalse(ShopServices.IsRentDue(6, economy));
            Assert.IsTrue(ShopServices.IsRentDue(7, economy));
            Assert.IsTrue(ShopServices.IsRentDue(14, economy));
            Assert.AreEqual(6, ShopServices.DaysUntilRent(1, economy));
            Assert.AreEqual(0, ShopServices.DaysUntilRent(7, economy));
        }

        [Test]
        public void Rent_FailsWhenMoneyIsShort()
        {
            var state = RunState.CreateNew(economy, weapon);
            state.day = economy.rentIntervalDays;
            state.money = economy.rentAmount - 1;
            Assert.IsFalse(ShopServices.TryPayRentIfDue(state, economy, out bool due));
            Assert.IsTrue(due);
            Assert.AreEqual(economy.rentAmount - 1, state.money);
        }

        [Test]
        public void Save_RoundTripsState()
        {
            string previous = SaveSystem.Directory;
            SaveSystem.Directory = Path.Combine(Path.GetTempPath(), "CursedCommerceTests");
            try
            {
                var state = RunState.CreateNew(economy, weapon);
                state.day = 4;
                state.money = 123;
                SaveSystem.Save(state);
                Assert.IsTrue(SaveSystem.TryLoad(out RunState loaded));
                Assert.AreEqual(4, loaded.day);
                Assert.AreEqual(123, loaded.money);
                SaveSystem.Delete();
                Assert.IsFalse(SaveSystem.HasSave);
            }
            finally
            {
                SaveSystem.Delete();
                SaveSystem.Directory = previous;
            }
        }
    }
}
