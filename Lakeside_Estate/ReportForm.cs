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
    public partial class ReportForm : Form
    {
        private PayUserControlCR payuserControl;
        private PodUserControlCR poduserControl;
        public ReportForm()
        {
            InitializeComponent();

            // Wire up the button click event
            btnBookings.Click += btnBookings_Click;
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {

        }

        private void btnBookings_Click(object sender, EventArgs e)
        {
            // Check if the user control is already created
            if (payuserControl == null)
            {
                // Instantiate the user control
                payuserControl = new PayUserControlCR();

                // Set properties if needed
                payuserControl.Dock = DockStyle.Fill;

                // Add the user control to the Panel's Controls collection
                pnlCR.Controls.Add(payuserControl);
            }
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            MainForm MF1 = new MainForm();
            this.Hide();
            MF1.ShowDialog();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Check if the user control is already created
            if (poduserControl == null)
            {
                // Instantiate the user control
                poduserControl = new PodUserControlCR();

                // Set properties if needed
                poduserControl.Dock = DockStyle.Fill;

                // Add the user control to the Panel's Controls collection
                pnlCR.Controls.Add(poduserControl);
            }
        }
    }
}
