using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SMS.Models.ViewModels.Masters
{
    public class FeesStandardViewModel
    {
        public int id { get; set; }
        [Display(Name = "Account Name")]
        [Required]
        [RegularExpression(RegExpression.OnlyAlphabets, ErrorMessage = RegExpression.OnlyAlphabets)]
        [MaxLength(75)]
        public string accountname { get; set; }
        [Display(Name = "Standard")]
        public string std { get; set; }
        public string? AuditKey { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public List<ValuePairModel>? standards { get; set; }
        public List<ValuePairModel>? feesaccounts { get; set; }
    }
}
