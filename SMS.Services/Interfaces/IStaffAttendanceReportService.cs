using SMS.DataTransfer.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Services.Interfaces
{
    public interface IStaffAttendanceReportService
    {
        public string GetPresentisomReport(string url, DataTable table,
            string schoolname, string address, string logopath, string fromdate, string todate);
        public string GetAbsentisomReport(string url, DataTable table,
            string schoolname, string address, string logopath, string fromdate, string todate);
        string GetLateComersReport(string url, DataTable table,
            string schoolname, string address, string logopath, string fromdate, string todate);
        string GetEarlyGoersReport(string url, DataTable table,
            string schoolname, string address, string logopath, string fromdate, string todate);
        string GetMonthlyReport(string url, StaffMonthlyReportViewModel model);
        string GetConsolidatedReport(string url, DataTable table, int days,
            string schoolname, string address, string logopath);
        string GetMonthlyInOutStaffReport(string url, DataTable table,
         string schoolname, string address, string logopath, string fromdate, string todate);
    }
}
