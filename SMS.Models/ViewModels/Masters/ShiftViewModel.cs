using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMS.Models.ViewModels.Helpers;

namespace SMS.Models.ViewModels.Masters
{
    public class ShiftViewModel
    {
        public int id { get; set; }
        [Display(Name = "Shift Name")]
        [Required]
        [RegularExpression(RegExpression.Alphanumeric, ErrorMessage = RegExpression.AlphanumericError)]
        [MaxLength(100)]
        public string shiftname { get; set; } = string.Empty;
        [Display(Name = "Is Out Punch")]
        public string? isoutpunch { get; set; }
        [Display(Name = "Start Time")]
        [Required]
        [MaxLength(50)]
        [DataType(DataType.Time)]
        public string? starttime { get; set; }
        [Display(Name = "End Time")]
        [Required]
        [MaxLength(50)]
        [DataType(DataType.Time)]
        public string? endtime { get; set; }
        [Display(Name = "Grace Time")]
        [Required]
        [DataType(DataType.Time)]
        public string? graceintime { get; set; }
        [Display(Name = "Span Time")]
        [Required]
        [DataType(DataType.Time)]
        public string? spanintime { get; set; }
        [Display(Name = "Lunch Start Time")]
        [Required]
        [DataType(DataType.Time)]
        public string? lunchstart { get; set; }
        [Display(Name = "Lunch End Time")]
        [Required]
        public string? lunchend { get; set; }
        [Display(Name = "Sr No")]
        public string? srno { get; set; }
        [Display(Name = "Description")]
        [Required]
        [RegularExpression(RegExpression.DescriptionRegex, ErrorMessage = RegExpression.DescriptionLength)]
        [MaxLength(100)]
        public string? description { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public string? AuditKey { get; set; }
        public List<ValuePairModel>? outpunchs { get; set; }
    }
}
