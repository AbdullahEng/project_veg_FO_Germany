namespace FruchtOase.Configuration
{
    /// <summary>
    /// The seller's details that are printed on every invoice.
    /// Loaded from App.config so real bank and tax data never has to live in source code.
    /// </summary>
    public sealed class CompanyInfo
    {
        public string Name { get; set; }
        public string LegalForm { get; set; }
        public string Tagline { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public string BankName { get; set; }
        public string Iban { get; set; }
        public string Bic { get; set; }
        public string TaxNumber { get; set; }
        public string RegisterEntry { get; set; }
        public string ManagingDirector { get; set; }

        /// <summary>Name including legal form, e.g. "Frucht-Oase UG (haftungsbeschränkt)".</summary>
        public string FullName
        {
            get { return string.IsNullOrWhiteSpace(LegalForm) ? Name : Name + " " + LegalForm; }
        }
    }
}
