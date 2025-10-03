using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Staff
{
    public class DesignationViewModel
    {
        public int id { get; set; }
        [Display(Name = "Designation")]
        [Required]
        [MaxLength(50)]
        [RegularExpression(RegExpression.Alphanumeric,ErrorMessage =RegExpression.AlphanumericError)]
        public string? desig { get; set; }
        [Display(Name = "Designation")]
        [MaxLength(50)]
        public string? description { get; set; }
        public bool isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public string? AuditKey { get; set; }
    }
}
