using SMS.DataTransfer.Models;
using SMS.DataTransfer.Models.DataSetXsds.Students;
using SMS.Models.ViewModels.Attendance;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DAL.Interfaces
{
    public interface IStudentAttendanceReportDBService
    {
        void GetStudentInOutFirstDataset(bool first, string shiftname, string std, string div, string academicyear,string date, ref Inoutds inoutds);
        DataTable GetStudentDayBookDataSet(string Shift, string date);
        StudentAttendanceWeeklyReportViewModel GetStudentWeeklyReportDataSet(string shift, string fromdate, string todate);
        DataTable GetStudentEducationalReportDataSet(string shiftname, string date);
        DataTable GetStudentAbsentReportDataSet(string shift, string std, string div, string stuname,
            string fromdate, string todate, string academicyear);
        DataTable GetStudentLateReportDataSet(string shift, string std, string div, string name, string fromdate, string todate);
        DataTable GetStudentEarlyGoersReportDataSet(string shift, string std, string div, string stuname, string fromdate, string todate);
        DataTable GetStudentConsolidatedReportDataSet(string shift, string std, string div, string fromdate,
            string todate);
        StudentAttendanceMonthlyReportViewModel GetStudentMonthlyReportDataSet(string shift, string std, string div, string month, string fromdate,
            string todate, string year);
        DataTable GetStudentMonthlyInOutPunchDataset(string std, string div, string month, string startdate, string enddate, string academicyear);
    }
}
