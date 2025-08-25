using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Fees
{
    public class FreeshipRuleViewModel
    {
        public int id { get; set; }
        [Display(Name = "Freeship Rule")]
        // [Required]
        [MaxLength(200)]
        public string? rulename { get; set; }
        [Display(Name = "Fees Account")]
         // [Required]
        [MaxLength(200)]
        public string? accountname { get; set; }
        [Display(Name = "Fees Header")]
        // [Required]
        [MaxLength(500)]
        public string? feeheadername { get; set; }
        [Display(Name = "Fees Category")]
        // [Required]
        [MaxLength(200)]
        public string? feecategory { get; set; }
        public string? amount { get; set; }
        [Display(Name = "Freeship %")]
        // [Required]
        [MaxLength(2)]
        public string? percent { get; set; }
        public string percentamt { get; set; }
        public string? partial { get; set; }
        public bool? isactive { get; set; }
        public string? createdby { get; set; }
        public DateTime? createdon { get; set; }
        public string? lastupdatedby { get; set; }
        public DateTime? lastupdatedon { get; set; }

        public List<ValuePairModel>? FeesAccounts { get; set; }
        public List<ValuePairModel>? FeesHeaders { get; set; }
        public List<ValuePairModel>? FeesCategories { get; set; }
        public List<ValuePairModel>? FreeshipRules { get; set; }

        [NotMapped]
        public Int64 freeshipamt { get; set; }
        [NotMapped]
        public string? month { get; set; }
        [NotMapped]
        public Int64 particularamt { get; set; }
    }
}
