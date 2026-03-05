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
            lblInvalidDOB.Visible = false;
            lblInvalidEmail.Visible = false;
            lblInvalidForename.Visible = false;
            lblInvalidSurname.Visible = false;
            lblInvalidPhone.Visible = false;
            lblInvalidPostcode.Visible = false;
            CustomerInfo();
            FillStaffCB();
            cbStaff.SelectedIndex = -1;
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
        public void CustomerInfo()
        {
            txtForename.Text = Global.custoForename;
            txtSurname.Text = Global.custoSurname;
            txtPhoneNo.Text = Global.custoPhoneNo;
            txtEmail.Text = Global.custoEmail;
            txtAddress1.Text = Global.custoAddress1;
            txtAddress2.Text = Global.custoAddress2;
            txtAddress3.Text = Global.custoAddress3;
            txtPostcode.Text = Global.custoPostcode;
            Global.custoDOBLoad = DateTime.Parse(Global.custoDOB);
            string dayString = Global.custoDOBLoad.Day.ToString();
            if (dayString.Length == 1)
            {
                dayString = "0" + dayString;
                Global.custoDOBLoad = new DateTime(Global.custoDOBLoad.Year, Global.custoDOBLoad.Month, int.Parse(dayString));
            }
            string monthString = Global.custoDOBLoad.Month.ToString();
            if (monthString.Length == 1)
            {
                monthString = "0" + monthString;
                Global.custoDOBLoad = new DateTime(Global.custoDOBLoad.Year, int.Parse(monthString), Global.custoDOBLoad.Day);
            }
            cboDD.SelectedItem = dayString;
            cboMM.SelectedItem = monthString;
            cboYY.SelectedItem = Global.custoDOBLoad.Year.ToString();
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            ValidateCustomer();
        }
        public void ValidateCustomer()
        {
            lblInvalidDOB.Visible = false;
            lblInvalidEmail.Visible = false;
            lblInvalidForename.Visible = false;
            lblInvalidSurname.Visible = false;
            lblInvalidPhone.Visible = false;
            lblInvalidPostcode.Visible = false;
            string validPost = "";
            bool validEmail = false;
            string days = "";
            string months = "";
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
            if (txtPhoneNo.Text.Length == 11 && (txtForename.Text.Any(char.IsDigit) == false) && 
                (txtSurname.Text.Any(char.IsDigit) == false) && (validEmail == true) && (cbStaff.SelectedIndex != -1))
            {
                {
                    string query = "UPDATE Customer SET Forename = @Forename, Surname = @Surname, PhoneNo = @PhoneNo, Address1 = @Address1, Address2 = @Address2, Address3 = @Address3, Postcode = @Postcode, DOB = @DOB, Email = @Email, StaffID = @StaffID Where CustID = @CustID";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();

                        command.Parameters.AddWithValue("@Forename", txtForename.Text);
                        command.Parameters.AddWithValue("@Surname", txtSurname.Text);
                        if (cboDD.SelectedItem.ToString() == "1" || cboDD.SelectedItem.ToString() == "2" || cboDD.SelectedItem.ToString() == "3" || cboDD.SelectedItem.ToString() == "4" || cboDD.SelectedItem.ToString() == "5" || cboDD.SelectedItem.ToString() == "6" || cboDD.SelectedItem.ToString() == "7" || cboDD.SelectedItem.ToString() == "8" || cboDD.SelectedItem.ToString() == "9")
                        {
                            days = "0" + cboDD.SelectedItem;
                        }
                        else
                        {
                            days = cboDD.SelectedItem.ToString();
                        }
                        if (cboMM.SelectedItem.ToString() == "1" || cboMM.SelectedItem.ToString() == "2" || cboMM.SelectedItem.ToString() == "3" || cboMM.SelectedItem.ToString() == "4" || cboMM.SelectedItem.ToString() == "5" || cboMM.SelectedItem.ToString() == "6" || cboMM.SelectedItem.ToString() == "7" || cboMM.SelectedItem.ToString() == "8" || cboMM.SelectedItem.ToString() == "9")
                        {
                            months = "0" + cboMM.SelectedItem;
                        }
                        else
                        {
                            months = cboMM.SelectedItem.ToString();
                        }
                        command.Parameters.AddWithValue("@DOB", days + "/" + months + "/" + cboYY.SelectedItem);
                        command.Parameters.AddWithValue("@Address1", txtAddress1.Text);
                        command.Parameters.AddWithValue("@Address2", txtAddress2.Text);
                        command.Parameters.AddWithValue("@Address3", txtAddress3.Text);
                        command.Parameters.AddWithValue("@Postcode", txtPostcode.Text);
                        command.Parameters.AddWithValue("@Email", txtEmail.Text);
                        command.Parameters.AddWithValue("@PhoneNo", txtPhoneNo.Text);
                        command.Parameters.AddWithValue("@CustID", Global.custoID);
                        command.Parameters.AddWithValue("@StaffID", Global.staffID);



                        command.ExecuteNonQuery();

                        connection.Close();
                        MessageBox.Show(txtForename.Text + "" + txtSurname.Text + " updated...", "Customer updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    CustMaintenance mainmenu = new CustMaintenance();
                    this.Hide();
                    mainmenu.Show();
                }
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
                    lblInvalidSurname.Visible = true;
                }
                if (!validPost.Contains("BT"))
                {
                    lblInvalidPostcode.Visible = true;
                }
                if (cbStaff.SelectedIndex == -1)
                {
                    lblInvalidStaff.Visible = true;
                }
            }
        }
        private void lblDOB_Click(object sender, EventArgs e)
        {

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

        private void btnQuit_Click(object sender, EventArgs e)
        {
            CustMaintenance CM1 = new CustMaintenance();
            this.Hide();
            CM1.Show();
        }

        private void txtSurname_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbStaff_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void cboDD_KeyDown(object sender, KeyEventArgs e)
        {
            e.Handled = true;
        }

        private void cboMM_KeyDown(object sender, KeyEventArgs e)
        {
            e.Handled = true;
        }

        private void cboYY_KeyDown(object sender, KeyEventArgs e)
        {
            e.Handled = true;
        }

        private void cboDD_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void cboMM_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void cboYY_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }
    }
}
