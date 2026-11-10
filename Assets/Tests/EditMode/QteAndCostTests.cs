using CursedCommerce.Combat;
using CursedCommerce.Config;
using CursedCommerce.Core;
using NUnit.Framework;
using UnityEngine;

namespace CursedCommerce.Tests
{
    public class QteAndCostTests
    {
        [Test]
        public void Qte_WindowsShrinkAndAllSuccessWins()
        {
            var qte = new QteSequence(3, 6f, 0.5f, 30);
            Assert.AreEqual(10, qte.DamagePerFailure);
            Assert.AreEqual(6f, qte.CurrentWindow, 0.001f);
            qte.Resolve(true);
            Assert.AreEqual(3f, qte.CurrentWindow, 0.001f);
            qte.Resolve(true);
            qte.Resolve(true);
            Assert.IsTrue(qte.IsFinished);
            Assert.IsTrue(qte.AllSucceeded);
        }

        [Test]
        public void Qte_TimeoutCountsAsFailure()
        {
            var qte = new QteSequence(2, 1f, 1f, 20);
            Assert.IsFalse(qte.Tick(0.5f));
            Assert.IsTrue(qte.Tick(0.6f));
            Assert.AreEqual(1, qte.Failures);
            qte.Resolve(true);
            Assert.IsTrue(qte.IsFinished);
            Assert.IsFalse(qte.AllSucceeded);
        }

        [Test]
        public void Stock_TracksAverageCost()
        {
            var economy = ScriptableObject.CreateInstance<EconomyConfig>();
            var weapon = ScriptableObject.CreateInstance<WeaponConfig>();
            var state = RunState.CreateNew(economy, weapon);
            state.AddStock("watch", "ok", 1, 10);
            state.AddStock("watch", "ok", 1, 20);
            Assert.AreEqual(15, state.StockUnitCost("watch", "ok"));
            state.RemoveStock("watch", "ok");
            Assert.AreEqual(15, state.StockUnitCost("watch", "ok"));
            state.RemoveStock("watch", "ok");
            Assert.AreEqual(0, state.StockUnitCost("watch", "ok"));
            Object.DestroyImmediate(economy);
            Object.DestroyImmediate(weapon);
        }
    }
}
