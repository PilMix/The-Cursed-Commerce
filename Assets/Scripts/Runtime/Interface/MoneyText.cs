using System.Text.RegularExpressions;

namespace CursedCommerce.Interface
{
    /// <summary>Petites retouches des textes de montants affichés.</summary>
    public static class MoneyText
    {
        // « -0 € » ou « +0 € » isolé (pas « -10 € ») : le signe n'a pas de sens pour un montant nul.
        private static readonly Regex SignedZero = new Regex(@"(?<![\d.,])[-+]0(?= ?€)");

        /// <summary>Remplace « -0 € » / « +0 € » par « 0 € » (textes où le signe est écrit dans le format).</summary>
        public static string CleanSignedZeroes(string text) =>
            string.IsNullOrEmpty(text) ? text : SignedZero.Replace(text, "0");
    }
}
