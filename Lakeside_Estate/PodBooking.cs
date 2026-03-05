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
using System.Data.Entity;

namespace Lakeside_Estate
{
    public partial class PodBooking : Form
    {
        SqlConnection connection;
        public PodBooking()
        {
            InitializeComponent();

        }

        private void PodBooking_Load(object sender, EventArgs e)
        {
            if (Global.validpod == true)
            {
                PopulateTempValues();
                CalculateCost();
                btnBooking.Enabled = true;
                lblTotalCost.Visible = true;
                lblNumCost.Visible = true;
                lblNumCost.Text = "£" + Global.totalcost.ToString();
            }
            else
            {
                Global.totalcost = 0;
                lblNumCost.Text = "£" + Global.totalcost.ToString();
            }
            txtForename.Text = Global.custoForename;
            txtSurname.Text = Global.custoSurname;
            if (Global.updatebook == false && Global.IsFromCusMain == false)
            {
                BookingInfo();
            }
        }
        public void ValidateBooking()
        {
            DateTime currentdate = DateTime.Now;
            string formattedDate = currentdate.ToString("dd/MM/yyyy");
            string query = "INSERT INTO PodBooking (Course, Provisional, LengthOfStay, StartDate, EndingDate, CustID, PodID, Occupants, TotalCost, DateOfBooking) " +
"VALUES (@Course, @Provisional, @LengthOfStay, @StartDate, @EndingDate, @CustID, @PodID, @Occupants, @TotalCost, @DateOfBooking)";
            // pleaseeeee workkk,   pleeeeaaaassssseeeeeeeeeeeeee :::::((((((((((((((((((((     thx
            using (connection = new SqlConnection(Global.connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();
                command.Parameters.AddWithValue("@Course", Global.tempCourse);
                command.Parameters.AddWithValue("@Provisional", Global.tempProvisional);
                command.Parameters.AddWithValue("@LengthOfStay", Global.LengthOfStay);
                command.Parameters.AddWithValue("@StartDate", Global.LaterStart);
                command.Parameters.AddWithValue("@EndingDate", Global.LaterEnd);
                command.Parameters.AddWithValue("@CustID", Global.custoID);
                command.Parameters.AddWithValue("@PodID", Global.podIDUpd);
                command.Parameters.AddWithValue("@Occupants", Global.tempPeople);
                command.Parameters.AddWithValue("@DateOfBooking", formattedDate);
                command.Parameters.AddWithValue("@TotalCost", Global.totalcost);

                command.ExecuteNonQuery();

                connection.Close();
                string selectquery = "Select BookingID From PodBooking Where StartDate = @StartDate AND EndingDate = @EndingDate";
                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                {
                    using (SqlCommand selectCommand = new SqlCommand(selectquery, connection))
                    {
                        connection.Open();
                        selectCommand.Parameters.AddWithValue("@StartDate", Global.LaterStart);
                        selectCommand.Parameters.AddWithValue("@EndingDate", Global.LaterEnd);
                        using (SqlDataReader reader = selectCommand.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Extract the primary key value
                                int BookID = reader.GetInt32(0);
                                Global.bookID = BookID.ToString();
                            }
                        }
                        connection.Close();
                    }
                }
                Global.tempFName = "";
                Global.tempSName = "";
                Global.LengthOfStay = "";
                Global.tempPodType = "";
                Global.tempCourse = "";
                Global.tempProvisional = false;
                Global.validpod = false;
            }
            //try
            //{

            //}
            //catch
            //{
            //    Console.WriteLine("An unexpected error occurred.");
            //}
        }
        public void BookingInfo()
        {
            // Assuming you have a string value to assign
            string podtype = Global.podType;

            // Assign the outside string value to the ComboBox
            cboPod.Items.Add(podtype);
            txtForename.Text = Global.custoForename;
            txtSurname.Text = Global.custoSurname;
            cboPod.Text = Global.podType;
            cboDuration.Text = Global.LengthOfStay;
            cboCourse.Text = Global.Course;
            cbNumPpl.Text = Global.numppl;
            Global.DateBookingLoad = DateTime.Parse(Global.StartDate);
            string dayString = Global.DateBookingLoad.Day.ToString();
            if (dayString.Length == 1)
            {
                dayString = "0" + dayString;
                Global.DateBookingLoad = new DateTime(Global.DateBookingLoad.Year, Global.DateBookingLoad.Month, int.Parse(dayString));
            }
            string monthString = Global.DateBookingLoad.Month.ToString();
            if (monthString.Length == 1)
            {
                monthString = "0" + monthString;
                Global.DateBookingLoad = new DateTime(Global.DateBookingLoad.Year, int.Parse(monthString), Global.DateBookingLoad.Day);
            }
            cbDD.SelectedItem = dayString;
            cbMM.SelectedItem = monthString;
            cbYY.SelectedItem = Global.DateBookingLoad.Year.ToString();
        }
        private void BookingCheck()
        {
            if (Global.validpod == true)
            {
                btnBooking.Enabled = false;
            }
        }
        private void btnBooking_Click_1(object sender, EventArgs e)
        {
            if (Global.updating == true || Global.updatebook == true)
            {
                UpdateBooking();
            }
            else
            {
                ValidateBooking();
            }
            Global.newpayment = true;
            if (cbBooking.Checked == true)
            {
                Global.nonpayment = true;
                Payment P1 = new Payment();
                this.Hide();
                P1.Show();
            }
            else
            {
                Payment pay = new Payment();
                this.Hide();
                pay.ShowDialog();
            }

        }
        public void UpdateBooking()
        {
            string query = "UPDATE PodBooking SET Course = @Course, Provisional = @Provisional, " +
                "LengthOfStay = @LengthOfStay, StartDate = @StartDate, EndingDate = @EndingDate, " +
                "PodID = @PodID, Occupants = @Occupants, TotalCost = @TotalCost, " +
                "DateOfBooking = @DateOfBooking Where BookingID = @BookingID";
            DateTime currentdate = DateTime.Now;
            string formattedDate = currentdate.ToString("dd/MM/yyyy");
            using (SqlConnection connection = new SqlConnection(Global.connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                command.Parameters.AddWithValue("@BookingID", Global.bookID);
                command.Parameters.AddWithValue("@Course", Global.tempCourse);
                command.Parameters.AddWithValue("@Provisional", Global.tempProvisional);
                command.Parameters.AddWithValue("@LengthOfStay", Global.LengthOfStay);
                command.Parameters.AddWithValue("@StartDate", Global.LaterStart);
                command.Parameters.AddWithValue("@EndingDate", Global.LaterEnd);
                command.Parameters.AddWithValue("@CustID", Global.custoID);
                command.Parameters.AddWithValue("@PodID", Global.podIDUpd);
                command.Parameters.AddWithValue("@Occupants", Global.tempPeople);
                command.Parameters.AddWithValue("@DateOfBooking", formattedDate);
                command.Parameters.AddWithValue("@TotalCost", Global.totalcost);    



                command.ExecuteNonQuery();

                connection.Close();
                MessageBox.Show(txtForename.Text + "" + txtSurname.Text + " Booking updated...", "Booking updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            string deletequery = "DELETE FROM Payment Where BookingID = @BookingID";
            using (SqlConnection connection = new SqlConnection(Global.connectionString))
            using (SqlCommand command = new SqlCommand(deletequery, connection))
            {
                connection.Open();

                command.Parameters.AddWithValue("@BookingID", Global.bookID);
                command.ExecuteNonQuery();

                connection.Close();
            }
            Payment P1 = new Payment();
            this.Hide();
            P1.Show();
        }
        public void VerifyStay()
        {
            try
            {
                if (cboDuration.SelectedItem.ToString() == "3 days")
                {
                    Global.lengthstay = 3;
                }
                if (cboDuration.SelectedItem.ToString() == "5 days")
                {
                    Global.lengthstay = 5;
                }
                if (cboDuration.SelectedItem.ToString() == "7 days")
                {
                    Global.lengthstay = 7;
                }
                if (cboDuration.SelectedItem.ToString() == "14 days")
                {
                    Global.lengthstay = 14;
                }
            }
            catch
            {

            }
        }
        public void VerifyStayCost()
        {
            try
            {
                if (cboDuration.SelectedItem.ToString() == "3 days")
                {
                    Global.lengthcost = 3;
                }
                if (cboDuration.SelectedItem.ToString() == "5 days")
                {
                    Global.lengthcost = 5;
                }
                if (cboDuration.SelectedItem.ToString() == "7 days")
                {
                    Global.lengthcost = 7;
                }
                if (cboDuration.SelectedItem.ToString() == "14 days")
                {
                    Global.lengthcost = 14;
                }
            }
            catch
            {

            }
        }
        public void VerifyPeopleCost()
        {
            try
            {
                if (cbNumPpl.SelectedItem.ToString() == "2")
                {
                    Global.peoplecost = 5;
                }
                if (cbNumPpl.SelectedItem.ToString() == "3")
                {
                    Global.peoplecost = 10;
                }
                if (cbNumPpl.SelectedItem.ToString() == "4")
                {
                    Global.peoplecost = 15;
                }
                if (cbNumPpl.SelectedItem.ToString() == "5")
                {
                    Global.peoplecost = 20;
                }
                if (cbNumPpl.SelectedItem.ToString() == "6")
                {
                    Global.peoplecost = 25;
                }
            }
            catch
            {

            }
        }
        public void VerifyCourseCost()
        {
            try
            {
                if (cboCourse.SelectedIndex != -1)
                {
                    if (cboCourse.SelectedItem.ToString() == "Yoga/Meditation")
                    {
                        Global.coursecost = 15;
                    }
                    if (cboCourse.SelectedItem.ToString() == "Painting")
                    {
                        Global.coursecost = 20;
                    }
                    if (cboCourse.SelectedItem.ToString() == "Pottery")
                    {
                        Global.coursecost = 30;
                    }
                    if (cboCourse.SelectedItem.ToString() == "None")
                    {
                        Global.coursecost = 0;
                    }
                }
            }
            catch
            {

            }
        }
        public void CalculateCost()
        {
            try
            {
                if (Global.priceUpd != 0)
                {
                    Global.totalcost = ((Global.priceUpd + Global.peoplecost) * Global.lengthcost) + (Global.coursecost * int.Parse(Global.numppl));
                }
                else
                {
                    Global.totalcost = Global.coursecost * int.Parse(Global.numppl);
                }
                lblNumCost.Text = "£" + Global.totalcost.ToString();
            }
            catch
            {

            }
        }

        private void btnPodList_Click(object sender, EventArgs e)
        {
            if ((string.IsNullOrWhiteSpace(cboDuration.Text) == false) && (string.IsNullOrWhiteSpace(cboPod.Text) == false)
                && (string.IsNullOrWhiteSpace(cbDD.Text) == false) && (string.IsNullOrWhiteSpace(cbMM.Text) == false)
                && (string.IsNullOrWhiteSpace(cbYY.Text)) == false && (string.IsNullOrWhiteSpace(cbNumPpl.Text)) == false)
            {
                if (Global.updating == false)
                {
                    Global.selectingpod = true;
                    VerifyStay();
                    string days;
                    string enddays;
                    string months;
                    int iendmonths;
                    string endmonths;
                    string enddaycheck = cbDD.SelectedItem.ToString();
                    int ienddaycheck = int.Parse(enddaycheck) + Global.lengthstay;
                    Global.bookingDate = cbDD.SelectedItem + "/" + cbMM.SelectedItem + "/" + cbYY.SelectedItem;
                    Global.CurrentType = cboPod.SelectedItem.ToString();
                    if (cbDD.SelectedItem.ToString().Length == 1)
                    {
                        days = "0" + cbDD.SelectedValue;
                    }
                    else
                    {
                        days = cbDD.SelectedItem.ToString();
                    }
                    if (cbMM.SelectedItem.ToString().Length == 1)
                    {
                        months = "0" + cbMM.SelectedItem;
                    }
                    else
                    {
                        months = cbMM.SelectedItem.ToString();
                    }
                    if (ienddaycheck > 31 && cbMM.SelectedItem.ToString() == "01" || ienddaycheck > 31 && cbMM.SelectedItem.ToString() == "03" || ienddaycheck > 30 && cbMM.SelectedItem.ToString() == "04" || ienddaycheck > 31 && cbMM.SelectedItem.ToString() == "05" || ienddaycheck > 31 && cbMM.SelectedItem.ToString() == "07" || ienddaycheck > 31 && cbMM.SelectedItem.ToString() == "08")
                    {
                        iendmonths = int.Parse(months) + 1;
                        endmonths = "0" + iendmonths.ToString();
                        ienddaycheck = ienddaycheck - 31;
                    }
                    else
                    {
                        if (ienddaycheck > 28 && cbMM.SelectedItem.ToString() == "02")
                        {
                            iendmonths = int.Parse(months) + 1;
                            endmonths = "0" + iendmonths.ToString();
                            ienddaycheck = ienddaycheck - 28;
                        }
                        else
                        {
                            if (ienddaycheck > 30 && cbMM.SelectedItem.ToString() == "06" || ienddaycheck > 30 && cbMM.SelectedItem.ToString() == "09")
                            {
                                iendmonths = int.Parse(months) + 1;
                                endmonths = "0" + iendmonths.ToString();
                                ienddaycheck = ienddaycheck - 30;
                            }
                            else
                            {
                                if (ienddaycheck > 31 && cbMM.SelectedItem.ToString() == "10" || ienddaycheck > 31 && cbMM.SelectedItem.ToString() == "12")
                                {
                                    iendmonths = int.Parse(months) + 1;
                                    endmonths = iendmonths.ToString();
                                    ienddaycheck = ienddaycheck - 30;
                                }
                                else
                                {
                                    if (ienddaycheck > 30 && cbMM.SelectedItem.ToString() == "11")
                                    {
                                        iendmonths = int.Parse(months) + 1;
                                        endmonths = iendmonths.ToString();
                                        ienddaycheck = ienddaycheck - 30;
                                    }
                                    else
                                    {
                                        if (ienddaycheck > 31 && cbMM.SelectedItem.ToString() == "12")
                                        {
                                            iendmonths = int.Parse(months) + 1;
                                            endmonths = iendmonths.ToString();
                                            ienddaycheck = ienddaycheck - 30;
                                        }
                                        else
                                        {
                                            iendmonths = int.Parse(months);
                                            endmonths = iendmonths.ToString();
                                            if (endmonths.ToString().Length == 1)
                                            {
                                                endmonths = "0" + endmonths;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    if (ienddaycheck.ToString().Length == 1)
                    {
                        enddays = "0" + ienddaycheck;
                    }
                    else
                    {
                        enddays = "" + ienddaycheck;
                    }
                    string years;
                    years = cbYY.SelectedItem.ToString();
                    Global.CurrentStart = DateTime.Parse(days + "/" + months + "/" + years.Substring(2, 2));
                    Global.CurrentEnd = DateTime.Parse(enddays + "/" + endmonths + "/" + years.Substring(2, 2));
                    Global.LaterStart = (days + "/" + months + "/" + years.Substring(2, 2));
                    Global.LaterEnd = (enddays + "/" + endmonths + "/" + years.Substring(2, 2));
                    Global.podType = cboPod.SelectedItem.ToString();
                    PopulateGlobals();

                    PodMaintenance RPM = new PodMaintenance();
                    this.Hide();
                    RPM.ShowDialog();
                    this.Close();
                }
                else
                {
                    UpdatingCBValues();
                }
            }
            else
            {
                if (cboDuration.SelectedIndex == -1)
                {
                    lblInvalidLength.Visible = true;
                }
                if (cboPod.SelectedIndex == -1)
                {
                    lblInvalidPod.Visible = true;
                }
                if (string.IsNullOrWhiteSpace(cbDD.Text))
                {
                    lblInvalidDate.Visible = true;
                }
                if (string.IsNullOrWhiteSpace(cbMM.Text))
                {
                    lblInvalidDate.Visible = true;
                }
                if (string.IsNullOrWhiteSpace(cbYY.Text))
                {
                    lblInvalidDate.Visible = true;
                }
                if (cbNumPpl.SelectedIndex == -1)
                {
                    lblInvalidNum.Visible = true;
                }
            }
        }
        public void PopulateTempValues()
        {
            if ((Global.tempFName != "") || (Global.tempSName != "") || (Global.tempPodType != "")
                || (Global.tempCourse != "") || (Global.tempLengthOfStay != "") ||
                (Global.tempPeople != "") || (Global.tempProvisional != false))
            {
                cboDuration.SelectedItem = Global.LengthOfStay;
                cboPod.SelectedItem = Global.tempPodType;
                cboCourse.SelectedItem = Global.tempCourse;
                cbNumPpl.SelectedItem = Global.tempPeople;
                cbBooking.Checked = Global.tempProvisional;
                string dayString = Global.tempSDate.Day.ToString();
                if (dayString.Length == 1)
                {
                    dayString = "0" + dayString;
                    Global.tempSDate = new DateTime(Global.tempSDate.Year, Global.tempSDate.Month, int.Parse(dayString));
                }
                string monthString = Global.tempSDate.Month.ToString();
                if (monthString.Length == 1)
                {
                    monthString = "0" + monthString;
                    Global.tempSDate = new DateTime(Global.tempSDate.Year, int.Parse(monthString), Global.tempSDate.Day);
                }
                cbDD.SelectedItem = dayString;
                cbMM.SelectedItem = monthString;
                cbYY.SelectedItem = Global.tempSDate.Year.ToString();
            }
        }
        public void UpdatingCBValues()
        {

        }
        public void PopulateGlobals()
        {
            Global.tempFName = txtForename.Text.ToString();
            Global.tempSName = txtSurname.Text.ToString();
            Global.LengthOfStay = cboDuration.SelectedItem.ToString();
            Global.tempPodType = cboPod.SelectedItem.ToString();
            Global.tempCourse = cboCourse.SelectedItem.ToString();
            Global.tempSDate = Global.CurrentStart;
            Global.tempPeople = cbNumPpl.SelectedItem.ToString();
            Global.tempProvisional = cbBooking.Checked;
            Global.CurrentStart = Global.tempSDate;
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void cboDuration_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDuration.SelectedIndex != -1)
            {
                VerifyStayCost();
            }
            if (Global.validpod == true)
            {
                btnBooking.Enabled = true;
            }
        }

        private void cboPod_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPod.SelectedIndex != -1)
            {
                if (cboPod.SelectedItem.ToString() == "Standard")
                {
                    Global.typecheck = "S";
                }
                else
                {
                    Global.typecheck = "L";
                }
            }
            if (Global.validpod == true)
            {
                btnBooking.Enabled = true;
            }
        }

        private void cbNumPpl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbNumPpl.SelectedIndex != -1)
            {
                Global.numppl = cbNumPpl.SelectedItem.ToString();
                VerifyPeopleCost();
                btnBooking.Enabled = false;
            }
            if (Global.validpod == true)
            {
                btnBooking.Enabled = true;
            }
        }

        private void cboCourse_SelectedIndexChanged(object sender, EventArgs e)
        {
            VerifyCourseCost();
            CalculateCost();
            if (Global.validpod == true)
            {
                btnBooking.Enabled = true;
            }
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            CustMaintenance CM1 = new CustMaintenance();
            this.Hide();
            CM1.ShowDialog();
            this.Close();
        }

        private void cbDD_SelectedIndexChanged(object sender, EventArgs e)
        {
            BookingCheck();
            if (Global.validpod == true)
            {
                btnBooking.Enabled = true;
            }
        }

        private void cbMM_SelectedIndexChanged(object sender, EventArgs e)
        {
            BookingCheck();
            if (Global.validpod == true)
            {
                btnBooking.Enabled = true;
            }
        }

        private void cbYY_SelectedIndexChanged(object sender, EventArgs e)
        {
            BookingCheck();
            if (Global.validpod == true)
            {
                btnBooking.Enabled = true;
            }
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

        private void cbBOOKING_CheckedChanged(object sender, EventArgs e)
        {
            if (cbBooking.Checked == true)
            {
                Global.tempProvisional = true;
            }
            else
            {
                Global.tempProvisional = false;
            }
            if (Global.validpod == true)
            {
                btnBooking.Enabled = true;
            }
        }

        private void txtForename_TextChanged(object sender, EventArgs e)
        {

        }

        private void cboPod_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void cboDuration_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void cboCourse_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void cbNumPpl_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }
    }
}

