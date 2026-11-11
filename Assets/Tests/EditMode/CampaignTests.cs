using CursedCommerce.Campaign;
using CursedCommerce.Combat;
using CursedCommerce.Customers;
using NUnit.Framework;
using UnityEngine;

namespace CursedCommerce.Tests
{
    public class CampaignTests
    {
        [Test]
        public void Months_FollowTheDays_AndLoopInInfiniteMode()
        {
            var campaign = ScriptableObject.CreateInstance<CampaignDefinition>();
            for (int i = 0; i < 6; i++) campaign.months.Add(ScriptableObject.CreateInstance<SeasonDefinition>());

            Assert.AreEqual(180, campaign.TotalDays(30));
            Assert.AreEqual(0, campaign.MonthIndex(1, 30));
            Assert.AreEqual(0, campaign.MonthIndex(30, 30));
            Assert.AreEqual(1, campaign.MonthIndex(31, 30));
            Assert.AreEqual(5, campaign.MonthIndex(180, 30));
            Assert.AreEqual(0, campaign.MonthIndex(181, 30)); // mode infini : on reboucle
            Assert.AreEqual(0, campaign.Loop(180, 30));
            Assert.AreEqual(1, campaign.Loop(181, 30));

            foreach (var month in campaign.months) Object.DestroyImmediate(month);
            Object.DestroyImmediate(campaign);
        }

        [Test]
        public void Events_RespectMinimumDayAndChance()
        {
            var campaign = ScriptableObject.CreateInstance<CampaignDefinition>();
            var police = ScriptableObject.CreateInstance<DayEventDefinition>();
            police.minDay = 3;
            police.chancePercent = 50;
            campaign.events.Add(police);

            Assert.IsNull(campaign.RollEvent(2, () => 0f));      // trop tôt
            Assert.AreEqual(police, campaign.RollEvent(3, () => 0.2f));
            Assert.IsNull(campaign.RollEvent(3, () => 0.9f));    // tirage raté

            Object.DestroyImmediate(police);
            Object.DestroyImmediate(campaign);
        }

        [Test]
        public void BloodyNight_MultipliesBountiesButNotFines()
        {
            var zombie = ScriptableObject.CreateInstance<CustomerTypeDefinition>();
            zombie.moneyOnKill = 40;
            var normal = ScriptableObject.CreateInstance<CustomerTypeDefinition>();
            normal.moneyOnKill = -150;
            Assert.AreEqual(80, CombatRules.KillMoney(zombie, 2f));
            Assert.AreEqual(-150, CombatRules.KillMoney(normal, 2f));
            Object.DestroyImmediate(zombie);
            Object.DestroyImmediate(normal);
        }
    }
}
