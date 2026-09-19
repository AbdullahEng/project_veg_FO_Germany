using System;
using System.ComponentModel;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using FruchtOase.Configuration;
using FruchtOase.Data;
using FruchtOase.Models;
using FruchtOase.Printing;

namespace FruchtOase.Forms
{
    /// <summary>The invoice screen: pick a customer, add positions, print.</summary>
    public partial class MainForm : Form
    {
        private readonly IShopRepository _repository;
        private readonly ShopSettings _settings;
        private readonly BindingList<InvoiceLine> _lines = new BindingList<InvoiceLine>();
        private readonly Image _logo;
        private int _invoiceNumber;

        public MainForm(IShopRepository repository, ShopSettings settings)
        {
            if (repository == null)
            {
                throw new ArgumentNullException("repository");
            }

            if (settings == null)
            {
                throw new ArgumentNullException("settings");
            }

            _repository = repository;
            _settings = settings;
            _logo = Properties.Resources.Logo;

            InitializeComponent();

            Icon = Properties.Resources.AppIcon;
            Text = settings.Company.Name + " – Rechnungen";
            pictureBoxLogo.Image = _logo;
            labelVatTitle.Text = string.Format(Money.Culture, "zzgl. {0:0.##} % MwSt.", settings.VatRatePercent);

            dataGridViewLines.AutoGenerateColumns = false;
            dataGridViewLines.DataSource = _lines;
            _lines.ListChanged += (sender, e) => UpdateTotals();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                }

                _logo.Dispose();
            }

