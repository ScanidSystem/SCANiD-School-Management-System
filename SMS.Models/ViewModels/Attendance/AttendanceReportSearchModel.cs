using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Attendance
{
    public class AttendanceReportSearchModel
    {
        public string? FromDate { get; set; }
        public string? ToDate { get; set; }
        public string? Shift { get; set; }
        public string? Std { get; set; }
        public string? Div { get; set; }
        public string? Student { get; set; }
        public string? Month { get; set; }
        public string? SubType { get; set; }
        public string? ReportType { get; set; }
    }
}
