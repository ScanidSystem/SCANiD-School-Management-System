using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Masters
{
    public class AdmissionTypeViewModel
    {
        public int id { get; set; }
        [Required]
        [DataType(DataType.Text)]
        [RegularExpression(RegExpression.OnlyAlphabets, ErrorMessage = RegExpression.OnlyAlphabetsError)]
        [Display(Name = "Admission Type")]
        [MaxLength(50)]
        public string admissiontype { get; set; } = string.Empty;
        [Display(Name = "Description")]
        [MaxLength(100)]
        [RegularExpression(RegExpression.DescriptionRegex, ErrorMessage =RegExpression.DescriptionLength)]
        public string? description { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public string? AuditKey { get; set; }
    }
}
