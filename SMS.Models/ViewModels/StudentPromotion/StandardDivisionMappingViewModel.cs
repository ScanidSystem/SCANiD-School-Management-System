using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.StudentPromotion
{
    public class StandardDivisionMappingViewModel
    {
        public int id { get; set; }
        public string? AuditKey { get; set; }
        [Display(Name ="School Section")]
        [Required]
        public string shiftname { get; set; }
        [Display(Name = "Standard")]
        [Required]
        public string std { get; set; }
        [Display(Name = "Division")]
        [Required]
        public string div { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public List<ValuePairModel>? sections { get; set; }
        public List<ValuePairModel>? standards { get; set; }
        public List<ValuePairModel>? divisions { get; set; }
    }
}
