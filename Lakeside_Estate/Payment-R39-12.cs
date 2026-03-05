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
            string query = "INSERT INTO CardInfo (Cardholder, CardNumber, ExpiryDate, CVV, CardUsed) " +
                "VALUES (@Cardholder, @CardNumber, @ExpiryDate, @CVV, @CardUsed)";
            string cardname = txtName.Text.Substring(0, 4);
            string num1 = txtNum1.Text;
            string num2 = txtNum2.Text;
            string num3 = txtNum3.Text;
            string num4 = txtNum4.Text;
            string cardnumber = num1 + " " + num2 + " " + num3 + " " + num4 + " ";
            if (cardname.Contains("Mr") == true || cardname.Contains("Mrs") == true || cardname.Contains("Ms") == true || cardname.Contains("Miss") == true)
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
                        Global.totalcost = 0;
                        Paylist PL1 = new Paylist();
                        this.Hide();
                        PL1.Show();
                    }
                }
            }
            else
            {
                if ((cardname.Contains("Mr") == false) && (cardname.Contains("Mrs") == false) && (cardname.Contains("Ms") == false) && (cardname.Contains("Miss") == false))
                {
                    lblInvalidName.Visible = true;
                }
                if (txtCVV.Text.Any(char.IsLetter) == true)
                {
                    lblInvalidCVV.Visible = true;
                }
                if ((num1.Any(char.IsLetter) == true) || (num1 == null) || (num2.Any(char.IsLetter)
                == true) || (num2 == null) && num3.Any(char.IsLetter) == true && (num3 == null) && num4.Any(char.IsLetter) == true && (num4 == null))
                {
                    lblInvalidNum.Visible = true;
                }
            }
        }
        public void ValidatePayment()
        {
            if (Global.newpayment == false)
            {
                FindRemainingCost();
            }
            if (cbMinDepos.Checked == true)
            {
                Global.amount = Global.totalcost / 2;
            }
            if (cbCusDeposit.Checked == true)
            {
                Global.amount = int.Parse(txtAmount.Text);
            }
            string query = "INSERT INTO Payment (PaymentDate, RemainingCost," +
    " BookingNumber, PaymentNumber, CardID, AmountPaid) VALUES (@PaymentDate, @RemainingCost, @BookingNumber, @PaymentNumber, @CardID, @AmountPaid)";
            int remain = 0;
            if (Global.newpayment == true)
            {
                remain = Global.totalcost - Global.amount;
            }
            else
            {
                int oldpaynum = Global.paynum - 1;
                string query2 = "SELECT RemainingCost FROM Payment WHERE BookingNumber = @BookingNumber AND PaymentNumber = @PaymentNumber";

                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                {
                    SqlCommand command = new SqlCommand(query2, connection);
                    connection.Open();
                    command.Parameters.AddWithValue("@BookingNumber", Global.booknum);
                    command.Parameters.AddWithValue("@PaymentNumber", oldpaynum);

                    object remaincost = command.ExecuteScalar();

                    if (remaincost != null && remaincost != DBNull.Value)
                    {
                        remain = int.Parse(remaincost.ToString()) - Global.amount;
                    }
                }
            }
            DateTime currentdate = DateTime.Now;
            string formattedDate = currentdate.ToString("dd/MM/yy");
            using (connection = new SqlConnection(Global.connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();
                command.Parameters.AddWithValue("@PaymentDate", formattedDate);
                command.Parameters.AddWithValue("@RemainingCost", remain);
                command.Parameters.AddWithValue("@BookingNumber", Global.booknum);
                command.Parameters.AddWithValue("@PaymentNumber", Global.paynum);
                command.Parameters.AddWithValue("@CardID", Global.cardID);
                command.Parameters.AddWithValue("@AmountPaid",  Global.amount);

                command.ExecuteNonQuery();

                connection.Close();
                if (Global.newpayment == true)
                {
                    InsertCardIDPodBook();
                    InsertBookIDPayment();
                    CustIDPayment();
                }
                else
                {
                    InsertBookIDPayment();
                    CustIDPayment();
                }
            }

        }
        public void FindRemainingCost()
        {
            string selectQuery = "SELECT RemainingCost FROM Payment WHERE BookingNumber = @BookingNumber " +
                "AND PaymentNumber = @PaymentNumber";
            using (SqlConnection connection = new SqlConnection(Global.connectionString))
            {
                int lastpaynum = Global.paynum - 1;
                SqlCommand command = new SqlCommand(selectQuery, connection);
                connection.Open();
                command.Parameters.AddWithValue("@BookingNumber", Global.booknum);
                command.Parameters.AddWithValue("@PaymentNumber", lastpaynum);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        // Extract the remaining cost
                        string remainingcost = "";
                        remainingcost = reader.GetString(0);
                        Global.totalcost = int.Parse(remainingcost);
                    }
                }
                connection.Close();
            }
        }
        public void InsertCardIDPodBook()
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
        public void InsertBookIDPayment()
        {
            string selectQuery = "SELECT BookingID FROM PodBooking WHERE CardID = @CardID";
            string updateQuery = "UPDATE Payment SET BookingID = @NewBookID WHERE CardID = @CardID";

            using (SqlConnection connection = new SqlConnection(Global.connectionString))
            {
                connection.Open();

                using (SqlCommand selectCommand = new SqlCommand(selectQuery, connection))
                {
                    selectCommand.Parameters.AddWithValue("@CardID", Global.cardID);
                    object selectedBookIDObj = selectCommand.ExecuteScalar();

                    if (selectedBookIDObj != null && selectedBookIDObj != DBNull.Value)
                    {
                        int selectedBookID = Convert.ToInt32(selectedBookIDObj);

                        using (SqlCommand updateCommand = new SqlCommand(updateQuery, connection))
                        {
                            updateCommand.Parameters.AddWithValue("@CardID", Global.cardID);
                            updateCommand.Parameters.AddWithValue("@NewBookID", selectedBookID);

                            updateCommand.ExecuteNonQuery();

                            if (Global.newpayment == false)
                            {
                                Global.bookID = selectedBookID.ToString();
                            }
                        }
                    }
                    else
                    {

                    }
                }
            }
        }
        public void CustIDPayment()
        {
            string selectQuery = "SELECT CustID FROM PodBooking WHERE BookingID = @BookingID";
            string updateQuery = "UPDATE Payment SET CustID = @NewCustID WHERE CardID = @CardID";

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

                        using (SqlCommand updateCommand = new SqlCommand(updateQuery, connection))
                        {
                            updateCommand.Parameters.AddWithValue("@CardID", Global.cardID);
                            updateCommand.Parameters.AddWithValue("@NewCustID", selectedCustID);

                            updateCommand.ExecuteNonQuery();
                        }
                    }
                    else
                    {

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
            CardCB();
            if (Global.newpayment == true)
            {
                CollectLastBookNum();
                Global.paynum = 1;
            }
            else
            {
                BookingNumCB();
                CollectLastPayNum();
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
                lblCard.Visible = true;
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
                cbCard.SelectedIndex = -1;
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

        }

        private void cbCusDeposit_CheckedChanged(object sender, EventArgs e)
        {
            if (cbCusDeposit.Checked == true)
            {
                txtAmount.Visible = true;
                cbMinDepos.Checked = false;
            }
        }

        private void txtAmount_TextChanged(object sender, EventArgs e)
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

        private void cbBookNum_SelectedIndexChanged(object sender, EventArgs e)
        {
            Global.booknum = cbBookNum.SelectedIndex + 1;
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
            Global.cardnum = cbBookNum.SelectedIndex + 1;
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
    }
}
