using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SMS.Models.Lookups
{
    public class Lookup_Fees_Reports
    {
        public const string _FeesDailyRegister = "_FeesDailyRegister";
        public const string _FeesCollection = "_FeesCollection";
        public const string _FeesOutstanding = "_FeesOutstanding";
        public const string _RecieptCancellation = "_RecieptCancellation";
        public const string _FeesSummary = "_FeesSummary";
        public const string _StudentFreeship = "_StudentFreeship";
        public const string _FeesConcession = "_FeesConcession";
    }

    public class Lookup_Attendance_Reports {
        public const string Student_In_Out = "Student_In_Out";
        public const string Student_Daybook = "Student_Daybook";
        public const string Student_Monthly_Punches = "Student_Monthly_Punches";
        public const string Weekly_Attendance = "Weekly_Attendance";
        public const string Educational_Department = "Educational_Department";
    }

    public class Lookup_Attendance_ReportsTypes
    {
        public const string Presentiesm = "_Presentiesm";
        public const string Absentiesm = "_Absentiesm";
        public const string Late_Comers = "_Late_Comers";
        public const string Monthly_Report = "_Monthly_Report";
        public const string Monthly_Late_Staff = "_Monthly_Late_Staff";
        public const string Early_Goers = "_Early_Goers";
        public const string Consolidated_Report = "_Consolidated_Report";
        public const string Monthly_InOut_Punch = "_Monthly_InOut_Punch";
    }

    public class Report_Messages
    {
        public const string NoData = "No data found for search filters selected";
    }

}
