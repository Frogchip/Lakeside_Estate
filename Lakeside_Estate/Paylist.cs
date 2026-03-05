using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Lakeside_Estate
{
    public partial class Paylist : Form
    {
        SqlConnection connection;
        public Paylist()
        {
            InitializeComponent();
        }

        private void Paylist_Load(object sender, EventArgs e)
        {
            Global.newpayment = false;
            lvPayment.View = View.Details;
            lvPayment.GridLines = true;
            lvPayment.FullRowSelect = true;
            lvPayment.Columns.Add("PayID");
            lvPayment.Columns[0].Width = 0;
            lvPayment.Columns.Add("Forename");
            lvPayment.Columns[1].Width = 100;
            lvPayment.Columns.Add("Surname");
            lvPayment.Columns[2].Width = 100;
            lvPayment.Columns.Add("Payment Date");
            lvPayment.Columns[3].Width = 120;
            lvPayment.Columns.Add("Total Cost");
            lvPayment.Columns[4].Width = 90;
            lvPayment.Columns.Add("Paid");
            lvPayment.Columns[5].Width = 80;
            lvPayment.Columns.Add("Booking Number");
            lvPayment.Columns[6].Width = 130;
            lvPayment.Columns.Add("Payment Number");
            lvPayment.Columns[7].Width = 130;
            lvPayment.Columns.Add("CardID");
            lvPayment.Columns[8].Width = 0;

            using (SqlConnection connection = new SqlConnection(Global.connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT py.PayID, c.Forename, c.Surname, py.PaymentDate, " +
                "pb.TotalCost, py.AmountPaid, py.BookingNumber, py.PaymentNumber, py.CardID, pb.BookingID " +
                "FROM Payment py INNER JOIN Customer c ON py.CustID = c.CustID INNER JOIN PodBooking " +
                "pb ON pb.BookingID = py.BookingID ORDER BY py.BookingNumber ASC", connection))
            {
                connection.Open();
                SqlDataReader Reader = cmd.ExecuteReader();
                while (Reader.Read())
                {
                    // Extract data from the reader
                    string payID = Reader["PayID"].ToString();
                    string forename = Reader["Forename"].ToString();
                    string surname = Reader["Surname"].ToString();
                    string paymentDate = Reader["PaymentDate"].ToString();
                    string totalCost = Reader["TotalCost"] != DBNull.Value ? Reader["TotalCost"].ToString() : "0";
                    string amountPaid = Reader["AmountPaid"] != DBNull.Value ? Reader["AmountPaid"].ToString() : "0";
                    string bookingNumber = Reader["BookingNumber"].ToString();
                    Global.booknum = int.Parse(bookingNumber);
                    string paymentNumber = Reader["PaymentNumber"].ToString();
                    string cardID = Reader["CardID"].ToString();

                    // Create ListViewItem with available data
                    ListViewItem item = new ListViewItem(new[] { payID, forename, surname, paymentDate,
                                       "£" + totalCost, "£" + amountPaid.ToString(), bookingNumber,
                                       paymentNumber, cardID }); // Default remaining cost to 0
                    lvPayment.Items.Add(item);
                }
                connection.Close();
            }
        }
        private void btnAddPay_Click(object sender, EventArgs e)
        {
            Payment P1 = new Payment();
            this.Hide();
            P1.ShowDialog();
            this.Close();
        }

        private void lvPayment_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MainForm MF1 = new MainForm();
            this.Hide();
            MF1.ShowDialog();
            this.Close();
        }
    }
}
