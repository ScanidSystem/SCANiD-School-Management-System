using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Fees
{
    public class FineCategoryViewModel
    {
        public int id { get; set; }
        public string? AuditKey { get; set; }
        [Display(Name = "Fine Amount")]
        [Required]
        [MaxLength(10)]
        public string fineamt { get; set; }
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
