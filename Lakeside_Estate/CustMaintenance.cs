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
    public partial class CustMaintenance : Form
    {
        SqlConnection connection;
        private SqlDataAdapter adapter;
        private DataTable dataTable;
        public CustMaintenance()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Initialize the SqlConnection and SqlDataAdapter
            adapter = new SqlDataAdapter("SELECT * FROM Customer", Global.connectionString);

            // Initialize and fill the DataTable
            dataTable = new DataTable();
            adapter.Fill(dataTable);

            // Set the ListView DataSource to the DataTable
            lvCust.View = View.Details;
            lvCust.FullRowSelect = true;
            LoadListViewData(dataTable);
            PopulateCustomerList();
        }
        public void PopulateCustomerList()
        {
            // Clear existing items
            lvCust.Items.Clear();

            // Define columns if not already defined
            if (lvCust.Columns.Count == 0)
            {
                lvCust.View = View.Details;
                lvCust.GridLines = true;
                lvCust.FullRowSelect = true;
                lvCust.Columns.Add("CustID");
                lvCust.Columns[0].Width = 0;
                lvCust.Columns.Add("Forename");
                lvCust.Columns[1].Width = 80;
                lvCust.Columns.Add("Surname");
                lvCust.Columns[2].Width = 80;
                lvCust.Columns.Add("DOB");
                lvCust.Columns[3].Width = 80;
                lvCust.Columns.Add("Address1");
                lvCust.Columns[4].Width = 150;
                lvCust.Columns.Add("Address2");
                lvCust.Columns[5].Width = 105;
                lvCust.Columns.Add("Address3");
                lvCust.Columns[6].Width = 100;
                lvCust.Columns.Add("Postcode");
                lvCust.Columns[7].Width = 90;
                lvCust.Columns.Add("Email");
                lvCust.Columns[8].Width = 200;
                lvCust.Columns.Add("PhoneNo");
                lvCust.Columns[9].Width = 100;
            }

            // Clear the existing DataTable and re-populate it
            dataTable.Clear();
            using (SqlConnection connection = new SqlConnection(Global.connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM Customer", connection))
            {
                connection.Open();
                SqlDataReader Reader = cmd.ExecuteReader();
                String[] subitems = new String[Reader.FieldCount];
                while (Reader.Read())
                {
                    for (int i = 0; i < Reader.FieldCount; i++)
                    {
                        subitems[i] = Reader[i].ToString();
                    }
                    ListViewItem item = new ListViewItem(subitems);
                    lvCust.Items.Add(item);
                }
                connection.Close();
            }
        }

        private void btnAddCust_Click(object sender, EventArgs e)
        {
            AddCust AC1 = new AddCust();
            this.Hide();
            AC1.ShowDialog();
        }

        private void lvCust_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnUpdateCust_Click(object sender, EventArgs e)
        {
            this.Hide();
            try

            {
                UpdateCust updateCustomerObj = new UpdateCust();

                SelectedCustomer();
                string query = "Select INTO Customer VALUES(@Forename, @Surname, @DOB, @Address1, @Address2, @Address3, @Postcode, @Email, @PhoneNo)";
                using (connection = new SqlConnection(Global.connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                    updateCustomerObj.Show();
            }

            catch

            {

                MessageBox.Show("Must select a customer to update", "Select customer",

                MessageBoxButtons.OK, MessageBoxIcon.Information);

            }

        }
        private void SelectedCustomer()
        {
            ListViewItem selectedItem = lvCust.SelectedItems[0];
            if (selectedItem.SubItems.Count >= 10)
            {
                Global.custoID = selectedItem.SubItems[0].Text;
                Global.custoForename = selectedItem.SubItems[1].Text;
                Global.custoSurname = selectedItem.SubItems[2].Text;
                Global.custoDOB = selectedItem.SubItems[3].Text;
                Global.custoDay = Global.custoDOB.Substring(0, 2);
                Global.custoMonth = Global.custoDOB.Substring(3, 2); // Assuming the month is always two digits
                Global.custoYear = Global.custoDOB.Substring(6, 4);
                Global.custoAddress1 = selectedItem.SubItems[4].Text;
                Global.custoAddress2 = selectedItem.SubItems[5].Text;
                Global.custoAddress3 = selectedItem.SubItems[6].Text;
                Global.custoPostcode = selectedItem.SubItems[7].Text;
                Global.custoEmail = selectedItem.SubItems[8].Text;
                Global.custoPhoneNo = selectedItem.SubItems[9].Text;
            }
        }
        public void DeleteCustomer()
        {
            try
            {
                SelectedCustomer();
                {
                    string query = "DELETE FROM Customer WHERE CustID = @CustID";
                    using (SqlConnection connection = new SqlConnection(Global.connectionString))
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();
                        command.Parameters.AddWithValue("@CustID", Global.custoID);

                        command.ExecuteNonQuery();

                        connection.Close();
                        MessageBox.Show(Global.custoForename + "" + Global.custoSurname + " deleted...", "Customer deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                CustMaintenance CM1 = new CustMaintenance();
                this.Hide();
                CM1.ShowDialog();
                this.Close();
            }
            catch
            {
                MessageBox.Show("An error occurred. A customer may not have been selected or the selected customer has bookings assigned to them.", "Error",

                MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void btnDeleteCust_Click(object sender, EventArgs e)
        {
            DeleteCustomer();
        }

        private void btnPodBook_Click_1(object sender, EventArgs e)
        {
            try

            {
                PodBooking podbook = new PodBooking();

                SelectedCustomer();
                string query = "Select INTO Customer VALUES(@Forename, @Surname, @DOB, @Address1, @Address2, @Address3, @Postcode, @Email, @PhoneNo)";
                using (connection = new SqlConnection(Global.connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                    podbook.Show();
            }

            catch

            {

                MessageBox.Show("Must select a customer to book", "Select customer",

                MessageBoxButtons.OK, MessageBoxIcon.Information);

            }

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MainForm MF1 = new MainForm();
            this.Hide();
            MF1.ShowDialog();
        }
        private void LoadListViewData(DataTable data)
        {
            lvCust.Items.Clear();

            foreach (DataRow row in data.Rows)
            {
                ListViewItem item = new ListViewItem(row["Forename"].ToString());

                // Add other sub-items/columns as needed
                for (int i = 1; i < data.Columns.Count; i++)
                {
                    item.SubItems.Add(row[i].ToString());
                }

                lvCust.Items.Add(item);
            }
        }
        private void btnPodBook_Click(object sender, EventArgs e)
        {
            Global.IsFromCusMain = true;
            try

            {
                PodBooking podbook = new PodBooking();

                SelectedCustomer();
                this.Hide();
                string query = "Select INTO Customer VALUES(@Forename, @Surname, @DOB, @Address1, @Address2, @Address3, @Postcode, @Email, @PhoneNo)";
                using (connection = new SqlConnection(Global.connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                    podbook.Show();
            }

            catch

            {

                MessageBox.Show("Must select a customer to book", "Select customer",

                MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }
    }
}
