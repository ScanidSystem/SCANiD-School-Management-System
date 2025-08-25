using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Fees
{
    public class FeesHeaderViewModel
    {
        public int id { get; set; }
        public string? fee_code { get; set; }
        [Display(Name ="Fee Header")]
        [Required]
        public string fee_header { get; set; }
        [Display(Name = "Month")]
        [Required]
        public string? month { get; set; }
        [Display(Name = "Due Date")]
        [Required]
        public string? duedate { get; set; }
        public string? tick { get; set; }
        [Display(Name = "Fee Category")]
        [Required]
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
        public List<ValuePairModel>? FeesCategories { get; set; }
        public List<ValuePairModel>? Months { get; set; }
        public bool selected { get; set; }
        public int srno { get; set; }

    }
}
