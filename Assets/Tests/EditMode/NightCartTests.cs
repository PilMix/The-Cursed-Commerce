using CursedCommerce.Core;
using CursedCommerce.Interface;
using NUnit.Framework;

namespace CursedCommerce.Tests
{
    /// <summary>Panier de la nuit : ajout borné par l'argent et par la limite, retrait, paiement.</summary>
    public class NightCartTests
    {
        private static CartEntry Entry(int price, string key, System.Action onApply = null) => new CartEntry
        {
            label = key, price = price, key = key,
            apply = () => { onApply?.Invoke(); return ServiceResult.Done; }
        };

        [Test]
        public void RefusesWhenMoneyMinusTotalTooLow()
        {
            var cart = new NightCart();
            Assert.IsTrue(cart.TryAdd(Entry(60, "a"), 100));
            Assert.IsFalse(cart.TryAdd(Entry(50, "b"), 100));
            Assert.IsTrue(cart.TryAdd(Entry(40, "b"), 100));
            Assert.AreEqual(100, cart.Total);
        }

        [Test]
        public void RespectsLimitPerKey()
        {
            var cart = new NightCart();
            Assert.IsTrue(cart.TryAdd(Entry(10, "upgrade"), 1000, 1));
            Assert.IsFalse(cart.TryAdd(Entry(10, "upgrade"), 1000, 1));
            cart.RemoveAt(0);
            Assert.IsTrue(cart.IsEmpty);
            Assert.IsTrue(cart.TryAdd(Entry(10, "upgrade"), 1000, 1));
        }

        [Test]
        public void CheckoutAppliesAllAndClears()
        {
            var cart = new NightCart();
            int applied = 0;
            cart.TryAdd(Entry(10, "a", () => applied++), 100);
            cart.TryAdd(Entry(10, "a", () => applied++), 100);
            Assert.AreEqual(2, cart.Checkout());
            Assert.AreEqual(2, applied);
            Assert.IsTrue(cart.IsEmpty);
        }
    }
}
