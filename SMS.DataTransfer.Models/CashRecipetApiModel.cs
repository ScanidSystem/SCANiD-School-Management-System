using System;
using System.Data;

namespace SMS.DataTransfer.Models
{
    public class CashRecipetApiModel
    {
        public DataTable datatable { get; set; }
        public string total { get; set; }
        public string balance { get; set; }
        public string receiptname { get; set; }
        public string logopath { get; set; }
    }
}
