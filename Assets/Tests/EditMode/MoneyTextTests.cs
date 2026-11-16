using CursedCommerce.Interface;
using NUnit.Framework;

namespace CursedCommerce.Tests
{
    /// <summary>Montants nuls affichés sans signe.</summary>
    public class MoneyTextTests
    {
        [Test]
        public void SignedZeroesAreCleaned()
        {
            Assert.AreEqual("Rachats : 0  (0 €)", MoneyText.CleanSignedZeroes("Rachats : 0  (-0 €)"));
            Assert.AreEqual("Primes : 0 €   Amendes : 0 €", MoneyText.CleanSignedZeroes("Primes : +0 €   Amendes : -0 €"));
        }

        [Test]
        public void OtherAmountsAreKept()
        {
            Assert.AreEqual("Amendes : -10 €", MoneyText.CleanSignedZeroes("Amendes : -10 €"));
            Assert.AreEqual("Bilan : +250 €", MoneyText.CleanSignedZeroes("Bilan : +250 €"));
            Assert.AreEqual("Confiance : 56 » 56 (0)", MoneyText.CleanSignedZeroes("Confiance : 56 » 56 (0)"));
        }
    }
}
