using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Fees
{
    public class FeesPaymentParticularScreenModel
    {
        public string month { get; set; }
        public string particular { get; set; }
        public string feeheadmount { get; set; }
        public string amount { get; set; }
        public string receiptno { get; set; }
        public bool tick { get; set; }
        [NotMapped]
        public Int64 balance { get; set; }
        [NotMapped]
        public Int64 total { get; set; }
        [NotMapped]
        public Int64 amountpaid { get; set; }
        [NotMapped]
        public string category { get; set; }
        [NotMapped]
        public string feesstatus { get; set; }
        [NotMapped]
        public string alreadypaid { get; set; }
        [NotMapped]
        public long freeshipamount { get; set; }
        [NotMapped]
        public long grandtotal { get; set; }
        [NotMapped]
        public string? receiptdate { get; set; }
    }
}
