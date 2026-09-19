using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using FruchtOase.Data;
using FruchtOase.Models;

namespace FruchtOase.Forms
{
    /// <summary>Maintains the price list and the next invoice number.</summary>
    public partial class ProductsForm : Form
    {
        private readonly IShopRepository _repository;
        private int _savedNextInvoiceNumber;

        public ProductsForm(IShopRepository repository)
        {
            if (repository == null)
            {
                throw new ArgumentNullException("repository");
            }

            _repository = repository;
            InitializeComponent();
            Icon = Properties.Resources.AppIcon;
            dataGridViewProducts.AutoGenerateColumns = false;
        }

        private Product SelectedProduct
        {
            get
            {
                return dataGridViewProducts.SelectedRows.Count == 0
                    ? null
                    : dataGridViewProducts.SelectedRows[0].DataBoundItem as Product;
            }
        }

        private void ProductsForm_Load(object sender, EventArgs e)
        {
            RefreshProducts(null);
            LoadInvoiceNumber();
            textBoxName.Focus();
        }

        // ----- Products -----------------------------------------------------

        private void RefreshProducts(string productToSelect)
        {
            IList<Product> products = null;
            if (!TryRun(() => products = _repository.GetProducts()))
            {
                return;
            }

            dataGridViewProducts.DataSource = products.ToList();

            int index = -1;
            if (productToSelect != null)
            {
                index = products
                    .Select((product, i) => new { product, i })
                    .Where(x => string.Equals(x.product.Name, productToSelect, StringComparison.CurrentCultureIgnoreCase))
                    .Select(x => x.i)
                    .DefaultIfEmpty(-1)
                    .First();
            }

            if (index >= 0)
            {
                dataGridViewProducts.CurrentCell = dataGridViewProducts.Rows[index].Cells[0];
            }
            else
            {
                // Start with nothing selected, so typing a name and pressing "Hinzufügen" is the obvious next step.
                dataGridViewProducts.CurrentCell = null;
                dataGridViewProducts.ClearSelection();
                ClearEditor();
            }

            UpdateButtons();
        }

        private void dataGridViewProducts_SelectionChanged(object sender, EventArgs e)
        {
            Product product = SelectedProduct;
            if (product != null)
            {
                textBoxName.Text = product.Name;
                numericPrice.Value = Clamp(product.PricePerKg, numericPrice);
            }

            UpdateButtons();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            string name = textBoxName.Text.Trim();
            decimal price = numericPrice.Value;
            if (ValidateInput(name, price) && TryRun(() => _repository.AddProduct(name, price)))
            {
                RefreshProducts(name);
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            Product product = SelectedProduct;
            if (product == null)
            {
                Warn("Bitte wählen Sie zuerst einen Artikel in der Liste aus.");
                return;
            }

            string name = textBoxName.Text.Trim();
            decimal price = numericPrice.Value;
            if (ValidateInput(name, price) && TryRun(() => _repository.UpdateProduct(product.Id, name, price)))
            {
                RefreshProducts(name);
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            Product product = SelectedProduct;
            if (product == null)
            {
                Warn("Bitte wählen Sie zuerst einen Artikel in der Liste aus.");
                return;
            }

            string question = string.Format(Money.Culture, "Den Artikel „{0}“ wirklich löschen?", product.Name);
            if (Confirm(question) && TryRun(() => _repository.DeleteProduct(product.Id)))
            {
                RefreshProducts(null);
            }
        }

        private bool ValidateInput(string name, decimal price)
        {
            if (name.Length == 0)
            {
                Warn("Bitte geben Sie eine Bezeichnung ein.");
                textBoxName.Focus();
                return false;
            }

            if (price <= 0m)
            {
                Warn("Bitte geben Sie einen Preis größer als 0 € ein.");
                numericPrice.Focus();
                return false;
            }

            return true;
        }

        private void ClearEditor()
        {
            textBoxName.Clear();
            numericPrice.Value = numericPrice.Minimum;
        }

        private void UpdateButtons()
        {
            bool hasSelection = SelectedProduct != null;
            buttonUpdate.Enabled = hasSelection;
            buttonDelete.Enabled = hasSelection;
        }

        // ----- Invoice number -----------------------------------------------

        private void LoadInvoiceNumber()
        {
            int next = 0;
            if (TryRun(() => next = _repository.GetNextInvoiceNumber()))
            {
                _savedNextInvoiceNumber = next;
                numericNextInvoice.Value = Clamp(next, numericNextInvoice);
            }
            else
            {
                groupBoxInvoiceNumber.Enabled = false;
            }
        }

        private void buttonSaveInvoiceNumber_Click(object sender, EventArgs e)
        {
            int number = (int)numericNextInvoice.Value;
            if (number == _savedNextInvoiceNumber)
            {
                return;
            }

            if (number < _savedNextInvoiceNumber)
            {
                string warning = string.Format(
                    Money.Culture,
                    "Die nächste Rechnungsnummer wird von {0} auf {1} zurückgesetzt.\n\n"
                    + "Rechnungsnummern müssen eindeutig sein. Bereits vergebene Nummern dürfen nicht noch einmal verwendet werden.\n\n"
                    + "Trotzdem fortfahren?",
                    Invoice.FormatNumber(_savedNextInvoiceNumber),
                    Invoice.FormatNumber(number));

                if (!Confirm(warning))
                {
                    numericNextInvoice.Value = _savedNextInvoiceNumber;
                    return;
                }
            }

            if (TryRun(() => _repository.SetNextInvoiceNumber(number)))
            {
                _savedNextInvoiceNumber = number;
                MessageBox.Show(this, "Die nächste Rechnung erhält die Nummer " + Invoice.FormatNumber(number) + ".",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ----- Helpers ------------------------------------------------------

        /// <summary>Runs a database action and shows a message instead of crashing if it fails.</summary>
        private bool TryRun(Action action)
        {
            try
            {
                action();
                return true;
            }
            catch (DuplicateProductException ex)
            {
                Warn(ex.Message);
                textBoxName.Focus();
                return false;
            }
            catch (Exception ex)
            {
                if (!MainForm.IsDataAccessError(ex))
                {
                    throw;
                }

                MessageBox.Show(this, "Der Datenbankzugriff ist fehlgeschlagen.\n\n" + ex.Message, Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private static decimal Clamp(decimal value, NumericUpDown control)
        {
            return Math.Max(control.Minimum, Math.Min(control.Maximum, value));
        }

        private bool Confirm(string question)
        {
            return MessageBox.Show(this, question, Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
                == DialogResult.Yes;
        }

        private void Warn(string message)
        {
            MessageBox.Show(this, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
