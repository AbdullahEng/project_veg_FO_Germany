namespace FruchtOase.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle alternatingStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rightAlignedStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle weightStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle priceStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle totalStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.pictureBoxLogo = new System.Windows.Forms.PictureBox();
            this.groupBoxCustomer = new System.Windows.Forms.GroupBox();
            this.textBoxCustomerAddress = new System.Windows.Forms.TextBox();
            this.labelCustomerAddress = new System.Windows.Forms.Label();
            this.textBoxCustomerName = new System.Windows.Forms.TextBox();
            this.labelCustomerName = new System.Windows.Forms.Label();
            this.groupBoxItem = new System.Windows.Forms.GroupBox();
            this.buttonRemoveLine = new System.Windows.Forms.Button();
            this.buttonAddLine = new System.Windows.Forms.Button();
            this.numericWeight = new System.Windows.Forms.NumericUpDown();
            this.labelWeight = new System.Windows.Forms.Label();
            this.numericBoxes = new System.Windows.Forms.NumericUpDown();
            this.labelBoxes = new System.Windows.Forms.Label();
            this.textBoxPrice = new System.Windows.Forms.TextBox();
            this.labelPrice = new System.Windows.Forms.Label();
            this.comboBoxProduct = new System.Windows.Forms.ComboBox();
            this.labelProduct = new System.Windows.Forms.Label();
            this.labelInvoiceNumber = new System.Windows.Forms.Label();
            this.labelDate = new System.Windows.Forms.Label();
            this.dataGridViewLines = new System.Windows.Forms.DataGridView();
            this.columnBoxes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnWeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnProduct = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.labelNetTitle = new System.Windows.Forms.Label();
            this.textBoxNet = new System.Windows.Forms.TextBox();
            this.labelVatTitle = new System.Windows.Forms.Label();
            this.textBoxVat = new System.Windows.Forms.TextBox();
            this.labelGrossTitle = new System.Windows.Forms.Label();
            this.textBoxGross = new System.Windows.Forms.TextBox();
            this.buttonProducts = new System.Windows.Forms.Button();
            this.buttonNewInvoice = new System.Windows.Forms.Button();
            this.buttonPreview = new System.Windows.Forms.Button();
            this.buttonPrint = new System.Windows.Forms.Button();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).BeginInit();
            this.groupBoxCustomer.SuspendLayout();
            this.groupBoxItem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericWeight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericBoxes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewLines)).BeginInit();
            this.SuspendLayout();
            //
            // pictureBoxLogo
            //
            this.pictureBoxLogo.Location = new System.Drawing.Point(12, 14);
            this.pictureBoxLogo.Name = "pictureBoxLogo";
            this.pictureBoxLogo.Size = new System.Drawing.Size(170, 170);
            this.pictureBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxLogo.TabIndex = 0;
            this.pictureBoxLogo.TabStop = false;
            //
            // groupBoxCustomer
            //
            this.groupBoxCustomer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxCustomer.Controls.Add(this.textBoxCustomerAddress);
            this.groupBoxCustomer.Controls.Add(this.labelCustomerAddress);
            this.groupBoxCustomer.Controls.Add(this.textBoxCustomerName);
            this.groupBoxCustomer.Controls.Add(this.labelCustomerName);
            this.groupBoxCustomer.Location = new System.Drawing.Point(196, 6);
            this.groupBoxCustomer.Name = "groupBoxCustomer";
            this.groupBoxCustomer.Size = new System.Drawing.Size(420, 182);
            this.groupBoxCustomer.TabIndex = 1;
            this.groupBoxCustomer.TabStop = false;
            this.groupBoxCustomer.Text = "Kunde";
            //
            // labelCustomerName
            //
            this.labelCustomerName.AutoSize = true;
            this.labelCustomerName.Location = new System.Drawing.Point(14, 30);
            this.labelCustomerName.Name = "labelCustomerName";
            this.labelCustomerName.Size = new System.Drawing.Size(45, 19);
            this.labelCustomerName.TabIndex = 0;
            this.labelCustomerName.Text = "Name";
            //
            // textBoxCustomerName
            //
            this.textBoxCustomerName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxCustomerName.Location = new System.Drawing.Point(100, 27);
            this.textBoxCustomerName.MaxLength = 60;
            this.textBoxCustomerName.Name = "textBoxCustomerName";
            this.textBoxCustomerName.Size = new System.Drawing.Size(304, 25);
            this.textBoxCustomerName.TabIndex = 1;
            //
            // labelCustomerAddress
            //
            this.labelCustomerAddress.AutoSize = true;
            this.labelCustomerAddress.Location = new System.Drawing.Point(14, 64);
            this.labelCustomerAddress.Name = "labelCustomerAddress";
            this.labelCustomerAddress.Size = new System.Drawing.Size(65, 19);
            this.labelCustomerAddress.TabIndex = 2;
            this.labelCustomerAddress.Text = "Anschrift";
            //
            // textBoxCustomerAddress
            //
            this.textBoxCustomerAddress.AcceptsReturn = true;
            this.textBoxCustomerAddress.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxCustomerAddress.Location = new System.Drawing.Point(100, 61);
            this.textBoxCustomerAddress.MaxLength = 200;
            this.textBoxCustomerAddress.Multiline = true;
            this.textBoxCustomerAddress.Name = "textBoxCustomerAddress";
            this.textBoxCustomerAddress.Size = new System.Drawing.Size(304, 104);
            this.textBoxCustomerAddress.TabIndex = 3;
            this.toolTip.SetToolTip(this.textBoxCustomerAddress, "Straße, PLZ und Ort (optional, bis zu 4 Zeilen)");
            //
            // groupBoxItem
            //
            this.groupBoxItem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxItem.Controls.Add(this.buttonRemoveLine);
            this.groupBoxItem.Controls.Add(this.buttonAddLine);
            this.groupBoxItem.Controls.Add(this.numericWeight);
            this.groupBoxItem.Controls.Add(this.labelWeight);
            this.groupBoxItem.Controls.Add(this.numericBoxes);
            this.groupBoxItem.Controls.Add(this.labelBoxes);
            this.groupBoxItem.Controls.Add(this.textBoxPrice);
            this.groupBoxItem.Controls.Add(this.labelPrice);
            this.groupBoxItem.Controls.Add(this.comboBoxProduct);
            this.groupBoxItem.Controls.Add(this.labelProduct);
            this.groupBoxItem.Location = new System.Drawing.Point(628, 6);
            this.groupBoxItem.Name = "groupBoxItem";
            this.groupBoxItem.Size = new System.Drawing.Size(460, 182);
            this.groupBoxItem.TabIndex = 2;
            this.groupBoxItem.TabStop = false;
            this.groupBoxItem.Text = "Position hinzufügen";
            //
            // labelProduct
            //
            this.labelProduct.AutoSize = true;
            this.labelProduct.Location = new System.Drawing.Point(14, 30);
            this.labelProduct.Name = "labelProduct";
            this.labelProduct.Size = new System.Drawing.Size(48, 19);
            this.labelProduct.TabIndex = 0;
            this.labelProduct.Text = "Artikel";
            //
            // comboBoxProduct
            //
            this.comboBoxProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxProduct.FormattingEnabled = true;
            this.comboBoxProduct.Location = new System.Drawing.Point(110, 27);
            this.comboBoxProduct.MaxDropDownItems = 15;
            this.comboBoxProduct.Name = "comboBoxProduct";
            this.comboBoxProduct.Size = new System.Drawing.Size(334, 25);
            this.comboBoxProduct.TabIndex = 1;
            this.comboBoxProduct.SelectedIndexChanged += new System.EventHandler(this.comboBoxProduct_SelectedIndexChanged);
            //
            // labelPrice
            //
            this.labelPrice.AutoSize = true;
            this.labelPrice.Location = new System.Drawing.Point(14, 64);
            this.labelPrice.Name = "labelPrice";
            this.labelPrice.Size = new System.Drawing.Size(58, 19);
            this.labelPrice.TabIndex = 2;
            this.labelPrice.Text = "Preis/kg";
            //
            // textBoxPrice
            //
            this.textBoxPrice.Location = new System.Drawing.Point(110, 61);
            this.textBoxPrice.Name = "textBoxPrice";
            this.textBoxPrice.ReadOnly = true;
            this.textBoxPrice.Size = new System.Drawing.Size(120, 25);
            this.textBoxPrice.TabIndex = 3;
            this.textBoxPrice.TabStop = false;
            this.textBoxPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // labelBoxes
            //
            this.labelBoxes.AutoSize = true;
            this.labelBoxes.Location = new System.Drawing.Point(14, 98);
            this.labelBoxes.Name = "labelBoxes";
            this.labelBoxes.Size = new System.Drawing.Size(45, 19);
            this.labelBoxes.TabIndex = 4;
            this.labelBoxes.Text = "Kisten";
            //
            // numericBoxes
            //
            this.numericBoxes.Location = new System.Drawing.Point(110, 95);
            this.numericBoxes.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.numericBoxes.Name = "numericBoxes";
            this.numericBoxes.Size = new System.Drawing.Size(80, 25);
            this.numericBoxes.TabIndex = 5;
            this.numericBoxes.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip.SetToolTip(this.numericBoxes, "Anzahl der Kisten. Bei 0 wird das Gewicht als lose Ware berechnet.");
            this.numericBoxes.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericBoxes.Enter += new System.EventHandler(this.numericInput_Enter);
            this.numericBoxes.KeyDown += new System.Windows.Forms.KeyEventHandler(this.numericInput_KeyDown);
            //
            // labelWeight
            //
            this.labelWeight.AutoSize = true;
            this.labelWeight.Location = new System.Drawing.Point(214, 98);
            this.labelWeight.Name = "labelWeight";
            this.labelWeight.Size = new System.Drawing.Size(76, 19);
            this.labelWeight.TabIndex = 6;
            this.labelWeight.Text = "kg je Kiste";
            //
            // numericWeight
            //
            this.numericWeight.DecimalPlaces = 2;
            this.numericWeight.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.numericWeight.Location = new System.Drawing.Point(324, 95);
            this.numericWeight.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            0});
            this.numericWeight.Name = "numericWeight";
            this.numericWeight.Size = new System.Drawing.Size(120, 25);
            this.numericWeight.TabIndex = 7;
            this.numericWeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip.SetToolTip(this.numericWeight, "Gewicht einer Kiste in kg (bei 0 Kisten: Gesamtgewicht). Enter fügt die Position hinzu.");
            this.numericWeight.Enter += new System.EventHandler(this.numericInput_Enter);
            this.numericWeight.KeyDown += new System.Windows.Forms.KeyEventHandler(this.numericInput_KeyDown);
            //
            // buttonAddLine
            //
            this.buttonAddLine.Location = new System.Drawing.Point(110, 132);
            this.buttonAddLine.Name = "buttonAddLine";
            this.buttonAddLine.Size = new System.Drawing.Size(160, 34);
            this.buttonAddLine.TabIndex = 8;
            this.buttonAddLine.Text = "Hinzufügen";
            this.buttonAddLine.UseVisualStyleBackColor = true;
            this.buttonAddLine.Click += new System.EventHandler(this.buttonAddLine_Click);
            //
            // buttonRemoveLine
            //
            this.buttonRemoveLine.Location = new System.Drawing.Point(284, 132);
            this.buttonRemoveLine.Name = "buttonRemoveLine";
            this.buttonRemoveLine.Size = new System.Drawing.Size(160, 34);
            this.buttonRemoveLine.TabIndex = 9;
            this.buttonRemoveLine.Text = "Entfernen";
            this.toolTip.SetToolTip(this.buttonRemoveLine, "Markierte Position entfernen (oder Entf-Taste in der Tabelle)");
            this.buttonRemoveLine.UseVisualStyleBackColor = true;
            this.buttonRemoveLine.Click += new System.EventHandler(this.buttonRemoveLine_Click);
            //
            // labelInvoiceNumber
            //
            this.labelInvoiceNumber.AutoSize = true;
            this.labelInvoiceNumber.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.labelInvoiceNumber.Location = new System.Drawing.Point(10, 200);
            this.labelInvoiceNumber.Name = "labelInvoiceNumber";
            this.labelInvoiceNumber.Size = new System.Drawing.Size(170, 21);
            this.labelInvoiceNumber.TabIndex = 3;
            this.labelInvoiceNumber.Text = "Rechnung Nr. 00001";
            //
            // labelDate
            //
            this.labelDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelDate.Location = new System.Drawing.Point(788, 199);
            this.labelDate.Name = "labelDate";
            this.labelDate.Size = new System.Drawing.Size(300, 25);
            this.labelDate.TabIndex = 4;
            this.labelDate.Text = "Datum: 01.01.2026";
            this.labelDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // dataGridViewLines
            //
            this.dataGridViewLines.AllowUserToAddRows = false;
            this.dataGridViewLines.AllowUserToResizeRows = false;
            alternatingStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.dataGridViewLines.AlternatingRowsDefaultCellStyle = alternatingStyle;
            this.dataGridViewLines.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewLines.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewLines.BackgroundColor = System.Drawing.SystemColors.Window;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(245)))), ((int)(((byte)(233)))));
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.SystemColors.WindowText;
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(245)))), ((int)(((byte)(233)))));
            headerStyle.SelectionForeColor = System.Drawing.SystemColors.WindowText;
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewLines.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dataGridViewLines.ColumnHeadersHeight = 32;
            this.dataGridViewLines.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridViewLines.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.columnBoxes,
            this.columnWeight,
            this.columnProduct,
            this.columnPrice,
            this.columnTotal});
            this.dataGridViewLines.EnableHeadersVisualStyles = false;
            this.dataGridViewLines.Location = new System.Drawing.Point(12, 232);
            this.dataGridViewLines.MultiSelect = false;
            this.dataGridViewLines.Name = "dataGridViewLines";
            this.dataGridViewLines.ReadOnly = true;
            this.dataGridViewLines.RowHeadersVisible = false;
            this.dataGridViewLines.RowTemplate.Height = 28;
            this.dataGridViewLines.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewLines.Size = new System.Drawing.Size(1076, 262);
            this.dataGridViewLines.TabIndex = 5;
            this.dataGridViewLines.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridViewLines_CellFormatting);
            //
            // columnBoxes
            //
            this.columnBoxes.DataPropertyName = "Boxes";
            rightAlignedStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.columnBoxes.DefaultCellStyle = rightAlignedStyle;
            this.columnBoxes.FillWeight = 10F;
            this.columnBoxes.HeaderText = "Kisten";
            this.columnBoxes.Name = "columnBoxes";
            this.columnBoxes.ReadOnly = true;
            //
            // columnWeight
            //
            this.columnWeight.DataPropertyName = "TotalWeightKg";
            weightStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            weightStyle.Format = "N2";
            this.columnWeight.DefaultCellStyle = weightStyle;
            this.columnWeight.FillWeight = 16F;
            this.columnWeight.HeaderText = "Gewicht (kg)";
            this.columnWeight.Name = "columnWeight";
            this.columnWeight.ReadOnly = true;
            //
            // columnProduct
            //
            this.columnProduct.DataPropertyName = "ProductName";
            this.columnProduct.FillWeight = 42F;
            this.columnProduct.HeaderText = "Artikel";
            this.columnProduct.Name = "columnProduct";
            this.columnProduct.ReadOnly = true;
            //
            // columnPrice
            //
            this.columnPrice.DataPropertyName = "PricePerKg";
            priceStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            priceStyle.Format = "C2";
            this.columnPrice.DefaultCellStyle = priceStyle;
            this.columnPrice.FillWeight = 16F;
            this.columnPrice.HeaderText = "Preis/kg";
            this.columnPrice.Name = "columnPrice";
            this.columnPrice.ReadOnly = true;
            //
            // columnTotal
            //
            this.columnTotal.DataPropertyName = "Total";
            totalStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            totalStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            totalStyle.Format = "C2";
            this.columnTotal.DefaultCellStyle = totalStyle;
            this.columnTotal.FillWeight = 16F;
            this.columnTotal.HeaderText = "Gesamt";
            this.columnTotal.Name = "columnTotal";
            this.columnTotal.ReadOnly = true;
            //
            // labelNetTitle
            //
            this.labelNetTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.labelNetTitle.Location = new System.Drawing.Point(740, 506);
            this.labelNetTitle.Name = "labelNetTitle";
            this.labelNetTitle.Size = new System.Drawing.Size(200, 25);
            this.labelNetTitle.TabIndex = 6;
            this.labelNetTitle.Text = "Summe netto";
            this.labelNetTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // textBoxNet
            //
            this.textBoxNet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxNet.Location = new System.Drawing.Point(948, 506);
            this.textBoxNet.Name = "textBoxNet";
            this.textBoxNet.ReadOnly = true;
            this.textBoxNet.Size = new System.Drawing.Size(140, 25);
            this.textBoxNet.TabIndex = 7;
            this.textBoxNet.TabStop = false;
            this.textBoxNet.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // labelVatTitle
            //
            this.labelVatTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.labelVatTitle.Location = new System.Drawing.Point(740, 537);
            this.labelVatTitle.Name = "labelVatTitle";
            this.labelVatTitle.Size = new System.Drawing.Size(200, 25);
            this.labelVatTitle.TabIndex = 8;
            this.labelVatTitle.Text = "zzgl. 7 % MwSt.";
            this.labelVatTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // textBoxVat
            //
            this.textBoxVat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxVat.Location = new System.Drawing.Point(948, 537);
            this.textBoxVat.Name = "textBoxVat";
            this.textBoxVat.ReadOnly = true;
            this.textBoxVat.Size = new System.Drawing.Size(140, 25);
            this.textBoxVat.TabIndex = 9;
            this.textBoxVat.TabStop = false;
            this.textBoxVat.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // labelGrossTitle
            //
            this.labelGrossTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.labelGrossTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelGrossTitle.Location = new System.Drawing.Point(740, 568);
            this.labelGrossTitle.Name = "labelGrossTitle";
            this.labelGrossTitle.Size = new System.Drawing.Size(200, 25);
            this.labelGrossTitle.TabIndex = 10;
            this.labelGrossTitle.Text = "Rechnungsbetrag";
            this.labelGrossTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // textBoxGross
            //
            this.textBoxGross.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxGross.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.textBoxGross.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(94)))), ((int)(((byte)(32)))));
            this.textBoxGross.Location = new System.Drawing.Point(948, 568);
            this.textBoxGross.Name = "textBoxGross";
            this.textBoxGross.ReadOnly = true;
            this.textBoxGross.Size = new System.Drawing.Size(140, 25);
            this.textBoxGross.TabIndex = 11;
            this.textBoxGross.TabStop = false;
            this.textBoxGross.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // buttonProducts
            //
            this.buttonProducts.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonProducts.Location = new System.Drawing.Point(12, 612);
            this.buttonProducts.Name = "buttonProducts";
            this.buttonProducts.Size = new System.Drawing.Size(170, 36);
            this.buttonProducts.TabIndex = 12;
            this.buttonProducts.Text = "Artikel verwalten …";
            this.buttonProducts.UseVisualStyleBackColor = true;
            this.buttonProducts.Click += new System.EventHandler(this.buttonProducts_Click);
            //
            // buttonNewInvoice
            //
            this.buttonNewInvoice.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonNewInvoice.Location = new System.Drawing.Point(192, 612);
            this.buttonNewInvoice.Name = "buttonNewInvoice";
            this.buttonNewInvoice.Size = new System.Drawing.Size(150, 36);
            this.buttonNewInvoice.TabIndex = 13;
            this.buttonNewInvoice.Text = "Neue Rechnung";
            this.buttonNewInvoice.UseVisualStyleBackColor = true;
            this.buttonNewInvoice.Click += new System.EventHandler(this.buttonNewInvoice_Click);
            //
            // buttonPreview
            //
            this.buttonPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonPreview.Location = new System.Drawing.Point(788, 612);
            this.buttonPreview.Name = "buttonPreview";
            this.buttonPreview.Size = new System.Drawing.Size(145, 36);
            this.buttonPreview.TabIndex = 14;
            this.buttonPreview.Text = "Vorschau";
            this.buttonPreview.UseVisualStyleBackColor = true;
            this.buttonPreview.Click += new System.EventHandler(this.buttonPreview_Click);
            //
            // buttonPrint
            //
            this.buttonPrint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonPrint.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.buttonPrint.Location = new System.Drawing.Point(943, 612);
            this.buttonPrint.Name = "buttonPrint";
            this.buttonPrint.Size = new System.Drawing.Size(145, 36);
            this.buttonPrint.TabIndex = 15;
            this.buttonPrint.Text = "Drucken …";
            this.buttonPrint.UseVisualStyleBackColor = true;
            this.buttonPrint.Click += new System.EventHandler(this.buttonPrint_Click);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1100, 660);
            this.Controls.Add(this.pictureBoxLogo);
            this.Controls.Add(this.groupBoxCustomer);
            this.Controls.Add(this.groupBoxItem);
            this.Controls.Add(this.labelInvoiceNumber);
            this.Controls.Add(this.labelDate);
            this.Controls.Add(this.dataGridViewLines);
            this.Controls.Add(this.labelNetTitle);
            this.Controls.Add(this.textBoxNet);
            this.Controls.Add(this.labelVatTitle);
            this.Controls.Add(this.textBoxVat);
            this.Controls.Add(this.labelGrossTitle);
            this.Controls.Add(this.textBoxGross);
            this.Controls.Add(this.buttonProducts);
            this.Controls.Add(this.buttonNewInvoice);
            this.Controls.Add(this.buttonPreview);
            this.Controls.Add(this.buttonPrint);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Frucht-Oase – Rechnungen";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).EndInit();
            this.groupBoxCustomer.ResumeLayout(false);
            this.groupBoxCustomer.PerformLayout();
            this.groupBoxItem.ResumeLayout(false);
            this.groupBoxItem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericWeight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericBoxes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewLines)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBoxLogo;
        private System.Windows.Forms.GroupBox groupBoxCustomer;
        private System.Windows.Forms.Label labelCustomerName;
        private System.Windows.Forms.TextBox textBoxCustomerName;
        private System.Windows.Forms.Label labelCustomerAddress;
        private System.Windows.Forms.TextBox textBoxCustomerAddress;
        private System.Windows.Forms.GroupBox groupBoxItem;
        private System.Windows.Forms.Label labelProduct;
        private System.Windows.Forms.ComboBox comboBoxProduct;
        private System.Windows.Forms.Label labelPrice;
        private System.Windows.Forms.TextBox textBoxPrice;
        private System.Windows.Forms.Label labelBoxes;
        private System.Windows.Forms.NumericUpDown numericBoxes;
        private System.Windows.Forms.Label labelWeight;
        private System.Windows.Forms.NumericUpDown numericWeight;
        private System.Windows.Forms.Button buttonAddLine;
        private System.Windows.Forms.Button buttonRemoveLine;
        private System.Windows.Forms.Label labelInvoiceNumber;
        private System.Windows.Forms.Label labelDate;
        private System.Windows.Forms.DataGridView dataGridViewLines;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnBoxes;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnWeight;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnTotal;
        private System.Windows.Forms.Label labelNetTitle;
        private System.Windows.Forms.TextBox textBoxNet;
        private System.Windows.Forms.Label labelVatTitle;
        private System.Windows.Forms.TextBox textBoxVat;
        private System.Windows.Forms.Label labelGrossTitle;
        private System.Windows.Forms.TextBox textBoxGross;
        private System.Windows.Forms.Button buttonProducts;
        private System.Windows.Forms.Button buttonNewInvoice;
        private System.Windows.Forms.Button buttonPreview;
        private System.Windows.Forms.Button buttonPrint;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
