using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;

namespace Lakeside_Estate
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            CustMaintenance CM1 = new CustMaintenance();
            this.Hide();
            CM1.ShowDialog();
            this.Close();
        }

        private void pbBooking_Click(object sender, EventArgs e)
        {
            BookingList BL1 = new BookingList();
            this.Hide();
            BL1.ShowDialog();
            this.Close();
        }   

        private void pbPod_Click(object sender, EventArgs e)
        {
            PodMaintenance PM1 = new PodMaintenance();
            this.Hide();
            PM1.ShowDialog();
            this.Close();
        }

        private void pbStaff_Click(object sender, EventArgs e)
        {
            StaffMaintenance SM1 = new StaffMaintenance();
            this.Hide();
            SM1.ShowDialog();
            this.Close();
        }

        private void pbPayment_Click(object sender, EventArgs e)
        {
            Paylist PL1 = new Paylist();
            this.Hide();
            PL1.ShowDialog();
            this.Close();
        }

        private void pbReports_Click(object sender, EventArgs e)
        {
            ReportForm RF1 = new ReportForm();
            this.Hide();
            RF1.ShowDialog();
            this.Close();
        }

        private void lblCustomer_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Path to your PDF file
            string pdfFilePath = @"C:\Users\fulle\OneDrive - C2k\Lakeside_Estate\A2 Lakeside Estate User Guide.pdf";

            // Page number you want to open
            int pageNumber = 3; // Change this to the desired page number

            // Construct the command to open PDF in Adobe Acrobat with the specific page number
            string command = $"\"{pdfFilePath}\" /A \"page={pageNumber}\"";

            // Start Adobe Acrobat process
            Process.Start("Acrobat.exe", command);
        }
    }
}
