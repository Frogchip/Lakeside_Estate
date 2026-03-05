
namespace Lakeside_Estate
{
    partial class PodMaintenance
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PodMaintenance));
            this.lvStandard = new System.Windows.Forms.ListView();
            this.lvPods = new System.Windows.Forms.ListView();
            this.lvLuxury = new System.Windows.Forms.ListView();
            this.btnAddPod = new System.Windows.Forms.Button();
            this.btnUpdatePod = new System.Windows.Forms.Button();
            this.btnDeletePod = new System.Windows.Forms.Button();
            this.cbStandard = new System.Windows.Forms.CheckBox();
            this.cbLuxury = new System.Windows.Forms.CheckBox();
            this.btnSelect = new System.Windows.Forms.Button();
            this.lblGuests = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.cbGuests = new System.Windows.Forms.ComboBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.btnBack = new System.Windows.Forms.Button();
            this.lblInvalidGuest = new System.Windows.Forms.Label();
            this.lblInvalidType = new System.Windows.Forms.Label();
            this.lblInvalidPrice = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lvStandard
            // 
            this.lvStandard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.lvStandard.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lvStandard.HideSelection = false;
            this.lvStandard.Location = new System.Drawing.Point(282, 103);
            this.lvStandard.Name = "lvStandard";
            this.lvStandard.Size = new System.Drawing.Size(266, 424);
            this.lvStandard.TabIndex = 0;
            this.lvStandard.UseCompatibleStateImageBehavior = false;
            // 
            // lvPods
            // 
            this.lvPods.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.lvPods.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lvPods.HideSelection = false;
            this.lvPods.Location = new System.Drawing.Point(12, 103);
            this.lvPods.Name = "lvPods";
            this.lvPods.Size = new System.Drawing.Size(264, 424);
            this.lvPods.TabIndex = 1;
            this.lvPods.UseCompatibleStateImageBehavior = false;
            // 
            // lvLuxury
            // 
            this.lvLuxury.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.lvLuxury.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lvLuxury.HideSelection = false;
            this.lvLuxury.Location = new System.Drawing.Point(554, 103);
            this.lvLuxury.Name = "lvLuxury";
            this.lvLuxury.Size = new System.Drawing.Size(265, 424);
            this.lvLuxury.TabIndex = 2;
            this.lvLuxury.UseCompatibleStateImageBehavior = false;
            // 
            // btnAddPod
            // 
            this.btnAddPod.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnAddPod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddPod.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddPod.ForeColor = System.Drawing.Color.Black;
            this.btnAddPod.Location = new System.Drawing.Point(836, 267);
            this.btnAddPod.Name = "btnAddPod";
            this.btnAddPod.Size = new System.Drawing.Size(156, 75);
            this.btnAddPod.TabIndex = 3;
            this.btnAddPod.Text = "Add New Pod";
            this.btnAddPod.UseVisualStyleBackColor = false;
            this.btnAddPod.Click += new System.EventHandler(this.btnAddCust_Click);
            // 
            // btnUpdatePod
            // 
            this.btnUpdatePod.BackColor = System.Drawing.Color.Cyan;
            this.btnUpdatePod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdatePod.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdatePod.Location = new System.Drawing.Point(836, 358);
            this.btnUpdatePod.Name = "btnUpdatePod";
            this.btnUpdatePod.Size = new System.Drawing.Size(156, 77);
            this.btnUpdatePod.TabIndex = 4;
            this.btnUpdatePod.Text = "Update a Pod";
            this.btnUpdatePod.UseVisualStyleBackColor = false;
            this.btnUpdatePod.Click += new System.EventHandler(this.btnUpdateCust_Click);
            // 
            // btnDeletePod
            // 
            this.btnDeletePod.BackColor = System.Drawing.Color.Red;
            this.btnDeletePod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeletePod.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeletePod.Location = new System.Drawing.Point(836, 450);
            this.btnDeletePod.Name = "btnDeletePod";
            this.btnDeletePod.Size = new System.Drawing.Size(156, 77);
            this.btnDeletePod.TabIndex = 5;
            this.btnDeletePod.Text = "Delete a Pod";
            this.btnDeletePod.UseVisualStyleBackColor = false;
            this.btnDeletePod.Click += new System.EventHandler(this.btnDeleteCust_Click);
            // 
            // cbStandard
            // 
            this.cbStandard.AutoSize = true;
            this.cbStandard.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbStandard.Location = new System.Drawing.Point(865, 46);
            this.cbStandard.Name = "cbStandard";
            this.cbStandard.Size = new System.Drawing.Size(127, 29);
            this.cbStandard.TabIndex = 6;
            this.cbStandard.Text = "Standard";
            this.cbStandard.UseVisualStyleBackColor = true;
            this.cbStandard.CheckedChanged += new System.EventHandler(this.cbStandard_CheckedChanged);
            // 
            // cbLuxury
            // 
            this.cbLuxury.AutoSize = true;
            this.cbLuxury.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbLuxury.Location = new System.Drawing.Point(865, 81);
            this.cbLuxury.Name = "cbLuxury";
            this.cbLuxury.Size = new System.Drawing.Size(102, 29);
            this.cbLuxury.TabIndex = 8;
            this.cbLuxury.Text = "Luxury";
            this.cbLuxury.UseVisualStyleBackColor = true;
            this.cbLuxury.CheckedChanged += new System.EventHandler(this.cbLuxury_CheckedChanged);
            // 
            // btnSelect
            // 
            this.btnSelect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnSelect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSelect.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSelect.ForeColor = System.Drawing.Color.Black;
            this.btnSelect.Location = new System.Drawing.Point(48, 12);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(156, 75);
            this.btnSelect.TabIndex = 9;
            this.btnSelect.Text = "Select Pod";
            this.btnSelect.UseVisualStyleBackColor = false;
            this.btnSelect.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblGuests
            // 
            this.lblGuests.AutoSize = true;
            this.lblGuests.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGuests.Location = new System.Drawing.Point(868, 113);
            this.lblGuests.Name = "lblGuests";
            this.lblGuests.Size = new System.Drawing.Size(84, 25);
            this.lblGuests.TabIndex = 10;
            this.lblGuests.Text = "Guests";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrice.Location = new System.Drawing.Point(873, 187);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(64, 25);
            this.lblPrice.TabIndex = 12;
            this.lblPrice.Text = "Price";
            // 
            // cbGuests
            // 
            this.cbGuests.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbGuests.FormattingEnabled = true;
            this.cbGuests.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8"});
            this.cbGuests.Location = new System.Drawing.Point(873, 141);
            this.cbGuests.Name = "cbGuests";
            this.cbGuests.Size = new System.Drawing.Size(64, 33);
            this.cbGuests.TabIndex = 14;
            // 
            // txtPrice
            // 
            this.txtPrice.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPrice.Location = new System.Drawing.Point(873, 215);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(64, 33);
            this.txtPrice.TabIndex = 15;
            this.txtPrice.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPrice_KeyPress);
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.White;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.Location = new System.Drawing.Point(608, 12);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(156, 77);
            this.btnBack.TabIndex = 16;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // lblInvalidGuest
            // 
            this.lblInvalidGuest.AutoSize = true;
            this.lblInvalidGuest.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInvalidGuest.ForeColor = System.Drawing.Color.Red;
            this.lblInvalidGuest.Location = new System.Drawing.Point(277, 35);
            this.lblInvalidGuest.Name = "lblInvalidGuest";
            this.lblInvalidGuest.Size = new System.Drawing.Size(296, 25);
            this.lblInvalidGuest.TabIndex = 34;
            this.lblInvalidGuest.Text = "Please select a guest limit.";
            this.lblInvalidGuest.Visible = false;
            // 
            // lblInvalidType
            // 
            this.lblInvalidType.AutoSize = true;
            this.lblInvalidType.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInvalidType.ForeColor = System.Drawing.Color.Red;
            this.lblInvalidType.Location = new System.Drawing.Point(277, 9);
            this.lblInvalidType.Name = "lblInvalidType";
            this.lblInvalidType.Size = new System.Drawing.Size(277, 25);
            this.lblInvalidType.TabIndex = 35;
            this.lblInvalidType.Text = "Please select a pod type.";
            this.lblInvalidType.Visible = false;
            // 
            // lblInvalidPrice
            // 
            this.lblInvalidPrice.AutoSize = true;
            this.lblInvalidPrice.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInvalidPrice.ForeColor = System.Drawing.Color.Red;
            this.lblInvalidPrice.Location = new System.Drawing.Point(277, 62);
            this.lblInvalidPrice.Name = "lblInvalidPrice";
            this.lblInvalidPrice.Size = new System.Drawing.Size(231, 25);
            this.lblInvalidPrice.TabIndex = 36;
            this.lblInvalidPrice.Text = "Please enter a price.";
            this.lblInvalidPrice.Visible = false;
            // 
            // PodMaintenance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1008, 530);
            this.ControlBox = false;
            this.Controls.Add(this.lblInvalidPrice);
            this.Controls.Add(this.lblInvalidType);
            this.Controls.Add(this.lblInvalidGuest);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.cbGuests);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.lblGuests);
            this.Controls.Add(this.btnSelect);
            this.Controls.Add(this.cbLuxury);
            this.Controls.Add(this.cbStandard);
            this.Controls.Add(this.btnDeletePod);
            this.Controls.Add(this.btnUpdatePod);
            this.Controls.Add(this.btnAddPod);
            this.Controls.Add(this.lvLuxury);
            this.Controls.Add(this.lvPods);
            this.Controls.Add(this.lvStandard);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "PodMaintenance";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RealPodMaintenance";
            this.Load += new System.EventHandler(this.RealPodMaintenance_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lvStandard;
        private System.Windows.Forms.ListView lvPods;
        private System.Windows.Forms.ListView lvLuxury;
        private System.Windows.Forms.Button btnAddPod;
        private System.Windows.Forms.Button btnUpdatePod;
        private System.Windows.Forms.Button btnDeletePod;
        private System.Windows.Forms.CheckBox cbStandard;
        private System.Windows.Forms.CheckBox cbLuxury;
        private System.Windows.Forms.Button btnSelect;
        private System.Windows.Forms.Label lblGuests;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.ComboBox cbGuests;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblInvalidGuest;
        private System.Windows.Forms.Label lblInvalidType;
        private System.Windows.Forms.Label lblInvalidPrice;
    }
}