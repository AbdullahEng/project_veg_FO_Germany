using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace FruchtOase.Models
{
    /// <summary>An invoice with its positions and totals. Immutable once created.</summary>
    public sealed class Invoice
    {
        public Invoice(
            int number,
            DateTime date,
            string customerName,
            string customerAddress,
            IEnumerable<InvoiceLine> lines,
            decimal vatRatePercent)
        {
            if (number < 1)
            {
                throw new ArgumentOutOfRangeException("number", "Invoice numbers start at 1.");
            }

            if (lines == null)
            {
                throw new ArgumentNullException("lines");
            }

            Number = number;
            Date = date.Date;
            CustomerName = (customerName ?? string.Empty).Trim();
            CustomerAddress = (customerAddress ?? string.Empty).Trim();
            Lines = lines.ToList().AsReadOnly();
            VatRatePercent = vatRatePercent;
        }

        public int Number { get; private set; }

        public DateTime Date { get; private set; }

        public string CustomerName { get; private set; }

        public string CustomerAddress { get; private set; }

        public IReadOnlyList<InvoiceLine> Lines { get; private set; }

        public decimal VatRatePercent { get; private set; }

        /// <summary>Invoice number as printed, e.g. "00042".</summary>
        public string FormattedNumber
        {
            get { return FormatNumber(Number); }
        }

        public decimal NetTotal
        {
            get { return Lines.Sum(line => line.Total); }
        }

        public decimal VatAmount
        {
            get { return CalculateVat(NetTotal, VatRatePercent); }
        }

        public decimal GrossTotal
        {
            get { return NetTotal + VatAmount; }
        }

        public static string FormatNumber(int number)
        {
            return number.ToString("D5", CultureInfo.InvariantCulture);
        }

        /// <summary>VAT on a net amount, rounded to cents.</summary>
        public static decimal CalculateVat(decimal netAmount, decimal vatRatePercent)
        {
            return Money.Round(netAmount * vatRatePercent / 100m);
        }
    }
}
