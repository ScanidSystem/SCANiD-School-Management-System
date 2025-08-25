using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SMS.DataTransfer.Models
{
    public class CertificateReportApiModel
    {
        //public List<Dictionary<string, object>> datatable { get; set; }
        public DataTable datatable { get; set; }
        public List<DataTable> datatables { get; set; }
        public string reportname { get; set; }
        public string schoolname { get; set; }
        public string academicyear { get; set; }
    }
}
