using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Masters
{
    public class CountryViewModel
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [Display(Name ="Country Name")]
        [RegularExpression(RegExpression.OnlyAlphabets,ErrorMessage =RegExpression.OnlyAlphabets)]
        public string CountryName { get; set; }
        [Display(Name = "Country Code")]
        public string CountryCode { get; set; }
        public string? AuditKey { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
    }
}
