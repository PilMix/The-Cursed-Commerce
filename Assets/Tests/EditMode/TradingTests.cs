using CursedCommerce.Config;
using CursedCommerce.Core;
using CursedCommerce.Items;
using CursedCommerce.Trading;
using NUnit.Framework;
using UnityEngine;

namespace CursedCommerce.Tests
{
    public class TradingTests
    {
        private NegotiationConfig rules;
        private EconomyConfig economy;
        private WeaponConfig weapon;
        private ItemConditionDefinition authentic;
        private ItemConditionDefinition fake;
        private ItemConditionDefinition cursed;
        private ItemDefinition watch;
        private ItemCatalog catalog;

        [SetUp]
        public void SetUp()
        {
            rules = ScriptableObject.CreateInstance<NegotiationConfig>();
            economy = ScriptableObject.CreateInstance<EconomyConfig>();
            weapon = ScriptableObject.CreateInstance<WeaponConfig>();

            authentic = ScriptableObject.CreateInstance<ItemConditionDefinition>();
            authentic.SetIdForTests("authentic");
            authentic.saleOrder = 0;

            fake = ScriptableObject.CreateInstance<ItemConditionDefinition>();
            fake.SetIdForTests("fake");
            fake.valuePercent = 10;
            fake.visibleToBuyers = false;
            fake.trustPenaltyOnSale = 5;
            fake.saleOrder = 2;

            cursed = ScriptableObject.CreateInstance<ItemConditionDefinition>();
            cursed.SetIdForTests("cursed");
            cursed.isCursed = true;
            cursed.nightDamageWhileInStock = 10;
            cursed.saleOrder = 3;

            watch = ScriptableObject.CreateInstance<ItemDefinition>();
            watch.SetIdForTests("watch");
            watch.basePrice = 60;
            watch.wholesalePrice = 33;
            watch.conditions.Add(new ItemConditionOption { condition = authentic, chancePercent = 80 });
            watch.conditions.Add(new ItemConditionOption { condition = fake, chancePercent = 10 });
            watch.conditions.Add(new ItemConditionOption { condition = cursed, chancePercent = 10 });

            catalog = ScriptableObject.CreateInstance<ItemCatalog>();
            catalog.SetItems(new[] { watch });
            economy.standardCondition = authentic;
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(rules);
            Object.DestroyImmediate(economy);
            Object.DestroyImmediate(weapon);
            Object.DestroyImmediate(authentic);
            Object.DestroyImmediate(fake);
            Object.DestroyImmediate(cursed);
            Object.DestroyImmediate(watch);
            Object.DestroyImmediate(catalog);
        }

        private static NegotiatorProfile Profile(float mood = 50f, float sensitivity = 1f)
        {
            return new NegotiatorProfile { startMood = mood, sensitivity = sensitivity, sellerFlexPercent = 20, buyerCounterDiscountPercent = 5 };
        }

        [Test]
        public void Buyer_TrustRaisesMaximumUpTo20Percent()
        {
            var lowTrust = Negotiation.ForBuyer(100, 1f, 100, 0, rules, Profile());
            var fullTrust = Negotiation.ForBuyer(100, 1f, 100, 100, rules, Profile());
            Assert.AreEqual(100, lowTrust.SecretLimit);
            Assert.AreEqual(120, fullTrust.SecretLimit);
        }

        [Test]
        public void Buyer_AcceptsOrCountersAndLosesMood()
        {
            var accept = Negotiation.ForBuyer(100, 1f, 100, 0, rules, Profile());
            Assert.AreEqual(OfferOutcome.Accepted, accept.Propose(90));
            Assert.AreEqual(90, accept.AgreedPrice);
            Assert.AreEqual(60f, accept.Mood, 0.01f); // bonne affaire : +10

            var counter = Negotiation.ForBuyer(100, 1f, 100, 0, rules, Profile());
            Assert.AreEqual(OfferOutcome.CounterOffer, counter.Propose(110));
            Assert.AreEqual(95, counter.PendingCounterOffer);
            Assert.AreEqual(50f - 8f - 10f, counter.Mood, 0.01f);
            counter.AcceptCounterOffer();
            Assert.AreEqual(95, counter.AgreedPrice);
            Assert.IsTrue(counter.IsClosed);
        }

