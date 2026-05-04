using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Fees
{
    public class FeeCategoryViewModel
    {
        public int id { get; set; }
        public string? AuditKey { get; set; }
        [Display(Name = "Fee Category")]
        [Required]
        [MaxLength(100)]
        [RegularExpression(RegExpression.Alphanumeric,ErrorMessage =RegExpression.AlphanumericError)]
        public string feecategory { get; set; }
        [Display(Name = "Fee Account")]
        [Required]
        public string accountname { get; set; }
        public bool? isactive { get; set; }
        public string? createdby { get; set; }
        public DateTime? createdon { get; set; }
        public string? lastupdatedby { get; set; }
        public DateTime? lastupdatedon { get; set; }

        public List<ValuePairModel>? FeesAccounts { get; set; }
    }
}
