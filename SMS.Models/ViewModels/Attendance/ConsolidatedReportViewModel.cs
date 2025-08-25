using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Attendance
{
    public class ConsolidatedReportViewModel
    {
        public string? shiftname { get; set; }
        public string? staffname { get; set; }
        public string? cardid { get; set; }
        public string? month { get; set; }
        public string? workingdays { get; set; }
        public string? absent { get; set; }
        public string? latedays { get; set; }
        public string? calculatedabsent { get; set; }
        public string? earneddays { get; set; }
        public string? fromdate { get; set; }
        public string? todate { get; set; }
        public string? std { get; set; }
        public string? div { get; set; }
        public string? present { get; set; }
    }
}
