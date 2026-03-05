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
    public partial class StaffMaintenance : Form
    {
        SqlConnection connection;
        public StaffMaintenance()
        {
            InitializeComponent();
        }

        private void StaffMaintenance_Load(object sender, EventArgs e)
        {
            lvStaff.View = View.Details;
            lvStaff.GridLines = true;
            lvStaff.FullRowSelect = true;
            lvStaff.Columns.Add("StaffID");
            lvStaff.Columns[0].Width = 0;
            lvStaff.Columns.Add("Forename");
            lvStaff.Columns[1].Width = 130;
            lvStaff.Columns.Add("Surname");
            lvStaff.Columns[2].Width = 130;

            using (SqlConnection connection = new SqlConnection(Global.connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM Staff", connection))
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
                    lvStaff.Items.Add(item);
                }
                connection.Close();
            }
        }
        public void SelectedStaff()
        {
            try
            {
                Global.staffID = lvStaff.SelectedItems[0].SubItems[0].Text;
                Global.staffFName = lvStaff.SelectedItems[0].SubItems[1].Text;
            }
            catch
            {
                Global.invalidStaff = true;
            }
        }

        private void btnAddStaff_Click(object sender, EventArgs e)
        {
            if ((txtForename.Text.All(char.IsLetter) == true && (string.IsNullOrWhiteSpace(txtForename.Text) == false))
                && (txtSurname.Text.All(char.IsLetter) == true && (string.IsNullOrWhiteSpace(txtSurname.Text) == false)))
            {
                string query = "Insert INTO Staff VALUES(@Forename, @Surname)";
                using (connection = new SqlConnection(Global.connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    command.Parameters.AddWithValue("@Forename", txtForename.Text);
                    command.Parameters.AddWithValue("@Surname", txtSurname.Text);
                    command.ExecuteNonQuery();

                    connection.Close();
                }
                MessageBox.Show("New staff created!", "Select pod",
                    
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                StaffMaintenance SM1 = new StaffMaintenance();
                this.Hide();
                SM1.ShowDialog();
                this.Close();
            }
            else
            {
                if (string.IsNullOrWhiteSpace(txtForename.Text))
                {
                    lblInvalidForename.Visible = true;
                }
                if (string.IsNullOrWhiteSpace(txtSurname.Text))
                {
                    lblInvalidSurname.Visible = true;
                }
            }
        }

        private void btnUpdateStaff_Click(object sender, EventArgs e)
        {
            SelectedStaff();
            if (Global.invalidStaff == false)
            {
                if (txtForename.Text.All(char.IsLetter) == true && (string.IsNullOrWhiteSpace(txtForename.Text) == false)
&& txtSurname.Text.All(char.IsLetter) == true && (string.IsNullOrWhiteSpace(txtSurname.Text) == false))
                {
                    {
                        string query = "UPDATE Staff SET Forename = @Forename, Surname = @Surname WHERE StaffID = @StaffID";
                        using (SqlConnection connection = new SqlConnection(Global.connectionString))
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            connection.Open();

                            command.Parameters.AddWithValue("@StaffID", Global.staffID);
                            command.Parameters.AddWithValue("@Forename", txtForename.Text);
                            command.Parameters.AddWithValue("@Surname", txtSurname.Text);

                            command.ExecuteNonQuery();

                            connection.Close();
                            MessageBox.Show("Staff member updated...", " Updated",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        StaffMaintenance SM1 = new StaffMaintenance();
                        this.Hide();
                        SM1.ShowDialog();
                        this.Close();
                    }
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(txtForename.Text))
                    {
                        lblInvalidForename.Visible = true;
                    }
                    if (string.IsNullOrWhiteSpace(txtSurname.Text))
                    {
                        lblInvalidSurname.Visible = true;
                    }
                }
            }
            else
            {
                MessageBox.Show("Must select a staff member to update!", " Error",
    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteStaff_Click(object sender, EventArgs e)
        {
            try
            {
                SelectedStaff();
                {
                    string query = "DELETE FROM Staff WHERE StaffID = @StaffID";
                    using (SqlConnection connection = new SqlConnection(Global.connectionString))
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();
                        command.Parameters.AddWithValue("@StaffID", Global.staffID);

                        command.ExecuteNonQuery();

                        connection.Close();
                        MessageBox.Show("Staff " + Global.staffFName + "" + "deleted...", "Staff deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                }
                StaffMaintenance SM1 = new StaffMaintenance();
                this.Hide();
                SM1.ShowDialog();
                this.Close();
            }
            catch
            {
                MessageBox.Show("Must select a staff member to delete!", "Error",

                MessageBoxButtons.OK, MessageBoxIcon.Error);
                Global.invalidStaff = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MainForm MF1 = new MainForm();
            this.Hide();
            MF1.ShowDialog();
            this.Close();
        }
    }
}
