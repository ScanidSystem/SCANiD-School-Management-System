using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Fees
{
    public class FourthChildViewModel
    {
        public int id { get; set; }
        public string? AuditKey { get; set; }
        [Required]
        [Display(Name = "Standard")]
        public string std { get; set; }
        [Required]
        [Display(Name = "Fee Header")]
        public string feeparticular { get; set; }
        public string? academicyear { get; set; }
        public bool? isactive { get; set; }
        public string? createdby { get; set; }
        public DateTime? createdon { get; set; }
        public string? lastupdatedby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public List<ValuePairModel>? stds {get;set;}
        public List<ValuePairModel>? particulars { get; set; }
    }
}
