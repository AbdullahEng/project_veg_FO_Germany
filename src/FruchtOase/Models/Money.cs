using System;
using System.Globalization;

namespace FruchtOase.Models
{
    /// <summary>
    /// Money helpers. All amounts are <see cref="decimal"/> (never double) and are
    /// rounded commercially to whole cents, as expected on a German invoice.
    /// </summary>
    public static class Money
    {
        /// <summary>German formatting: comma as decimal separator, euro sign after the amount.</summary>
        public static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("de-DE");

        public static decimal Round(decimal amount)
        {
            return Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        }

        /// <summary>Formats an amount as "1.234,50 €".</summary>
        public static string Format(decimal amount)
        {
            return amount.ToString("C2", Culture);
        }

        /// <summary>Formats a weight as "12,50".</summary>
        public static string FormatWeight(decimal kilograms)
        {
            return kilograms.ToString("N2", Culture);
        }
    }
}
