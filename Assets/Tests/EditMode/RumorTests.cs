using CursedCommerce.Campaign;
using CursedCommerce.Combat;
using CursedCommerce.Config;
using CursedCommerce.Customers;
using NUnit.Framework;
using UnityEngine;

namespace CursedCommerce.Tests
{
    /// <summary>Rumeurs du jour : tirage et bonus de créature ciblé.</summary>
    public class RumorTests
    {
        [Test]
        public void RollRumor_RespectsChanceDaysAndCreature()
        {
            var campaign = ScriptableObject.CreateInstance<CampaignDefinition>();
            var early = ScriptableObject.CreateInstance<DailyRumorDefinition>();
            var late = ScriptableObject.CreateInstance<DailyRumorDefinition>();
            var vampire = ScriptableObject.CreateInstance<CustomerTypeDefinition>();
            early.minDay = 3; early.maxDay = 10;
            late.minDay = 20; late.requiresCreature = vampire;
            campaign.rumors.Add(early);
            campaign.rumors.Add(late);
            campaign.rumorChancePercent = 50;
            campaign.rumorsFromDay = 1;

            // Tirage de chance raté : aucune rumeur.
            Assert.IsNull(campaign.RollRumor(5, t => true, () => 0.9f));
            // Avant le premier jour : aucune.
            Assert.IsNull(campaign.RollRumor(2, t => true, () => 0f));
            Assert.AreEqual(early, campaign.RollRumor(5, t => true, () => 0f));
            // Jour 25 : « early » est finie ; « late » demande une créature pas encore apparue.
            Assert.IsNull(campaign.RollRumor(25, t => false, () => 0f));
            Assert.AreEqual(late, campaign.RollRumor(25, t => true, () => 0f));

            Object.DestroyImmediate(campaign);
            Object.DestroyImmediate(early);
            Object.DestroyImmediate(late);
            Object.DestroyImmediate(vampire);
        }

        [Test]
        public void PickArrivalType_AppliesPerCreatureBonus()
        {
            var traffic = ScriptableObject.CreateInstance<TrafficConfig>();
            var normal = ScriptableObject.CreateInstance<CustomerTypeDefinition>();
            var zombie = ScriptableObject.CreateInstance<CustomerTypeDefinition>();
            var mimic = ScriptableObject.CreateInstance<CustomerTypeDefinition>();
            traffic.normalCustomer = normal;
            traffic.zombieCustomer = zombie;
            traffic.mimicCustomer = mimic;
            traffic.zombieFromDay = 1; traffic.mimicFromDay = 1;
            traffic.zombiePercentFirstDay = traffic.zombiePercentLastDay = 10;
            traffic.mimicPercentFirstDay = traffic.mimicPercentLastDay = 10;

            // Sans bonus : 0,15 tombe sur un mimic (zombies 0–10, mimics 10–20).
            Assert.AreEqual(mimic, CombatRules.PickArrivalType(traffic, 1, 30, 0.15f));
            // « Les zombies évitent la lumière » : −10 points pour les zombies → 0,05 tombe sur un mimic.
            Assert.AreEqual(mimic, CombatRules.PickArrivalType(traffic, 1, 30, 0.05f, 0f, 0f, 1f, 0, t => t == zombie ? -10f : 0f));
            // Un bonus négatif ne fait jamais passer une part sous zéro (pas d'effet sur les autres).
            Assert.AreEqual(mimic, CombatRules.PickArrivalType(traffic, 1, 30, 0.05f, 0f, 0f, 1f, 0, t => t == zombie ? -50f : 0f));

            Object.DestroyImmediate(traffic);
            Object.DestroyImmediate(normal);
            Object.DestroyImmediate(zombie);
            Object.DestroyImmediate(mimic);
        }
    }
}
