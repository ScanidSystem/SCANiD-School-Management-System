using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Masters
{
    public class StandardViewModel
    {
        public int id { get; set; }
        [Display(Name = "Standard")]
        [Required]
        [RegularExpression(RegExpression.Alphanumeric, ErrorMessage = RegExpression.AlphanumericError)]
        [MinLength(1)]
        [MaxLength(50)]
        public string std { get; set; } = string.Empty;
        [Display(Name = "Description")]
        [MaxLength(50)]
        [RegularExpression(RegExpression.Alphanumeric, ErrorMessage = RegExpression.AlphanumericError)]
        public string? description { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public bool? Tick { get; set; }
        [NotMapped]
        public long totalfees { get; set; }
        public string? AuditKey { get; set; }
    }
}
