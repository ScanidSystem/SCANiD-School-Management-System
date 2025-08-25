using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SMS.DataTransfer.Models
{
    public class StafftAttendanceReportApiModel
    {
        public string schoolname { get; set; }
        public string address { get; set; }
        public string logopath { get; set; }
        public DataTable table { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string month { get; set; }
        public int days { get; set; }
    }
}
