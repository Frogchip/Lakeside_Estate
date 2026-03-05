
namespace Lakeside_Estate
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.btnQuit = new System.Windows.Forms.Button();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.lblBooking = new System.Windows.Forms.Label();
            this.lblPod = new System.Windows.Forms.Label();
            this.lblPayment = new System.Windows.Forms.Label();
            this.lblStaff = new System.Windows.Forms.Label();
            this.lblReports = new System.Windows.Forms.Label();
            this.pbReports = new System.Windows.Forms.PictureBox();
            this.pbStaff = new System.Windows.Forms.PictureBox();
            this.pbCustomer = new System.Windows.Forms.PictureBox();
            this.pbBooking = new System.Windows.Forms.PictureBox();
            this.pbPod = new System.Windows.Forms.PictureBox();
            this.pbPayment = new System.Windows.Forms.PictureBox();
            this.pbUserGuide = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbReports)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbStaff)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCustomer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbBooking)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPod)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPayment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbUserGuide)).BeginInit();
            this.SuspendLayout();
            // 
            // btnQuit
            // 
            this.btnQuit.BackColor = System.Drawing.Color.Red;
            this.btnQuit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuit.Font = new System.Drawing.Font("Verdana", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.Location = new System.Drawing.Point(340, 461);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(151, 56);
            this.btnQuit.TabIndex = 7;
            this.btnQuit.Text = "Quit";
            this.btnQuit.UseVisualStyleBackColor = false;
            this.btnQuit.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Bahnschrift", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomer.Location = new System.Drawing.Point(54, 187);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(228, 25);
            this.lblCustomer.TabIndex = 15;
            this.lblCustomer.Text = "Customer Maintenance";
            this.lblCustomer.Click += new System.EventHandler(this.lblCustomer_Click);
            // 
            // lblBooking
            // 
            this.lblBooking.AutoSize = true;
            this.lblBooking.Font = new System.Drawing.Font("Bahnschrift", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBooking.Location = new System.Drawing.Point(306, 187);
            this.lblBooking.Name = "lblBooking";
            this.lblBooking.Size = new System.Drawing.Size(211, 25);
            this.lblBooking.TabIndex = 16;
            this.lblBooking.Text = "Booking Maintenance";
            // 
            // lblPod
            // 
            this.lblPod.AutoSize = true;
            this.lblPod.Font = new System.Drawing.Font("Bahnschrift", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPod.Location = new System.Drawing.Point(574, 187);
            this.lblPod.Name = "lblPod";
            this.lblPod.Size = new System.Drawing.Size(170, 25);
            this.lblPod.TabIndex = 17;
            this.lblPod.Text = "Pod Maintenance";
            // 
            // lblPayment
            // 
            this.lblPayment.AutoSize = true;
            this.lblPayment.Font = new System.Drawing.Font("Bahnschrift", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPayment.Location = new System.Drawing.Point(54, 415);
            this.lblPayment.Name = "lblPayment";
            this.lblPayment.Size = new System.Drawing.Size(217, 25);
            this.lblPayment.TabIndex = 18;
            this.lblPayment.Text = "Payment Maintenance";
            // 
            // lblStaff
            // 
            this.lblStaff.AutoSize = true;
            this.lblStaff.Font = new System.Drawing.Font("Bahnschrift", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStaff.Location = new System.Drawing.Point(325, 415);
            this.lblStaff.Name = "lblStaff";
            this.lblStaff.Size = new System.Drawing.Size(181, 25);
            this.lblStaff.TabIndex = 19;
            this.lblStaff.Text = "Staff Maintenance";
            // 
            // lblReports
            // 
            this.lblReports.AutoSize = true;
            this.lblReports.Font = new System.Drawing.Font("Bahnschrift", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReports.Location = new System.Drawing.Point(578, 415);
            this.lblReports.Name = "lblReports";
            this.lblReports.Size = new System.Drawing.Size(166, 25);
            this.lblReports.TabIndex = 21;
            this.lblReports.Text = "General Reports";
            // 
            // pbReports
            // 
            this.pbReports.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbReports.Image = global::Lakeside_Estate.Properties.Resources.reports_2;
            this.pbReports.Location = new System.Drawing.Point(547, 238);
            this.pbReports.Name = "pbReports";
            this.pbReports.Size = new System.Drawing.Size(224, 174);
            this.pbReports.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbReports.TabIndex = 20;
            this.pbReports.TabStop = false;
            this.pbReports.Click += new System.EventHandler(this.pbReports_Click);
            // 
            // pbStaff
            // 
            this.pbStaff.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbStaff.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbStaff.Image = global::Lakeside_Estate.Properties.Resources.staff_main_2;
            this.pbStaff.Location = new System.Drawing.Point(302, 238);
            this.pbStaff.Name = "pbStaff";
            this.pbStaff.Size = new System.Drawing.Size(224, 174);
            this.pbStaff.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbStaff.TabIndex = 13;
            this.pbStaff.TabStop = false;
            this.pbStaff.Click += new System.EventHandler(this.pbStaff_Click);
            // 
            // pbCustomer
            // 
            this.pbCustomer.BackColor = System.Drawing.Color.Transparent;
            this.pbCustomer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbCustomer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbCustomer.Image = global::Lakeside_Estate.Properties.Resources.customer_maintenance;
            this.pbCustomer.Location = new System.Drawing.Point(58, 12);
            this.pbCustomer.Name = "pbCustomer";
            this.pbCustomer.Size = new System.Drawing.Size(224, 172);
            this.pbCustomer.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbCustomer.TabIndex = 12;
            this.pbCustomer.TabStop = false;
            this.pbCustomer.Click += new System.EventHandler(this.pictureBox4_Click);
            // 
            // pbBooking
            // 
            this.pbBooking.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbBooking.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbBooking.Image = global::Lakeside_Estate.Properties.Resources.book_main_2;
            this.pbBooking.Location = new System.Drawing.Point(302, 12);
            this.pbBooking.Name = "pbBooking";
            this.pbBooking.Size = new System.Drawing.Size(224, 172);
            this.pbBooking.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbBooking.TabIndex = 11;
            this.pbBooking.TabStop = false;
            this.pbBooking.Click += new System.EventHandler(this.pbBooking_Click);
            // 
            // pbPod
            // 
            this.pbPod.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbPod.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbPod.Image = global::Lakeside_Estate.Properties.Resources.pod_main_2;
            this.pbPod.Location = new System.Drawing.Point(547, 12);
            this.pbPod.Name = "pbPod";
            this.pbPod.Size = new System.Drawing.Size(224, 172);
            this.pbPod.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbPod.TabIndex = 10;
            this.pbPod.TabStop = false;
            this.pbPod.Click += new System.EventHandler(this.pbPod_Click);
            // 
            // pbPayment
            // 
            this.pbPayment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbPayment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbPayment.Image = global::Lakeside_Estate.Properties.Resources.pay_main_2;
            this.pbPayment.Location = new System.Drawing.Point(58, 238);
            this.pbPayment.Name = "pbPayment";
            this.pbPayment.Size = new System.Drawing.Size(224, 174);
            this.pbPayment.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbPayment.TabIndex = 9;
            this.pbPayment.TabStop = false;
            this.pbPayment.Click += new System.EventHandler(this.pbPayment_Click);
            // 
            // pbUserGuide
            // 
            this.pbUserGuide.Image = global::Lakeside_Estate.Properties.Resources.question_mark;
            this.pbUserGuide.Location = new System.Drawing.Point(11, 476);
            this.pbUserGuide.Margin = new System.Windows.Forms.Padding(2);
            this.pbUserGuide.Name = "pbUserGuide";
            this.pbUserGuide.Size = new System.Drawing.Size(42, 41);
            this.pbUserGuide.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbUserGuide.TabIndex = 22;
            this.pbUserGuide.TabStop = false;
            this.pbUserGuide.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(839, 520);
            this.ControlBox = false;
            this.Controls.Add(this.pbUserGuide);
            this.Controls.Add(this.lblReports);
            this.Controls.Add(this.pbReports);
            this.Controls.Add(this.lblStaff);
            this.Controls.Add(this.lblPayment);
            this.Controls.Add(this.lblPod);
            this.Controls.Add(this.lblBooking);
            this.Controls.Add(this.lblCustomer);
            this.Controls.Add(this.pbStaff);
            this.Controls.Add(this.pbCustomer);
            this.Controls.Add(this.pbBooking);
            this.Controls.Add(this.pbPod);
            this.Controls.Add(this.pbPayment);
            this.Controls.Add(this.btnQuit);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Main Menu";
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbReports)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbStaff)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCustomer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbBooking)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPod)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPayment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbUserGuide)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.PictureBox pbPayment;
        private System.Windows.Forms.PictureBox pbPod;
        private System.Windows.Forms.PictureBox pbBooking;
        private System.Windows.Forms.PictureBox pbCustomer;
        private System.Windows.Forms.PictureBox pbStaff;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.Label lblBooking;
        private System.Windows.Forms.Label lblPod;
        private System.Windows.Forms.Label lblPayment;
        private System.Windows.Forms.Label lblStaff;
        private System.Windows.Forms.PictureBox pbReports;
        private System.Windows.Forms.Label lblReports;
        private System.Windows.Forms.PictureBox pbUserGuide;
    }
}