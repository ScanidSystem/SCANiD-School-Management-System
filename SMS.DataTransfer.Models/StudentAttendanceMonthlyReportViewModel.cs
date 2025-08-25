using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DataTransfer.Models
{
    public class StudentAttendanceMonthlyReportViewModel
    {
        public DataTable table { get; set; }
        public string std { get; set; }
        public string month { get; set; }
        public string strength { get; set; }
        public List<MonthlyReportParameters> galist { get; set; }
        public List<MonthlyReportParameters> gplist { get; set; }
        public List<MonthlyReportParameters> balist { get; set; }
        public List<MonthlyReportParameters> bplist { get; set; }
        public string btotal { get; set; }
        public string gtotal { get; set; }
    }

    public class MonthlyReportParameters
    {
        public string name { get; set; }
        public string value { get; set; }
    }
}
