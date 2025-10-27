using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Reports
{
    public class ReportSettingsViewModel
    {
        public int id { get; set; }
        public string? AuditKey { get; set; }
        [Display(Name = "Report Name")]
        [Required]
        [MaxLength(200)]
        public string report { get; set; }
        [Display(Name = "Report Type")]
        [Required]
        [MaxLength(200)]
        public string reporttype { get; set; }
        public bool isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public List<ValuePairModel>? reporttypes { get; set; }
    }
}
