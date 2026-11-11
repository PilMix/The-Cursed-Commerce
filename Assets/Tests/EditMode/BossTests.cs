using CursedCommerce.Combat;
using NUnit.Framework;
using UnityEngine;

namespace CursedCommerce.Tests
{
    public class BossTests
    {
        [Test]
        public void BossComesEverySeventhDayOfEachMonth()
        {
            Assert.AreEqual(0, BossRules.BossWeek(6, 30, 7));
            Assert.AreEqual(1, BossRules.BossWeek(7, 30, 7));
            Assert.AreEqual(4, BossRules.BossWeek(28, 30, 7));
            Assert.AreEqual(0, BossRules.BossWeek(30, 30, 7));
            Assert.AreEqual(0, BossRules.BossWeek(35, 30, 7)); // 5e jour du 2e mois
            Assert.AreEqual(1, BossRules.BossWeek(37, 30, 7)); // le compte repart au début du mois
            Assert.AreEqual(4, BossRules.BossesPerMonth(30, 7));
        }

        [Test]
        public void BossGetsStrongerEachWeek_AndInFinalForm()
        {
            var boss = ScriptableObject.CreateInstance<BossDefinition>();
            boss.maxHealth = 100;
            boss.healthPercentPerWeek = 20;
            boss.finalHealthBonusPercent = 50;
            boss.moneyReward = 100;
            boss.rewardPercentPerWeek = 25;
            boss.finalRewardBonusPercent = 100;

            Assert.AreEqual(100, BossRules.Strength(boss, 1, false, 0, 4).health);
            Assert.AreEqual(120, BossRules.Strength(boss, 2, false, 0, 4).health);
            Assert.AreEqual(240, BossRules.Strength(boss, 4, true, 0, 4).health);          // (1 + 3 × 20 %) × 1,5
            Assert.AreEqual(180, BossRules.Strength(boss, 1, false, 1, 4).health);         // mode infini : +4 semaines
            Assert.AreEqual(3.5f, BossRules.Strength(boss, 4, true, 0, 4).rewardMultiplier, 0.001f);
            Object.DestroyImmediate(boss);
        }

        [Test]
        public void GaugeDamage_BestAtCenter_MissAtEdges()
        {
            var range = new Vector2Int(8, 20);
            Assert.AreEqual(20, BossRules.AttackDamage(0.5f, range, 15));
            Assert.AreEqual(0, BossRules.AttackDamage(0.02f, range, 15));
            Assert.AreEqual(0, BossRules.AttackDamage(-1f, range, 15));                   // trop tard
            int mid = BossRules.AttackDamage(0.3f, range, 15);
            Assert.That(mid, Is.InRange(9, 19));
        }

        [Test]
        public void Overlap_DetectsTouchingCircles()
        {
            Assert.IsTrue(BossRules.Overlap(Vector2.zero, 3f, new Vector2(5f, 0f), 3f));
            Assert.IsFalse(BossRules.Overlap(Vector2.zero, 2f, new Vector2(5f, 0f), 2f));
        }
    }
}
