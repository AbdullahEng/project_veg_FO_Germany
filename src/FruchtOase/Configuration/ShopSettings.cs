using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Globalization;
using System.IO;

namespace FruchtOase.Configuration
{
    /// <summary>All settings the application reads from App.config.</summary>
    public sealed class ShopSettings
    {
        private const string DefaultDatabasePath = @"%LOCALAPPDATA%\FruchtOase\FruchtOase.accdb";

        public string DatabasePath { get; set; }
        public decimal VatRatePercent { get; set; }
        public string PaymentTerms { get; set; }
        public CompanyInfo Company { get; set; }

        public static ShopSettings Load()
        {
            return FromAppSettings(ConfigurationManager.AppSettings);
        }

        public static ShopSettings FromAppSettings(NameValueCollection values)
        {
            return new ShopSettings
            {
                DatabasePath = ResolvePath(Get(values, "DatabasePath", DefaultDatabasePath)),
                VatRatePercent = GetPercent(values, "VatRatePercent", 7m),
                PaymentTerms = Get(values, "Invoice.PaymentTerms", string.Empty),
                Company = new CompanyInfo
                {
                    Name = Get(values, "Company.Name", "Frucht-Oase"),
                    LegalForm = Get(values, "Company.LegalForm", string.Empty),
                    Tagline = Get(values, "Company.Tagline", string.Empty),
                    Street = Get(values, "Company.Street", string.Empty),
                    City = Get(values, "Company.City", string.Empty),
                    Phone = Get(values, "Company.Phone", string.Empty),
                    Fax = Get(values, "Company.Fax", string.Empty),
                    BankName = Get(values, "Company.BankName", string.Empty),
                    Iban = Get(values, "Company.Iban", string.Empty),
                    Bic = Get(values, "Company.Bic", string.Empty),
                    TaxNumber = Get(values, "Company.TaxNumber", string.Empty),
                    RegisterEntry = Get(values, "Company.RegisterEntry", string.Empty),
                    ManagingDirector = Get(values, "Company.ManagingDirector", string.Empty),
                },
            };
        }

        private static string Get(NameValueCollection values, string key, string fallback)
        {
            string value = values == null ? null : values[key];
            return string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
        }

        private static decimal GetPercent(NameValueCollection values, string key, decimal fallback)
        {
            string text = Get(values, key, null);
            decimal value;
            if (text != null
                && decimal.TryParse(text.Replace(',', '.'), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value)
                && value >= 0m && value < 100m)
            {
                return value;
            }

            if (text != null)
            {
                throw new ConfigurationErrorsException(
                    string.Format(CultureInfo.InvariantCulture, "App.config: '{0}' must be a number between 0 and 100, but is '{1}'.", key, text));
            }

            return fallback;
        }

        private static string ResolvePath(string path)
        {
            string expanded = Environment.ExpandEnvironmentVariables(path);
            return Path.IsPathRooted(expanded)
                ? expanded
                : Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, expanded));
        }
    }
}
