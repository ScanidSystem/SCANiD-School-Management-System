using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.StudentPromotion
{
    public class PromotedStandardViewModel
    {
        public int id { get; set; }

        [Display(Name = "Promoted Standard")]
        [Required]
        public int promotedstdId { get; set; }
        public string? promotedstd { get; set; }

        [Display(Name ="Standard")]
        [Required]
        public int StdId { get; set; }
        public string? std { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public string? AuditKey { get; set; }
        public List<ValuePairModelId>? standards { get; set; }
    }
}
