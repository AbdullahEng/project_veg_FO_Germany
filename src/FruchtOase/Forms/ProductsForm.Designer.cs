namespace FruchtOase.Forms
{
    partial class ProductsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle alternatingStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle priceStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridViewProducts = new System.Windows.Forms.DataGridView();
            this.columnName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnPricePerKg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBoxProduct = new System.Windows.Forms.GroupBox();
            this.labelPriceHint = new System.Windows.Forms.Label();
            this.buttonDelete = new System.Windows.Forms.Button();
            this.buttonUpdate = new System.Windows.Forms.Button();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.numericPrice = new System.Windows.Forms.NumericUpDown();
            this.labelPrice = new System.Windows.Forms.Label();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.labelName = new System.Windows.Forms.Label();
            this.groupBoxInvoiceNumber = new System.Windows.Forms.GroupBox();
            this.buttonSaveInvoiceNumber = new System.Windows.Forms.Button();
            this.numericNextInvoice = new System.Windows.Forms.NumericUpDown();
            this.labelNextInvoice = new System.Windows.Forms.Label();
            this.buttonClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewProducts)).BeginInit();
            this.groupBoxProduct.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericPrice)).BeginInit();
            this.groupBoxInvoiceNumber.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericNextInvoice)).BeginInit();
            this.SuspendLayout();
            //
            // dataGridViewProducts
            //
            this.dataGridViewProducts.AllowUserToAddRows = false;
            this.dataGridViewProducts.AllowUserToDeleteRows = false;
            this.dataGridViewProducts.AllowUserToResizeRows = false;
            alternatingStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.dataGridViewProducts.AlternatingRowsDefaultCellStyle = alternatingStyle;
            this.dataGridViewProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewProducts.BackgroundColor = System.Drawing.SystemColors.Window;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(245)))), ((int)(((byte)(233)))));
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.SystemColors.WindowText;
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(245)))), ((int)(((byte)(233)))));
            headerStyle.SelectionForeColor = System.Drawing.SystemColors.WindowText;
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewProducts.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dataGridViewProducts.ColumnHeadersHeight = 32;
            this.dataGridViewProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridViewProducts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.columnName,
            this.columnPricePerKg});
            this.dataGridViewProducts.EnableHeadersVisualStyles = false;
            this.dataGridViewProducts.Location = new System.Drawing.Point(12, 12);
            this.dataGridViewProducts.MultiSelect = false;
            this.dataGridViewProducts.Name = "dataGridViewProducts";
            this.dataGridViewProducts.ReadOnly = true;
            this.dataGridViewProducts.RowHeadersVisible = false;
            this.dataGridViewProducts.RowTemplate.Height = 26;
            this.dataGridViewProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewProducts.Size = new System.Drawing.Size(576, 250);
            this.dataGridViewProducts.TabIndex = 0;
            this.dataGridViewProducts.SelectionChanged += new System.EventHandler(this.dataGridViewProducts_SelectionChanged);
            //
            // columnName
            //
            this.columnName.DataPropertyName = "Name";
            this.columnName.FillWeight = 70F;
            this.columnName.HeaderText = "Artikel";
            this.columnName.Name = "columnName";
            this.columnName.ReadOnly = true;
            //
            // columnPricePerKg
            //
            this.columnPricePerKg.DataPropertyName = "PricePerKg";
            priceStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            priceStyle.Format = "C2";
            this.columnPricePerKg.DefaultCellStyle = priceStyle;
            this.columnPricePerKg.FillWeight = 30F;
            this.columnPricePerKg.HeaderText = "Preis/kg (netto)";
            this.columnPricePerKg.Name = "columnPricePerKg";
            this.columnPricePerKg.ReadOnly = true;
            //
            // groupBoxProduct
            //
            this.groupBoxProduct.Controls.Add(this.labelPriceHint);
            this.groupBoxProduct.Controls.Add(this.buttonDelete);
            this.groupBoxProduct.Controls.Add(this.buttonUpdate);
            this.groupBoxProduct.Controls.Add(this.buttonAdd);
            this.groupBoxProduct.Controls.Add(this.numericPrice);
            this.groupBoxProduct.Controls.Add(this.labelPrice);
            this.groupBoxProduct.Controls.Add(this.textBoxName);
            this.groupBoxProduct.Controls.Add(this.labelName);
            this.groupBoxProduct.Location = new System.Drawing.Point(12, 270);
            this.groupBoxProduct.Name = "groupBoxProduct";
            this.groupBoxProduct.Size = new System.Drawing.Size(576, 126);
            this.groupBoxProduct.TabIndex = 1;
            this.groupBoxProduct.TabStop = false;
            this.groupBoxProduct.Text = "Artikel bearbeiten";
            //
            // labelName
            //
            this.labelName.AutoSize = true;
            this.labelName.Location = new System.Drawing.Point(14, 30);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(88, 19);
            this.labelName.TabIndex = 0;
            this.labelName.Text = "Bezeichnung";
            //
            // textBoxName
            //
            this.textBoxName.Location = new System.Drawing.Point(130, 27);
            this.textBoxName.MaxLength = 100;
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(290, 25);
            this.textBoxName.TabIndex = 1;
            //
            // labelPrice
            //
            this.labelPrice.AutoSize = true;
            this.labelPrice.Location = new System.Drawing.Point(14, 64);
            this.labelPrice.Name = "labelPrice";
            this.labelPrice.Size = new System.Drawing.Size(81, 19);
            this.labelPrice.TabIndex = 2;
            this.labelPrice.Text = "Preis/kg (€)";
            //
            // numericPrice
            //
            this.numericPrice.DecimalPlaces = 2;
            this.numericPrice.Increment = new decimal(new int[] {
            10,
            0,
            0,
            131072});
            this.numericPrice.Location = new System.Drawing.Point(130, 61);
            this.numericPrice.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            0});
            this.numericPrice.Name = "numericPrice";
            this.numericPrice.Size = new System.Drawing.Size(120, 25);
            this.numericPrice.TabIndex = 3;
            this.numericPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // labelPriceHint
            //
            this.labelPriceHint.AutoSize = true;
            this.labelPriceHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.labelPriceHint.Location = new System.Drawing.Point(256, 64);
            this.labelPriceHint.Name = "labelPriceHint";
            this.labelPriceHint.Size = new System.Drawing.Size(126, 19);
            this.labelPriceHint.TabIndex = 4;
            this.labelPriceHint.Text = "netto, ohne MwSt.";
            //
            // buttonAdd
            //
            this.buttonAdd.Location = new System.Drawing.Point(440, 22);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(122, 30);
            this.buttonAdd.TabIndex = 5;
            this.buttonAdd.Text = "Hinzufügen";
            this.buttonAdd.UseVisualStyleBackColor = true;
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);
            //
            // buttonUpdate
            //
            this.buttonUpdate.Location = new System.Drawing.Point(440, 56);
            this.buttonUpdate.Name = "buttonUpdate";
            this.buttonUpdate.Size = new System.Drawing.Size(122, 30);
            this.buttonUpdate.TabIndex = 6;
            this.buttonUpdate.Text = "Ändern";
            this.buttonUpdate.UseVisualStyleBackColor = true;
            this.buttonUpdate.Click += new System.EventHandler(this.buttonUpdate_Click);
            //
            // buttonDelete
            //
            this.buttonDelete.Location = new System.Drawing.Point(440, 90);
            this.buttonDelete.Name = "buttonDelete";
            this.buttonDelete.Size = new System.Drawing.Size(122, 30);
            this.buttonDelete.TabIndex = 7;
            this.buttonDelete.Text = "Löschen";
            this.buttonDelete.UseVisualStyleBackColor = true;
            this.buttonDelete.Click += new System.EventHandler(this.buttonDelete_Click);
            //
            // groupBoxInvoiceNumber
            //
            this.groupBoxInvoiceNumber.Controls.Add(this.buttonSaveInvoiceNumber);
            this.groupBoxInvoiceNumber.Controls.Add(this.numericNextInvoice);
            this.groupBoxInvoiceNumber.Controls.Add(this.labelNextInvoice);
            this.groupBoxInvoiceNumber.Location = new System.Drawing.Point(12, 404);
            this.groupBoxInvoiceNumber.Name = "groupBoxInvoiceNumber";
            this.groupBoxInvoiceNumber.Size = new System.Drawing.Size(576, 66);
            this.groupBoxInvoiceNumber.TabIndex = 2;
            this.groupBoxInvoiceNumber.TabStop = false;
            this.groupBoxInvoiceNumber.Text = "Rechnungsnummer";
            //
            // labelNextInvoice
            //
            this.labelNextInvoice.AutoSize = true;
            this.labelNextInvoice.Location = new System.Drawing.Point(14, 30);
            this.labelNextInvoice.Name = "labelNextInvoice";
            this.labelNextInvoice.Size = new System.Drawing.Size(111, 19);
            this.labelNextInvoice.TabIndex = 0;
            this.labelNextInvoice.Text = "Nächste Nummer";
            //
            // numericNextInvoice
            //
            this.numericNextInvoice.Location = new System.Drawing.Point(130, 27);
            this.numericNextInvoice.Maximum = new decimal(new int[] {
            99999999,
            0,
            0,
            0});
            this.numericNextInvoice.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericNextInvoice.Name = "numericNextInvoice";
            this.numericNextInvoice.Size = new System.Drawing.Size(120, 25);
            this.numericNextInvoice.TabIndex = 1;
            this.numericNextInvoice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numericNextInvoice.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // buttonSaveInvoiceNumber
            //
            this.buttonSaveInvoiceNumber.Location = new System.Drawing.Point(440, 24);
            this.buttonSaveInvoiceNumber.Name = "buttonSaveInvoiceNumber";
            this.buttonSaveInvoiceNumber.Size = new System.Drawing.Size(122, 30);
            this.buttonSaveInvoiceNumber.TabIndex = 2;
            this.buttonSaveInvoiceNumber.Text = "Übernehmen";
            this.buttonSaveInvoiceNumber.UseVisualStyleBackColor = true;
            this.buttonSaveInvoiceNumber.Click += new System.EventHandler(this.buttonSaveInvoiceNumber_Click);
            //
            // buttonClose
            //
            this.buttonClose.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.buttonClose.Location = new System.Drawing.Point(458, 482);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(130, 34);
            this.buttonClose.TabIndex = 3;
            this.buttonClose.Text = "Schließen";
            this.buttonClose.UseVisualStyleBackColor = true;
            //
            // ProductsForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.buttonClose;
            this.ClientSize = new System.Drawing.Size(600, 528);
            this.Controls.Add(this.dataGridViewProducts);
            this.Controls.Add(this.groupBoxProduct);
            this.Controls.Add(this.groupBoxInvoiceNumber);
            this.Controls.Add(this.buttonClose);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ProductsForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Artikel verwalten";
            this.Load += new System.EventHandler(this.ProductsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewProducts)).EndInit();
            this.groupBoxProduct.ResumeLayout(false);
            this.groupBoxProduct.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericPrice)).EndInit();
            this.groupBoxInvoiceNumber.ResumeLayout(false);
            this.groupBoxInvoiceNumber.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericNextInvoice)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewProducts;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnName;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnPricePerKg;
        private System.Windows.Forms.GroupBox groupBoxProduct;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Label labelPrice;
        private System.Windows.Forms.NumericUpDown numericPrice;
        private System.Windows.Forms.Label labelPriceHint;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.Button buttonUpdate;
        private System.Windows.Forms.Button buttonDelete;
        private System.Windows.Forms.GroupBox groupBoxInvoiceNumber;
        private System.Windows.Forms.Label labelNextInvoice;
        private System.Windows.Forms.NumericUpDown numericNextInvoice;
        private System.Windows.Forms.Button buttonSaveInvoiceNumber;
        private System.Windows.Forms.Button buttonClose;
    }
}
