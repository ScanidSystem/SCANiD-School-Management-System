using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SMS.DataTransfer.Models
{
    public class MarksheetOverallSummmaryReportViewModel
    {
        public DataTable table {  get; set; }
        public string std {  get; set; }
        public string div { get; set; }
        public string teachername { get; set; }
        public string schoolname { get; set; }
        public string hm_name { get; set; }
        public string arttr { get; set; }
        public string scitr { get; set; }
        public string sstr { get; set; }
        public string pttr { get; set; }
        public string hintr { get; set; }
        public string martr { get; set; }
        public string engtr { get; set; }
        public string mathtr { get; set; }
        public string evstr { get; set; }
        public string santr { get; set; }
        public string wrktr { get; set;}
        public string academicyear { get; set; }
    }
}
