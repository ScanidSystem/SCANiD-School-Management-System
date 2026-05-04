using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Masters
{
    public class StateViewModel
    {
        public int id { get; set; }
        [Display(Name = "State")]
        [Required]
        [RegularExpression(RegExpression.OnlyAlphabets, ErrorMessage = RegExpression.OnlyAlphabetsError)]
        [StringLength(60)]
        public string state { get; set; }

        [Display(Name = "Country")]
        public int countryid { get; set; }

        [NotMapped]
        public string? CountryName { get; set; }
        [Display(Name = "Description")]
        [MaxLength(50)]
        public string? description { get; set; }
        public string? AuditKey { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
    }
}
