using SMS.DataTransfer.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DAL.Interfaces
{
    public interface IStaffAttendanceReportDBService
    {
        DataTable GetPresentisomReportDataSet(string shift, string staffname, string fromdate, string todate);
        public DataTable GetAbsentisomReportDataSet(string shift, string staffname, string fromdate, string todate);
        public DataTable GetLateStaffReportDataSet(string shift, string name, string fromdate, string todate);
        public DataTable GetEarlyGoersStaffReportDataSet(string shift, string stuname, string fromdate, string todate);
        StaffMonthlyReportViewModel GetMonthlyStaffReportDataSet(string shift, string stuname, string month, string year, string fromdate, string todate);
        DataTable GetConsolidatedStaffReportDataSet(int day, string shift, string stuname, string from, string to);
        DataTable GetMonthlyInOutStaffReportDataSet(string shiftname, string staffname, string month, string fromdate, string todate);
    }
}
