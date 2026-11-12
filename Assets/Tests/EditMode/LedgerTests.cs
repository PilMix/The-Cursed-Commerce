using System.Collections.Generic;
using CursedCommerce.Core;
using NUnit.Framework;
using UnityEngine;

namespace CursedCommerce.Tests
{
    /// <summary>Registre : résumé d'une journée, compteurs, sauvegarde de l'historique.</summary>
    public class LedgerTests
    {
        [Test]
        public void RecordCopiesTheDay()
        {
            var state = new RunState { day = 4, money = 300, trust = 52, reputation = 49 };
            var report = new DayReport();
            report.Reset(250, 50, 50);
            report.RecordSale(80, 50);
            report.RecordKill(40, true);
            report.RecordLostCustomer();
            DayRecord record = report.ToRecord(state);
            Assert.AreEqual(4, record.day);
            Assert.AreEqual(1, record.sales);
            Assert.AreEqual(30, record.salesMargin);
            Assert.AreEqual(40, record.bounties);
            Assert.AreEqual(1, record.entitiesKilled);
            Assert.AreEqual(1, record.customersLost);
            Assert.AreEqual(50, record.Net);
            Assert.AreEqual(50, record.startTrust);
            Assert.AreEqual(52, record.endTrust);
        }

        [Test]
        public void CountersIncrement()
        {
            var counts = new List<IdCount>();
            RunState.Increment(counts, "zombie");
            RunState.Increment(counts, "zombie");
            RunState.Increment(counts, "mimic");
            RunState.Increment(counts, null);
            Assert.AreEqual(2, RunState.CountOf(counts, "zombie"));
            Assert.AreEqual(1, RunState.CountOf(counts, "mimic"));
            Assert.AreEqual(0, RunState.CountOf(counts, "vampire"));
            Assert.AreEqual(2, counts.Count);
        }

        [Test]
        public void HistorySurvivesSave()
        {
            var state = new RunState { day = 3 };
            state.history.Add(new DayRecord { day = 2, objectiveText = "Vends 3 objets.", objectiveDone = true, endMoney = 120 });
            RunState.Increment(state.killCounts, "zombie");
            RunState copy = JsonUtility.FromJson<RunState>(JsonUtility.ToJson(state));
            Assert.AreEqual(1, copy.history.Count);
            Assert.IsTrue(copy.history[0].objectiveDone);
            Assert.AreEqual("Vends 3 objets.", copy.history[0].objectiveText);
            Assert.AreEqual(1, RunState.CountOf(copy.killCounts, "zombie"));
        }
    }
}
