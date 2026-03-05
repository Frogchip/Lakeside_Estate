using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lakeside_Estate
{
    public partial class PayUserControlCR : UserControl
    {
        public PayUserControlCR()
        {
            InitializeComponent();
        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {
            //1 Fill the dataset table using the DataAdapter

            daPayRpt.FillSchema(dsPayRpt, SchemaType.Source);

            daPayRpt.Fill(dsPayRpt, "Customer");

            //2 Create a new instance of our Crystal Report

            CRPayment myRep = new CRPayment();

            //3 Set the report datasource to the Dataset table

            myRep.SetDataSource(dsPayRpt.Tables["Customer"]);

            //4 Link the Report viewer to the new instance of the Crystal Report

            crystalReportViewer1.ReportSource = myRep;

            crystalReportViewer1.RefreshReport();
        }
    }
}
