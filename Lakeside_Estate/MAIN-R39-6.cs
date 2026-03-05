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
    public partial class MAIN : Form
    {
        string connectionString;
        SqlConnection connection;
        public MAIN()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["Lakeside_Estate.Properties.Settings.Lakeside_EstateConnectionString"].ConnectionString;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            PopulateCustomerList();
        }
        public void PopulateCustomerList()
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
            lvCust.Columns[4].Width = 100;
            lvCust.Columns.Add("Address2");
            lvCust.Columns[5].Width = 100;
            lvCust.Columns.Add("Address3");
            lvCust.Columns[6].Width = 100;
            lvCust.Columns.Add("Postcode");
            lvCust.Columns[7].Width = 90;
            lvCust.Columns.Add("Email");
            lvCust.Columns[8].Width = 150;
            lvCust.Columns.Add("PhoneNo");
            lvCust.Columns[9].Width = 85;

            using (SqlConnection connection = new SqlConnection(connectionString))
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
            AddCust addcustomer = new AddCust();
            this.Hide();
            addcustomer.Show();
        }

        private void lvCust_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnUpdateCust_Click(object sender, EventArgs e)
        {
            try
            {
                UpdateCust updateCustomerObj = new UpdateCust();
                SelectedCustomer();
                string query = "Select INTO Customer VALUES(@CustId, @Forename, @Surname, @DOB, @Address1, @Address2, @Address3, @Postcode, @Email, @PhoneNo)";
                using (connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                    this.Hide();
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
            string CustID = lvCust.SelectedItems[0].SubItems[0].Text;
            string CustForename = lvCust.SelectedItems[0].SubItems[1].Text;
            string CustSurname = lvCust.SelectedItems[0].SubItems[2].Text;
            string CustDOB = lvCust.SelectedItems[0].SubItems[3].Text;
            string CustAddress1 = lvCust.SelectedItems[0].SubItems[4].Text;
            string CustAddress2 = lvCust.SelectedItems[0].SubItems[5].Text;
            string CustAddress3 = lvCust.SelectedItems[0].SubItems[6].Text;
            string CustPostcode = lvCust.SelectedItems[0].SubItems[7].Text;
            string CustEmail = lvCust.SelectedItems[0].SubItems[8].Text;
            string CustPhoneNo = lvCust.SelectedItems[0].SubItems[9].Text;

        }
    }
}
