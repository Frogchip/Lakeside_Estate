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
    public partial class PodMaintenance : Form
    {
        SqlConnection connection;
        public PodMaintenance()
        {
            InitializeComponent();
        }
        public void PodValidation()
        {
            if (Global.selectingpod == true)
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
            else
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
                lvPods.Columns.Add("Limit");
                lvPods.Columns[4].Width = 70;
                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Pods ORDER BY CAST(PodNumber AS INT) ASC", connection))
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
                        subitems[4] = Reader["Limit"].ToString();

                        ListViewItem item = new ListViewItem(subitems);
                        lvPods.Items.Add(item);
                    }
                    connection.Close();
                }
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
                                        Color backgroundColor = Color.FromArgb(255, 192, 192);
                                        removedItem.BackColor = backgroundColor;
                                        lvStandard.Items.Add((ListViewItem)removedItem.Clone());
                                        Global.guestcap = true;
                                    }
                                    else
                                    {
                                        ListViewItem removedItem = lvPods.Items[i];
                                        lvPods.Items.RemoveAt(i);
                                        Color backgroundColor = Color.FromArgb(255, 192, 192);
                                        removedItem.BackColor = backgroundColor;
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
                    if (lvPods.Items[i].SubItems[1].Text == Global.PodNumber.ToString())
                    {
                        if (lvPods.Items[i].SubItems[2].Text == "S")
                        {
                            ListViewItem removedItem = lvPods.Items[i];
                            lvPods.Items.RemoveAt(i);
                            lvStandard.Items.Add((ListViewItem)removedItem.Clone());
                            removedItem.BackColor = Color.Red;
                        }
                        else
                        {
                            ListViewItem removedItem = lvPods.Items[i];
                            lvPods.Items.RemoveAt(i);
                            lvLuxury.Items.Add((ListViewItem)removedItem.Clone());
                            removedItem.BackColor = Color.Red;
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
            if (Global.selectingpod == true)
            {
                ListLoad();
                PodValidation();
                TypeCheck();
                GuestCheck();
            }
            else
            {
                PodValidation();
            }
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
            lvPods.Columns.Add("Limit");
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
                    subitems[4] = Reader["Limit"].ToString();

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
            lvStandard.Columns.Add("Number");
            lvStandard.Columns[1].Width = 70;
            lvStandard.Columns.Add("PodType");
            lvStandard.Columns[2].Width = 70;
            lvStandard.Columns.Add("Price");
            lvStandard.Columns[3].Width = 50;
            lvStandard.Columns.Add("Limit");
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
            lvLuxury.Columns.Add("Number");
            lvLuxury.Columns[1].Width = 70;
            lvLuxury.Columns.Add("PodType");
            lvLuxury.Columns[2].Width = 70;
            lvLuxury.Columns.Add("Price");
            lvLuxury.Columns[3].Width = 50;
            lvLuxury.Columns.Add("Limit");
            lvLuxury.Columns[4].Width = 70;
        }

        public void FindPodNumber()
        {
            string columnName = "PodNumber";

            string query = $"SELECT TOP 1 {columnName} FROM Pods WHERE PodType = @PodType ORDER BY PodNumber DESC";

            using (SqlConnection connection = new SqlConnection(Global.connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();

                command.Parameters.AddWithValue("@PodType", Global.BookingID);

                object lastValue = command.ExecuteScalar();

                if (lastValue != null && lastValue != DBNull.Value)
                {
                    Global.podaddnum = int.Parse(lastValue.ToString());
                }
            }
            //string query = "SELECT PodNumber FROM Pods WHERE PodType = @PodType";
            //using (SqlConnection connection = new SqlConnection(Global.connectionString))
            //{
            //    SqlCommand command = new SqlCommand(query, connection);
            //    connection.Open();
        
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
                string query = "Insert INTO Pods VALUES(@PodNumber, @PodType, @Price, @Limit)";
                using (connection = new SqlConnection(Global.connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    command.Parameters.AddWithValue("@PodNumber", Global.podaddnum);
                    command.Parameters.AddWithValue("@PodType", type);
                    command.Parameters.AddWithValue("@Price", txtPrice.Text);
                    command.Parameters.AddWithValue("@Limit ", cbGuests.SelectedItem);
                    command.ExecuteNonQuery();

                    connection.Close();
                }
                PodMaintenance R1 = new PodMaintenance();
                this.Hide();
                R1.ShowDialog();
                this.Close();
            }
            else
            {
                if (cbStandard.Checked == false && cbLuxury.Checked == false)
                {
                    lblInvalidType.Visible = true;
                }
                if (cbGuests.SelectedItem == null)
                {
                    lblInvalidGuest.Visible = true;
                }
                if (txtPrice.Text.Any(char.IsLetter) == true)
                {
                    lblInvalidPrice.Visible = true;
                }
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
                    string query = "UPDATE Pods SET PodNumber = @PodNumber, PodType = @PodType, Price = @Price, Limit = @Limit Where PodID = @PodID";
                    using (SqlConnection connection = new SqlConnection(Global.connectionString))
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();

                        command.Parameters.AddWithValue("@PodNumber", Global.podnumUpd);
                        command.Parameters.AddWithValue("@PodType", type);
                        command.Parameters.AddWithValue("@Price", txtPrice.Text);
                        command.Parameters.AddWithValue("@Limit", cbGuests.SelectedItem);
                        command.Parameters.AddWithValue("@PodID", Global.podIDUpd);

                        command.ExecuteNonQuery();

                        connection.Close();
                        MessageBox.Show(Global.podnumUpd + " updated...", " updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    CustMaintenance mainmenu = new CustMaintenance();
                    this.Hide();
                    mainmenu.ShowDialog();
                    this.Close();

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
            else
            {
                if (cbStandard.Checked == false && cbLuxury.Checked == false)
                {
                    lblInvalidType.Visible = true;
                }
                if (cbGuests.SelectedItem == null)
                {
                    lblInvalidGuest.Visible = true;
                }
                if (txtPrice.Text.Any(char.IsLetter) == true)
                {
                    lblInvalidPrice.Visible = true;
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
                Global.priceUpd = int.Parse(lvPods.SelectedItems[0].SubItems[3].Text);
                Global.guestsUpd = lvPods.SelectedItems[0].SubItems[4].Text;
                try
                {
                    Global.notesUpd = lvPods.SelectedItems[0].SubItems[5].Text;
                }
                catch
                {

                }
                return;
            }
            catch
            {

            }
            try
            {
                {
                    Global.podIDUpd = lvStandard.SelectedItems[0].SubItems[0].Text;
                    Global.podnumUpd = lvStandard.SelectedItems[0].SubItems[1].Text;
                    Global.podtypeUpd = lvStandard.SelectedItems[0].SubItems[2].Text;
                    Global.priceUpd = int.Parse(lvStandard.SelectedItems[0].SubItems[3].Text);
                    Global.guestsUpd = lvStandard.SelectedItems[0].SubItems[4].Text;
                    Global.invalidLV = true;
                    try
                    {
                        Global.notesUpd = lvStandard.SelectedItems[0].SubItems[5].Text;
                    }
                    catch
                    {

                    }
                }
            }
            catch
            {

            }
            try
            {
                { 
                    Global.podIDUpd = lvLuxury.SelectedItems[0].SubItems[0].Text;
                    Global.podnumUpd = lvLuxury.SelectedItems[0].SubItems[1].Text;
                    Global.podtypeUpd = lvLuxury.SelectedItems[0].SubItems[2].Text;
                    Global.priceUpd = int.Parse(lvLuxury.SelectedItems[0].SubItems[3].Text);
                    Global.guestsUpd = lvLuxury.SelectedItems[0].SubItems[4].Text;
                    Global.invalidLV = true;
                    try
                    {
                        Global.notesUpd = lvLuxury.SelectedItems[0].SubItems[5].Text;
                    }
                    catch
                    {

                    }
                }
            }
            catch
            {

            }
        }
        public void NoBookingClash()
        {
            string query = "SELECT * FROM PodBooking WHERE PodID = @PodID";
            using (SqlConnection connection = new SqlConnection(Global.connectionString))
            {
                using (SqlCommand selectCommand = new SqlCommand(query, connection))
                {
                    connection.Open();
                    selectCommand.Parameters.AddWithValue("@PodID", Global.podIDUpd);
                    using (SqlDataReader reader = selectCommand.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            Global.noclash = false;
                        }
                        else
                        {
                            Global.noclash = true;
                        }
                    }
                }
            }
        }
        public void DeletePod()
        {
            { 
                SelectedCustomer(); // Assuming this method sets up the Global.podIDUpd and Global.podnumUpd

                NoBookingClash();

                if (Global.noclash == true)
                {
                    string deleteQuery = "DELETE FROM Pods WHERE PodID = @PodID";

                    using (SqlConnection connection = new SqlConnection(Global.connectionString))
                    {
                        connection.Open();

                        using (SqlCommand deleteCommand = new SqlCommand(deleteQuery, connection))
                        {
                            deleteCommand.Parameters.AddWithValue("@PodID", Global.podIDUpd);
                            deleteCommand.ExecuteNonQuery();
                        }
                    }

                    // Update the remaining records
                    string selectQuery = "SELECT * FROM Pods";
                    string updateQuery = "UPDATE Pods SET PodNumber = @PodNumber WHERE PodNumber = @podNumUpd";

                    using (SqlConnection connection2 = new SqlConnection(Global.connectionString))
                    {
                        connection2.Open();

                        // Use a DataTable to store the results from the SELECT query
                        DataTable dataTable = new DataTable();

                        using (SqlCommand selectCommand = new SqlCommand(selectQuery, connection2))
                        {
                            using (SqlDataReader reader = selectCommand.ExecuteReader())
                            {
                                // Load the data into the DataTable
                                dataTable.Load(reader);
                            }
                        }

                        // Close the DataReader and perform the update operation
                        foreach (DataRow row in dataTable.Rows)
                        {
                            int podNumber = Convert.ToInt32(row["PodNumber"]);
                            Global.podnumberupdating = podNumber - 1;


                            if (podNumber > int.Parse(Global.podnumUpd))
                            {
                                using (SqlCommand updateCommand = new SqlCommand(updateQuery, connection2))
                                {
                                    updateCommand.Parameters.AddWithValue("@PodNumber", Global.podnumberupdating);
                                    updateCommand.Parameters.AddWithValue("@podNumUpd", podNumber);
                                    updateCommand.ExecuteNonQuery();
                                }
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("You cannot delete a pod with existing bookings!", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            PodMaintenance PM = new PodMaintenance();
            this.Hide();
            PM.ShowDialog();
            this.Close();
        }

        private void btnDeleteCust_Click(object sender, EventArgs e)
        {
            DeletePod();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Global.updating == true)
            {
                Global.updatebook = true;
            }
            SelectedCustomer();
            if (Global.invalidLV != true)
            {
                try
                {
                    this.Hide();
                    PodBooking PB1 = new PodBooking();

    
                    Global.validpod = true;
                    string query = "Select INTO Pods VALUES(@PodID, @Price)";
                    using (connection = new SqlConnection(Global.connectionString))
                    using (SqlCommand command = new SqlCommand(query, connection))
                        PB1.ShowDialog();
                }

                catch

                {

                    MessageBox.Show("Must select a pod", "Select pod",

                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
            }
            else
            {

                MessageBox.Show("Must select an open pod", "Select pod",

                MessageBoxButtons.OK, MessageBoxIcon.Information);
                Global.invalidLV = false;
            }

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Global.updating = false;
            if (Global.selectingpod == true)
            {
                PodBooking PB1 = new PodBooking();
                this.Hide();
                PB1.ShowDialog();
                this.Close();
            }
            else
            {
                MainForm MF1 = new MainForm();
                this.Hide();
                MF1.ShowDialog();
                this.Close();
            }
        }

        private void cbStandard_CheckedChanged(object sender, EventArgs e)
        {
            cbLuxury.Checked = false;
        }

        private void cbLuxury_CheckedChanged(object sender, EventArgs e)
        {
            cbStandard.Checked = false;
        }
    }
}
