using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Masters
{
    public class FeesAccountViewModel
    {
        public int id { get; set; }
        [Display(Name ="Account Name")]
        [Required]
        [MaxLength(500)]
        [RegularExpression(RegExpression.Alphanumeric, ErrorMessage = RegExpression.AlphanumericError)]
        public string accountname { get; set; }
        [Display(Name = "Receipt Name")]
        [Required]
        [MaxLength(500)]
        [RegularExpression(RegExpression.Alphanumeric, ErrorMessage = RegExpression.AlphanumericError)]
        public string receiptname { get; set; }
        public string? AuditKey { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
    }
}
