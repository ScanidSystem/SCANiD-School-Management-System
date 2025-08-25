using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SMS.DataTransfer.Models
{
    public class StudentAttendanceReportApiModel
    {
        public DataTable inoutds1 { get; set; }
        public DataTable inoutds2 { get; set; }
        public string stddiv { get; set; }
        public string schoolname { get; set; }
        public string address { get; set; }
        public string date { get; set; }
        public string logopath { get; set; }
        public DataTable table { get; set; }
        public string[] dates { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string month { get; set; }
    }
}
