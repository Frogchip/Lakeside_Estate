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
                btnBooking2.Visible = true;
                lblNumCost.Text = "£" + Global.totalcost.ToString();
                PopulateTempValues();
            }
            else
            {
                Global.totalcost = 0;
                lblNumCost.Text = "£" + Global.totalcost.ToString();
            }
            txtForename.Text = Global.custoForename;
            txtSurname.Text = Global.custoSurname;
        }
        public void ValidateBooking()
        {
            try
            {
                string query = "INSERT INTO PodBooking (Course, Provisional, LengthOfStay, StartDate, EndingDate, CustID, Occupants, TotalCost) " +
                "VALUES (@Course, @Provisional, @LengthOfStay, @StartDate, @EndingDate, @CustID, @Occupants, @TotalCost)";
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
                    command.Parameters.AddWithValue("@Occupants", Global.tempPeople);
                    command.Parameters.AddWithValue("@TotalCost", Global.totalcost);

                    command.ExecuteNonQuery();

                    connection.Close();
                    Global.totalcost = 0;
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
            }
            catch
            {
                Console.WriteLine("An unexpected error occurred.");
            }
        }
        private void BookingCheck()
        {
            if (Global.validpod == true)
            {
                btnBooking2.Visible = false;
            }
        }
        private void btnBooking_Click_1(object sender, EventArgs e)
        {
            ValidateBooking();
            VerifyPod();
            DialogResult result = MessageBox.Show("Would you like to proceed to payment?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Payment pay = new Payment();
                this.Hide();
                pay.Show();
            }
            else
            {
                BookingList list = new BookingList();
                this.Hide();
                list.Show();
            }
        }
        public void VerifyStay()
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
        public void VerifyStayCost()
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
        public void VerifyPodCost()
        {
            if (cboPod.SelectedItem.ToString() == "Standard")
            {
                Global.podcost = 25;
            }
            if (cboPod.SelectedItem.ToString() == "Luxury")
            {
                Global.podcost = 50;
            }
        }
        public void VerifyPeopleCost()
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
        public void VerifyCourseCost()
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
        public void VerifyPod()
        {
            string selectQuery = "SELECT PodID FROM Pods WHERE PodID = @PodID";
            string updateQuery = "UPDATE PodBooking SET PodID = @NewPodID WHERE BookingID = @BookingID";

            using (SqlConnection connection = new SqlConnection(Global.connectionString))
            {
                connection.Open();

                using (SqlCommand selectCommand = new SqlCommand(selectQuery, connection))
                {
                    selectCommand.Parameters.AddWithValue("@PodID", Global.podnum);


                    int? selectedPodID = selectCommand.ExecuteScalar() as int?;

                    if (selectedPodID != null)
                    {
                        selectedPodID = int.Parse(Global.podnum);


                        using (SqlCommand updateCommand = new SqlCommand(updateQuery, connection))
                        {
                            updateCommand.Parameters.AddWithValue("@BookingID", Global.bookID);
                            updateCommand.Parameters.AddWithValue("@NewPodID", selectedPodID);

                            updateCommand.ExecuteNonQuery();
                        }
                    }
                }
            }
        }
        public void CalculateCost()
        {
            try
            {
                if (Global.podcost != 0)
                {
                    Global.totalcost = ((Global.podcost + Global.peoplecost) * Global.lengthcost) + (Global.coursecost * int.Parse(Global.numppl));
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
            bool invalid;
            if (cboDuration.SelectedItem == null)
            {
                lblInvalidLength.Visible = true;
            }
            if (cboPod.SelectedItem == null)
            {
                lblInvalidPod.Visible = true;
            }
            if (cbDD.SelectedItem == null)
            {
                lblInvalidDate.Visible = true;
            }
            if (cbMM.SelectedItem == null)
            {
                lblInvalidDate.Visible = true;
            }
            if (cbYY.SelectedItem == null)
            {
                lblInvalidDate.Visible = true;
            }
            VerifyStay();
            string ID;
            string days;
            string enddays;
            string months;
            int iendmonths; 
            string endmonths;
            string enddaycheck = cbDD.SelectedItem.ToString();
            int ienddaycheck = int.Parse(enddaycheck) + Global.lengthstay;
            Global.bookingDate = cbDD.SelectedValue + "/" + cbMM.SelectedValue + "/" + cbYY.SelectedValue;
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
                months = "0" + cbMM.SelectedValue;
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
            Global.CurrentStart = DateTime.Parse(days + "/" + months + "/" + cbYY.SelectedItem);
            Global.CurrentEnd = DateTime.Parse(enddays + "/" + endmonths + "/" + cbYY.SelectedItem);
            Global.LaterStart = (days + "/" + months + "/" + cbYY.SelectedItem);
            Global.LaterEnd = (enddays + "/" + endmonths + "/" + cbYY.SelectedItem);
            Global.podType = cboPod.SelectedItem.ToString();

            RealPodMaintenance RPM = new RealPodMaintenance();
            this.Hide();
            RPM.Show();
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
                cbBOOKING.Checked = Global.tempProvisional;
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
        public void PopulateGlobals()
        {
            Global.LengthOfStay = cboDuration.SelectedItem.ToString();
            Global.tempPodType = cboPod.SelectedItem.ToString();
            Global.tempCourse = cboCourse.SelectedItem.ToString();
            Global.tempSDate = Global.CurrentStart;
            Global.tempPeople = cbNumPpl.SelectedItem.ToString();
            Global.tempProvisional = cbBOOKING.Checked;
            Global.CurrentStart = Global.tempSDate;
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void cboDuration_SelectedIndexChanged(object sender, EventArgs e)
        {
            VerifyStayCost();
            CalculateCost();
        }

        private void cboPod_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPod.SelectedItem.ToString() == "Standard")
            {
                Global.typecheck = "S";
            }
            else
            {
                Global.typecheck = "L";
            }
            VerifyPodCost();
            CalculateCost();
        }

        private void cbNumPpl_SelectedIndexChanged(object sender, EventArgs e)
        {
            Global.numppl = cbNumPpl.SelectedItem.ToString();
            VerifyPeopleCost();
            CalculateCost();
        }

        private void cboCourse_SelectedIndexChanged(object sender, EventArgs e)
        {
            VerifyCourseCost();
            CalculateCost();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            BookingList book = new BookingList();
            this.Hide();
            book.Show();
        }

        private void cbDD_SelectedIndexChanged(object sender, EventArgs e)
        {
            BookingCheck();
        }

        private void cbMM_SelectedIndexChanged(object sender, EventArgs e)
        {
            BookingCheck();
        }

        private void cbYY_SelectedIndexChanged(object sender, EventArgs e)
        {
            BookingCheck();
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
    }
}

