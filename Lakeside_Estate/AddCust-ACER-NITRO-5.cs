using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;

namespace Lakeside_Estate
{
    public partial class AddCust : Form
    {
        SqlConnection connection;

        public AddCust()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        public void ValidateCustomer()
        {
            bool validEmail = false;
            string validPost = "";
            string days = "";
            string months = "";
            lblInvalidDOB.Visible = false;
            lblInvalidEmail.Visible = false;
            lblInvalidForename.Visible = false;
            lblInvalidSur.Visible = false;
            lblInvalidPhone.Visible = false;
            lblInvalidPostcode.Visible = false;
            try
            {
                validPost = txtPostcode.Text.Substring(0, 2);
            }
            catch
            {

            }
            if (txtEmail.Text.Contains("@"))
            {
                validEmail = true;
            }
            if (txtPhoneNo.Text.Length == 11 && (txtForename.Text.Any(char.IsDigit) == false) && (txtSurname.Text.Any(char.IsDigit) == false) && (validEmail = true) && (validPost.Contains("BT")))
            {
                string query = "Insert INTO Customer VALUES(@Forename, @Surname, @DOB, @Address1, @Address2, @Address3, @Postcode, @Email, @PhoneNo)";
                using (connection = new SqlConnection(Global.connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    command.Parameters.AddWithValue("@Forename", txtForename.Text);
                    command.Parameters.AddWithValue("@Surname", txtSurname.Text);
                    command.Parameters.AddWithValue("@Address1", txtAddress1.Text);
                    command.Parameters.AddWithValue("@Address2", txtAddress2.Text);
                    command.Parameters.AddWithValue("@Address3", txtAddress3.Text);
                    command.Parameters.AddWithValue("@Postcode", txtPostcode.Text);
                    command.Parameters.AddWithValue("@Email", txtEmail.Text);
                    command.Parameters.AddWithValue("@PhoneNo", txtPhoneNo.Text);
                    if (cbDD.SelectedValue.ToString() == "1" || cbDD.SelectedValue.ToString() == "2" || cbDD.SelectedValue.ToString() == "3" || cbDD.SelectedValue.ToString() == "4" || cbDD.SelectedValue.ToString() == "5" || cbDD.SelectedValue.ToString() == "6" || cbDD.SelectedValue.ToString() == "7" || cbDD.SelectedValue.ToString() == "8" || cbDD.SelectedValue.ToString() == "9")
                    {
                        days = "0" + cbDD.SelectedValue;
                    }
                    else
                    {
                        days = cbDD.SelectedValue.ToString();
                    }
                    if (cbMM.SelectedValue.ToString() == "1" || cbMM.SelectedValue.ToString() == "2" || cbMM.SelectedValue.ToString() == "3" || cbMM.SelectedValue.ToString() == "4" || cbMM.SelectedValue.ToString() == "5" || cbMM.SelectedValue.ToString() == "6" || cbMM.SelectedValue.ToString() == "7" || cbMM.SelectedValue.ToString() == "8" || cbMM.SelectedValue.ToString() == "9")
                    {
                        months = "0" + cbMM.SelectedValue;
                    }
                    else
                    {
                        months = cbMM.SelectedValue.ToString();
                    }
                    command.Parameters.AddWithValue("@DOB", days + "/" + months + "/" + cbYY.SelectedValue);

                    command.ExecuteNonQuery(); // Executes SQL that does not expect to return a result

                    connection.Close();
                }
                CustMaintenance mainmenu = new CustMaintenance();
                this.Hide();
                mainmenu.Show();
            }
            else
            {
                if (validEmail == false)
                {
                    lblInvalidEmail.Visible = true;
                }
                if (txtPhoneNo.Text.Length != 11)
                {
                    lblInvalidPhone.Visible = true;
                }
                if (txtForename.Text.Any(char.IsDigit) == true)
                {
                    lblInvalidForename.Visible = true;
                }
                if (txtSurname.Text.Any(char.IsDigit) == true)
                {
                    lblInvalidSur.Visible = true;
                }
                if (!validPost.Contains("BT"))
                {
                    lblInvalidPostcode.Visible = true;
                }
            }
        }
        public void PopulateDD()
        {
            string query = "Select * from DD";
            using (connection = new SqlConnection(Global.connectionString))
            using (SqlDataAdapter adaptor = new SqlDataAdapter(query, connection))
            {
                DataTable DD = new DataTable();
                adaptor.Fill(DD);

                cbDD.DisplayMember = "Days";
                cbDD.ValueMember = "Id";
                cbDD.DataSource = DD;
            }
        }
        public void PopulateMM()
        {
            string query = "Select * from MM";
            using (connection = new SqlConnection(Global.connectionString))
            using (SqlDataAdapter adaptor = new SqlDataAdapter(query, connection))
            {
                DataTable MM = new DataTable();
                adaptor.Fill(MM);

                cbMM.DisplayMember = "Months";
                cbMM.ValueMember = "Id";
                cbMM.DataSource = MM;
            }
        }
        public void PopulateYYYY()
        {
            string query = "Select * from YYYY";
            using (connection = new SqlConnection(Global.connectionString))
            using (SqlDataAdapter adaptor = new SqlDataAdapter(query, connection))
            {
                DataTable YYYY = new DataTable();
                adaptor.Fill(YYYY);

                cbYY.DisplayMember = "Years";
                cbYY.ValueMember = "Years";
                cbYY.DataSource = YYYY;
            }
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            ValidateCustomer();
        }
        private void AddCust_Load(object sender, EventArgs e)
        {
            lblInvalidDOB.Visible = false;
            lblInvalidEmail.Visible = false;
            lblInvalidForename.Visible = false;
            lblInvalidSur.Visible = false;
            lblInvalidPhone.Visible = false;
            lblInvalidPostcode.Visible = false;
            PopulateDD();
            PopulateMM();
            PopulateYYYY();
        }

        private void cbDD_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblInvalidPostcode_Click(object sender, EventArgs e)
        {

        }

        private void lblInvalidName_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            CustMaintenance mainmenu = new CustMaintenance();
            this.Hide();
            mainmenu.Show();
        }
    }
}
