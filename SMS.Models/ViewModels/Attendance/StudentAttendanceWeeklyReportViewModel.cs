using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Attendance
{
    public class StudentAttendanceWeeklyReportViewModel
    {
        public string? day1 { get; set; }
        public string? day2 { get; set; }
        public string? day3 { get; set; }
        public string? day4 { get; set; }
        public string? day5 { get; set; }
        public string? day6 { get; set; }
        public string? day7 { get; set; }
        public string? std { get; set;}
        public string? div { get; set; }
        public string[] dates {get;set;}
        public DataTable dataTable { get; set; }    
    }
}