            base.Dispose(disposing);
        }

        private bool HasUnsavedWork
        {
            get { return _lines.Count > 0; }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            MinimumSize = Size;
            LoadProducts();
            StartNewInvoice();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && HasUnsavedWork
                && !Confirm("Die aktuelle Rechnung wurde noch nicht gedruckt.\n\nProgramm trotzdem beenden?"))
            {
                e.Cancel = true;
            }
        }

        // ----- Products -----------------------------------------------------

        private void LoadProducts()
        {
            var selected = comboBoxProduct.SelectedItem as Product;
            var products = TryLoad(() => _repository.GetProducts());
            if (products == null)
            {
                return;
            }

            comboBoxProduct.BeginUpdate();
            comboBoxProduct.Items.Clear();
            comboBoxProduct.Items.AddRange(products.Cast<object>().ToArray());
            comboBoxProduct.EndUpdate();

            // Keep the previous selection if that product still exists.
            Product again = selected == null ? null : products.FirstOrDefault(p => p.Id == selected.Id);
            comboBoxProduct.SelectedItem = again;
            if (again == null)
            {
                comboBoxProduct.SelectedIndex = -1;
                textBoxPrice.Clear();
            }
        }

        private void comboBoxProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            var product = comboBoxProduct.SelectedItem as Product;
            textBoxPrice.Text = product == null ? string.Empty : Money.Format(product.PricePerKg);
        }

        private void buttonProducts_Click(object sender, EventArgs e)
        {
            using (var dialog = new ProductsForm(_repository))
            {
                dialog.ShowDialog(this);
            }

            // Prices or the next invoice number may have changed.
            LoadProducts();
            int? next = TryLoad<int?>(() => _repository.GetNextInvoiceNumber());
            if (next.HasValue)
            {
                _invoiceNumber = next.Value;
                UpdateHeader();
            }
        }

        // ----- Invoice lines ------------------------------------------------

        private void buttonAddLine_Click(object sender, EventArgs e)
        {
            AddLine();
        }

        private void numericInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                AddLine();
            }
        }

        private void numericInput_Enter(object sender, EventArgs e)
        {
            // Select the whole number so typing replaces it.
            var numeric = (NumericUpDown)sender;
            BeginInvoke((Action)(() => numeric.Select(0, numeric.Text.Length)));
        }

        private void AddLine()
        {
            var product = comboBoxProduct.SelectedItem as Product;
            if (product == null)
            {
                Warn("Bitte wählen Sie einen Artikel aus.");
                comboBoxProduct.Focus();
                return;
            }

            decimal weight = numericWeight.Value;
            if (weight <= 0m)
            {
                Warn("Bitte geben Sie ein Gewicht größer als 0 kg ein.");
                numericWeight.Focus();
                return;
            }

            _lines.Add(new InvoiceLine(product.Name, product.PricePerKg, (int)numericBoxes.Value, weight));
            SelectRow(_lines.Count - 1);

            numericWeight.Value = 0m;
            comboBoxProduct.Focus();
        }

        private void buttonRemoveLine_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = dataGridViewLines.CurrentRow;
            if (row == null)
            {
                Warn("Bitte markieren Sie die Position, die entfernt werden soll.");
                return;
            }

            int index = row.Index;
            _lines.RemoveAt(index);
            SelectRow(Math.Min(index, _lines.Count - 1));
        }

        private void dataGridViewLines_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Loose goods have no boxes; show a dash instead of "0".
            if (e.ColumnIndex == columnBoxes.Index && e.Value is int && (int)e.Value == 0)
            {
                e.Value = "–";
                e.FormattingApplied = true;
            }
        }

        private void SelectRow(int index)
        {
            if (index < 0 || index >= dataGridViewLines.Rows.Count)
            {
                return;
            }

            dataGridViewLines.CurrentCell = dataGridViewLines.Rows[index].Cells[columnProduct.Index];
        }

        // ----- Invoice ------------------------------------------------------

        private void StartNewInvoice()
        {
            int? next = TryLoad<int?>(() => _repository.GetNextInvoiceNumber());
            _invoiceNumber = next ?? _invoiceNumber;

            _lines.Clear();
            textBoxCustomerName.Clear();
            textBoxCustomerAddress.Clear();
            comboBoxProduct.SelectedIndex = -1;
            numericBoxes.Value = 1m;
            numericWeight.Value = 0m;

            UpdateHeader();
            UpdateTotals();
            textBoxCustomerName.Focus();
        }

        private Invoice CreateInvoice()
        {
            return new Invoice(
                _invoiceNumber,
                DateTime.Today,
                textBoxCustomerName.Text,
                textBoxCustomerAddress.Text,
                _lines,
                _settings.VatRatePercent);
        }

        private void UpdateHeader()
        {
            labelInvoiceNumber.Text = "Rechnung Nr. " + (_invoiceNumber > 0 ? Invoice.FormatNumber(_invoiceNumber) : "–");
            labelDate.Text = "Datum: " + DateTime.Today.ToString("dd.MM.yyyy", Money.Culture);
        }

        private void UpdateTotals()
        {
            decimal net = _lines.Sum(line => line.Total);
            decimal vat = Invoice.CalculateVat(net, _settings.VatRatePercent);
            textBoxNet.Text = Money.Format(net);
            textBoxVat.Text = Money.Format(vat);
            textBoxGross.Text = Money.Format(net + vat);

            bool hasLines = _lines.Count > 0;
            buttonRemoveLine.Enabled = hasLines;
            buttonPreview.Enabled = hasLines;
            buttonPrint.Enabled = hasLines;
        }

        private void buttonNewInvoice_Click(object sender, EventArgs e)
        {
            if (!HasUnsavedWork || Confirm("Die aktuelle Rechnung verwerfen und eine neue beginnen?"))
            {
                StartNewInvoice();
            }
        }

        private bool ValidateForPrinting()
        {
            if (string.IsNullOrWhiteSpace(textBoxCustomerName.Text))
            {
                Warn("Bitte geben Sie den Namen des Kunden ein.");
                textBoxCustomerName.Focus();
                return false;
            }

            if (_lines.Count == 0)
            {
                Warn("Die Rechnung enthält noch keine Positionen.");
                comboBoxProduct.Focus();
                return false;
            }

            if (_invoiceNumber < 1)
            {
                Warn("Die Rechnungsnummer konnte nicht aus der Datenbank gelesen werden.");
                return false;
            }

            UpdateHeader();
            return true;
        }

        private InvoicePrintDocument CreatePrintDocument()
        {
            var renderer = new InvoiceRenderer(CreateInvoice(), _settings.Company, _settings.PaymentTerms, _logo);
            return new InvoicePrintDocument(renderer);
        }

        private void buttonPreview_Click(object sender, EventArgs e)
        {
            if (!ValidateForPrinting())
            {
                return;
            }

            using (InvoicePrintDocument document = CreatePrintDocument())
            using (var preview = new PrintPreviewDialog())
            {
                preview.Document = document;
                preview.Text = "Vorschau – " + document.DocumentName;
                preview.ShowIcon = false;
                preview.UseAntiAlias = true;
                preview.WindowState = FormWindowState.Maximized;
                preview.ShowDialog(this);

                // The preview has its own print button; only then is the number used up.
                if (document.WasPrinted)
                {
                    CompleteInvoice();
                }
            }
        }

        private void buttonPrint_Click(object sender, EventArgs e)
        {
            if (!ValidateForPrinting())
            {
                return;
            }

            using (InvoicePrintDocument document = CreatePrintDocument())
            using (var dialog = new PrintDialog())
            {
                dialog.Document = document;
                dialog.UseEXDialog = true;
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    document.Print();
                }
                catch (InvalidPrinterException ex)
                {
                    ShowError("Der Drucker ist nicht verfügbar.", ex);
                    return;
                }
                catch (Win32Exception ex)
                {
                    ShowError("Die Rechnung konnte nicht gedruckt werden.", ex);
                    return;
                }

                if (document.WasPrinted)
                {
                    CompleteInvoice();
                }
            }
        }

        /// <summary>Called once an invoice was printed: reserve its number and start the next one.</summary>
        private void CompleteInvoice()
        {
            try
            {
                _repository.SetNextInvoiceNumber(_invoiceNumber + 1);
            }
            catch (Exception ex)
            {
                if (!IsDataAccessError(ex))
                {
                    throw;
                }

                ShowError("Die Rechnung wurde gedruckt, aber die nächste Rechnungsnummer konnte nicht gespeichert werden. "
                    + "Bitte prüfen Sie die Nummer unter „Artikel verwalten“.", ex);
            }

            StartNewInvoice();
        }

        // ----- Helpers ------------------------------------------------------

        private T TryLoad<T>(Func<T> load)
        {
            try
            {
                return load();
            }
            catch (Exception ex)
            {
                if (!IsDataAccessError(ex))
                {
                    throw;
                }

                ShowError("Die Daten konnten nicht aus der Datenbank gelesen werden.", ex);
                return default(T);
            }
        }

        internal static bool IsDataAccessError(Exception ex)
        {
            return ex is OleDbException || ex is InvalidOperationException;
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

        private void ShowError(string message, Exception ex)
        {
            MessageBox.Show(this, message + "\n\n" + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
