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
            cbDD.KeyDown += cbDD_KeyDown;
            cbMM.KeyDown += cbMM_KeyDown;
            cbYY.KeyDown += cbYY_KeyDown;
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
            //lblInvalidDOB.Visible = false;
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
            if ((txtPhoneNo.Text.Length == 11 && !string.IsNullOrWhiteSpace(txtPhoneNo.Text))
                && (!txtForename.Text.Any(char.IsDigit) && !string.IsNullOrWhiteSpace(txtForename.Text))
                && (!txtSurname.Text.Any(char.IsDigit) && !string.IsNullOrWhiteSpace(txtSurname.Text))
                && validEmail && validPost.Contains("BT")
                && !string.IsNullOrWhiteSpace(cbDD.Text) && !string.IsNullOrWhiteSpace(cbMM.Text)
                && !string.IsNullOrWhiteSpace(cbYY.Text))
            {
                string query = "INSERT INTO Customer (Forename, Surname, DOB, Address1, Address2, Address3, Postcode, Email, PhoneNo, StaffID) VALUES (@Forename, @Surname, @DOB, @Address1, @Address2, @Address3, @Postcode, @Email, @PhoneNo, @StaffID)";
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
                    if (cbDD.SelectedItem.ToString() == "1" || cbDD.SelectedItem.ToString() == "2" || cbDD.SelectedItem.ToString() == "3" || cbDD.SelectedItem.ToString() == "4" || cbDD.SelectedItem.ToString() == "5" || cbDD.SelectedItem.ToString() == "6" || cbDD.SelectedItem.ToString() == "7" || cbDD.SelectedItem.ToString() == "8" || cbDD.SelectedItem.ToString() == "9")
                    {
                        days = "0" + cbDD.SelectedItem;
                    }
                    else
                    {
                        days = cbDD.SelectedItem.ToString();
                    }
                    if (cbMM.SelectedItem.ToString() == "1" || cbMM.SelectedItem.ToString() == "2" || cbMM.SelectedItem.ToString() == "3" || cbMM.SelectedItem.ToString() == "4" || cbMM.SelectedItem.ToString() == "5" || cbMM.SelectedItem.ToString() == "6" || cbMM.SelectedItem.ToString() == "7" || cbMM.SelectedItem.ToString() == "8" || cbMM.SelectedItem.ToString() == "9")
                    {
                        months = "0" + cbMM.SelectedItem;
                    }
                    else
                    {
                        months = cbMM.SelectedItem.ToString();
                    }
                    command.Parameters.AddWithValue("@DOB", days + "/" + months + "/" + cbYY.SelectedItem);
                    command.Parameters.AddWithValue("@StaffID", Global.staffID);

                    command.ExecuteNonQuery(); // Executes SQL that does not expect to return a result

                    connection.Close();
                }
                CustMaintenance CM1 = new CustMaintenance();
                this.Hide();
                CM1.ShowDialog();
                this.Close();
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

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            ValidateCustomer();
        }
        private void AddCust_Load(object sender, EventArgs e)
        {
            FillStaffCB();
            cbStaff.SelectedIndex = -1;
            lblInvalidEmail.Visible = false;
            lblInvalidForename.Visible = false;
            lblInvalidSur.Visible = false;
            lblInvalidPhone.Visible = false;
            lblInvalidPostcode.Visible = false;
        }

        public void FillStaffCB()
        {
            {
                Global.isFilling = true;
                string query = "SELECT Forename, Surname FROM Staff";

                // Create a SqlConnection
                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                {
                    // Create a SqlDataAdapter
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        // Create a DataTable to hold the data
                        DataTable dataTable = new DataTable();

                        // Fill the DataTable with data from the database
                        adapter.Fill(dataTable);

                        // Set the DataTable as the data source for the ComboBox
                        cbStaff.DataSource = dataTable;

                        // Set the DisplayMember to the column you want to display in the ComboBox
                        cbStaff.DisplayMember = "Surname";

                        // Set the ValueMember to the column you want to use as the underlying value
                        cbStaff.ValueMember = "Surname";
                    }
                }
                Global.isFilling = false;
            }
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
            CustMaintenance CM1 = new CustMaintenance();
            this.Hide();
            CM1.ShowDialog();
            this.Close();
        }

        private void txtAddress1_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbDD_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void cbMM_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void cbYY_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void cbStaff_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbStaff.SelectedIndex != -1 && (Global.isFilling == false))
            {
                string query = "SELECT StaffID FROM Staff WHERE Surname = @Surname";
                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                {
                    using (SqlCommand selectCommand = new SqlCommand(query, connection))
                    {
                        connection.Open();
                        string staffmember = cbStaff.SelectedValue.ToString();
                        selectCommand.Parameters.AddWithValue("@Surname", staffmember);
                        using (SqlDataReader reader = selectCommand.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Extract the primary key value
                                int StaffID = reader.GetInt32(0);
                                Global.staffID = StaffID.ToString();
                            }
                        }
                        connection.Close();
                    }
                }
            }
        }

        private void cbDD_KeyDown(object sender, KeyEventArgs e)
        {
            e.Handled = true;
        }

        private void cbMM_KeyDown(object sender, KeyEventArgs e)
        {
            e.Handled = true;
        }

        private void cbYY_KeyDown(object sender, KeyEventArgs e)
        {
            e.Handled = true;
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
    }
}
