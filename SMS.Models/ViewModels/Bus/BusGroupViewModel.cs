using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Bus
{
    public class BusGroupViewModel
    {
        public int id { get; set; }
        [Display(Name = "Bus Group")]
        [Required]
        [RegularExpression(RegExpression.Alphanumeric,ErrorMessage =RegExpression.AlphanumericError)]
        public string busgroupname { get; set; }=string.Empty;
        [Display(Name = "Description")]
        public string? description { get; set; }
        public bool isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public string? AuditKey { get; set; }
    }
}
