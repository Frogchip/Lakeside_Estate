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
    public partial class UpdateCust : Form
    {
        string connectionString;
        SqlConnection connection;
        public UpdateCust()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["Lakeside_Estate.Properties.Settings.Lakeside_EstateConnectionString"].ConnectionString;
        }

        private void UpdateCust_Load(object sender, EventArgs e)
        {
            PopulateDD();
            PopulateMM();
            PopulateYYYY();
        }
        public void CustomerInfo(string custForename, string custSurname, string custPhone, string custEmail, string custAddress1, string custAddress2, string custAddress3, string custPostcode, string custDOB)
        {
            txtForename.Text = custForename;
            txtSurname.Text = custSurname;
            txtPhoneNo.Text = custPhone;
            txtAddress1.Text = custAddress1;
            txtAddress2.Text = custAddress2;
            txtAddress3.Text = custAddress3;
            txtEmail.Text = custEmail;
            txtEmail.Text = custPostcode;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            bool validEmail;
            if (txtEmail.Text.Contains(".com") || txtEmail.Text.Contains(".co.uk") || txtEmail.Text.Contains("@"))
            {
                validEmail = true;
            }
            if (txtPhoneNo.Text.Length == 11 && (txtForename.Text.Any(char.IsDigit) == false) && (txtSurname.Text.Any(char.IsDigit) == false) && (validEmail = true))
            {
                {
                    string query = "UPDATE Customer SET Forename = @Forename, PhoneNo = @PhoneNo, Address1 = @Address1, Address2 = @Address2, Address3 = @Address3, Email = @Email Where CustID = @CustID";

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();

                        command.Parameters.AddWithValue("@Forename", txtForename.Text);
                        command.Parameters.AddWithValue("@Surname", txtSurname.Text);
                        command.Parameters.AddWithValue("@DOB", cboDD.SelectedValue + "/" + cboMM.SelectedValue + "/" + cboYY.SelectedValue);
                        command.Parameters.AddWithValue("@Address1", txtAddress1.Text);
                        command.Parameters.AddWithValue("@Address2", txtAddress2.Text);
                        command.Parameters.AddWithValue("@Address3", txtAddress3.Text);
                        command.Parameters.AddWithValue("@Postcode", txtEmail.Text);
                        command.Parameters.AddWithValue("@Email", txtEmail.Text);
                        command.Parameters.AddWithValue("@PhoneNo", txtPhoneNo.Text);

                        SqlDataReader Reader = command.ExecuteReader();
                        while (Reader.Read())
                        {
                            for (int i = 0; i < 1; i++)
                            {
                                string CustoID = Reader[i].ToString();
                            }
                        }
                        command.ExecuteNonQuery();

                        connection.Close();
                        MessageBox.Show(txtForename.Text + "" + txtSurname.Text + " updated...", "Business updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    MAIN mainmenu = new MAIN();
                    this.Hide();
                    mainmenu.Show();
                }
            }
            else
            {
                MessageBox.Show("Failed");
            }
        }
        public void PopulateDD()
        {
            string query = "Select * from DD";
            using (connection = new SqlConnection(connectionString))
            using (SqlDataAdapter adaptor = new SqlDataAdapter(query, connection))
            {
                DataTable DD = new DataTable();
                adaptor.Fill(DD);

                cboDD.DisplayMember = "Days";
                cboDD.ValueMember = "Id";
                cboDD.DataSource = DD;
            }
        }
        public void PopulateMM()
        {
            string query = "Select * from MM";
            using (connection = new SqlConnection(connectionString))
            using (SqlDataAdapter adaptor = new SqlDataAdapter(query, connection))
            {
                DataTable MM = new DataTable();
                adaptor.Fill(MM);

                cboMM.DisplayMember = "Months";
                cboMM.ValueMember = "Id";
                cboMM.DataSource = MM;
            }
        }
        public void PopulateYYYY()
        {
            string query = "Select * from YYYY";
            using (connection = new SqlConnection(connectionString))
            using (SqlDataAdapter adaptor = new SqlDataAdapter(query, connection))
            {
                DataTable YYYY = new DataTable();
                adaptor.Fill(YYYY);

                cboYY.DisplayMember = "Years";
                cboYY.ValueMember = "Years";
                cboYY.DataSource = YYYY;
            }
        }
    }
}
