using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Masters
{
    public class OrganizationViewModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Organization Name")]
        [RegularExpression(RegExpression.Alphanumeric,ErrorMessage =RegExpression.AlphanumericError)]
        public string? Name { get; set; }
        [Required]
        [Display(Name = "Organization Code")]
        [MaxLength(4)]
        [RegularExpression(RegExpression.OnlyAlphabets, ErrorMessage = RegExpression.OnlyAlphabets)]
        public string? Code { get; set; }
        public string? AuditKey { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }

    }

    public class OrganizationSearchViewModel
    {
        public string? NameSearch { get; set; }
    }
}
