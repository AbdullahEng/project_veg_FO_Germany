using System;

namespace FruchtOase.Models
{
    /// <summary>
    /// One position on the invoice.
    /// Goods are sold in boxes of a given weight, or loose when <see cref="Boxes"/> is 0.
    /// </summary>
    public sealed class InvoiceLine
    {
        public InvoiceLine(string productName, decimal pricePerKg, int boxes, decimal weightPerBoxKg)
        {
            if (string.IsNullOrWhiteSpace(productName))
            {
                throw new ArgumentException("A product name is required.", "productName");
            }

            if (pricePerKg < 0m)
            {
                throw new ArgumentOutOfRangeException("pricePerKg", "The price must not be negative.");
            }

            if (boxes < 0)
            {
                throw new ArgumentOutOfRangeException("boxes", "The number of boxes must not be negative.");
            }

            if (weightPerBoxKg <= 0m)
            {
                throw new ArgumentOutOfRangeException("weightPerBoxKg", "The weight must be greater than zero.");
            }

            ProductName = productName.Trim();
            PricePerKg = pricePerKg;
            Boxes = boxes;
            WeightPerBoxKg = weightPerBoxKg;
        }

        public string ProductName { get; private set; }

        /// <summary>Net price per kilogram.</summary>
        public decimal PricePerKg { get; private set; }

        /// <summary>Number of boxes; 0 means the goods are sold loose.</summary>
        public int Boxes { get; private set; }

        /// <summary>Weight of one box, or the total weight for loose goods.</summary>
        public decimal WeightPerBoxKg { get; private set; }

        /// <summary>The weight that is billed.</summary>
        public decimal TotalWeightKg
        {
            get { return Boxes > 0 ? WeightPerBoxKg * Boxes : WeightPerBoxKg; }
        }

        /// <summary>Net line total, rounded to cents.</summary>
        public decimal Total
        {
            get { return Money.Round(TotalWeightKg * PricePerKg); }
        }
    }
}
