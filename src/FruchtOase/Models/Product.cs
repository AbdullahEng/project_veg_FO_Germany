namespace FruchtOase.Models
{
    /// <summary>A product from the price list. Prices are net prices per kilogram.</summary>
    public sealed class Product
    {
        public Product(int id, string name, decimal pricePerKg)
        {
            Id = id;
            Name = name;
            PricePerKg = pricePerKg;
        }

        public int Id { get; private set; }

        public string Name { get; private set; }

        public decimal PricePerKg { get; private set; }

        /// <summary>Shown in the product drop-down.</summary>
        public override string ToString()
        {
            return Name;
        }
    }
}
