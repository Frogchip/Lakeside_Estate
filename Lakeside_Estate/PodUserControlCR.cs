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
    public partial class PodUserControlCR : UserControl
    {
        public PodUserControlCR()
        {
            InitializeComponent();
        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {
            //1 Fill the dataset table using the DataAdapter

            daPodRpt2.FillSchema(dsPodRpt2, SchemaType.Source);

            daPodRpt2.Fill(dsPodRpt2, "Payment");

            //2 Create a new instance of our Crystal Report

            CRPodTest myRep = new CRPodTest();

            //3 Set the report datasource to the Dataset table

            myRep.SetDataSource(dsPodRpt2.Tables["Payment"]);

            //4 Link the Report viewer to the new instance of the Crystal Report

            crystalReportViewer2.ReportSource = myRep;

            crystalReportViewer2.RefreshReport();
        }

        private void CRPods1_InitReport(object sender, EventArgs e)
        {

        }

        private void daPodRpt_RowUpdated(object sender, System.Data.SqlClient.SqlRowUpdatedEventArgs e)
        {

        }
    }
}
