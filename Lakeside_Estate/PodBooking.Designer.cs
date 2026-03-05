
namespace Lakeside_Estate
{
    partial class PodBooking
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PodBooking));
            this.cbBooking = new System.Windows.Forms.CheckBox();
            this.lblDateBooked = new System.Windows.Forms.Label();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.txtForename = new System.Windows.Forms.TextBox();
            this.txtSurname = new System.Windows.Forms.TextBox();
            this.cboDuration = new System.Windows.Forms.ComboBox();
            this.cbDD = new System.Windows.Forms.ComboBox();
            this.cbMM = new System.Windows.Forms.ComboBox();
            this.cboPod = new System.Windows.Forms.ComboBox();
            this.cbYY = new System.Windows.Forms.ComboBox();
            this.cboCourse = new System.Windows.Forms.ComboBox();
            this.lblNum = new System.Windows.Forms.Label();
            this.cbNumPpl = new System.Windows.Forms.ComboBox();
            this.btnPodList = new System.Windows.Forms.Button();
            this.lblInvalidLength = new System.Windows.Forms.Label();
            this.lblInvalidNum = new System.Windows.Forms.Label();
            this.lblInvalidPod = new System.Windows.Forms.Label();
            this.lblInvalidDate = new System.Windows.Forms.Label();
            this.lblInvalidCourse = new System.Windows.Forms.Label();
            this.lblTotalCost = new System.Windows.Forms.Label();
            this.lblNumCost = new System.Windows.Forms.Label();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnBooking = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // cbBooking
            // 
            this.cbBooking.AutoSize = true;
            this.cbBooking.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbBooking.Location = new System.Drawing.Point(513, 466);
            this.cbBooking.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbBooking.Name = "cbBooking";
            this.cbBooking.Size = new System.Drawing.Size(299, 36);
            this.cbBooking.TabIndex = 5;
            this.cbBooking.Text = "Provisional Booking";
            this.cbBooking.UseVisualStyleBackColor = true;
            this.cbBooking.CheckedChanged += new System.EventHandler(this.cbBOOKING_CheckedChanged);
            // 
            // lblDateBooked
            // 
            this.lblDateBooked.AutoSize = true;
            this.lblDateBooked.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateBooked.Location = new System.Drawing.Point(573, 190);
            this.lblDateBooked.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDateBooked.Name = "lblDateBooked";
            this.lblDateBooked.Size = new System.Drawing.Size(233, 32);
            this.lblDateBooked.TabIndex = 11;
            this.lblDateBooked.Text = "Date of Booking";
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomer.Location = new System.Drawing.Point(611, 18);
            this.lblCustomer.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(146, 32);
            this.lblCustomer.TabIndex = 13;
            this.lblCustomer.Text = "Customer";
            // 
            // txtForename
            // 
            this.txtForename.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtForename.Location = new System.Drawing.Point(425, 53);
            this.txtForename.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtForename.Name = "txtForename";
            this.txtForename.ReadOnly = true;
            this.txtForename.Size = new System.Drawing.Size(252, 39);
            this.txtForename.TabIndex = 14;
            this.txtForename.TextChanged += new System.EventHandler(this.txtForename_TextChanged);
            // 
            // txtSurname
            // 
            this.txtSurname.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSurname.Location = new System.Drawing.Point(699, 53);
            this.txtSurname.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtSurname.Name = "txtSurname";
            this.txtSurname.ReadOnly = true;
            this.txtSurname.Size = new System.Drawing.Size(252, 39);
            this.txtSurname.TabIndex = 15;
            // 
            // cboDuration
            // 
            this.cboDuration.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDuration.FormattingEnabled = true;
            this.cboDuration.Items.AddRange(new object[] {
            "3 days",
            "5 days",
            "7 days",
            "14 days"});
            this.cboDuration.Location = new System.Drawing.Point(425, 114);
            this.cboDuration.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboDuration.Name = "cboDuration";
            this.cboDuration.Size = new System.Drawing.Size(252, 40);
            this.cboDuration.TabIndex = 17;
            this.cboDuration.Text = "Length of stay";
            this.cboDuration.SelectedIndexChanged += new System.EventHandler(this.cboDuration_SelectedIndexChanged);
            this.cboDuration.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cboDuration_KeyPress);
            // 
            // cbDD
            // 
            this.cbDD.DropDownHeight = 300;
            this.cbDD.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbDD.FormattingEnabled = true;
            this.cbDD.IntegralHeight = false;
            this.cbDD.ItemHeight = 32;
            this.cbDD.Items.AddRange(new object[] {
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
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20",
            "21",
            "22",
            "23",
            "24",
            "25",
            "26",
            "27",
            "28",
            "29",
            "30",
            "31"});
            this.cbDD.Location = new System.Drawing.Point(425, 236);
            this.cbDD.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbDD.Name = "cbDD";
            this.cbDD.Size = new System.Drawing.Size(119, 40);
            this.cbDD.TabIndex = 21;
            this.cbDD.SelectedIndexChanged += new System.EventHandler(this.cbDD_SelectedIndexChanged);
            this.cbDD.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cbDD_KeyPress);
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
            this.cbMM.Location = new System.Drawing.Point(637, 236);
            this.cbMM.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbMM.MaxDropDownItems = 12;
            this.cbMM.Name = "cbMM";
            this.cbMM.Size = new System.Drawing.Size(112, 40);
            this.cbMM.TabIndex = 22;
            this.cbMM.SelectedIndexChanged += new System.EventHandler(this.cbMM_SelectedIndexChanged);
            this.cbMM.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cbMM_KeyPress);
            // 
            // cboPod
            // 
            this.cboPod.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboPod.FormattingEnabled = true;
            this.cboPod.Items.AddRange(new object[] {
            "Standard",
            "Luxury"});
            this.cboPod.Location = new System.Drawing.Point(699, 114);
            this.cboPod.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboPod.Name = "cboPod";
            this.cboPod.Size = new System.Drawing.Size(252, 40);
            this.cboPod.TabIndex = 23;
            this.cboPod.Text = "Pod type";
            this.cboPod.SelectedIndexChanged += new System.EventHandler(this.cboPod_SelectedIndexChanged);
            this.cboPod.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cboPod_KeyPress);
            // 
            // cbYY
            // 
            this.cbYY.DropDownHeight = 500;
            this.cbYY.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbYY.FormattingEnabled = true;
            this.cbYY.IntegralHeight = false;
            this.cbYY.Items.AddRange(new object[] {
            "2024",
            "2025"});
            this.cbYY.Location = new System.Drawing.Point(832, 236);
            this.cbYY.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbYY.MaxDropDownItems = 100;
            this.cbYY.Name = "cbYY";
            this.cbYY.Size = new System.Drawing.Size(119, 40);
            this.cbYY.TabIndex = 24;
            this.cbYY.SelectedIndexChanged += new System.EventHandler(this.cbYY_SelectedIndexChanged);
            this.cbYY.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cbYY_KeyPress);
            // 
            // cboCourse
            // 
            this.cboCourse.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboCourse.FormattingEnabled = true;
            this.cboCourse.Items.AddRange(new object[] {
            "Yoga/Meditation",
            "Painting",
            "Pottery",
            "None"});
            this.cboCourse.Location = new System.Drawing.Point(425, 313);
            this.cboCourse.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboCourse.Name = "cboCourse";
            this.cboCourse.Size = new System.Drawing.Size(525, 40);
            this.cboCourse.TabIndex = 25;
            this.cboCourse.Text = "Select a course....";
            this.cboCourse.SelectedIndexChanged += new System.EventHandler(this.cboCourse_SelectedIndexChanged);
            this.cboCourse.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cboCourse_KeyPress);
            // 
            // lblNum
            // 
            this.lblNum.AutoSize = true;
            this.lblNum.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNum.Location = new System.Drawing.Point(547, 369);
            this.lblNum.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNum.Name = "lblNum";
            this.lblNum.Size = new System.Drawing.Size(273, 32);
            this.lblNum.TabIndex = 27;
            this.lblNum.Text = "Number of Persons";
            // 
            // cbNumPpl
            // 
            this.cbNumPpl.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbNumPpl.FormattingEnabled = true;
            this.cbNumPpl.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8"});
            this.cbNumPpl.Location = new System.Drawing.Point(617, 404);
            this.cbNumPpl.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbNumPpl.Name = "cbNumPpl";
            this.cbNumPpl.Size = new System.Drawing.Size(144, 40);
            this.cbNumPpl.TabIndex = 28;
            this.cbNumPpl.SelectedIndexChanged += new System.EventHandler(this.cbNumPpl_SelectedIndexChanged);
            this.cbNumPpl.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cbNumPpl_KeyPress);
            // 
            // btnPodList
            // 
            this.btnPodList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnPodList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPodList.Font = new System.Drawing.Font("Verdana", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPodList.Location = new System.Drawing.Point(383, 507);
            this.btnPodList.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnPodList.Name = "btnPodList";
            this.btnPodList.Size = new System.Drawing.Size(296, 100);
            this.btnPodList.TabIndex = 30;
            this.btnPodList.Text = "Select Pod";
            this.btnPodList.UseVisualStyleBackColor = false;
            this.btnPodList.Click += new System.EventHandler(this.btnPodList_Click);
            // 
            // lblInvalidLength
            // 
            this.lblInvalidLength.AutoSize = true;
            this.lblInvalidLength.BackColor = System.Drawing.Color.Transparent;
            this.lblInvalidLength.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInvalidLength.ForeColor = System.Drawing.Color.Red;
            this.lblInvalidLength.Location = new System.Drawing.Point(-3, 118);
            this.lblInvalidLength.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInvalidLength.Name = "lblInvalidLength";
            this.lblInvalidLength.Size = new System.Drawing.Size(419, 32);
            this.lblInvalidLength.TabIndex = 31;
            this.lblInvalidLength.Text = "Please select a length of stay.";
            this.lblInvalidLength.Visible = false;
            // 
            // lblInvalidNum
            // 
            this.lblInvalidNum.AutoSize = true;
            this.lblInvalidNum.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInvalidNum.ForeColor = System.Drawing.Color.Red;
            this.lblInvalidNum.Location = new System.Drawing.Point(43, 407);
            this.lblInvalidNum.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInvalidNum.Name = "lblInvalidNum";
            this.lblInvalidNum.Size = new System.Drawing.Size(335, 32);
            this.lblInvalidNum.TabIndex = 32;
            this.lblInvalidNum.Text = "Please select a number.";
            this.lblInvalidNum.Visible = false;
            // 
            // lblInvalidPod
            // 
            this.lblInvalidPod.AutoSize = true;
            this.lblInvalidPod.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInvalidPod.ForeColor = System.Drawing.Color.Red;
            this.lblInvalidPod.Location = new System.Drawing.Point(959, 118);
            this.lblInvalidPod.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInvalidPod.Name = "lblInvalidPod";
            this.lblInvalidPod.Size = new System.Drawing.Size(354, 32);
            this.lblInvalidPod.TabIndex = 33;
            this.lblInvalidPod.Text = "Please select a pod type.";
            this.lblInvalidPod.Visible = false;
            // 
            // lblInvalidDate
            // 
            this.lblInvalidDate.AutoSize = true;
            this.lblInvalidDate.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInvalidDate.ForeColor = System.Drawing.Color.Red;
            this.lblInvalidDate.Location = new System.Drawing.Point(53, 236);
            this.lblInvalidDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInvalidDate.Name = "lblInvalidDate";
            this.lblInvalidDate.Size = new System.Drawing.Size(294, 32);
            this.lblInvalidDate.TabIndex = 34;
            this.lblInvalidDate.Text = "Please select a date.";
            this.lblInvalidDate.Visible = false;
            this.lblInvalidDate.Click += new System.EventHandler(this.label5_Click);
            // 
            // lblInvalidCourse
            // 
            this.lblInvalidCourse.AutoSize = true;
            this.lblInvalidCourse.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInvalidCourse.ForeColor = System.Drawing.Color.Red;
            this.lblInvalidCourse.Location = new System.Drawing.Point(53, 322);
            this.lblInvalidCourse.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInvalidCourse.Name = "lblInvalidCourse";
            this.lblInvalidCourse.Size = new System.Drawing.Size(323, 32);
            this.lblInvalidCourse.TabIndex = 35;
            this.lblInvalidCourse.Text = "Please select a course.";
            this.lblInvalidCourse.Visible = false;
            // 
            // lblTotalCost
            // 
            this.lblTotalCost.AutoSize = true;
            this.lblTotalCost.Font = new System.Drawing.Font("Verdana", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalCost.Location = new System.Drawing.Point(1023, 215);
            this.lblTotalCost.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalCost.Name = "lblTotalCost";
            this.lblTotalCost.Size = new System.Drawing.Size(260, 57);
            this.lblTotalCost.TabIndex = 36;
            this.lblTotalCost.Text = "Total Cost";
            this.lblTotalCost.Visible = false;
            // 
            // lblNumCost
            // 
            this.lblNumCost.AutoSize = true;
            this.lblNumCost.Font = new System.Drawing.Font("Verdana", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumCost.Location = new System.Drawing.Point(1067, 295);
            this.lblNumCost.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNumCost.Name = "lblNumCost";
            this.lblNumCost.Size = new System.Drawing.Size(166, 57);
            this.lblNumCost.TabIndex = 37;
            this.lblNumCost.Text = "label3";
            this.lblNumCost.Visible = false;
            // 
            // btnQuit
            // 
            this.btnQuit.BackColor = System.Drawing.Color.Red;
            this.btnQuit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuit.Font = new System.Drawing.Font("Verdana", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.Location = new System.Drawing.Point(1077, 539);
            this.btnQuit.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(252, 100);
            this.btnQuit.TabIndex = 38;
            this.btnQuit.Text = "Quit";
            this.btnQuit.UseVisualStyleBackColor = false;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // btnBooking
            // 
            this.btnBooking.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnBooking.Enabled = false;
            this.btnBooking.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBooking.Font = new System.Drawing.Font("Verdana", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBooking.Location = new System.Drawing.Point(699, 507);
            this.btnBooking.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnBooking.Name = "btnBooking";
            this.btnBooking.Size = new System.Drawing.Size(360, 100);
            this.btnBooking.TabIndex = 39;
            this.btnBooking.Text = "Book customer";
            this.btnBooking.UseVisualStyleBackColor = false;
            this.btnBooking.Click += new System.EventHandler(this.btnBooking_Click_1);
            // 
            // PodBooking
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1344, 652);
            this.ControlBox = false;
            this.Controls.Add(this.btnBooking);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.lblNumCost);
            this.Controls.Add(this.lblTotalCost);
            this.Controls.Add(this.lblInvalidCourse);
            this.Controls.Add(this.lblInvalidDate);
            this.Controls.Add(this.lblInvalidPod);
            this.Controls.Add(this.lblInvalidNum);
            this.Controls.Add(this.btnPodList);
            this.Controls.Add(this.cbNumPpl);
            this.Controls.Add(this.lblNum);
            this.Controls.Add(this.cboCourse);
            this.Controls.Add(this.cbYY);
            this.Controls.Add(this.cboPod);
            this.Controls.Add(this.cbMM);
            this.Controls.Add(this.cbDD);
            this.Controls.Add(this.cboDuration);
            this.Controls.Add(this.txtSurname);
            this.Controls.Add(this.txtForename);
            this.Controls.Add(this.lblCustomer);
            this.Controls.Add(this.lblDateBooked);
            this.Controls.Add(this.cbBooking);
            this.Controls.Add(this.lblInvalidLength);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "PodBooking";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PodBooking";
            this.Load += new System.EventHandler(this.PodBooking_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.CheckBox cbBooking;
        private System.Windows.Forms.Label lblDateBooked;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.TextBox txtForename;
        private System.Windows.Forms.TextBox txtSurname;
        private System.Windows.Forms.ComboBox cboDuration;
        private System.Windows.Forms.ComboBox cbDD;
        private System.Windows.Forms.ComboBox cbMM;
        private System.Windows.Forms.ComboBox cboPod;
        private System.Windows.Forms.ComboBox cbYY;
        private System.Windows.Forms.ComboBox cboCourse;
        private System.Windows.Forms.Label lblNum;
        private System.Windows.Forms.ComboBox cbNumPpl;
        private System.Windows.Forms.Button btnPodList;
        private System.Windows.Forms.Label lblInvalidLength;
        private System.Windows.Forms.Label lblInvalidNum;
        private System.Windows.Forms.Label lblInvalidPod;
        private System.Windows.Forms.Label lblInvalidDate;
        private System.Windows.Forms.Label lblInvalidCourse;
        private System.Windows.Forms.Label lblTotalCost;
        private System.Windows.Forms.Label lblNumCost;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Button btnBooking;
    }
}