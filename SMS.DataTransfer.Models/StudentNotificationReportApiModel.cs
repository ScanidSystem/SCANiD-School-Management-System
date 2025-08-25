using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SMS.DataTransfer.Models
{
    public class StudentNotificationReportApiModel
    {
        public DataTable datatable { get; set; }
        public List<string> standards { get; set; }
        public string schoolname { get; set; }
        public string address { get; set; }
        public string logopath { get; set; }
    }
}
