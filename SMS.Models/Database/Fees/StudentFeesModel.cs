using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.Fees
{
    [Table("StudentFees")]
    public class StudentFeesModel
    {
        public string? receiptno { get; set; }
        public string receiptdate { get; set; }
        public string? studentname { get; set; }
        public string? std { get; set; }
        public string? div { get; set; }
        public string? grno { get; set; }
        public string? cardid { get; set; }
        public string? paymode { get; set; }
        public string? modeno { get; set; }
        public string? bankname { get; set; }
        public string? branch { get; set; }
        public string? fine { get; set; }
        public string? concession { get; set; }
        public string? totalamt { get; set; }
        public string? amtpaid { get; set; }
        public string? balanceamt { get; set; }
        public string? fullfees { get; set; }
        public string? actualFees { get; set; }
        public string? receiptstatus { get; set; }
        public string? reason { get; set; }
        public string? chequecleardate { get; set; }
        public string? fine_bounce { get; set; }
        public string? fine_bounce_rcpt { get; set; }
        public string? accountname { get; set; }
        public string? academicyear { get; set; }
    }

    public class BulkPrint
    {
        public string ReceiptNo { get; set; }
        public string GRNO { get; set; }
        public string AcademicYear { get; set; }
        public string AccountName { get; set; }
    }
}
