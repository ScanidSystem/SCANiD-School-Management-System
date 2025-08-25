using SMS.DataTransfer.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Services.Interfaces
{
    public interface IStudentAttendanceReportService
    {
        string GetStudentInOutReport(string url, DataTable inoutds1, DataTable inoutds2, string stddiv,
            string schoolname, string address, string logopath, string date);
        string GetStudentDayBookReport(string url, DataTable table);
        string GetStudentWeeklyReport(string url, DataTable table, string schoolname, string address, string fromdate,
                                            string todate, string[] dates);
        string GetStudentEducationalReport(string url, DataTable table, string schoolname, string address, string fromdate);
        string GetStudentAbsentReport(string url, DataTable table, string schoolname, string address, string fromdate, string todate);
        string GetStudentLateComersReport(string url, DataTable table, string schoolname, string address, string fromdate, string todate);
        string GetEarlyGoersReport(string url, DataTable table, string schoolname, string address, string fromdate, string todate);
        string GetConsolidatedReport(string url, DataTable table, string schoolname, string address, string fromdate, string todate);
        string GetStudentMonthlyReport(string url, StudentAttendanceMonthlyReportViewModel model);
        string GetStudentMonthlyInOutPunchReport(string url, DataTable table, string schoolname, string address, string fromdate, string todate);
    }
}
