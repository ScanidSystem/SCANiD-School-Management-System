using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.SearchModels
{
    public class ReportSearchModel
    {
        public string ReportType { get; set; }
        public string? AccountName { get; set; }
        public string? PaymentMode { get; set; }
        public string? Standard { get; set; }
        public string? Division { get; set; }
        public string? FromDate { get; set; }
        public string? ToDate { get; set; }
        public string? Month { get;set; }
        public string? Freeship { get; set; }
        public string? SubType { get; set; }
        public bool Detailed { get; set; }  
    }
}
