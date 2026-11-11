using CursedCommerce.Combat;
using NUnit.Framework;

namespace CursedCommerce.Tests
{
    /// <summary>Barre de timing du combat : aller-retour du curseur et détection de la zone.</summary>
    public class TimingBarTests
    {
        [Test]
        public void CursorBouncesBetweenEnds()
        {
            var bar = new TimingBar(0.5f, 0.2f, 1f);
            bar.Tick(0.5f);
            Assert.AreEqual(0.5f, bar.Cursor, 0.001f);
            Assert.IsTrue(bar.IsInZone);
            bar.Tick(0.5f);
            Assert.AreEqual(1f, bar.Cursor, 0.001f);
            Assert.IsFalse(bar.IsInZone);
            bar.Tick(0.25f);
            Assert.AreEqual(0.75f, bar.Cursor, 0.001f);
        }

        [Test]
        public void ZoneStaysInsideBar()
        {
            var bar = new TimingBar(0.99f, 0.3f, 1f);
            Assert.AreEqual(0.85f, bar.ZoneCenter, 0.001f);
        }
    }
}
