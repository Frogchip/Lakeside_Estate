
namespace Lakeside_Estate
{
    partial class Payment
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payment));
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtCVV = new System.Windows.Forms.TextBox();
            this.cbMM = new System.Windows.Forms.ComboBox();
            this.txtNum1 = new System.Windows.Forms.TextBox();
            this.cbYY = new System.Windows.Forms.ComboBox();
            this.lblCVV = new System.Windows.Forms.Label();
            this.lblExpiry = new System.Windows.Forms.Label();
            this.lblCardNumber = new System.Windows.Forms.Label();
            this.lblCardName = new System.Windows.Forms.Label();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.txtNum4 = new System.Windows.Forms.TextBox();
            this.txtNum3 = new System.Windows.Forms.TextBox();
            this.txtNum2 = new System.Windows.Forms.TextBox();
            this.lblInvalidName = new System.Windows.Forms.Label();
            this.lblInvalidNum = new System.Windows.Forms.Label();
            this.lblInvalidCVV = new System.Windows.Forms.Label();
            this.cbMinDepos = new System.Windows.Forms.CheckBox();
            this.cbCusDeposit = new System.Windows.Forms.CheckBox();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.cbBookNum = new System.Windows.Forms.ComboBox();
            this.lblBookNum = new System.Windows.Forms.Label();
            this.cbCard = new System.Windows.Forms.ComboBox();
            this.lblCardNum = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.lblTotalCost = new System.Windows.Forms.Label();
            this.lblNumCost = new System.Windows.Forms.Label();
            this.lblCusDepo = new System.Windows.Forms.Label();
            this.lblPayment = new System.Windows.Forms.Label();
            this.lblInvalidDate = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.Location = new System.Drawing.Point(328, 84);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(446, 33);
            this.txtName.TabIndex = 1;
            this.txtName.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // txtCVV
            // 
            this.txtCVV.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCVV.Location = new System.Drawing.Point(495, 294);
            this.txtCVV.Name = "txtCVV";
            this.txtCVV.Size = new System.Drawing.Size(100, 33);
            this.txtCVV.TabIndex = 7;
            this.txtCVV.TextChanged += new System.EventHandler(this.txtCVV_TextChanged);
            this.txtCVV.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCVV_KeyPress);
            // 
            // cbMM
            // 
            this.cbMM.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbMM.FormattingEnabled = true;
            this.cbMM.Items.AddRange(new object[] {
            "01",
            "02",
            "03",
            "04",
            "05",
            "06",
            "07",
            "08",
            "09",
            "10",
            "11",
            "12"});
            this.cbMM.Location = new System.Drawing.Point(451, 235);
            this.cbMM.Name = "cbMM";
            this.cbMM.Size = new System.Drawing.Size(86, 33);
            this.cbMM.TabIndex = 5;
            // 
            // txtNum1
            // 
            this.txtNum1.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNum1.Location = new System.Drawing.Point(328, 161);
            this.txtNum1.Name = "txtNum1";
            this.txtNum1.Size = new System.Drawing.Size(94, 33);
            this.txtNum1.TabIndex = 2;
            this.txtNum1.TextChanged += new System.EventHandler(this.txtNum_TextChanged);
            this.txtNum1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNum1_KeyPress);
            // 
            // cbYY
            // 
            this.cbYY.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbYY.FormattingEnabled = true;
            this.cbYY.Items.AddRange(new object[] {
            "23",
            "24",
            "25",
            "26",
            "27",
            "28",
            "29",
            "30"});
            this.cbYY.Location = new System.Drawing.Point(555, 235);
            this.cbYY.Name = "cbYY";
            this.cbYY.Size = new System.Drawing.Size(86, 33);
            this.cbYY.TabIndex = 6;
            // 
            // lblCVV
            // 
            this.lblCVV.AutoSize = true;
            this.lblCVV.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCVV.Location = new System.Drawing.Point(267, 294);
            this.lblCVV.Name = "lblCVV";
            this.lblCVV.Size = new System.Drawing.Size(55, 25);
            this.lblCVV.TabIndex = 7;
            this.lblCVV.Text = "CVV";
            // 
            // lblExpiry
            // 
            this.lblExpiry.AutoSize = true;
            this.lblExpiry.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExpiry.Location = new System.Drawing.Point(188, 238);
            this.lblExpiry.Name = "lblExpiry";
            this.lblExpiry.Size = new System.Drawing.Size(134, 25);
            this.lblExpiry.TabIndex = 8;
            this.lblExpiry.Text = "Expiry Date";
            // 
            // lblCardNumber
            // 
            this.lblCardNumber.AutoSize = true;
            this.lblCardNumber.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardNumber.Location = new System.Drawing.Point(169, 164);
            this.lblCardNumber.Name = "lblCardNumber";
            this.lblCardNumber.Size = new System.Drawing.Size(153, 25);
            this.lblCardNumber.TabIndex = 9;
            this.lblCardNumber.Text = "Card Number";
            // 
            // lblCardName
            // 
            this.lblCardName.AutoSize = true;
            this.lblCardName.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardName.Location = new System.Drawing.Point(124, 87);
            this.lblCardName.Name = "lblCardName";
            this.lblCardName.Size = new System.Drawing.Size(198, 25);
            this.lblCardName.TabIndex = 10;
            this.lblCardName.Text = "Cardholder Name";
            // 
            // btnSubmit
            // 
            this.btnSubmit.BackColor = System.Drawing.Color.LightGreen;
            this.btnSubmit.Enabled = false;
            this.btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmit.Font = new System.Drawing.Font("Verdana", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubmit.Location = new System.Drawing.Point(385, 434);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(310, 84);
            this.btnSubmit.TabIndex = 11;
            this.btnSubmit.Text = "Submit";
            this.btnSubmit.UseVisualStyleBackColor = false;
            this.btnSubmit.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtNum4
            // 
            this.txtNum4.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNum4.Location = new System.Drawing.Point(674, 161);
            this.txtNum4.Name = "txtNum4";
            this.txtNum4.Size = new System.Drawing.Size(100, 33);
            this.txtNum4.TabIndex = 4;
            this.txtNum4.TextChanged += new System.EventHandler(this.txtNum4_TextChanged);
            this.txtNum4.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNum4_KeyPress);
            // 
            // txtNum3
            // 
            this.txtNum3.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNum3.Location = new System.Drawing.Point(555, 161);
            this.txtNum3.Name = "txtNum3";
            this.txtNum3.Size = new System.Drawing.Size(100, 33);
            this.txtNum3.TabIndex = 3;
            this.txtNum3.TextChanged += new System.EventHandler(this.txtNum3_TextChanged);
            this.txtNum3.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNum3_KeyPress);
            // 
            // txtNum2
            // 
            this.txtNum2.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNum2.Location = new System.Drawing.Point(437, 161);
            this.txtNum2.Name = "txtNum2";
            this.txtNum2.Size = new System.Drawing.Size(100, 33);
            this.txtNum2.TabIndex = 3;
            this.txtNum2.TextChanged += new System.EventHandler(this.txtNum2_TextChanged);
            this.txtNum2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNum2_KeyPress);
            // 
            // lblInvalidName
            // 
            this.lblInvalidName.AutoSize = true;
            this.lblInvalidName.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInvalidName.ForeColor = System.Drawing.Color.Red;
            this.lblInvalidName.Location = new System.Drawing.Point(778, 92);
            this.lblInvalidName.Name = "lblInvalidName";
            this.lblInvalidName.Size = new System.Drawing.Size(179, 18);
            this.lblInvalidName.TabIndex = 26;
            this.lblInvalidName.Text = "This name is invalid.";
            this.lblInvalidName.Visible = false;
            // 
            // lblInvalidNum
            // 
            this.lblInvalidNum.AutoSize = true;
            this.lblInvalidNum.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInvalidNum.ForeColor = System.Drawing.Color.Red;
            this.lblInvalidNum.Location = new System.Drawing.Point(778, 168);
            this.lblInvalidNum.Name = "lblInvalidNum";
            this.lblInvalidNum.Size = new System.Drawing.Size(235, 18);
            this.lblInvalidNum.TabIndex = 31;
            this.lblInvalidNum.Text = "This card number is invalid.";
            this.lblInvalidNum.Visible = false;
            // 
            // lblInvalidCVV
            // 
            this.lblInvalidCVV.AutoSize = true;
            this.lblInvalidCVV.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInvalidCVV.ForeColor = System.Drawing.Color.Red;
            this.lblInvalidCVV.Location = new System.Drawing.Point(617, 301);
            this.lblInvalidCVV.Name = "lblInvalidCVV";
            this.lblInvalidCVV.Size = new System.Drawing.Size(167, 18);
            this.lblInvalidCVV.TabIndex = 33;
            this.lblInvalidCVV.Text = "This CVV is invalid.";
            this.lblInvalidCVV.Visible = false;
            // 
            // cbMinDepos
            // 
            this.cbMinDepos.AutoSize = true;
            this.cbMinDepos.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbMinDepos.Location = new System.Drawing.Point(328, 341);
            this.cbMinDepos.Name = "cbMinDepos";
            this.cbMinDepos.Size = new System.Drawing.Size(231, 29);
            this.cbMinDepos.TabIndex = 35;
            this.cbMinDepos.Text = "Min Deposit (50%)";
            this.cbMinDepos.UseVisualStyleBackColor = true;
            this.cbMinDepos.CheckedChanged += new System.EventHandler(this.cbMinDepos_CheckedChanged);
            // 
            // cbCusDeposit
            // 
            this.cbCusDeposit.AutoSize = true;
            this.cbCusDeposit.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbCusDeposit.Location = new System.Drawing.Point(328, 376);
            this.cbCusDeposit.Name = "cbCusDeposit";
            this.cbCusDeposit.Size = new System.Drawing.Size(198, 29);
            this.cbCusDeposit.TabIndex = 36;
            this.cbCusDeposit.Text = "Custom Deposit";
            this.cbCusDeposit.UseVisualStyleBackColor = true;
            this.cbCusDeposit.CheckedChanged += new System.EventHandler(this.cbCusDeposit_CheckedChanged);
            // 
            // txtAmount
            // 
            this.txtAmount.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmount.Location = new System.Drawing.Point(532, 376);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(109, 33);
            this.txtAmount.TabIndex = 8;
            this.txtAmount.Visible = false;
            this.txtAmount.TextChanged += new System.EventHandler(this.txtAmount_TextChanged);
            this.txtAmount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAmount_KeyPress);
            // 
            // cbBookNum
            // 
            this.cbBookNum.Font = new System.Drawing.Font("Verdana", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbBookNum.FormattingEnabled = true;
            this.cbBookNum.Items.AddRange(new object[] {
            "01",
            "02",
            "03",
            "04",
            "05",
            "06",
            "07",
            "08",
            "09",
            "10",
            "11",
            "12"});
            this.cbBookNum.Location = new System.Drawing.Point(46, 359);
            this.cbBookNum.Name = "cbBookNum";
            this.cbBookNum.Size = new System.Drawing.Size(86, 46);
            this.cbBookNum.TabIndex = 9;
            this.cbBookNum.Visible = false;
            this.cbBookNum.SelectedIndexChanged += new System.EventHandler(this.cbBookNum_SelectedIndexChanged);
            // 
            // lblBookNum
            // 
            this.lblBookNum.AutoSize = true;
            this.lblBookNum.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBookNum.Location = new System.Drawing.Point(4, 331);
            this.lblBookNum.Name = "lblBookNum";
            this.lblBookNum.Size = new System.Drawing.Size(187, 25);
            this.lblBookNum.TabIndex = 39;
            this.lblBookNum.Text = "Booking Number";
            this.lblBookNum.Visible = false;
            // 
            // cbCard
            // 
            this.cbCard.Font = new System.Drawing.Font("Verdana", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbCard.FormattingEnabled = true;
            this.cbCard.Items.AddRange(new object[] {
            "01",
            "02",
            "03",
            "04",
            "05",
            "06",
            "07",
            "08",
            "09",
            "10",
            "11",
            "12"});
            this.cbCard.Location = new System.Drawing.Point(871, 359);
            this.cbCard.Name = "cbCard";
            this.cbCard.Size = new System.Drawing.Size(86, 46);
            this.cbCard.TabIndex = 10;
            this.cbCard.Visible = false;
            this.cbCard.SelectedIndexChanged += new System.EventHandler(this.cbCard_SelectedIndexChanged);
            // 
            // lblCardNum
            // 
            this.lblCardNum.AutoSize = true;
            this.lblCardNum.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardNum.Location = new System.Drawing.Point(840, 331);
            this.lblCardNum.Name = "lblCardNum";
            this.lblCardNum.Size = new System.Drawing.Size(134, 25);
            this.lblCardNum.TabIndex = 41;
            this.lblCardNum.Text = "Select Card";
            this.lblCardNum.Visible = false;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.White;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.Location = new System.Drawing.Point(840, 434);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(156, 77);
            this.btnBack.TabIndex = 42;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // lblTotalCost
            // 
            this.lblTotalCost.AutoSize = true;
            this.lblTotalCost.Font = new System.Drawing.Font("Verdana", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalCost.Location = new System.Drawing.Point(13, 428);
            this.lblTotalCost.Name = "lblTotalCost";
            this.lblTotalCost.Size = new System.Drawing.Size(309, 45);
            this.lblTotalCost.TabIndex = 43;
            this.lblTotalCost.Text = "Remaining Cost";
            // 
            // lblNumCost
            // 
            this.lblNumCost.AutoSize = true;
            this.lblNumCost.Font = new System.Drawing.Font("Verdana", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumCost.Location = new System.Drawing.Point(97, 476);
            this.lblNumCost.Name = "lblNumCost";
            this.lblNumCost.Size = new System.Drawing.Size(113, 38);
            this.lblNumCost.TabIndex = 44;
            this.lblNumCost.Text = "label3";
            this.lblNumCost.Click += new System.EventHandler(this.lblNumCost_Click);
            // 
            // lblCusDepo
            // 
            this.lblCusDepo.AutoSize = true;
            this.lblCusDepo.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCusDepo.ForeColor = System.Drawing.Color.Red;
            this.lblCusDepo.Location = new System.Drawing.Point(361, 413);
            this.lblCusDepo.Name = "lblCusDepo";
            this.lblCusDepo.Size = new System.Drawing.Size(370, 18);
            this.lblCusDepo.TabIndex = 45;
            this.lblCusDepo.Text = "Please enter at least 50% of the total cost.";
            this.lblCusDepo.Visible = false;
            // 
            // lblPayment
            // 
            this.lblPayment.AutoSize = true;
            this.lblPayment.Font = new System.Drawing.Font("Bahnschrift", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPayment.ForeColor = System.Drawing.Color.Orange;
            this.lblPayment.Location = new System.Drawing.Point(443, 24);
            this.lblPayment.Name = "lblPayment";
            this.lblPayment.Size = new System.Drawing.Size(164, 45);
            this.lblPayment.TabIndex = 46;
            this.lblPayment.Text = "Payment";
            // 
            // lblInvalidDate
            // 
            this.lblInvalidDate.AutoSize = true;
            this.lblInvalidDate.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInvalidDate.ForeColor = System.Drawing.Color.Red;
            this.lblInvalidDate.Location = new System.Drawing.Point(647, 244);
            this.lblInvalidDate.Name = "lblInvalidDate";
            this.lblInvalidDate.Size = new System.Drawing.Size(226, 18);
            this.lblInvalidDate.TabIndex = 47;
            this.lblInvalidDate.Text = "This expiry date is invalid.";
            this.lblInvalidDate.Visible = false;
            // 
            // Payment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1008, 530);
            this.ControlBox = false;
            this.Controls.Add(this.lblInvalidDate);
            this.Controls.Add(this.lblPayment);
            this.Controls.Add(this.lblCusDepo);
            this.Controls.Add(this.lblNumCost);
            this.Controls.Add(this.lblTotalCost);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.lblCardNum);
            this.Controls.Add(this.cbCard);
            this.Controls.Add(this.lblBookNum);
            this.Controls.Add(this.cbBookNum);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.cbCusDeposit);
            this.Controls.Add(this.cbMinDepos);
            this.Controls.Add(this.lblInvalidCVV);
            this.Controls.Add(this.lblInvalidNum);
            this.Controls.Add(this.lblInvalidName);
            this.Controls.Add(this.txtNum2);
            this.Controls.Add(this.txtNum3);
            this.Controls.Add(this.txtNum4);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.lblCardName);
            this.Controls.Add(this.lblCardNumber);
            this.Controls.Add(this.lblExpiry);
            this.Controls.Add(this.lblCVV);
            this.Controls.Add(this.cbYY);
            this.Controls.Add(this.txtNum1);
            this.Controls.Add(this.cbMM);
            this.Controls.Add(this.txtCVV);
            this.Controls.Add(this.txtName);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Payment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Payment";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Payment_FormClosing);
            this.Load += new System.EventHandler(this.Payment_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtCVV;
        private System.Windows.Forms.ComboBox cbMM;
        private System.Windows.Forms.TextBox txtNum1;
        private System.Windows.Forms.ComboBox cbYY;
        private System.Windows.Forms.Label lblCVV;
        private System.Windows.Forms.Label lblExpiry;
        private System.Windows.Forms.Label lblCardNumber;
        private System.Windows.Forms.Label lblCardName;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.TextBox txtNum4;
        private System.Windows.Forms.TextBox txtNum3;
        private System.Windows.Forms.TextBox txtNum2;
        private System.Windows.Forms.Label lblInvalidName;
        private System.Windows.Forms.Label lblInvalidNum;
        private System.Windows.Forms.Label lblInvalidCVV;
        private System.Windows.Forms.CheckBox cbMinDepos;
        private System.Windows.Forms.CheckBox cbCusDeposit;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.ComboBox cbBookNum;
        private System.Windows.Forms.Label lblBookNum;
        private System.Windows.Forms.ComboBox cbCard;
        private System.Windows.Forms.Label lblCardNum;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblTotalCost;
        private System.Windows.Forms.Label lblNumCost;
        private System.Windows.Forms.Label lblCusDepo;
        private System.Windows.Forms.Label lblPayment;
        private System.Windows.Forms.Label lblInvalidDate;
    }
}