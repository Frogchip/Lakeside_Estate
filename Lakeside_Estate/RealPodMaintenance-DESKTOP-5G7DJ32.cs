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
    public partial class RealPodMaintenance : Form
    {
        SqlConnection connection;
        public RealPodMaintenance()
        {
            InitializeComponent();
        }
        public void PodValidation()
        {
            string query = "SELECT StartDate, EndingDate, CustID,  BookingID FROM PodBooking";
            using (SqlConnection connection = new SqlConnection(Global.connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Global.overlap = false;
                            DateTime PodCurrentStart = Global.CurrentStart;
                            DateTime PodCurrentEnd = Global.CurrentEnd;
                            string sdate = reader["StartDate"].ToString();
                            string edate = reader["EndingDate"].ToString();

                            DateTime date1 = DateTime.Parse(sdate);
                            DateTime date2 = DateTime.Parse(edate);

                            string existingStart = reader["StartDate"].ToString();
                            string existingEnd = reader["EndingDate"].ToString();
                            DateTime existingStartDate = DateTime.Parse(existingStart);
                            DateTime existingEndDate = DateTime.Parse(existingEnd);

                            if ((date1 <= PodCurrentEnd && date1 >= PodCurrentStart) || (date2 <= PodCurrentEnd && date2 >= PodCurrentStart))
                            {
                                Global.BookingID = reader["BookingID"].ToString();
                                EliminatePods();
                                Global.overlap = true;
                                if (reader["CustID"].ToString() != Global.custoID)
                                {
                                    break;
                                }
                            }
                        }

                    }
                }
                connection.Close();
            }
        }
        public void GuestCheck()
        {
            string query = "Select * From Pods";
            using (SqlConnection connection = new SqlConnection(Global.connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int occupants = int.Parse(Global.numppl);
                            for (int i = 0; i < lvPods.Items.Count; i++)
                            {
                                if (int.Parse(lvPods.Items[i].SubItems[4].Text) < occupants)
                                {
                                    if (lvPods.Items[i].SubItems[2].Text == "S")
                                    {
                                        ListViewItem removedItem = lvPods.Items[i];
                                        lvPods.Items.RemoveAt(i);
                                        lvStandard.Items.Add((ListViewItem)removedItem.Clone());
                                        Global.guestcap = true;
                                    }
                                    else
                                    {
                                        ListViewItem removedItem = lvPods.Items[i];
                                        lvPods.Items.RemoveAt(i);
                                        lvLuxury.Items.Add((ListViewItem)removedItem.Clone());
                                        Global.guestcap = true;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        public void EliminatePods()
        {
            {
                string selectquery = "Select PodID From PodBooking Where BookingID = @BookingID";

                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                {
                    connection.Open();
                    using (SqlCommand selectCommand = new SqlCommand(selectquery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@BookingID", Global.BookingID);

                        Global.PodID = (int)(selectCommand.ExecuteScalar() as int?);
                    }
                    connection.Close();
                }
                string selectquery2 = "Select PodNumber From Pods Where PodID = @PodID";

                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                {
                    connection.Open();
                    using (SqlCommand selectCommand = new SqlCommand(selectquery2, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@PodID", Global.PodID);

                        object result = selectCommand.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            int.TryParse(result.ToString(), out int podNumber);
                            Global.PodNumber = podNumber;
                        }
                    }
                    connection.Close();
                }
                for (int i = 0; i < lvPods.Items.Count; i++)
                {
                    // Assuming the SubItems[1] (second column) contains the PodNumber
                    if (lvPods.Items[i].SubItems[1].Text == Global.PodNumber.ToString())
                    {
                        if (lvPods.Items[i].SubItems[2].Text == "S")
                        {
                            ListViewItem removedItem = lvPods.Items[i];
                            lvPods.Items.RemoveAt(i);
                            lvStandard.Items.Add((ListViewItem)removedItem.Clone());    
                        }
                        else
                        {
                            ListViewItem removedItem = lvPods.Items[i];
                            lvPods.Items.RemoveAt(i);
                            lvLuxury.Items.Add((ListViewItem)removedItem.Clone());
                        }
                    }
                }
            }
        }
        public void TypeCheck()
        {
            string query = "Select * From Pods";
            using (SqlConnection connection = new SqlConnection(Global.connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            for (int i = 0; i < lvPods.Items.Count; i++)
                            {

                                if (lvPods.Items[i].SubItems[2].Text != Global.typecheck)
                                {
                                    if (Global.typecheck == "L")
                                    {
                                        ListViewItem removedItem = lvPods.Items[i];
                                        lvPods.Items.RemoveAt(i);
                                        lvStandard.Items.Add((ListViewItem)removedItem.Clone());
                                    }
                                    else
                                    {
                                        ListViewItem removedItem = lvPods.Items[i];
                                        lvPods.Items.RemoveAt(i);
                                        lvLuxury.Items.Add((ListViewItem)removedItem.Clone());
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        private void RealPodMaintenance_Load(object sender, EventArgs e)
        {
            ListLoad();
            PodValidation();
            TypeCheck();
            GuestCheck();
        }

        public void ListLoad()
        {
            lvPods.View = View.Details;
            lvPods.GridLines = true;
            lvPods.FullRowSelect = true;
            lvPods.Columns.Add("PodID");
            lvPods.Columns[0].Width = 0;
            lvPods.Columns.Add("Number");
            lvPods.Columns[1].Width = 70;
            lvPods.Columns.Add("PodType");
            lvPods.Columns[2].Width = 70;
            lvPods.Columns.Add("Price");
            lvPods.Columns[3].Width = 50;
            lvPods.Columns.Add("Guests");
            lvPods.Columns[4].Width = 70;
            using (SqlConnection connection = new SqlConnection(Global.connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM Pods", connection))
            {
                connection.Open();
                SqlDataReader Reader = cmd.ExecuteReader();
                String[] subitems = new String[5]; // Assuming there are 5 columns

                while (Reader.Read())
                {
                    subitems[0] = Reader["PodID"].ToString();
                    subitems[1] = Reader["PodNumber"].ToString();
                    subitems[2] = Reader["PodType"].ToString();
                    subitems[3] = Reader["Price"].ToString();
                    subitems[4] = Reader["Guests"].ToString();

                    ListViewItem item = new ListViewItem(subitems);
                    lvPods.Items.Add(item);
                }
                connection.Close();
            }
            lvStandard.View = View.Details;
            lvStandard.GridLines = true;
            lvStandard.FullRowSelect = true;
            lvStandard.Columns.Add("PodID");
            lvStandard.Columns[0].Width = 0;
            lvStandard.Columns.Add("PodNumber");
            lvStandard.Columns[1].Width = 70;
            lvStandard.Columns.Add("PodType");
            lvStandard.Columns[2].Width = 70;
            lvStandard.Columns.Add("Price");
            lvStandard.Columns[3].Width = 50;
            lvStandard.Columns.Add("Guests");
            lvStandard.Columns[4].Width = 70;

            //using (SqlConnection connection = new SqlConnection(Global.connectionString))
            //using (SqlCommand cmd = new SqlCommand("SELECT * FROM Pods WHERE ", connection))
            //{
            //    connection.Open();
            //    SqlDataReader Reader = cmd.ExecuteReader();
            //    String[] subitems = new String[4]; // Assuming there are 12 columns

            //    while (Reader.Read())
            //    {
            //        subitems[0] = Reader["PodID"].ToString();
            //        subitems[1] = Reader["PodNumber"].ToString();
            //        subitems[2] = Reader["PodType"].ToString();
            //        subitems[3] = Reader["Price"].ToString();
            //        subitems[3] = Reader["Guests"].ToString();

            //        ListViewItem item = new ListViewItem(subitems);
            //        lvPods.Items.Add(item);
            //    }
            //    connection.Close();
            //}

            lvLuxury.View = View.Details;
            lvLuxury.GridLines = true;
            lvLuxury.FullRowSelect = true;
            lvLuxury.Columns.Add("PodID");
            lvLuxury.Columns[0].Width = 0;
            lvLuxury.Columns.Add("PodNumber");
            lvLuxury.Columns[1].Width = 70;
            lvLuxury.Columns.Add("PodType");
            lvLuxury.Columns[2].Width = 70;
            lvLuxury.Columns.Add("Price");
            lvLuxury.Columns[3].Width = 50;
            lvLuxury.Columns.Add("Guests");
            lvLuxury.Columns[4].Width = 70;
        }

        private void btnAddCust_Click(object sender, EventArgs e)
        {
            string type = "";
            CollectLastID();
            if ((cbStandard.Checked == true || cbLuxury.Checked == true) && cbGuests.SelectedItem != null && (txtPrice.Text.All(char.IsDigit) == true))
            {
                if (cbStandard.Checked == true)
                {
                    type = "S";
                }
                if (cbLuxury.Checked == true)
                {
                    type = "L";
                }
                Global.podaddnum++;
                string query = "Insert INTO Pods VALUES(@PodNumber, @PodType, @Price, @Guests, @Notes)";
                using (connection = new SqlConnection(Global.connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    command.Parameters.AddWithValue("@PodNumber", Global.podaddnum);
                    command.Parameters.AddWithValue("@PodType", type);
                    command.Parameters.AddWithValue("@Price", txtPrice.Text);
                    command.Parameters.AddWithValue("@Guests", cbGuests.SelectedItem);
                    command.Parameters.AddWithValue("@Notes", "None");
                    command.ExecuteNonQuery();

                    connection.Close();
                }
                RealPodMaintenance R1 = new RealPodMaintenance();
                this.Hide();
                R1.Show();
            }
        }

        public void CollectLastID()
        {
            {
                string columnName = "PodNumber";

                string query = $"SELECT TOP 1 {columnName} FROM Pods ORDER BY PodID DESC";

                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    connection.Open();

                    object lastValue = command.ExecuteScalar();

                    if (lastValue != null && lastValue != DBNull.Value)
                    {
                        Global.podaddnum = int.Parse(lastValue.ToString());
                    }
                }
            }
        }

        private void txtPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnUpdateCust_Click(object sender, EventArgs e)
        {
            string type = "";
            if ((cbStandard.Checked == true || cbLuxury.Checked == true) && cbGuests.SelectedItem != null && (txtPrice.Text.All(char.IsDigit) == true))
            {
                if (cbStandard.Checked == true)
                {
                    type = "S";
                }
                if (cbLuxury.Checked == true)
                {
                    type = "L";
                }
                SelectedCustomer();
                {
                    string query = "UPDATE Pods SET PodNumber = @PodNumber, PodType = @PodType, Price = @Price, Guests = @Guests, Notes = @Notes Where PodID = @PodID";
                    using (SqlConnection connection = new SqlConnection(Global.connectionString))
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();

                        command.Parameters.AddWithValue("@PodNumber", Global.podnumUpd);
                        command.Parameters.AddWithValue("@PodType", type);
                        command.Parameters.AddWithValue("@Price", txtPrice.Text);
                        command.Parameters.AddWithValue("@Guests", cbGuests.SelectedItem);
                        command.Parameters.AddWithValue("@Notes", "None");
                        command.Parameters.AddWithValue("@PodID", Global.podIDUpd);

                        command.ExecuteNonQuery();

                        connection.Close();
                        MessageBox.Show(Global.podnumUpd + " updated...", " updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    CustMaintenance mainmenu = new CustMaintenance();
                    this.Hide();
                    mainmenu.Show();

                    //    try
                    //{
                    //}

                    //catch

                    //{

                    //    MessageBox.Show("Must select a pod to update", "Select pod",

                    //    MessageBoxButtons.OK, MessageBoxIcon.Information);

                    //}

                }
            }
        }
        private void SelectedCustomer()
        {
            try
            {
                Global.podIDUpd = lvPods.SelectedItems[0].SubItems[0].Text;
                Global.podnumUpd = lvPods.SelectedItems[0].SubItems[1].Text;
                Global.podtypeUpd = lvPods.SelectedItems[0].SubItems[2].Text;
                Global.priceUpd = lvPods.SelectedItems[0].SubItems[3].Text;
                Global.guestsUpd = lvPods.SelectedItems[0].SubItems[4].Text;
                try
                {
                    Global.notesUpd = lvPods.SelectedItems[0].SubItems[5].Text;
                }
                catch
                {

                }
            }
            catch
            {

            }
            try
            {
                Global.podIDUpd = lvStandard.SelectedItems[0].SubItems[0].Text;
                Global.podnumUpd = lvStandard.SelectedItems[0].SubItems[1].Text;
                Global.podtypeUpd = lvStandard.SelectedItems[0].SubItems[2].Text;
                Global.priceUpd = lvStandard.SelectedItems[0].SubItems[3].Text;
                Global.guestsUpd = lvStandard.SelectedItems[0].SubItems[4].Text;
                try
                {
                    Global.notesUpd = lvStandard.SelectedItems[0].SubItems[5].Text;
                }
                catch
                {

                }
            }
            catch
            {

            }
            try
            {
                Global.podIDUpd = lvLuxury.SelectedItems[0].SubItems[0].Text;
                Global.podnumUpd = lvLuxury.SelectedItems[0].SubItems[1].Text;
                Global.podtypeUpd = lvLuxury.SelectedItems[0].SubItems[2].Text;
                Global.priceUpd = lvLuxury.SelectedItems[0].SubItems[3].Text;
                Global.guestsUpd = lvLuxury.SelectedItems[0].SubItems[4].Text;
                try
                {
                    Global.notesUpd = lvLuxury.SelectedItems[0].SubItems[5].Text;
                }
                catch
                {

                }
            }
            catch
            {

            }
        }
        public void DeletePod()
        {
            try
            {
                SelectedCustomer();
                {
                    string query = "DELETE FROM Pods WHERE PodID = @PodID";
                    using (SqlConnection connection = new SqlConnection(Global.connectionString))
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();
                        command.Parameters.AddWithValue("@PodID", Global.podIDUpd);

                        command.ExecuteNonQuery();

                        connection.Close();
                        MessageBox.Show("Pod" + Global.podnumUpd + " deleted...", "Customer deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                CustMaintenance mainmenu = new CustMaintenance();
                this.Hide();
                mainmenu.Show();
            }
            catch
            {
                MessageBox.Show("Must select a pod to delete", "Select pod",

                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDeleteCust_Click(object sender, EventArgs e)
        {
            DeletePod();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                PodBooking PB1 = new PodBooking();

                SelectedCustomer();
                Global.validpod = true;
                string query = "Select INTO Pods VALUES(@PodID)";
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

        private void btnBack_Click(object sender, EventArgs e)
        {
            CustMaintenance CM1 = new CustMaintenance();
            this.Hide();
            CM1.Show();
        }
    }
}
