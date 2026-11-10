using System.Collections.Generic;
using CursedCommerce.Config;
using CursedCommerce.DayCycle;
using NUnit.Framework;
using UnityEngine;

namespace CursedCommerce.Tests
{
    public class DayClockTests
    {
        private DayScheduleConfig schedule;

        [SetUp]
        public void SetUp()
        {
            schedule = ScriptableObject.CreateInstance<DayScheduleConfig>();
            schedule.realSecondsPerGameHour = 10f;
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(schedule);
        }

        [Test]
        public void StartDay_OpensAtMorningHour()
        {
            var clock = new DayClock(schedule);
            clock.StartDay();
            Assert.AreEqual(DayPhase.Morning, clock.Phase);
            Assert.AreEqual(8f, clock.Hour, 0.001f);
            Assert.IsTrue(clock.IsDoorOpen);
        }

        [Test]
        public void Tick_AdvancesHoursFromRealSeconds()
        {
            var clock = new DayClock(schedule);
            clock.StartDay();
            clock.Tick(15f, true); // 1,5 heure de jeu
            Assert.AreEqual(9.5f, clock.Hour, 0.001f);
        }

        [Test]
        public void Noon_WaitsForEmptyShopBeforeLunchBreak()
        {
            var clock = new DayClock(schedule);
            clock.StartDay();
            clock.Tick(100f, false); // dépasse midi, boutique occupée
            Assert.AreEqual(DayPhase.MorningClosing, clock.Phase);
            Assert.AreEqual(12f, clock.Hour, 0.001f);
            Assert.IsFalse(clock.IsDoorOpen);

            clock.Tick(1f, true);
            Assert.AreEqual(DayPhase.LunchBreak, clock.Phase);
        }

        [Test]
        public void FullDay_GoesThroughEveryPhaseInOrder()
        {
            var clock = new DayClock(schedule);
            var phases = new List<DayPhase>();
            clock.PhaseChanged += phases.Add;

            clock.StartDay();
            clock.Tick(40f, true);
            clock.ResumeAfternoon();
            Assert.AreEqual(14f, clock.Hour, 0.001f);
            clock.Tick(60f, true);

            CollectionAssert.AreEqual(new[]
            {
                DayPhase.Morning, DayPhase.MorningClosing, DayPhase.LunchBreak,
                DayPhase.Afternoon, DayPhase.AfternoonClosing, DayPhase.Night
            }, phases);
        }

        [Test]
        public void TimeDoesNotFlowDuringLunchBreak()
        {
            var clock = new DayClock(schedule);
            clock.StartDay();
            clock.Tick(40f, true);
            clock.Tick(500f, true);
            Assert.AreEqual(DayPhase.LunchBreak, clock.Phase);
            Assert.AreEqual(12f, clock.Hour, 0.001f);
        }

        [Test]
        public void DisplayTime_RoundsDownToStep()
        {
            schedule.clockDisplayStepMinutes = 10;
            var clock = new DayClock(schedule);
            clock.StartDay();
            clock.Tick(10f * (47f / 60f), true); // 8h47
            clock.GetDisplayTime(out int hours, out int minutes);
            Assert.AreEqual(8, hours);
            Assert.AreEqual(40, minutes);
        }
    }
}
