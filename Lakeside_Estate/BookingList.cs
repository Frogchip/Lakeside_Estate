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
using System.Configuration;

namespace Lakeside_Estate
{
    public partial class BookingList : Form
    {
        SqlConnection connection;
        public BookingList()
        {
            InitializeComponent();
        }

        private void BookingList_Load(object sender, EventArgs e)
        {
            PopulateBookingList();
        }
        public void PopulateBookingList()
        {
            lvBooking.View = View.Details;
            lvBooking.GridLines = true;
            lvBooking.FullRowSelect = true;
            lvBooking.Columns.Add("BookingID");
            lvBooking.Columns[0].Width = 0;
            lvBooking.Columns.Add("Forename");
            lvBooking.Columns[1].Width = 90;
            lvBooking.Columns.Add("Surname");
            lvBooking.Columns[2].Width = 89;
            lvBooking.Columns.Add("PodType");
            lvBooking.Columns[3].Width = 60;
            lvBooking.Columns.Add("Course");
            lvBooking.Columns[4].Width = 70;
            lvBooking.Columns.Add("Provisional");
            lvBooking.Columns[5].Width = 80;
            lvBooking.Columns.Add("LengthOfStay");
            lvBooking.Columns[6].Width = 90;
            lvBooking.Columns.Add("StartDate");
            lvBooking.Columns[7].Width = 72;
            lvBooking.Columns.Add("EndDate");
            lvBooking.Columns[8].Width = 70;
            lvBooking.Columns.Add("CustID");
            lvBooking.Columns[9].Width = 0;
            lvBooking.Columns.Add("PodID");
            lvBooking.Columns[10].Width = 0;
            lvBooking.Columns.Add("Occupants");
            lvBooking.Columns[11].Width = 75;
            lvBooking.Columns.Add("DateOfBooking");
            lvBooking.Columns[12].Width = 98;
            lvBooking.Columns.Add("TotalCost");
            lvBooking.Columns[13].Width = 70;

            using (SqlConnection connection = new SqlConnection(Global.connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT pb.BookingID, c.Forename, c.Surname, p.PodType, pb.Course, " +
                "pb.Provisional, pb.LengthOfStay, pb.StartDate, pb.EndingDate, pb.CustID, pb.PodID, pb.Occupants, pb.DateOfBooking, " +
                "pb.TotalCost FROM PodBooking pb INNER JOIN Customer c ON pb.CustID = c.CustID INNER JOIN Pods " +
                "p ON pb.PodID = p.PodID", connection))
            {
                connection.Open();
                SqlDataReader Reader = cmd.ExecuteReader();
                String[] subitems = new String[14]; // Assuming there are 13 columns

                while (Reader.Read())
                {
                    subitems[0] = Reader["BookingID"].ToString();
                    subitems[1] = Reader["Forename"].ToString();
                    subitems[2] = Reader["Surname"].ToString();
                    subitems[3] = Reader["PodType"].ToString();
                    subitems[4] = Reader["Course"].ToString();
                    subitems[5] = Reader["Provisional"].ToString();
                    subitems[6] = Reader["LengthOfStay"].ToString();
                    subitems[7] = Reader["StartDate"].ToString();
                    subitems[8] = Reader["EndingDate"].ToString();
                    subitems[9] = Reader["CustID"].ToString();
                    subitems[10] = Reader["PodID"].ToString();
                    subitems[11] = Reader["Occupants"].ToString();
                    subitems[12] = Reader["DateOfBooking"].ToString();
                    subitems[13] = Reader["TotalCost"].ToString();

                    if (subitems[5] == "1")
                    {
                        DateTime existingDate = DateTime.ParseExact(subitems[12], "dd/MM/yyyy", null);
                        DateTime currentdate = DateTime.Now;

                        TimeSpan difference = currentdate - existingDate;
                        int daysDifference = (int)difference.TotalDays;

                        // Check if the difference is not more than 3 days
                        if (daysDifference <= 3)
                        {
                            Global.bookID = subitems[0];
                            DeleteBooking();
                        }
                    }
                    ListViewItem item = new ListViewItem(subitems);
                    lvBooking.Items.Add(item);
                }
                connection.Close();
            }
        }
        private void SelectedBooking()
        {
            Global.bookID = lvBooking.SelectedItems[0].SubItems[0].Text;
            Global.custoForename = lvBooking.SelectedItems[0].SubItems[1].Text;
            Global.custoSurname = lvBooking.SelectedItems[0].SubItems[2].Text;
            Global.podType = lvBooking.SelectedItems[0].SubItems[3].Text;
            Global.Course = lvBooking.SelectedItems[0].SubItems[4].Text;
            Global.Provisional = lvBooking.SelectedItems[0].SubItems[5].Text;
            Global.LengthOfStay = lvBooking.SelectedItems[0].SubItems[6].Text;
            Global.StartDate = lvBooking.SelectedItems[0].SubItems[7].Text;
            Global.EndingDate = lvBooking.SelectedItems[0].SubItems[8].Text;
            Global.custoID = lvBooking.SelectedItems[0].SubItems[9].Text;
            Global.podnum = lvBooking.SelectedItems[0].SubItems[10].Text;
            Global.occupants = lvBooking.SelectedItems[0].SubItems[11].Text;
            Global.dayBooking = Global.StartDate.Substring(0, 2);
            Global.monthBooking = Global.StartDate.Substring(3, 1);
            Global.yearBooking = Global.StartDate.Substring(5, 2);
        }
        public void DeleteBooking()
        {
            DeletePayments();
            try
            {
                SelectedBooking();
            }
            catch
            {

            }
            {
                {
                    string query = "DELETE FROM PodBooking WHERE BookingID = @BookingID";
                    using (SqlConnection connection = new SqlConnection(Global.connectionString))
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();
                        command.Parameters.AddWithValue("@BookingID", Global.bookID);

                        command.ExecuteNonQuery();

                        connection.Close();
                        try
                        {
                            MessageBox.Show(Global.custoForename + "" + Global.custoSurname + " deleted...", "Customer deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch
                        {

                        }
                    }
                }
            }
            BookingList list = new BookingList();
            this.Hide();
            list.Show();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DeleteBooking();
        }

        private void btnUpdateCust_Click(object sender, EventArgs e)
        {
            try
            {
                PodBooking PB1 = new PodBooking();

                SelectedBooking();
                Global.updating = true;
                string query = "Select INTO PodBooking VALUES(@Course, @Provisional, @LengthOfStay, @StartDate, @EndingDate, @CustID, @PodID, @Occupants)";
                using (connection = new SqlConnection(Global.connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                PB1.Show();
            }
            catch
            {
                MessageBox.Show("Must select a customer to update", "Select customer",

                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        public void DeletePayments()
        {
            try
            {
                SelectedBooking();
            }
            catch
            {

            }
            {
                {
                    string query = "DELETE FROM Payment WHERE BookingID = @BookingID";
                    using (SqlConnection connection = new SqlConnection(Global.connectionString))
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();
                        command.Parameters.AddWithValue("@BookingID", Global.bookID);

                        command.ExecuteNonQuery();

                        connection.Close();
                    }
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MainForm MF1 = new MainForm();
            this.Hide();
            MF1.ShowDialog();
            this.Close();
        }

        private void btnPodBook_Click(object sender, EventArgs e)
        {
            CustMaintenance CM1 = new CustMaintenance();
            this.Hide();
            CM1.Show();
        }
    }
}
