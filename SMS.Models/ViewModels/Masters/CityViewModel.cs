using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Masters
{
    public class CityViewModel
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [Display(Name = "City Name")]
        [RegularExpression(RegExpression.Alphanumeric, ErrorMessage = RegExpression.AlphanumericError)]
        public string? CityName { get; set; }
        [Required]
        [Display(Name = "State Name")]
        public int StateId { get; set; }
        [Required]
        [Display(Name = "Country Name")]
        public int CountryId { get; set; }
        public string? AuditKey { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }

        [NotMapped]
        public string? CountryName { get; set; }
        [NotMapped]
        public string? StateName { get; set; }
        public int? OrgId { get; set; }
    }
}