        [Test]
        public void Buyer_TouchyCustomerLeavesSooner()
        {
            var calm = Negotiation.ForBuyer(100, 1f, 100, 0, rules, Profile(50f, 0.5f));
            var touchy = Negotiation.ForBuyer(100, 1f, 100, 0, rules, Profile(50f, 2f));
            Assert.AreEqual(OfferOutcome.CounterOffer, calm.Propose(130));
            Assert.AreEqual(OfferOutcome.Refused, touchy.Propose(130));
            Assert.IsTrue(touchy.IsClosed);
        }

        [Test]
        public void Seller_AcceptsAboveMinimum_CountersBelow()
        {
            var negotiation = Negotiation.ForSeller(100, 50, rules, Profile()); // demande 50, minimum 40
            Assert.AreEqual(50, negotiation.AskPrice);
            Assert.AreEqual(40, negotiation.SecretLimit);
            Assert.AreEqual(OfferOutcome.CounterOffer, negotiation.Propose(35));
            Assert.AreEqual(45, negotiation.PendingCounterOffer);
            Assert.AreEqual(OfferOutcome.Accepted, negotiation.Propose(40));

            var lowball = Negotiation.ForSeller(100, 50, rules, Profile());
            Assert.AreEqual(OfferOutcome.Refused, lowball.Propose(5));
        }

        [Test]
        public void HurriedCustomer_LeavesWhenMoodRunsOut()
        {
            var negotiation = Negotiation.ForBuyer(100, 1f, 100, 0, rules, Profile(10f));
            Assert.IsFalse(negotiation.LoseMood(5f));
            Assert.IsTrue(negotiation.LoseMood(6f));
            Assert.IsTrue(negotiation.IsClosed);
        }

        [Test]
        public void Stock_SellsBestConditionFirst()
        {
            var state = RunState.CreateNew(economy, weapon);
            state.AddStock("watch", "fake", 1);
            state.AddStock("watch", "authentic", 1);
            Assert.AreEqual(2, state.CountStock("watch"));
            Assert.AreEqual(authentic, StockService.PickConditionToSell(state, watch, catalog));
            Assert.IsTrue(state.RemoveStock("watch", "authentic"));
            Assert.AreEqual(fake, StockService.PickConditionToSell(state, watch, catalog));
        }

        [Test]
        public void Sale_FairPriceRaisesTrust_FakeLowersIt()
        {
            var state = RunState.CreateNew(economy, weapon);
            state.AddStock("watch", "authentic", 1);
            state.AddStock("watch", "fake", 1);
            int trust = state.trust;
            int money = state.money;

            StockService.ApplySale(state, watch, authentic, 60, rules);
            Assert.AreEqual(trust + rules.trustGainFairSale, state.trust);
            Assert.AreEqual(money + 60, state.money);

            trust = state.trust;
            StockService.ApplySale(state, watch, fake, 60, rules);
            Assert.AreEqual(trust + rules.trustGainFairSale - fake.trustPenaltyOnSale, state.trust);
            Assert.AreEqual(0, state.CountStock("watch"));
        }

        [Test]
        public void Purchase_FailsWithoutMoney_AndCursedStockHurtsAtNight()
        {
            var state = RunState.CreateNew(economy, weapon);
            state.money = 10;
            Assert.IsFalse(StockService.ApplyPurchase(state, watch, cursed, 30, rules));
            state.money = 100;
            Assert.IsTrue(StockService.ApplyPurchase(state, watch, cursed, 30, rules));
            Assert.AreEqual(70, state.money);
            Assert.AreEqual(10, StockService.NightCurseDamage(state, catalog));
        }

        [Test]
        public void Wholesaler_AddsStandardCondition()
        {
            var state = RunState.CreateNew(economy, weapon);
            Assert.AreEqual(ServiceResult.Done, StockService.BuyFromWholesaler(state, watch, economy));
            Assert.AreEqual(1, state.CountStock("watch"));
            Assert.AreEqual(economy.startingMoney - watch.wholesalePrice, state.money);
        }

        [Test]
        public void Item_RollConditionFollowsChances()
        {
            Assert.AreEqual(authentic, watch.RollCondition(0f));
            Assert.AreEqual(authentic, watch.RollCondition(0.79f));
            Assert.AreEqual(fake, watch.RollCondition(0.85f));
            Assert.AreEqual(cursed, watch.RollCondition(0.99f));
        }
    }
}
