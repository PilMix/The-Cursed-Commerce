using CursedCommerce.Core;
using NUnit.Framework;

namespace CursedCommerce.Tests
{
    public class DayReportTests
    {
        [Test]
        public void Report_SumsTheDay()
        {
            var report = new DayReport();
            report.Reset(300);
            report.RecordSale(60, 33);
            report.RecordSale(30, 16);
            report.RecordPurchase(25);
            report.RecordKill(-150, false);
            report.RecordKill(40, true);
            report.RecordDemand("watch");
            report.RecordDemand("watch");
            report.RecordRent(250);

            Assert.AreEqual(2, report.Sales);
            Assert.AreEqual(90, report.SalesRevenue);
            Assert.AreEqual(41, report.SalesMargin);
            Assert.AreEqual(25, report.PurchasesSpent);
            Assert.AreEqual(150, report.Fines);
            Assert.AreEqual(40, report.Bounties);
            Assert.AreEqual(1, report.EntitiesKilled);
            Assert.AreEqual(1, report.InnocentsKilled);
            Assert.AreEqual(2, report.DemandFor("watch"));
            Assert.AreEqual(250, report.Rent);
            Assert.AreEqual(-55, report.Net(245));

            report.Reset(245);
            Assert.AreEqual(0, report.Sales);
            Assert.AreEqual(0, report.DemandFor("watch"));
        }
    }
}
