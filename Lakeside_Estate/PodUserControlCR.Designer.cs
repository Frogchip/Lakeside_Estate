
namespace Lakeside_Estate
{
    partial class PodUserControlCR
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PodUserControlCR));
            this.dsPayRpt1 = new Lakeside_Estate.dsPayRpt();
            this.sqlSelectCommand2 = new System.Data.SqlClient.SqlCommand();
            this.sqlConnection2 = new System.Data.SqlClient.SqlConnection();
            this.daPodRpt2 = new System.Data.SqlClient.SqlDataAdapter();
            this.sqlCommand1 = new System.Data.SqlClient.SqlCommand();
            this.dsPodRpt2 = new Lakeside_Estate.dsPodRpt2();
            this.crystalReportViewer2 = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.CRPods1 = new Lakeside_Estate.CRPods();
            this.SqlConnection1 = new System.Data.SqlClient.SqlConnection();
            ((System.ComponentModel.ISupportInitialize)(this.dsPayRpt1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsPodRpt2)).BeginInit();
            this.SuspendLayout();
            // 
            // dsPayRpt1
            // 
            this.dsPayRpt1.DataSetName = "dsPayRpt";
            this.dsPayRpt1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // sqlSelectCommand2
            // 
            this.sqlSelectCommand2.CommandText = resources.GetString("sqlSelectCommand2.CommandText");
            this.sqlSelectCommand2.Connection = this.sqlConnection2;
            // 
            // sqlConnection2
            // 
            this.sqlConnection2.ConnectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\Estate.mdf;In" +
    "tegrated Security=True";
            this.sqlConnection2.FireInfoMessageEventOnUserErrors = false;
            // 
            // daPodRpt2
            // 
            this.daPodRpt2.SelectCommand = this.sqlSelectCommand2;
            this.daPodRpt2.TableMappings.AddRange(new System.Data.Common.DataTableMapping[] {
            new System.Data.Common.DataTableMapping("Table", "Payment", new System.Data.Common.DataColumnMapping[] {
                        new System.Data.Common.DataColumnMapping("PayID", "PayID"),
                        new System.Data.Common.DataColumnMapping("TotalCost", "TotalCost"),
                        new System.Data.Common.DataColumnMapping("PodNumber", "PodNumber"),
                        new System.Data.Common.DataColumnMapping("PodType", "PodType"),
                        new System.Data.Common.DataColumnMapping("Price", "Price"),
                        new System.Data.Common.DataColumnMapping("Limit", "Limit"),
                        new System.Data.Common.DataColumnMapping("AmountPaid", "AmountPaid")})});
            // 
            // dsPodRpt2
            // 
            this.dsPodRpt2.DataSetName = "dsPodRpt2";
            this.dsPodRpt2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // crystalReportViewer2
            // 
            this.crystalReportViewer2.ActiveViewIndex = 0;
            this.crystalReportViewer2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crystalReportViewer2.Cursor = System.Windows.Forms.Cursors.Default;
            this.crystalReportViewer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crystalReportViewer2.Location = new System.Drawing.Point(0, 0);
            this.crystalReportViewer2.Margin = new System.Windows.Forms.Padding(2);
            this.crystalReportViewer2.Name = "crystalReportViewer2";
            this.crystalReportViewer2.ReportSource = this.CRPods1;
            this.crystalReportViewer2.Size = new System.Drawing.Size(806, 526);
            this.crystalReportViewer2.TabIndex = 0;
            this.crystalReportViewer2.ToolPanelWidth = 150;
            this.crystalReportViewer2.Load += new System.EventHandler(this.crystalReportViewer1_Load);
            // 
            // CRPods1
            // 
            this.CRPods1.InitReport += new System.EventHandler(this.CRPods1_InitReport);
            // 
            // SqlConnection1
            // 
            this.SqlConnection1.ConnectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\Estate.mdf;In" +
    "tegrated Security=True";
            this.SqlConnection1.FireInfoMessageEventOnUserErrors = false;
            // 
            // PodUserControlCR
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.crystalReportViewer2);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "PodUserControlCR";
            this.Size = new System.Drawing.Size(806, 526);
            ((System.ComponentModel.ISupportInitialize)(this.dsPayRpt1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsPodRpt2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private CrystalDecisions.Windows.Forms.CrystalReportViewer crystalReportViewer2;
        private CRPods CRPods1;
        private dsPayRpt dsPayRpt1;
        private System.Data.SqlClient.SqlCommand sqlSelectCommand2;
        private System.Data.SqlClient.SqlConnection sqlConnection2;
        private System.Data.SqlClient.SqlDataAdapter daPodRpt2;
        private System.Data.SqlClient.SqlCommand sqlCommand1;
        private dsPodRpt2 dsPodRpt2;
        private System.Data.SqlClient.SqlConnection SqlConnection1;
    }
}
