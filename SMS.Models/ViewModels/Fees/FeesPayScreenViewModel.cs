using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Fees
{
    public class FeesPayScreenViewModel
    {
        public string feesaccount {  get; set; }
        public string receiptdate { get; set; }
        public string paymentmode { get; set; }
        public string cheque { get; set; }
        public string bankname { get; set; }
        public string branch { get; set; }
        public string feesamount { get; set; }
        public string fine { get; set; }
        public string concession { get; set;}
        public string total { get;set; }
        public string amountpaid { get; set; }
        public string balance { get; set;}
        public string freeship { get; set; }
        public int studentid { get; set; }
        public string gridrowdata { get; set; }
    }
}
