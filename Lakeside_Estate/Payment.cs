using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Globalization;
using System.Configuration;
using System.Text.RegularExpressions;

namespace Lakeside_Estate
{
    public partial class Payment : Form
    {
        SqlConnection connection;
        public Payment()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ValidateCardInfo();
        }

        public void ValidateCardInfo()
        {
            CollectLastCardNum();
            if (cbCusDeposit.Checked == true)
            {
                if (int.Parse(txtAmount.Text) >= (Global.remaincost / 2))
                {
                    CardInsert();
                }
                else
                {
                    lblCusDepo.Visible = true;
                }
            }
            else
            {
                CardInsert();
            }
        }
        public void CardInsert()
        {
            if (cbCard.SelectedItem == null)
            {
                string query = "INSERT INTO CardInfo (Cardholder, CardNumber, ExpiryDate, CVV, CardUsed) " +
    "VALUES (@Cardholder, @CardNumber, @ExpiryDate, @CVV, @CardUsed)";
                string cardname = txtName.Text.Substring(0, 4);
                string num1 = txtNum1.Text;
                string num2 = txtNum2.Text;
                string num3 = txtNum3.Text;
                string num4 = txtNum4.Text;
                string cardnumber = num1 + " " + num2 + " " + num3 + " " + num4 + " ";
                if (cardname.Contains("Mr") == true || cardname.Contains("mr") == true 
                    ||  cardname.Contains("Mrs") == true || cardname.Contains("mrs") == true ||
                    cardname.Contains("Ms") == true || cardname.Contains("ms") == true ||
                    cardname.Contains("Miss") == true || cardname.Contains("miss") == true)
                {
                    if ((num1.Any(char.IsLetter) == false) && (num1 != null) && (num1.Length == 4) && (num2.Any(char.IsLetter)
                    == false) && (num2 != null) && (num2.Length == 4) && num3.Any(char.IsLetter) == false && (num3 != null) && (num3.Length == 4) && num4.Any(char.IsLetter) == false && (num4 != null) && (num4.Length == 4) && (txtCVV.Text.Any(char.IsLetter) == false))
                    {
                        using (connection = new SqlConnection(Global.connectionString))
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            connection.Open();
                            command.Parameters.AddWithValue("@Cardholder", txtName.Text);
                            command.Parameters.AddWithValue("@CardNumber", cardnumber);
                            command.Parameters.AddWithValue("@ExpiryDate", cbMM.SelectedItem + "/" + cbYY.SelectedItem);
                            command.Parameters.AddWithValue("@CVV", txtCVV.Text);
                            command.Parameters.AddWithValue("@CardUsed", Global.cardnum);


                            command.ExecuteNonQuery();

                            connection.Close();
                        }
                    }
                    string selectquery = "Select CardID From CardInfo Where CardNumber = @CardNumber";
                    using (SqlConnection connection = new SqlConnection(Global.connectionString))
                    {
                        using (SqlCommand selectCommand = new SqlCommand(selectquery, connection))
                        {
                            connection.Open();
                            selectCommand.Parameters.AddWithValue("@CardNumber", cardnumber);
                            using (SqlDataReader reader = selectCommand.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    // Extract the primary key value
                                    int cardID = reader.GetInt32(0);
                                    Global.cardID = cardID.ToString();
                                    ValidatePayment();
                                }
                            }
                            connection.Close();
                        }
                    }
                    string newprov = "0";
                    string updatequery = "UPDATE PodBooking SET Provisional = @Provisional WHERE BookingID = @BookingID";
                    using (SqlConnection connection = new SqlConnection(Global.connectionString))
                    using (SqlCommand updatecommand = new SqlCommand(updatequery, connection))
                    {
                        connection.Open();

                        updatecommand.Parameters.AddWithValue("@Provisional", newprov);
                        updatecommand.Parameters.AddWithValue("@BookingID", Global.bookID);

                        updatecommand.ExecuteNonQuery();
                        connection.Close();
                    }
                    Global.totalcost = 0;
                    //SortBookNum();
                    Paylist PL1 = new Paylist();
                    this.Hide();
                    PL1.ShowDialog();
                    this.Close();
                }
                else
                {
                    if ((cardname.Contains("Mr") == false) && (cardname.Contains("Mrs") == false) && (cardname.Contains("Ms") == false) && (cardname.Contains("Miss") == false))
                    {
                        lblInvalidName.Visible = true;
                    }
                    if (txtCVV.Text.Any(char.IsLetter) == true || txtCVV.Text.Length != 3)
                    {
                        lblInvalidCVV.Visible = true;
                    }
                    if (txtNum1.Text.Any(char.IsLetter) == true || txtNum1.Text.Length != 4 || txtNum2.Text.Any(char.IsLetter) == true || txtNum2.Text.Length != 4 
                        || txtNum3.Text.Any(char.IsLetter) == true || txtNum3.Text.Length != 4 || txtNum4.Text.Any(char.IsLetter) == true || txtNum4.Text.Length != 4)
                    {
                        lblInvalidNum.Visible = true;
                    }
                    if (cbMM.SelectedIndex == -1 || cbYY.SelectedIndex == -1)
                    {
                        lblInvalidDate.Visible = true;
                    }
                }
            }
            else
            {
                Global.cardnum = int.Parse(cbCard.SelectedItem.ToString());
                string query = "SELECT CardID FROM CardInfo WHERE CardUsed = @CardUsed";
                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                {
                    using (SqlCommand selectCommand = new SqlCommand(query, connection))
                    {
                        connection.Open();
                        selectCommand.Parameters.AddWithValue("@CardUsed", Global.cardnum);
                        using (SqlDataReader reader = selectCommand.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Extract the primary key value
                                int CardID = reader.GetInt32(0);
                                Global.cardID = CardID.ToString();
                            }
                        }
                        connection.Close();
                    }
                }
                ValidatePayment();
                Paylist PL1 = new Paylist();
                this.Hide();
                PL1.ShowDialog();
                this.Close();
            }
        }
        public void ValidatePayment()
        {
            InsertBookIDPayment();
            if (cbMinDepos.Checked == true)
            {
                Global.amount = Global.totalcost / 2;
            }
            if (cbCusDeposit.Checked == true)
            {
                Global.amount = int.Parse(txtAmount.Text);
            }
            string query = "INSERT INTO Payment (PaymentDate, BookingNumber, PaymentNumber, CardID, AmountPaid, " +
                "BookingID) VALUES (@PaymentDate, @BookingNumber, @PaymentNumber, @CardID, @AmountPaid, @BookingID)";
            //else
            //{
            //    int oldpaynum = Global.paynum - 1;
            //    string query2 = "SELECT RemainingCost FROM PodBooking WHERE BookingNumber = @BookingNumber AND PaymentNumber = @PaymentNumber";

            //    using (SqlConnection connection = new SqlConnection(Global.connectionString))
            //    {
            //        SqlCommand command = new SqlCommand(query2, connection);
            //        connection.Open();
            //        command.Parameters.AddWithValue("@BookingNumber", Global.booknum);
            //        command.Parameters.AddWithValue("@PaymentNumber", oldpaynum);

            //        object remaincost = command.ExecuteScalar();
            //        float origremain = int.Parse(remaincost.ToString());
            //        Global.amount = origremain;

            //        if (remaincost != null && remaincost != DBNull.Value)
            //        {
            //            remain = int.Parse(remaincost.ToString()) - Global.amount;
            //        }
            //    }
            //}
            if (Global.remaincost <= Global.amount)
            {
                Global.amount = Global.remaincost;
                DiscountCheck();
                if (Global.discount != 0)
                {
                    Global.amount = Global.amount - (Global.amount * (1 - (Global.discount / 100)));
                }
            }
            DateTime currentdate = DateTime.Now;
            string formattedDate = currentdate.ToString("dd/MM/yy");
            using (connection = new SqlConnection(Global.connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();
                command.Parameters.AddWithValue("@PaymentDate", formattedDate);
                command.Parameters.AddWithValue("@BookingNumber", Global.booknum);
                command.Parameters.AddWithValue("@PaymentNumber", Global.paynum);
                command.Parameters.AddWithValue("@CardID", Global.cardID);
                command.Parameters.AddWithValue("@AmountPaid", Global.amount);
                command.Parameters.AddWithValue("@BookingID", Global.bookID);

                command.ExecuteNonQuery();

                connection.Close();
                if (Global.newpayment == true)
                {
                    CustIDPayment();
                    InsertCardIDPodBook();
                }
                else
                {
                    CustIDPayment();
                }
            }
            string selectquery = "Select PayID From Payment Where BookingNumber = @BookingNumber and PaymentNumber = @PaymentNumber";
            using (SqlConnection connection = new SqlConnection(Global.connectionString))
            {
                using (SqlCommand selectCommand = new SqlCommand(selectquery, connection))
                {
                    connection.Open();
                    selectCommand.Parameters.AddWithValue("@BookingNumber", Global.booknum);
                    selectCommand.Parameters.AddWithValue("@PaymentNumber", Global.paynum);
                    using (SqlDataReader reader = selectCommand.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Extract the primary key value
                            int PayID = reader.GetInt32(0);
                            Global.payID = PayID.ToString();
                        }
                    }
                    connection.Close();
                }
            }
        }
        public void DiscountCheck()
        {
            string query = "SELECT StartDate FROM PodBooking WHERE BookingID = @BookingID";
            using (SqlConnection connection = new SqlConnection(Global.connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@BookingID", Global.bookID);
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        // Get the date from the database
                        DateTime startdate = DateTime.ParseExact("31/01/2024", "dd/mm/yyyy", CultureInfo.InvariantCulture);
                        DateTime datecheck = startdate.AddMonths(6);
                        if (datecheck < DateTime.Now)
                        {
                            Global.discount = 3;
                        }
                    }
                }
            }
            string custQuery = "SELECT CustID FROM Payment WHERE BookingID = @BookingID";
            using (SqlConnection connection = new SqlConnection(Global.connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand(custQuery, connection);
                command.Parameters.AddWithValue("@BookingID", Global.bookID);
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        int cid = reader.GetInt32(0);
                        Global.custID = cid.ToString();
                    }
                }
            }
            string selectQuery = "SELECT CustID FROM Payment WHERE BookingID <> @BookingID";
            using (SqlConnection connection = new SqlConnection(Global.connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand(selectQuery, connection);
                command.Parameters.AddWithValue("@BookingID", Global.bookID);
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    int customerid = int.Parse(Global.custID);
                    while (reader.Read())
                    {
                        if (reader.GetInt32(0) == customerid)
                        {
                            Global.discount = Global.discount + 2;
                            break;
                        }
                    }
                }
            }
            
        }
        public void FindRemainingCost()
        {
            Global.remaincost = 0;
            string selectQuery = "SELECT AmountPaid FROM Payment WHERE BookingNumber = @BookingNumber";
            using (SqlConnection connection = new SqlConnection(Global.connectionString))
            {
                SqlCommand command = new SqlCommand(selectQuery, connection);
                connection.Open();
                command.Parameters.AddWithValue("@BookingNumber", Global.booknum);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Global.remaincost = Global.remaincost + Convert.ToSingle(reader.GetDouble(0));
                    }
                }
                connection.Close();
                try
                {
                    string tcquery = "SELECT TotalCost FROM PodBooking WHERE BookingID = @BookingID";
                    using (SqlConnection connection2 = new SqlConnection(Global.connectionString))
                    {
                        using (SqlCommand selectCommand = new SqlCommand(tcquery, connection2))
                        {
                            connection2.Open();
                            selectCommand.Parameters.AddWithValue("@BookingID", Global.bookID);
                            using (SqlDataReader reader = selectCommand.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    float TotalCost = Convert.ToSingle(reader.GetDouble(0));
                                    Global.remaincost = TotalCost - Global.remaincost;
                                }
                            }
                            connection2.Close();
                        }
                    }
                    connection.Close();
                    lblNumCost.Text = Global.remaincost.ToString();
                }
                catch
                {

                }
            }
        }
        public void InsertCardIDPodBook()
        {
            try
            {
                string query = "UPDATE PodBooking SET CardID = @CardID WHERE BookingID = @BookingID";
                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    command.Parameters.AddWithValue("@CardID", Global.cardID);
                    command.Parameters.AddWithValue("@BookingID", Global.bookID);

                    command.ExecuteNonQuery();

                    connection.Close();
                }
            }
            catch
            {

            }
        }
        public void InsertBookIDPayment()
        {
            try
            {
                string selectQuery = "SELECT BookingID FROM Payment WHERE BookingNumber = @BookingNumber";

                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                {
                    connection.Open();

                    using (SqlCommand selectCommand = new SqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@BookingNumber", cbBookNum.SelectedItem);
                        object selectedBookIDObj = selectCommand.ExecuteScalar();

                        if (selectedBookIDObj != null && selectedBookIDObj != DBNull.Value)
                        {
                            int selectedBookID = Convert.ToInt32(selectedBookIDObj);

                            Global.bookID = selectedBookID.ToString();
                        }
                    }
                }
            }
            catch
            {

            }
        }
        public void CustIDPayment()
        {
            string selectQuery = "SELECT CustID FROM PodBooking  WHERE BookingID = @BookingID";
            string updateQuery = "UPDATE Payment SET CustID = @CustID WHERE BookingID = @BookingID";

            using (SqlConnection connection = new SqlConnection(Global.connectionString))
            {
                connection.Open();

                using (SqlCommand selectCommand = new SqlCommand(selectQuery, connection))
                {
                    selectCommand.Parameters.AddWithValue("@BookingID", Global.bookID);
                    object selectedCustIDObj = selectCommand.ExecuteScalar();

                    if (selectedCustIDObj != null && selectedCustIDObj != DBNull.Value)
                    {
                        int selectedCustID = Convert.ToInt32(selectedCustIDObj);

                        Global.custID = selectedCustID.ToString();

                        using (SqlCommand updateCommand = new SqlCommand(updateQuery, connection))
                        {
                            updateCommand.Parameters.AddWithValue("@CustID", Global.custID);
                            updateCommand.Parameters.AddWithValue("@BookingID", Global.bookID);

                            updateCommand.ExecuteNonQuery();

                            connection.Close();
                        }
                    }
                }
            }
        }
        public void CollectLastCardNum()
        {
            {
                string columnName = "CardUsed";

                string query = $"SELECT TOP 1 {columnName} FROM CardInfo ORDER BY CardID DESC";

                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    connection.Open();

                    object lastValue = command.ExecuteScalar();

                    if (lastValue != null && lastValue != DBNull.Value)
                    {
                        Global.cardnum = int.Parse(lastValue.ToString()) + 1;
                    }
                    else
                    {
                        Global.cardnum = 1;
                    }
                }
            }
        }
        public void CollectLastBookNum()
        {
            {
                string columnName = "BookingNumber";

                string query = $"SELECT TOP 1 {columnName} FROM Payment ORDER BY PayID DESC";

                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    connection.Open();

                    object lastValue = command.ExecuteScalar();

                    if (lastValue != null && lastValue != DBNull.Value)
                    {
                        Global.booknum = int.Parse(lastValue.ToString()) + 1;
                    }
                    else
                    {
                        Global.booknum = 1;
                    }
                }
            }
        }
        public void CollectLastPayNum()
        {
            {
                string columnName = "PaymentNumber";

                string query = $"SELECT TOP 1 {columnName} FROM Payment WHERE BookingNumber = @BookingNumber ORDER BY PaymentNumber DESC";

                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    connection.Open();
                    command.Parameters.AddWithValue("@BookingNumber", Global.booknum);
                    
                    object lastValue = command.ExecuteScalar();

                    if (lastValue != null && lastValue != DBNull.Value)
                    {
                        Global.paynum = int.Parse(lastValue.ToString()) + 1;
                    }
                    else
                    {
                        Global.paynum = 1;
                    }
                }
            }
        }
        private void Payment_Load(object sender, EventArgs e)
        {
            cbBookNum.SelectedItem = null;
            cbCard.SelectedItem = null;
            lblNumCost.Text = "0";
            CardCB();
            if (Global.newpayment == true)
            {
                CollectLastBookNum();
                Global.paynum = 1;
                string remain = Global.totalcost.ToString();
                lblNumCost.Text = "£" + remain;
            }
            else
            {
                lblBookNum.Visible = true;
                cbBookNum.Visible = true;
                BookingNumCB();
                CollectLastPayNum();
            }
            if (Global.newpayment == false)
            {
                FindRemainingCost();
            }
            else
            {
                lblNumCost.Text = Global.totalcost.ToString();
                Global.remaincost = Global.totalcost;
            }
            if (Global.nonpayment == true)
            {
                CreateNonPayment();
            }
        }
        public void CreateNonPayment()
        {
            string query = "INSERT INTO Payment (PaymentDate, BookingNumber, PaymentNumber, AmountPaid, BookingID) " +
                "VALUES (@PaymentDate, @BookingNumber, @PaymentNumber, @AmountPaid, @BookingID)";
            Global.amount = 0;
            DateTime currentdate = DateTime.Now;
            string formattedDate = currentdate.ToString("dd/MM/yy");
            using (connection = new SqlConnection(Global.connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();
                command.Parameters.AddWithValue("@PaymentDate", formattedDate);
                command.Parameters.AddWithValue("@BookingNumber", Global.booknum);
                command.Parameters.AddWithValue("@PaymentNumber", Global.paynum);
                command.Parameters.AddWithValue("@AmountPaid", Global.amount);
                command.Parameters.AddWithValue("@BookingID", Global.bookID);

                command.ExecuteNonQuery();

                connection.Close();
                if (Global.newpayment == true)
                {
                    CustIDPayment();
                    InsertCardIDPodBook();
                }
                else
                {
                    CustIDPayment();
                    InsertBookIDPayment();
                }
                Close();
                Global.newpayment = false;
                Global.nonpayment = false;
                Paylist PL1 = new Paylist();
                this.Hide();
                PL1.ShowDialog();
                this.Close();
            }
        }
        public void BookingNumCB()
        {
            cbBookNum.Visible = true;
            lblBookNum.Visible = true;
            string query = "SELECT DISTINCT BookingNumber FROM Payment";

            using (SqlConnection connection = new SqlConnection(Global.connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();

                // Create a SqlDataReader to retrieve data
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    // Create a HashSet to store unique BookingNumbers
                    HashSet<string> bookingNumbersSet = new HashSet<string>();

                    // Loop through the results and add unique BookingNumbers to the HashSet
                    while (reader.Read())
                    {
                        string bookingNumber = reader["BookingNumber"].ToString();
                        bookingNumbersSet.Add(bookingNumber);
                    }

                    // Convert the HashSet to a list to set as the DataSource for the CheckedListBox
                    List<string> uniqueBookingNumbers = new List<string>(bookingNumbersSet);
                    cbBookNum.DataSource = uniqueBookingNumbers;
                }
            }
        }
        public void CardCB()
        {
            try
            {
                cbCard.Visible = true;
                lblCardNum.Visible = true;
                string query = "SELECT DISTINCT CardUsed FROM CardInfo";

                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    connection.Open();

                    // Create a SqlDataReader to retrieve data
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        // Create a HashSet to store unique Cards
                        HashSet<string> cardNumbersSet = new HashSet<string>();

                        // Loop through the results and add unique Cards to the HashSet
                        while (reader.Read())
                        {
                            string cardNumber = reader["CardUsed"].ToString();
                            cardNumbersSet.Add(cardNumber);
                        }

                        // Convert the HashSet to a list to set as the DataSource for the CheckedListBox
                        List<string> uniqueCardNumbers = new List<string>(cardNumbersSet);
                        cbCard.DataSource = uniqueCardNumbers;
                    }
                }
            }
            catch
            {

            }
        }
        private void txtNum_TextChanged(object sender, EventArgs e)
        {
            int characterLimit = 4;

            TextBox textBox = (TextBox)sender;

            if (textBox.Text.Length > characterLimit)
            {
                textBox.Text = textBox.Text.Substring(0, characterLimit);

                textBox.SelectionStart = characterLimit;
                textBox.SelectionLength = 0;
            }

        }

        private void txtNum2_TextChanged(object sender, EventArgs e)
        {
            int characterLimit = 4;

            TextBox textBox = (TextBox)sender;

            if (textBox.Text.Length > characterLimit)
            {
                textBox.Text = textBox.Text.Substring(0, characterLimit);

                textBox.SelectionStart = characterLimit;
                textBox.SelectionLength = 0;
            }
        }

        private void txtNum3_TextChanged(object sender, EventArgs e)
        {
            int characterLimit = 4;

            TextBox textBox = (TextBox)sender;

            if (textBox.Text.Length > characterLimit)
            {
                textBox.Text = textBox.Text.Substring(0, characterLimit);

                textBox.SelectionStart = characterLimit;
                textBox.SelectionLength = 0;
            }
        }

        private void txtNum4_TextChanged(object sender, EventArgs e)
        {
            int characterLimit = 4;

            TextBox textBox = (TextBox)sender;

            if (textBox.Text.Length > characterLimit)
            {
                textBox.Text = textBox.Text.Substring(0, characterLimit);

                textBox.SelectionStart = characterLimit;
                textBox.SelectionLength = 0;
            }
        }

        private void txtCVV_TextChanged(object sender, EventArgs e)
        {
            int characterLimit = 3;

            TextBox textBox = (TextBox)sender;

            if (textBox.Text.Length > characterLimit)
            {
                textBox.Text = textBox.Text.Substring(0, characterLimit);

                textBox.SelectionStart = characterLimit;
                textBox.SelectionLength = 0;
            }
        }

        private void cbMinDepos_CheckedChanged(object sender, EventArgs e)
        {
            if (cbMinDepos.Checked == true)
            {
                cbCusDeposit.Checked = false;
                txtAmount.Visible = false;
            }
        }

        private void cbCusDeposit_CheckedChanged(object sender, EventArgs e)
        {
            if (cbCusDeposit.Checked == true)
            {
                cbMinDepos.Checked = false;
                txtAmount.Visible = true;
            }
        }

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {
            int characterLimit = 5;

            TextBox textBox = (TextBox)sender;

            if (textBox.Text.Length > characterLimit)   
            {
                textBox.Text = textBox.Text.Substring(0, characterLimit);

                textBox.SelectionStart = characterLimit;
                textBox.SelectionLength = 0;
            }
            if (txtAmount.Text != null && txtAmount.Text.Length > 2)
            {
                btnSubmit.Enabled = true;
            }
        }

        private void cbBookNum_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // Check if SelectedValue is not null
                if (cbBookNum.SelectedValue != null)
                {
                    string selectedValueAsString = cbBookNum.SelectedValue.ToString();

                    if (int.TryParse(selectedValueAsString, out int parsedValue))
                    {
                        Global.booknum = parsedValue;
                    }
                }
            }
            catch
            {

            }

            if (cbBookNum.SelectedItem != null)
            {
                string query = "SELECT BookingID FROM Payment WHERE BookingNumber = @BookingNumber";
                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                {
                    using (SqlCommand selectCommand = new SqlCommand(query, connection))
                    {
                        connection.Open();

                        // Check if cbBookNum.SelectedItem is not null before using it
                        if (cbBookNum.SelectedItem != null)
                        {
                            selectCommand.Parameters.AddWithValue("@BookingNumber", Global.booknum);
                            using (SqlDataReader reader = selectCommand.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    // Extract the primary key value
                                    int BookID = reader.GetInt32(0);
                                    Global.bookID = BookID.ToString();
                                }
                            }
                        }

                        connection.Close();
                    }
                }
                FindRemainingCost();
            }
        }

        private void txtNum1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Ignore the key press
            }

            // Allow only one decimal point
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true; // Ignore the key press
            }
        }

        private void txtNum2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Ignore the key press
            }

            // Allow only one decimal point
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true; // Ignore the key press
            }
        }

        private void txtNum3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Ignore the key press
            }

            // Allow only one decimal point
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true; // Ignore the key press
            }
        }

        private void txtNum4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Ignore the key press
            }

            // Allow only one decimal point
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true; // Ignore the key press
            }
        }

        private void txtCVV_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Ignore the key press
            }

            // Allow only one decimal point
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true; // Ignore the key press
            }
        }

        private void txtAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Ignore the key press
            }

            // Allow only one decimal point
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true; // Ignore the key press
            }
        }

        private void cbCard_SelectedIndexChanged(object sender, EventArgs e)
        {
            Global.cardnum = cbCard.SelectedIndex + 1;
            if (cbCard.SelectedIndex != -1)
            {
                try
                {
                    string query = "SELECT * FROM CardInfo WHERE CardUsed = @CardUsed";
                    using (SqlConnection connection = new SqlConnection(Global.connectionString))
                    {
                        SqlCommand command = new SqlCommand(query, connection);
                        connection.Open();
                        command.Parameters.AddWithValue("@CardUsed", Global.cardnum);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Extract the primary key value
                                Global.cardholder = reader.GetString(1);
                                Global.cardnumber = reader.GetString(2);
                                Global.expirydate = reader.GetString(3);
                                Global.cvv = reader.GetString(4);
                                FillBoxes();
                            }
                        }
                        connection.Close();
                    }
                }
                catch
                {

                }
            }
        }
        public void FillBoxes()
        {
            txtName.Text = Global.cardholder;
            txtNum1.Text = Global.cardnumber.Substring(0, 4);
            txtNum2.Text = Global.cardnumber.Substring(5, 4);
            txtNum3.Text = Global.cardnumber.Substring(10, 4);
            txtNum4.Text = Global.cardnumber.Substring(15, 4);
            cbMM.SelectedItem = Global.expirydate.Substring(0, 2);
            cbYY.SelectedItem = Global.expirydate.Substring(3, 2);
            txtCVV.Text = Global.cvv;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (Global.newpayment == true)
            {
                ShowYesNoMessageBox();
            }
            else
            {
                Paylist PL1 = new Paylist();
                this.Hide();
                PL1.ShowDialog();
                this.Close();
            }
        }
        public void ShowYesNoMessageBox()
        {
            DialogResult result = MessageBox.Show("Are you sure you want to continue? You will lose all saved data on this booking.", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                string query = "DELETE FROM PodBooking WHERE BookingID = @BookingID";
                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    command.Parameters.AddWithValue("@BookingID", Global.bookID);

                    command.ExecuteNonQuery();

                    connection.Close();
                }
                if (Global.newpayment == true)
                {
                    PodBooking PB1 = new PodBooking();
                    this.Hide();
                    PB1.ShowDialog();
                    this.Close();
                }
                else
                {
                    Paylist PL1 = new Paylist();
                    this.Hide();
                    PL1.ShowDialog();
                    this.Close();
                }
            }
            else
            {

            }
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblNumCost_Click(object sender, EventArgs e)
        {

        }

        private void Payment_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (Global.newpayment == true)
            {
                string query = "DELETE FROM PodBooking WHERE BookingID = @BookingID";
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
}
