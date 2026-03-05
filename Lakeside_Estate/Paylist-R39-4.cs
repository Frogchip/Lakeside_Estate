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
            lvPayment.View = View.Details;
            lvPayment.GridLines = true;
            lvPayment.FullRowSelect = true;
            lvPayment.Columns.Add("PayID");
            lvPayment.Columns[0].Width = 0;
            lvPayment.Columns.Add("Forename");
            lvPayment.Columns[1].Width = 100;
            lvPayment.Columns.Add("Surname");
            lvPayment.Columns[2].Width = 100;
            lvPayment.Columns.Add("PaymentDate");
            lvPayment.Columns[3].Width = 100;
            lvPayment.Columns.Add("TotalCost");
            lvPayment.Columns[4].Width = 80;
            lvPayment.Columns.Add("Paid");
            lvPayment.Columns[5].Width = 100;
            lvPayment.Columns.Add("BookNum");
            lvPayment.Columns[6].Width = 80;
            lvPayment.Columns.Add("PayNum");
            lvPayment.Columns[7].Width = 70;
            lvPayment.Columns.Add("CardID");
            lvPayment.Columns[8].Width = 0;
            lvPayment.Columns.Add("RemainingCost");
            lvPayment.Columns[9].Width = 120;

            using (SqlConnection connection = new SqlConnection(Global.connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT py.PayID, c.Forename, c.Surname, py.PaymentDate, " +
                "pb.TotalCost, py.AmountPaid, py.BookingNumber, py.PaymentNumber, py.CardID " +
                "FROM Payment py INNER JOIN Customer c ON py.CustID = c.CustID INNER JOIN PodBooking " +
                "pb ON pb.BookingID = py.BookingID", connection))
            {
                connection.Open();
                SqlDataReader Reader = cmd.ExecuteReader();
                while (Reader.Read())
                {
                    string payID = Reader["PayID"].ToString();
                    string forename = Reader["Forename"].ToString();
                    string surname = Reader["Surname"].ToString();
                    string paymentDate = Reader["PaymentDate"].ToString();
                    string totalCost = Reader["TotalCost"] != DBNull.Value ? Reader["TotalCost"].ToString() : "0";
                    string amountPaid = Reader["AmountPaid"] != DBNull.Value ? Reader["AmountPaid"].ToString() : "0";
                    string bookingNumber = Reader["BookingNumber"].ToString();
                    string paymentNumber = Reader["PaymentNumber"].ToString();
                    string cardID = Reader["CardID"].ToString();

                    // Calculate remaining cost
                    float amount = Convert.ToSingle(amountPaid);
                    float amountpaid = lvPayment.Items.Count > 0 ? Convert.ToSingle(lvPayment.Items[lvPayment.Items.Count - 1].SubItems[5].Text) : 0;
                    float remainingCost = CalculateRemainingCost(payID, amountpaid);

                    // Create ListViewItem with all values
                    ListViewItem item = new ListViewItem(new[] { payID, forename, surname, paymentDate,
                                               totalCost, amountPaid.ToString(), bookingNumber,
                                               paymentNumber, cardID, remainingCost.ToString()});
                    lvPayment.Items.Add(item);
                }
                connection.Close();
            }
        }
        private float CalculateRemainingCost(string payID, float amountPaid)
        {
            string costQuery = "SELECT TotalCost FROM PodBooking WHERE PayID = @PayID";
            using (SqlConnection connection = new SqlConnection(Global.connectionString))
            {
                SqlCommand command = new SqlCommand(costQuery, connection);
                connection.Open();
                command.Parameters.AddWithValue("@PayID", payID);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        float totalCost = Convert.ToSingle(reader.GetDouble(0));
                        float paidAmount = Convert.ToSingle(amountPaid);
                        return totalCost - paidAmount;
                    }
                }
            }
            return 0; // or any default value
        }
        //public void RemainingCost()
        //{
        //    string costQuery = "SELECT TotalCost FROM PodBooking WHERE PayID = @PayID";
        //    using (SqlConnection connection = new SqlConnection(Global.connectionString))
        //    {
        //        SqlCommand command = new SqlCommand(costQuery, connection);
        //        connection.Open();
        //        command.Parameters.AddWithValue("@PayID", Global.payID);

        //        using (SqlDataReader reader = command.ExecuteReader())
        //        {
        //            if (reader.Read())
        //            {
        //                Global.totremaincost = Convert.ToSingle(reader.GetDouble(0)) - Global.remaincost;
        //            }
        //        }
        //    }
        //}
        private void btnAddPay_Click(object sender, EventArgs e)
        {
            Payment P1 = new Payment();
            this.Hide();
            P1.Show();
        }

        private void lvPayment_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            CustMaintenance CM1 = new CustMaintenance();
            this.Hide();
            CM1.Show();
        }
    }
}
