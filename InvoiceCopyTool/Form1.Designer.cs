namespace InvoiceDuplicate
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.buttonClose = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.buttonHelp = new System.Windows.Forms.Button();
            this.buttonSearch = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.label5 = new System.Windows.Forms.Label();
            this.textBoxInvoiceToBeDuplicatedNumber = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxDescription = new System.Windows.Forms.TextBox();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.buttonDuplicate = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.checkBoxConvertVoucherCurrencyOnBillback = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.comboBoxDestination = new System.Windows.Forms.ComboBox();
            this.checkBoxKeepVoucher = new System.Windows.Forms.CheckBox();
            this.checkBoxPerformBillback = new System.Windows.Forms.CheckBox();
            this.checkBoxAddAllLines = new System.Windows.Forms.CheckBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.groupBoxSaleVendorModification = new System.Windows.Forms.GroupBox();
            this.comboBoxNewVendor1 = new System.Windows.Forms.ComboBox();
            this.labelNewVendor3 = new System.Windows.Forms.Label();
            this.labelNewVendor2 = new System.Windows.Forms.Label();
            this.textBoxCurrentVendor3 = new System.Windows.Forms.TextBox();
            this.textBoxCurrentVendor2 = new System.Windows.Forms.TextBox();
            this.labelCurrentVendor3 = new System.Windows.Forms.Label();
            this.labelCurrentVendor2 = new System.Windows.Forms.Label();
            this.textBoxCurrentVendor1 = new System.Windows.Forms.TextBox();
            this.labelNewVendor1 = new System.Windows.Forms.Label();
            this.labelCurrentVendor1 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.comboBoxNewVendor2 = new System.Windows.Forms.ComboBox();
            this.comboBoxNewVendor3 = new System.Windows.Forms.ComboBox();
            this.statusStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBoxSaleVendorModification.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonClose
            // 
            this.buttonClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonClose.Location = new System.Drawing.Point(503, 514);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(75, 23);
            this.buttonClose.TabIndex = 3;
            this.buttonClose.Text = "Close";
            this.buttonClose.UseVisualStyleBackColor = true;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1});
            this.statusStrip1.Location = new System.Drawing.Point(0, 546);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(596, 22);
            this.statusStrip1.TabIndex = 27;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(118, 17);
            this.toolStripStatusLabel1.Text = "toolStripStatusLabel1";
            // 
            // buttonHelp
            // 
            this.buttonHelp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonHelp.Location = new System.Drawing.Point(488, 269);
            this.buttonHelp.Name = "buttonHelp";
            this.buttonHelp.Size = new System.Drawing.Size(75, 23);
            this.buttonHelp.TabIndex = 4;
            this.buttonHelp.Text = "Help";
            this.buttonHelp.UseVisualStyleBackColor = true;
            this.buttonHelp.Click += new System.EventHandler(this.buttonHelp_Click);
            // 
            // buttonSearch
            // 
            this.buttonSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonSearch.Location = new System.Drawing.Point(488, 30);
            this.buttonSearch.Name = "buttonSearch";
            this.buttonSearch.Size = new System.Drawing.Size(75, 23);
            this.buttonSearch.TabIndex = 2;
            this.buttonSearch.Text = "Search";
            this.buttonSearch.UseVisualStyleBackColor = true;
            this.buttonSearch.Click += new System.EventHandler(this.buttonSearch_Click);
            // 
            // textBox1
            // 
            this.textBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox1.Location = new System.Drawing.Point(12, 470);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox1.Size = new System.Drawing.Size(485, 67);
            this.textBox1.TabIndex = 6;
            this.textBox1.TabStop = false;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 16);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(82, 13);
            this.label5.TabIndex = 17;
            this.label5.Text = "Invoice Number";
            // 
            // textBoxInvoiceToBeDuplicatedNumber
            // 
            this.textBoxInvoiceToBeDuplicatedNumber.Location = new System.Drawing.Point(9, 32);
            this.textBoxInvoiceToBeDuplicatedNumber.MaxLength = 8;
            this.textBoxInvoiceToBeDuplicatedNumber.Name = "textBoxInvoiceToBeDuplicatedNumber";
            this.textBoxInvoiceToBeDuplicatedNumber.Size = new System.Drawing.Size(100, 20);
            this.textBoxInvoiceToBeDuplicatedNumber.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.BackColor = System.Drawing.Color.LightSkyBlue;
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.textBoxDescription);
            this.groupBox1.Controls.Add(this.textBoxInvoiceToBeDuplicatedNumber);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.buttonSearch);
            this.groupBox1.Location = new System.Drawing.Point(15, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(569, 61);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Search for Existing Invoice by Invoice Number or Description";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(190, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 13);
            this.label1.TabIndex = 20;
            this.label1.Text = "Description";
            // 
            // textBoxDescription
            // 
            this.textBoxDescription.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxDescription.Location = new System.Drawing.Point(186, 32);
            this.textBoxDescription.Name = "textBoxDescription";
            this.textBoxDescription.Size = new System.Drawing.Size(279, 20);
            this.textBoxDescription.TabIndex = 1;
            // 
            // listBox1
            // 
            this.listBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new System.Drawing.Point(6, 19);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(557, 199);
            this.listBox1.TabIndex = 0;
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // buttonDuplicate
            // 
            this.buttonDuplicate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonDuplicate.Location = new System.Drawing.Point(503, 470);
            this.buttonDuplicate.Name = "buttonDuplicate";
            this.buttonDuplicate.Size = new System.Drawing.Size(75, 23);
            this.buttonDuplicate.TabIndex = 1;
            this.buttonDuplicate.Text = "Duplicate";
            this.buttonDuplicate.UseVisualStyleBackColor = true;
            this.buttonDuplicate.Click += new System.EventHandler(this.buttonDuplicate_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.BackColor = System.Drawing.Color.LightSkyBlue;
            this.groupBox2.Controls.Add(this.checkBoxConvertVoucherCurrencyOnBillback);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.comboBoxDestination);
            this.groupBox2.Controls.Add(this.checkBoxKeepVoucher);
            this.groupBox2.Controls.Add(this.checkBoxPerformBillback);
            this.groupBox2.Controls.Add(this.buttonHelp);
            this.groupBox2.Controls.Add(this.checkBoxAddAllLines);
            this.groupBox2.Controls.Add(this.listBox1);
            this.groupBox2.Location = new System.Drawing.Point(15, 79);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(571, 298);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Highlight the invoice to be duplicated and press the Duplicate button";
            // 
            // checkBoxConvertVoucherCurrencyOnBillback
            // 
            this.checkBoxConvertVoucherCurrencyOnBillback.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.checkBoxConvertVoucherCurrencyOnBillback.AutoSize = true;
            this.checkBoxConvertVoucherCurrencyOnBillback.Location = new System.Drawing.Point(6, 241);
            this.checkBoxConvertVoucherCurrencyOnBillback.Name = "checkBoxConvertVoucherCurrencyOnBillback";
            this.checkBoxConvertVoucherCurrencyOnBillback.Size = new System.Drawing.Size(290, 17);
            this.checkBoxConvertVoucherCurrencyOnBillback.TabIndex = 3;
            this.checkBoxConvertVoucherCurrencyOnBillback.Text = "Upon billback, convert non-GBP vouchers to GBP sales";
            this.checkBoxConvertVoucherCurrencyOnBillback.UseVisualStyleBackColor = true;
            this.checkBoxConvertVoucherCurrencyOnBillback.CheckStateChanged += new System.EventHandler(this.checkBoxConvertVoucherCurrencyOnBillback_CheckStateChanged);
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Cursor = System.Windows.Forms.Cursors.Default;
            this.label2.Location = new System.Drawing.Point(313, 228);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(105, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Destination Interface";
            // 
            // comboBoxDestination
            // 
            this.comboBoxDestination.AllowDrop = true;
            this.comboBoxDestination.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.comboBoxDestination.FormattingEnabled = true;
            this.comboBoxDestination.Items.AddRange(new object[] {
            "A",
            "B",
            "C",
            "D",
            "E",
            "F",
            "G",
            "H",
            "I",
            "J",
            "K",
            "L",
            "M",
            "N",
            "O",
            "P"});
            this.comboBoxDestination.Location = new System.Drawing.Point(424, 225);
            this.comboBoxDestination.Name = "comboBoxDestination";
            this.comboBoxDestination.Size = new System.Drawing.Size(41, 21);
            this.comboBoxDestination.TabIndex = 6;
            this.comboBoxDestination.SelectedIndexChanged += new System.EventHandler(this.comboBoxDestination_SelectedIndexChanged);
            // 
            // checkBoxKeepVoucher
            // 
            this.checkBoxKeepVoucher.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.checkBoxKeepVoucher.AutoSize = true;
            this.checkBoxKeepVoucher.Location = new System.Drawing.Point(6, 258);
            this.checkBoxKeepVoucher.Name = "checkBoxKeepVoucher";
            this.checkBoxKeepVoucher.Size = new System.Drawing.Size(209, 17);
            this.checkBoxKeepVoucher.TabIndex = 4;
            this.checkBoxKeepVoucher.Text = "Keep Voucher In New Billback Invoice";
            this.checkBoxKeepVoucher.UseVisualStyleBackColor = true;
            this.checkBoxKeepVoucher.CheckStateChanged += new System.EventHandler(this.checkBoxKeepVoucher_CheckStateChanged);
            // 
            // checkBoxPerformBillback
            // 
            this.checkBoxPerformBillback.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.checkBoxPerformBillback.AutoSize = true;
            this.checkBoxPerformBillback.Location = new System.Drawing.Point(6, 224);
            this.checkBoxPerformBillback.Name = "checkBoxPerformBillback";
            this.checkBoxPerformBillback.Size = new System.Drawing.Size(237, 17);
            this.checkBoxPerformBillback.TabIndex = 2;
            this.checkBoxPerformBillback.Text = "Perform Billback (Convert Vouchers to Sales)";
            this.checkBoxPerformBillback.UseVisualStyleBackColor = true;
            this.checkBoxPerformBillback.CheckStateChanged += new System.EventHandler(this.checkBoxPerformBillback_CheckStateChanged);
            // 
            // checkBoxAddAllLines
            // 
            this.checkBoxAddAllLines.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.checkBoxAddAllLines.AutoSize = true;
            this.checkBoxAddAllLines.Location = new System.Drawing.Point(6, 275);
            this.checkBoxAddAllLines.Name = "checkBoxAddAllLines";
            this.checkBoxAddAllLines.Size = new System.Drawing.Size(252, 17);
            this.checkBoxAddAllLines.TabIndex = 5;
            this.checkBoxAddAllLines.Text = "Add all Lines to New Invoice (not just Vouchers)";
            this.checkBoxAddAllLines.UseVisualStyleBackColor = true;
            this.checkBoxAddAllLines.CheckStateChanged += new System.EventHandler(this.checkBoxAddAllLines_CheckStateChanged);
            // 
            // groupBoxSaleVendorModification
            // 
            this.groupBoxSaleVendorModification.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxSaleVendorModification.BackColor = System.Drawing.Color.SkyBlue;
            this.groupBoxSaleVendorModification.Controls.Add(this.comboBoxNewVendor3);
            this.groupBoxSaleVendorModification.Controls.Add(this.comboBoxNewVendor2);
            this.groupBoxSaleVendorModification.Controls.Add(this.comboBoxNewVendor1);
            this.groupBoxSaleVendorModification.Controls.Add(this.labelNewVendor3);
            this.groupBoxSaleVendorModification.Controls.Add(this.labelNewVendor2);
            this.groupBoxSaleVendorModification.Controls.Add(this.textBoxCurrentVendor3);
            this.groupBoxSaleVendorModification.Controls.Add(this.textBoxCurrentVendor2);
            this.groupBoxSaleVendorModification.Controls.Add(this.labelCurrentVendor3);
            this.groupBoxSaleVendorModification.Controls.Add(this.labelCurrentVendor2);
            this.groupBoxSaleVendorModification.Controls.Add(this.textBoxCurrentVendor1);
            this.groupBoxSaleVendorModification.Controls.Add(this.labelNewVendor1);
            this.groupBoxSaleVendorModification.Controls.Add(this.labelCurrentVendor1);
            this.groupBoxSaleVendorModification.Location = new System.Drawing.Point(13, 383);
            this.groupBoxSaleVendorModification.Name = "groupBoxSaleVendorModification";
            this.groupBoxSaleVendorModification.Size = new System.Drawing.Size(571, 81);
            this.groupBoxSaleVendorModification.TabIndex = 28;
            this.groupBoxSaleVendorModification.TabStop = false;
            this.groupBoxSaleVendorModification.Text = "Optional Sale Vendor Modification";
            // 
            // comboBoxNewVendor1
            // 
            this.comboBoxNewVendor1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.comboBoxNewVendor1.FormattingEnabled = true;
            this.comboBoxNewVendor1.Location = new System.Drawing.Point(459, 15);
            this.comboBoxNewVendor1.MaxLength = 10;
            this.comboBoxNewVendor1.Name = "comboBoxNewVendor1";
            this.comboBoxNewVendor1.Size = new System.Drawing.Size(87, 21);
            this.comboBoxNewVendor1.TabIndex = 12;
            this.comboBoxNewVendor1.Visible = false;
            this.comboBoxNewVendor1.Validating += new System.ComponentModel.CancelEventHandler(this.comboBoxNewVendor1_Validating);
            this.comboBoxNewVendor1.Validated += new System.EventHandler(this.comboBoxNewVendor1_Validated);
            // 
            // labelNewVendor3
            // 
            this.labelNewVendor3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelNewVendor3.Location = new System.Drawing.Point(321, 60);
            this.labelNewVendor3.Name = "labelNewVendor3";
            this.labelNewVendor3.Size = new System.Drawing.Size(132, 13);
            this.labelNewVendor3.TabIndex = 11;
            this.labelNewVendor3.Text = "Change Vendor to";
            this.labelNewVendor3.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.labelNewVendor3.Visible = false;
            // 
            // labelNewVendor2
            // 
            this.labelNewVendor2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelNewVendor2.Location = new System.Drawing.Point(318, 40);
            this.labelNewVendor2.Name = "labelNewVendor2";
            this.labelNewVendor2.Size = new System.Drawing.Size(135, 13);
            this.labelNewVendor2.TabIndex = 10;
            this.labelNewVendor2.Text = "Change Vendor to";
            this.labelNewVendor2.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.labelNewVendor2.Visible = false;
            // 
            // textBoxCurrentVendor3
            // 
            this.textBoxCurrentVendor3.Location = new System.Drawing.Point(141, 57);
            this.textBoxCurrentVendor3.Name = "textBoxCurrentVendor3";
            this.textBoxCurrentVendor3.Size = new System.Drawing.Size(100, 20);
            this.textBoxCurrentVendor3.TabIndex = 7;
            this.textBoxCurrentVendor3.Visible = false;
            // 
            // textBoxCurrentVendor2
            // 
            this.textBoxCurrentVendor2.Location = new System.Drawing.Point(141, 37);
            this.textBoxCurrentVendor2.Name = "textBoxCurrentVendor2";
            this.textBoxCurrentVendor2.Size = new System.Drawing.Size(100, 20);
            this.textBoxCurrentVendor2.TabIndex = 6;
            this.textBoxCurrentVendor2.Visible = false;
            // 
            // labelCurrentVendor3
            // 
            this.labelCurrentVendor3.AutoSize = true;
            this.labelCurrentVendor3.Location = new System.Drawing.Point(3, 57);
            this.labelCurrentVendor3.Name = "labelCurrentVendor3";
            this.labelCurrentVendor3.Size = new System.Drawing.Size(202, 13);
            this.labelCurrentVendor3.TabIndex = 5;
            this.labelCurrentVendor3.Text = "The Vendor Name will remain unchanged";
            // 
            // labelCurrentVendor2
            // 
            this.labelCurrentVendor2.AutoSize = true;
            this.labelCurrentVendor2.Location = new System.Drawing.Point(3, 37);
            this.labelCurrentVendor2.Name = "labelCurrentVendor2";
            this.labelCurrentVendor2.Size = new System.Drawing.Size(179, 13);
            this.labelCurrentVendor2.TabIndex = 4;
            this.labelCurrentVendor2.Text = "Leave blank if no change is required";
            // 
            // textBoxCurrentVendor1
            // 
            this.textBoxCurrentVendor1.Location = new System.Drawing.Point(141, 16);
            this.textBoxCurrentVendor1.Name = "textBoxCurrentVendor1";
            this.textBoxCurrentVendor1.Size = new System.Drawing.Size(100, 20);
            this.textBoxCurrentVendor1.TabIndex = 3;
            this.textBoxCurrentVendor1.Visible = false;
            // 
            // labelNewVendor1
            // 
            this.labelNewVendor1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelNewVendor1.Location = new System.Drawing.Point(311, 19);
            this.labelNewVendor1.Name = "labelNewVendor1";
            this.labelNewVendor1.Size = new System.Drawing.Size(142, 13);
            this.labelNewVendor1.TabIndex = 2;
            this.labelNewVendor1.Text = "Change Vendor to";
            this.labelNewVendor1.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.labelNewVendor1.Visible = false;
            // 
            // labelCurrentVendor1
            // 
            this.labelCurrentVendor1.AutoSize = true;
            this.labelCurrentVendor1.Location = new System.Drawing.Point(3, 19);
            this.labelCurrentVendor1.Name = "labelCurrentVendor1";
            this.labelCurrentVendor1.Size = new System.Drawing.Size(309, 13);
            this.labelCurrentVendor1.TabIndex = 0;
            this.labelCurrentVendor1.Text = "Use this area to change the vendor number on the new sale line";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // comboBoxNewVendor2
            // 
            this.comboBoxNewVendor2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.comboBoxNewVendor2.FormattingEnabled = true;
            this.comboBoxNewVendor2.Location = new System.Drawing.Point(459, 36);
            this.comboBoxNewVendor2.MaxLength = 10;
            this.comboBoxNewVendor2.Name = "comboBoxNewVendor2";
            this.comboBoxNewVendor2.Size = new System.Drawing.Size(87, 21);
            this.comboBoxNewVendor2.TabIndex = 8;
            this.comboBoxNewVendor2.Visible = false;
            this.comboBoxNewVendor2.Validating += new System.ComponentModel.CancelEventHandler(this.comboBoxNewVendor2_Validating);
            this.comboBoxNewVendor2.Validated += new System.EventHandler(this.comboBoxNewVendor2_Validated);
            // 
            // comboBoxNewVendor3
            // 
            this.comboBoxNewVendor3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.comboBoxNewVendor3.FormattingEnabled = true;
            this.comboBoxNewVendor3.Location = new System.Drawing.Point(459, 57);
            this.comboBoxNewVendor3.MaxLength = 10;
            this.comboBoxNewVendor3.Name = "comboBoxNewVendor3";
            this.comboBoxNewVendor3.Size = new System.Drawing.Size(87, 21);
            this.comboBoxNewVendor3.TabIndex = 8;
            this.comboBoxNewVendor3.Visible = false;
            this.comboBoxNewVendor3.Validating += new System.ComponentModel.CancelEventHandler(this.comboBoxNewVendor3_Validating);
            this.comboBoxNewVendor3.Validated += new System.EventHandler(this.comboBoxNewVendor3_Validated);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SkyBlue;
            this.ClientSize = new System.Drawing.Size(596, 568);
            this.Controls.Add(this.groupBoxSaleVendorModification);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.buttonDuplicate);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "TravCom Billback/Copy Invoice Duplicator";
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBoxSaleVendorModification.ResumeLayout(false);
            this.groupBoxSaleVendorModification.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonClose;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.Button buttonHelp;
        private System.Windows.Forms.Button buttonSearch;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBoxInvoiceToBeDuplicatedNumber;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button buttonDuplicate;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxDescription;
        private System.Windows.Forms.CheckBox checkBoxAddAllLines;
        private System.Windows.Forms.CheckBox checkBoxKeepVoucher;
        private System.Windows.Forms.CheckBox checkBoxPerformBillback;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboBoxDestination;
        private System.Windows.Forms.GroupBox groupBoxSaleVendorModification;
        private System.Windows.Forms.Label labelCurrentVendor1;
        private System.Windows.Forms.Label labelNewVendor1;
        private System.Windows.Forms.TextBox textBoxCurrentVendor1;
        private System.Windows.Forms.Label labelCurrentVendor3;
        private System.Windows.Forms.Label labelCurrentVendor2;
        private System.Windows.Forms.Label labelNewVendor3;
        private System.Windows.Forms.Label labelNewVendor2;
        private System.Windows.Forms.TextBox textBoxCurrentVendor3;
        private System.Windows.Forms.TextBox textBoxCurrentVendor2;
        private System.Windows.Forms.CheckBox checkBoxConvertVoucherCurrencyOnBillback;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.ComboBox comboBoxNewVendor1;
        private System.Windows.Forms.ComboBox comboBoxNewVendor2;
        private System.Windows.Forms.ComboBox comboBoxNewVendor3;
    }
}

