using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lakeside_Estate
{
    static class Global
    {
        public static string custoID;
        public static string custoForename;
        public static string custoSurname;
        public static string custoDOB;
        public static DateTime custoDOBLoad;
        public static string custoDay;
        public static string custoMonth;
        public static string custoYear;
        public static string custoAddress1;
        public static string custoAddress2;
        public static string custoAddress3;
        public static string custoPostcode;
        public static string custoEmail;
        public static string custoPhoneNo;
        public static string bookingDate;
        public static string staffID;
        public static string staffFName;
        public static bool invalidStaff = false;
        public static bool isFilling = false;
        public static int lengthstay;

        public static string bookID;
        public static string podType;
        public static string podNum;
        public static string Course;
        public static string Provisional;
        public static string LengthOfStay;
        public static string StartDate;
        public static string EndingDate;
        public static string occupants;
        public static string DateBooking;
        public static DateTime DateBookingLoad;
        public static string dayBooking;
        public static string monthBooking;
        public static string yearBooking;

        public static bool IsFromCusMain;

        public static bool UProvisional;
        public static DateTime UStartDate;
        public static bool updating = false;

        public static string numppl = "1";

        public static string type;
        public static string CurrentType;
        public static DateTime CurrentStart;
        public static DateTime CurrentEnd;
        public static bool overlap = false;
        public static bool guestcap = false;
        public static string typecheck = "";
        public static int PodNumber = 0;
        public static int PodID;
        public static string podnum;
        public static int textbox = 1;
        public static string BookingID;

        public static bool selectingpod = false;

        public static string tempFName = "";
        public static string tempSName = "";
        public static DateTime tempSDate;
        public static string tempPodType = "";
        public static string tempCourse = "";
        public static string tempLengthOfStay = "";
        public static string tempPeople = "";
        public static bool tempProvisional = false;

        public static bool validpod = false;
        public static bool invalidLV = false;
        public static bool updatebook = false;
        public static string LaterStart;
        public static string LaterEnd;

        public static float totalcost = 0;
        public static int podcost = 0;
        public static int lengthcost = 0;
        public static int peoplecost = 0;
        public static int coursecost = 0;

        public static bool nonpayment = false;
        public static string custID;

        public static string cardID;
        public static int booknum;
        public static int paynum;
        public static int cardnum = 0;
        public static bool newpayment = false;
        public static float amount = 0;

        public static string payID;

        public static int discount = 0;

        public static float remaincost = 0;
        public static float totremaincost = 0;

        public static string cardholder;
        public static string cardnumber;
        public static string expirydate;
        public static string cvv;
        public static int podaddnum = 0;

        public static string podIDUpd;
        public static string podnumUpd;
        public static string podtypeUpd;
        public static int priceUpd;
        public static string guestsUpd;
        public static string notesUpd;

        public static int podnumberupdating;

        public static string payPayID;
        public static string payBookNum;
        public static string payPayNum;

        public static bool noclash;

        public static bool lvcreated = true;

        public static string connectionString
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["Lakeside_Estate.Properties.Settings.Lakeside_EstateConnectionString"].ConnectionString;
            }
        }
    }
}
