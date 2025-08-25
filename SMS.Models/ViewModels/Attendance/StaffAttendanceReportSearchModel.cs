using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Attendance
{
    public class StaffAttendanceReportSearchModel
    {
        public string? ReportType { get; set; }
        public string? FromDate { get; set; }
        public string? ToDate { get; set; }
        public string? Shift { get; set; }
        public string? Staff { get; set; }
        public string? Month {  get; set; }
        public int days { get; set; }
    }
}
