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

        [Test]
        public void Buyer_TrustRaisesMaximumUpTo20Percent()
        {
            var lowTrust = Negotiation.ForBuyer(100, 1f, 100, 0, rules);
            var fullTrust = Negotiation.ForBuyer(100, 1f, 100, 100, rules);
            Assert.AreEqual(100, lowTrust.SecretLimit);
            Assert.AreEqual(120, fullTrust.SecretLimit);
        }

        [Test]
        public void Buyer_AcceptsCountersOrRefuses()
        {
            var accept = Negotiation.ForBuyer(100, 1f, 100, 0, rules);
            Assert.AreEqual(OfferOutcome.Accepted, accept.Propose(100));
            Assert.AreEqual(100, accept.AgreedPrice);

            var counter = Negotiation.ForBuyer(100, 1f, 100, 0, rules);
            Assert.AreEqual(OfferOutcome.CounterOffer, counter.Propose(110));
            Assert.AreEqual(95, counter.PendingCounterOffer);
            counter.AcceptCounterOffer();
            Assert.AreEqual(95, counter.AgreedPrice);
            Assert.IsTrue(counter.IsClosed);

            var refuse = Negotiation.ForBuyer(100, 1f, 100, 0, rules);
            Assert.AreEqual(OfferOutcome.Refused, refuse.Propose(200));
            Assert.IsTrue(refuse.IsClosed);
        }

        [Test]
        public void Buyer_RefusesWhenCounterOffersAreExhausted()
        {
            rules.maxCounterOffers = 1;
            var negotiation = Negotiation.ForBuyer(100, 1f, 100, 0, rules);
            Assert.AreEqual(OfferOutcome.CounterOffer, negotiation.Propose(110));
            Assert.AreEqual(OfferOutcome.Refused, negotiation.Propose(110));
        }

        [Test]
        public void Seller_AcceptsAboveMinimum_CountersSlightlyBelow()
        {
            var negotiation = Negotiation.ForSeller(100, 50, rules); // demande 50, minimum 40
            Assert.AreEqual(50, negotiation.AskPrice);
            Assert.AreEqual(40, negotiation.SecretLimit);
            Assert.AreEqual(OfferOutcome.CounterOffer, negotiation.Propose(35));
            Assert.AreEqual(45, negotiation.PendingCounterOffer);
            Assert.AreEqual(OfferOutcome.Accepted, negotiation.Propose(40));

            var lowball = Negotiation.ForSeller(100, 50, rules);
            Assert.AreEqual(OfferOutcome.Refused, lowball.Propose(5));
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
