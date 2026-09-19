using System.Collections.Generic;
using FruchtOase.Models;

namespace FruchtOase.Data
{
    /// <summary>Storage for the price list and the invoice number counter.</summary>
    public interface IShopRepository
    {
        /// <summary>All products, sorted by name.</summary>
        IList<Product> GetProducts();

        /// <exception cref="DuplicateProductException">A product with this name already exists.</exception>
        void AddProduct(string name, decimal pricePerKg);

        /// <exception cref="DuplicateProductException">Another product already uses this name.</exception>
        void UpdateProduct(int id, string name, decimal pricePerKg);

        void DeleteProduct(int id);

        /// <summary>The number the next printed invoice will get.</summary>
        int GetNextInvoiceNumber();

        void SetNextInvoiceNumber(int number);
    }
}
