using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Exams
{
    public class MarksheetAttendanceViewModel
    {
        public int id { get; set; }
        public int student { get; set; }
        public int std { get; set; }
        public int div { get; set; }
        public string? june { get; set; }
        public string? july { get; set; }
        public string? august { get; set; }
        public string? september { get; set; }
        public string? october { get; set; }
        public string? midtotal { get; set; }
        public string? november { get; set; }
        public string? december { get; set; }
        public string? january { get; set; }
        public string? february { get; set; }
        public string? march { get; set; }
        public string? april { get; set; }
        public string? may { get; set; }
        public string? endtotal { get; set; }
        public string? grandtotal { get; set; }
        public string? academicyear { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public string? rollno { get; set; }
        public string? grno { get; set; }
        public string? studentname { get; set; }
        public int number { get; set; }
    }
}
