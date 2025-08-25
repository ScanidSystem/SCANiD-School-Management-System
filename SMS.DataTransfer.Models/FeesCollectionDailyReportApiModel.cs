using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SMS.DataTransfer.Models
{
    public class FeesCollectionDailyReportApiModel
    {
        public DataTable datatable { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string amtpaid { get; set; }
        public string total { get; set; }
        public string fine { get; set; }
        public string concession { get; set; }
        public string receiptheader { get; set; }
        public string month { get; set; }
        public string accountname { get; set; }
        public string schoolname { get; set; } 
        public string logopath { get; set; }
    }
}
