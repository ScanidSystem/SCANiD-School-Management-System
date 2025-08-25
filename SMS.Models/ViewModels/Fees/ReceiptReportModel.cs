using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Fees
{
    public class ReceiptReportModel
    {
        public string receiptno { get; set; }
        public string studentname { get; set; }
        public string std_div { get; set; }
        public string grno { get; set; }
        public string particular { get; set; }
        public Int64 amount { get; set; }
        public Int64 amtpaid { get; set; }
        public string std { get; set; }
        public string receiptstatus { get; set; }
        public string accountname { get; set; }
        public string academicyear { get; set; }   
        public bool tick { get; set; }
    }
}
