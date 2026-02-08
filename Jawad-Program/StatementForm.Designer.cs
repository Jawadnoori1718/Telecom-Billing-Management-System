using System.ComponentModel;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    partial class StatementForm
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








        private void numMinutes_Validating(object sender, CancelEventArgs e)
        {
            if (numMinutes.Value < 0)
            {
                e.Cancel = true;
                MessageBox.Show("Minutes used cannot be negative.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void numText_Validating(object sender, CancelEventArgs e)
        {
            if (numText.Value < 0)
            {
                e.Cancel = true;
                MessageBox.Show("Texts used cannot be negative.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void numData_Validating(object sender, CancelEventArgs e)
        {
            if (numData.Value < 0)
            {
                e.Cancel = true;
                MessageBox.Show("Data used cannot be negative.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }







        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StatementForm));
            this.Label11 = new System.Windows.Forms.Label();
            this.cmbSelectCustomer = new System.Windows.Forms.ComboBox();
            this.LblStatement = new System.Windows.Forms.Label();
            this.grpBill = new System.Windows.Forms.GroupBox();
            this.lblTotalExVAT = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lblTotalIncVAT = new System.Windows.Forms.Label();
            this.btnCalculateBill = new System.Windows.Forms.Button();
            this.txtTariffCost = new System.Windows.Forms.Label();
            this.lblVAT = new System.Windows.Forms.Label();
            this.txtDataCost = new System.Windows.Forms.Label();
            this.txtTextsCost = new System.Windows.Forms.Label();
            this.txtMinutesCost = new System.Windows.Forms.Label();
            this.lblGrandTotal = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblTariff = new System.Windows.Forms.Label();
            this.lblData = new System.Windows.Forms.Label();
            this.lblTexts = new System.Windows.Forms.Label();
            this.lblMinutes = new System.Windows.Forms.Label();
            this.lblBill = new System.Windows.Forms.Label();
            this.cmbBill = new System.Windows.Forms.ComboBox();
            this.lblTax = new System.Windows.Forms.Label();
            this.lblCustomerAddress = new System.Windows.Forms.Label();
            this.cmbMonth = new System.Windows.Forms.ComboBox();
            this.Label15 = new System.Windows.Forms.Label();
            this.numMinutes = new System.Windows.Forms.NumericUpDown();
            this.lblCustomerPlan = new System.Windows.Forms.Label();
            this.Label13 = new System.Windows.Forms.Label();
            this.lblCustomerPhone = new System.Windows.Forms.Label();
            this.btmAddBill = new System.Windows.Forms.Button();
            this.Label10 = new System.Windows.Forms.Label();
            this.numData = new System.Windows.Forms.NumericUpDown();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.Label6 = new System.Windows.Forms.Label();
            this.Label8 = new System.Windows.Forms.Label();
            this.Label5 = new System.Windows.Forms.Label();
            this.numText = new System.Windows.Forms.NumericUpDown();
            this.Label4 = new System.Windows.Forms.Label();
            this.Label2 = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.btnExit = new System.Windows.Forms.Button();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.printDocument2 = new System.Drawing.Printing.PrintDocument();
            this.btnPrint = new System.Windows.Forms.Button();
            this.grpBill.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMinutes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numText)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // Label11
            // 
            this.Label11.AutoSize = true;
            this.Label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label11.ForeColor = System.Drawing.Color.Black;
            this.Label11.Location = new System.Drawing.Point(677, 44);
            this.Label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label11.Name = "Label11";
            this.Label11.Size = new System.Drawing.Size(190, 25);
            this.Label11.TabIndex = 26;
            this.Label11.Text = "Select a Customer";
            this.Label11.Click += new System.EventHandler(this.Label11_Click);
            // 
            // cmbSelectCustomer
            // 
            this.cmbSelectCustomer.BackColor = System.Drawing.Color.White;
            this.cmbSelectCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbSelectCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSelectCustomer.ForeColor = System.Drawing.Color.Black;
            this.cmbSelectCustomer.FormattingEnabled = true;
            this.cmbSelectCustomer.Location = new System.Drawing.Point(679, 80);
            this.cmbSelectCustomer.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmbSelectCustomer.Name = "cmbSelectCustomer";
            this.cmbSelectCustomer.Size = new System.Drawing.Size(234, 28);
            this.cmbSelectCustomer.TabIndex = 25;
            this.cmbSelectCustomer.SelectedIndexChanged += new System.EventHandler(this.cmbSelectCustomer_SelectedIndexChanged);
            // 
            // LblStatement
            // 
            this.LblStatement.AutoSize = true;
            this.LblStatement.Font = new System.Drawing.Font("Times New Roman", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblStatement.ForeColor = System.Drawing.Color.Transparent;
            this.LblStatement.Location = new System.Drawing.Point(375, 57);
            this.LblStatement.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LblStatement.Name = "LblStatement";
            this.LblStatement.Size = new System.Drawing.Size(381, 60);
            this.LblStatement.TabIndex = 24;
            this.LblStatement.Text = "Statement Form";
            this.LblStatement.Click += new System.EventHandler(this.Label1_Click);
            // 
            // grpBill
            // 
            this.grpBill.Controls.Add(this.btnPrint);
            this.grpBill.Controls.Add(this.lblTotalExVAT);
            this.grpBill.Controls.Add(this.label7);
            this.grpBill.Controls.Add(this.Label11);
            this.grpBill.Controls.Add(this.lblTotalIncVAT);
            this.grpBill.Controls.Add(this.cmbSelectCustomer);
            this.grpBill.Controls.Add(this.btnCalculateBill);
            this.grpBill.Controls.Add(this.txtTariffCost);
            this.grpBill.Controls.Add(this.lblVAT);
            this.grpBill.Controls.Add(this.txtDataCost);
            this.grpBill.Controls.Add(this.txtTextsCost);
            this.grpBill.Controls.Add(this.txtMinutesCost);
            this.grpBill.Controls.Add(this.lblGrandTotal);
            this.grpBill.Controls.Add(this.btnClear);
            this.grpBill.Controls.Add(this.lblTariff);
            this.grpBill.Controls.Add(this.lblData);
            this.grpBill.Controls.Add(this.lblTexts);
            this.grpBill.Controls.Add(this.lblMinutes);
            this.grpBill.Controls.Add(this.lblBill);
            this.grpBill.Controls.Add(this.cmbBill);
            this.grpBill.Controls.Add(this.lblTax);
            this.grpBill.Controls.Add(this.lblCustomerAddress);
            this.grpBill.Controls.Add(this.cmbMonth);
            this.grpBill.Controls.Add(this.Label15);
            this.grpBill.Controls.Add(this.numMinutes);
            this.grpBill.Controls.Add(this.lblCustomerPlan);
            this.grpBill.Controls.Add(this.Label13);
            this.grpBill.Controls.Add(this.lblCustomerPhone);
            this.grpBill.Controls.Add(this.btmAddBill);
            this.grpBill.Controls.Add(this.Label10);
            this.grpBill.Controls.Add(this.numData);
            this.grpBill.Controls.Add(this.lblCustomer);
            this.grpBill.Controls.Add(this.Label6);
            this.grpBill.Controls.Add(this.Label8);
            this.grpBill.Controls.Add(this.Label5);
            this.grpBill.Controls.Add(this.numText);
            this.grpBill.Controls.Add(this.Label4);
            this.grpBill.Controls.Add(this.Label2);
            this.grpBill.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpBill.ForeColor = System.Drawing.Color.White;
            this.grpBill.Location = new System.Drawing.Point(58, 194);
            this.grpBill.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpBill.Name = "grpBill";
            this.grpBill.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpBill.Size = new System.Drawing.Size(966, 640);
            this.grpBill.TabIndex = 23;
            this.grpBill.TabStop = false;
            this.grpBill.Text = "Bill Details";
            this.grpBill.Enter += new System.EventHandler(this.grpBill_Enter);
            // 
            // lblTotalExVAT
            // 
            this.lblTotalExVAT.AutoSize = true;
            this.lblTotalExVAT.BackColor = System.Drawing.SystemColors.Control;
            this.lblTotalExVAT.ForeColor = System.Drawing.Color.Black;
            this.lblTotalExVAT.Location = new System.Drawing.Point(866, 450);
            this.lblTotalExVAT.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalExVAT.Name = "lblTotalExVAT";
            this.lblTotalExVAT.Size = new System.Drawing.Size(47, 25);
            this.lblTotalExVAT.TabIndex = 50;
            this.lblTotalExVAT.Text = "-----";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(675, 455);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(113, 20);
            this.label7.TabIndex = 49;
            this.label7.Text = "Total Ex VAT";
            // 
            // lblTotalIncVAT
            // 
            this.lblTotalIncVAT.AutoSize = true;
            this.lblTotalIncVAT.BackColor = System.Drawing.SystemColors.Control;
            this.lblTotalIncVAT.ForeColor = System.Drawing.Color.Black;
            this.lblTotalIncVAT.Location = new System.Drawing.Point(866, 489);
            this.lblTotalIncVAT.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalIncVAT.Name = "lblTotalIncVAT";
            this.lblTotalIncVAT.Size = new System.Drawing.Size(47, 25);
            this.lblTotalIncVAT.TabIndex = 46;
            this.lblTotalIncVAT.Text = "-----";
            // 
            // btnCalculateBill
            // 
            this.btnCalculateBill.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(42)))), ((int)(((byte)(84)))));
            this.btnCalculateBill.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalculateBill.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCalculateBill.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalculateBill.Location = new System.Drawing.Point(701, 574);
            this.btnCalculateBill.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnCalculateBill.Name = "btnCalculateBill";
            this.btnCalculateBill.Size = new System.Drawing.Size(157, 35);
            this.btnCalculateBill.TabIndex = 45;
            this.btnCalculateBill.Text = "Calculate";
            this.btnCalculateBill.UseVisualStyleBackColor = false;
            this.btnCalculateBill.Click += new System.EventHandler(this.btnCalculateBill_Click);
            // 
            // txtTariffCost
            // 
            this.txtTariffCost.AutoSize = true;
            this.txtTariffCost.ForeColor = System.Drawing.Color.Black;
            this.txtTariffCost.Location = new System.Drawing.Point(866, 152);
            this.txtTariffCost.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.txtTariffCost.Name = "txtTariffCost";
            this.txtTariffCost.Size = new System.Drawing.Size(47, 25);
            this.txtTariffCost.TabIndex = 44;
            this.txtTariffCost.Text = "-----";
            this.txtTariffCost.Click += new System.EventHandler(this.txtTariffCost_Click);
            // 
            // lblVAT
            // 
            this.lblVAT.AutoSize = true;
            this.lblVAT.ForeColor = System.Drawing.Color.Black;
            this.lblVAT.Location = new System.Drawing.Point(866, 381);
            this.lblVAT.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblVAT.Name = "lblVAT";
            this.lblVAT.Size = new System.Drawing.Size(47, 25);
            this.lblVAT.TabIndex = 43;
            this.lblVAT.Text = "-----";
            // 
            // txtDataCost
            // 
            this.txtDataCost.AutoSize = true;
            this.txtDataCost.ForeColor = System.Drawing.Color.Black;
            this.txtDataCost.Location = new System.Drawing.Point(866, 306);
            this.txtDataCost.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.txtDataCost.Name = "txtDataCost";
            this.txtDataCost.Size = new System.Drawing.Size(47, 25);
            this.txtDataCost.TabIndex = 42;
            this.txtDataCost.Text = "-----";
            // 
            // txtTextsCost
            // 
            this.txtTextsCost.AutoSize = true;
            this.txtTextsCost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(206)))), ((int)(((byte)(246)))));
            this.txtTextsCost.ForeColor = System.Drawing.Color.Black;
            this.txtTextsCost.Location = new System.Drawing.Point(866, 273);
            this.txtTextsCost.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.txtTextsCost.Name = "txtTextsCost";
            this.txtTextsCost.Size = new System.Drawing.Size(47, 25);
            this.txtTextsCost.TabIndex = 41;
            this.txtTextsCost.Text = "-----";
            // 
            // txtMinutesCost
            // 
            this.txtMinutesCost.AutoSize = true;
            this.txtMinutesCost.ForeColor = System.Drawing.Color.Black;
            this.txtMinutesCost.Location = new System.Drawing.Point(866, 234);
            this.txtMinutesCost.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.txtMinutesCost.Name = "txtMinutesCost";
            this.txtMinutesCost.Size = new System.Drawing.Size(47, 25);
            this.txtMinutesCost.TabIndex = 40;
            this.txtMinutesCost.Text = "-----";
            // 
            // lblGrandTotal
            // 
            this.lblGrandTotal.AutoSize = true;
            this.lblGrandTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGrandTotal.ForeColor = System.Drawing.Color.Black;
            this.lblGrandTotal.Location = new System.Drawing.Point(675, 489);
            this.lblGrandTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGrandTotal.Name = "lblGrandTotal";
            this.lblGrandTotal.Size = new System.Drawing.Size(118, 20);
            this.lblGrandTotal.TabIndex = 37;
            this.lblGrandTotal.Text = "Total Inc VAT";
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(42)))), ((int)(((byte)(84)))));
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClear.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(245, 575);
            this.btnClear.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(157, 35);
            this.btnClear.TabIndex = 36;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // lblTariff
            // 
            this.lblTariff.AutoSize = true;
            this.lblTariff.ForeColor = System.Drawing.Color.Black;
            this.lblTariff.Location = new System.Drawing.Point(674, 152);
            this.lblTariff.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTariff.Name = "lblTariff";
            this.lblTariff.Size = new System.Drawing.Size(97, 25);
            this.lblTariff.TabIndex = 34;
            this.lblTariff.Text = "Plan Cost";
            this.lblTariff.Click += new System.EventHandler(this.lblTariff_Click);
            // 
            // lblData
            // 
            this.lblData.AutoSize = true;
            this.lblData.ForeColor = System.Drawing.Color.Black;
            this.lblData.Location = new System.Drawing.Point(674, 306);
            this.lblData.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblData.Name = "lblData";
            this.lblData.Size = new System.Drawing.Size(138, 25);
            this.lblData.TabIndex = 29;
            this.lblData.Text = "Extra Dat Cost";
            // 
            // lblTexts
            // 
            this.lblTexts.AutoSize = true;
            this.lblTexts.ForeColor = System.Drawing.Color.Black;
            this.lblTexts.Location = new System.Drawing.Point(674, 273);
            this.lblTexts.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTexts.Name = "lblTexts";
            this.lblTexts.Size = new System.Drawing.Size(147, 25);
            this.lblTexts.TabIndex = 28;
            this.lblTexts.Text = "Extra Text Cost";
            // 
            // lblMinutes
            // 
            this.lblMinutes.AutoSize = true;
            this.lblMinutes.ForeColor = System.Drawing.Color.Black;
            this.lblMinutes.Location = new System.Drawing.Point(674, 234);
            this.lblMinutes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMinutes.Name = "lblMinutes";
            this.lblMinutes.Size = new System.Drawing.Size(142, 25);
            this.lblMinutes.TabIndex = 27;
            this.lblMinutes.Text = "Extra Call Cost";
            // 
            // lblBill
            // 
            this.lblBill.AutoSize = true;
            this.lblBill.ForeColor = System.Drawing.Color.Black;
            this.lblBill.Location = new System.Drawing.Point(27, 232);
            this.lblBill.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBill.Name = "lblBill";
            this.lblBill.Size = new System.Drawing.Size(97, 25);
            this.lblBill.TabIndex = 14;
            this.lblBill.Text = "Select Bill";
            // 
            // cmbBill
            // 
            this.cmbBill.FormattingEnabled = true;
            this.cmbBill.Items.AddRange(new object[] {
            "Jan",
            "Feb",
            "Mar",
            "Apr",
            "May",
            "Jun",
            "Jul",
            "Aug",
            "Sept",
            "Oct",
            "Nov",
            "Dec"});
            this.cmbBill.Location = new System.Drawing.Point(175, 229);
            this.cmbBill.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmbBill.Name = "cmbBill";
            this.cmbBill.Size = new System.Drawing.Size(228, 33);
            this.cmbBill.TabIndex = 13;
            // 
            // lblTax
            // 
            this.lblTax.AutoSize = true;
            this.lblTax.ForeColor = System.Drawing.Color.Black;
            this.lblTax.Location = new System.Drawing.Point(674, 381);
            this.lblTax.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTax.Name = "lblTax";
            this.lblTax.Size = new System.Drawing.Size(98, 25);
            this.lblTax.TabIndex = 25;
            this.lblTax.Text = "VAT 20%";
            // 
            // lblCustomerAddress
            // 
            this.lblCustomerAddress.AutoSize = true;
            this.lblCustomerAddress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(161)))), ((int)(((byte)(119)))));
            this.lblCustomerAddress.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerAddress.ForeColor = System.Drawing.Color.Black;
            this.lblCustomerAddress.Location = new System.Drawing.Point(218, 155);
            this.lblCustomerAddress.Name = "lblCustomerAddress";
            this.lblCustomerAddress.Size = new System.Drawing.Size(173, 22);
            this.lblCustomerAddress.TabIndex = 24;
            this.lblCustomerAddress.Text = "lblCustomerAddress";
            this.lblCustomerAddress.Click += new System.EventHandler(this.lblCustomerAddress_Click);
            // 
            // cmbMonth
            // 
            this.cmbMonth.FormattingEnabled = true;
            this.cmbMonth.Items.AddRange(new object[] {
            "Jan",
            "Feb",
            "Mar",
            "Apr",
            "May",
            "Jun",
            "Jul",
            "Aug",
            "Sept",
            "Oct",
            "Nov",
            "Dec"});
            this.cmbMonth.Location = new System.Drawing.Point(174, 277);
            this.cmbMonth.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmbMonth.Name = "cmbMonth";
            this.cmbMonth.Size = new System.Drawing.Size(228, 33);
            this.cmbMonth.TabIndex = 2;
            this.cmbMonth.SelectedIndexChanged += new System.EventHandler(this.cmbMonth_SelectedIndexChanged);
            // 
            // Label15
            // 
            this.Label15.AutoSize = true;
            this.Label15.ForeColor = System.Drawing.Color.Black;
            this.Label15.Location = new System.Drawing.Point(27, 150);
            this.Label15.Name = "Label15";
            this.Label15.Size = new System.Drawing.Size(175, 25);
            this.Label15.TabIndex = 23;
            this.Label15.Text = "Customer Address";
            // 
            // numMinutes
            // 
            this.numMinutes.Location = new System.Drawing.Point(175, 378);
            this.numMinutes.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.numMinutes.Maximum = new decimal(new int[] {
            44640,
            0,
            0,
            0});
            this.numMinutes.Name = "numMinutes";
            this.numMinutes.Size = new System.Drawing.Size(227, 30);
            this.numMinutes.TabIndex = 7;
            this.numMinutes.ValueChanged += new System.EventHandler(this.numMinutes_ValueChanged);
            // 
            // lblCustomerPlan
            // 
            this.lblCustomerPlan.AutoSize = true;
            this.lblCustomerPlan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(161)))), ((int)(((byte)(119)))));
            this.lblCustomerPlan.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerPlan.ForeColor = System.Drawing.Color.Black;
            this.lblCustomerPlan.Location = new System.Drawing.Point(218, 83);
            this.lblCustomerPlan.Name = "lblCustomerPlan";
            this.lblCustomerPlan.Size = new System.Drawing.Size(142, 22);
            this.lblCustomerPlan.TabIndex = 22;
            this.lblCustomerPlan.Text = "lblCustomerPlan";
            // 
            // Label13
            // 
            this.Label13.AutoSize = true;
            this.Label13.ForeColor = System.Drawing.Color.Black;
            this.Label13.Location = new System.Drawing.Point(28, 78);
            this.Label13.Name = "Label13";
            this.Label13.Size = new System.Drawing.Size(141, 25);
            this.Label13.TabIndex = 21;
            this.Label13.Text = "Customer Plan";
            // 
            // lblCustomerPhone
            // 
            this.lblCustomerPhone.AutoSize = true;
            this.lblCustomerPhone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(161)))), ((int)(((byte)(119)))));
            this.lblCustomerPhone.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerPhone.ForeColor = System.Drawing.Color.Black;
            this.lblCustomerPhone.Location = new System.Drawing.Point(218, 120);
            this.lblCustomerPhone.Name = "lblCustomerPhone";
            this.lblCustomerPhone.Size = new System.Drawing.Size(155, 22);
            this.lblCustomerPhone.TabIndex = 20;
            this.lblCustomerPhone.Text = "lblCustomerPhone";
            // 
            // btmAddBill
            // 
            this.btmAddBill.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(42)))), ((int)(((byte)(84)))));
            this.btmAddBill.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btmAddBill.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btmAddBill.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btmAddBill.Location = new System.Drawing.Point(29, 574);
            this.btmAddBill.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btmAddBill.Name = "btmAddBill";
            this.btmAddBill.Size = new System.Drawing.Size(157, 35);
            this.btmAddBill.TabIndex = 12;
            this.btmAddBill.Text = "Add Bill";
            this.btmAddBill.UseVisualStyleBackColor = false;
            this.btmAddBill.Click += new System.EventHandler(this.btmAddBill_Click);
            // 
            // Label10
            // 
            this.Label10.AutoSize = true;
            this.Label10.ForeColor = System.Drawing.Color.Black;
            this.Label10.Location = new System.Drawing.Point(27, 115);
            this.Label10.Name = "Label10";
            this.Label10.Size = new System.Drawing.Size(159, 25);
            this.Label10.TabIndex = 19;
            this.Label10.Text = "Customer Phone";
            // 
            // numData
            // 
            this.numData.Location = new System.Drawing.Point(174, 469);
            this.numData.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.numData.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numData.Name = "numData";
            this.numData.Size = new System.Drawing.Size(228, 30);
            this.numData.TabIndex = 11;
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(161)))), ((int)(((byte)(119)))));
            this.lblCustomer.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomer.ForeColor = System.Drawing.Color.Black;
            this.lblCustomer.Location = new System.Drawing.Point(219, 47);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(107, 22);
            this.lblCustomer.TabIndex = 18;
            this.lblCustomer.Text = "lblCustomer";
            // 
            // Label6
            // 
            this.Label6.AutoSize = true;
            this.Label6.ForeColor = System.Drawing.Color.Black;
            this.Label6.Location = new System.Drawing.Point(28, 469);
            this.Label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(104, 25);
            this.Label6.TabIndex = 10;
            this.Label6.Text = "Data Used";
            // 
            // Label8
            // 
            this.Label8.AutoSize = true;
            this.Label8.ForeColor = System.Drawing.Color.Black;
            this.Label8.Location = new System.Drawing.Point(28, 43);
            this.Label8.Name = "Label8";
            this.Label8.Size = new System.Drawing.Size(154, 25);
            this.Label8.TabIndex = 17;
            this.Label8.Text = "Customer Name";
            // 
            // Label5
            // 
            this.Label5.AutoSize = true;
            this.Label5.ForeColor = System.Drawing.Color.Black;
            this.Label5.Location = new System.Drawing.Point(26, 425);
            this.Label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label5.Name = "Label5";
            this.Label5.Size = new System.Drawing.Size(112, 25);
            this.Label5.TabIndex = 9;
            this.Label5.Text = "Texts Used";
            // 
            // numText
            // 
            this.numText.Location = new System.Drawing.Point(175, 423);
            this.numText.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.numText.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numText.Name = "numText";
            this.numText.Size = new System.Drawing.Size(227, 30);
            this.numText.TabIndex = 8;
            // 
            // Label4
            // 
            this.Label4.AutoSize = true;
            this.Label4.ForeColor = System.Drawing.Color.Black;
            this.Label4.Location = new System.Drawing.Point(26, 379);
            this.Label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(132, 25);
            this.Label4.TabIndex = 6;
            this.Label4.Text = "Minutes Used";
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.ForeColor = System.Drawing.Color.Black;
            this.Label2.Location = new System.Drawing.Point(28, 278);
            this.Label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(67, 25);
            this.Label2.TabIndex = 0;
            this.Label2.Text = "Month";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDate.ForeColor = System.Drawing.Color.Transparent;
            this.lblDate.Location = new System.Drawing.Point(527, 169);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(51, 23);
            this.lblDate.TabIndex = 51;
            this.lblDate.Text = "Date";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(58, -2);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(172, 152);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 27;
            this.pictureBox2.TabStop = false;
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(35)))), ((int)(((byte)(0)))));
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.Transparent;
            this.btnExit.Location = new System.Drawing.Point(857, 57);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(167, 74);
            this.btnExit.TabIndex = 52;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(42)))), ((int)(((byte)(84)))));
            this.btnPrint.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnPrint.ForeColor = System.Drawing.Color.Transparent;
            this.btnPrint.Location = new System.Drawing.Point(473, 575);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(157, 35);
            this.btnPrint.TabIndex = 53;
            this.btnPrint.Text = "Print Statement";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click_2);
            // 
            // StatementForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(206)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(1087, 871);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.grpBill);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.LblStatement);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "StatementForm";
            this.Text = "StatementForm";
            this.Load += new System.EventHandler(this.StatementForm_Load);
            this.grpBill.ResumeLayout(false);
            this.grpBill.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMinutes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numText)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Label Label11;
        internal System.Windows.Forms.ComboBox cmbSelectCustomer;
        internal System.Windows.Forms.Label LblStatement;
        internal System.Windows.Forms.GroupBox grpBill;
        internal System.Windows.Forms.Label lblGrandTotal;
        internal System.Windows.Forms.Button btnClear;
        internal System.Windows.Forms.Label lblTariff;
        internal System.Windows.Forms.Label lblData;
        internal System.Windows.Forms.Label lblTexts;
        internal System.Windows.Forms.Label lblMinutes;
        internal System.Windows.Forms.Label lblBill;
        internal System.Windows.Forms.ComboBox cmbBill;
        internal System.Windows.Forms.Label lblTax;
        internal System.Windows.Forms.Label lblCustomerAddress;
        internal System.Windows.Forms.ComboBox cmbMonth;
        internal System.Windows.Forms.Label Label15;
        internal System.Windows.Forms.NumericUpDown numMinutes;
        internal System.Windows.Forms.Label lblCustomerPlan;
        internal System.Windows.Forms.Label Label13;
        internal System.Windows.Forms.Label lblCustomerPhone;
        internal System.Windows.Forms.Button btmAddBill;
        internal System.Windows.Forms.Label Label10;
        internal System.Windows.Forms.NumericUpDown numData;
        internal System.Windows.Forms.Label lblCustomer;
        internal System.Windows.Forms.Label Label6;
        internal System.Windows.Forms.Label Label8;
        internal System.Windows.Forms.Label Label5;
        internal System.Windows.Forms.NumericUpDown numText;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.Label Label2;
        private System.Windows.Forms.Label txtMinutesCost;
        private System.Windows.Forms.Label txtTextsCost;
        private System.Windows.Forms.Label txtDataCost;
        private System.Windows.Forms.Label lblVAT;
        private System.Windows.Forms.Label txtTariffCost;
        internal System.Windows.Forms.Button btnCalculateBill;
        private System.Windows.Forms.Label lblTotalIncVAT;
        private System.Windows.Forms.Label lblTotalExVAT;
        internal System.Windows.Forms.Label label7;
        private System.Windows.Forms.PictureBox pictureBox2;
        private Label lblDate;
        private Button btnExit;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Drawing.Printing.PrintDocument printDocument2;
        private Button btnPrint;
    }
}