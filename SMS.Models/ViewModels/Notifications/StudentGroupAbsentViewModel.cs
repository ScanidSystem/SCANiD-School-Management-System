using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Notifications
{
    public class StudentGroupAbsentViewModel
    {
        [Display(Name = "Shift")]
        [Required]
        public string shift { get; set; }
        [Display(Name = "Standard")]
        [Required]
        public string std { get; set; }
        [Display(Name = "Division")]
        [Required]
        public string div { get; set; }
        [Display(Name = "Send SMS To Teacher")]
        public bool classteacher { get; set; }
        public List<ValuePairModel>? shifts { get; set; }
        public List<ValuePairModel>? stds { get; set; }
        public List<ValuePairModel>? divs { get; set; }
    }
}
