using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Notifications
{
    public class StudentClassWiseNotificationModel
    {
        [Display(Name = "Standard")]
        [Required]
        public string std { get; set; }
        [Display(Name = "Division")]
        [Required]
        public string div { get; set; }
        [Display(Name = "Division")]
        [Required]
        public string students { get; set; }
        [Display(Name = "Message Template")]
        [Required]
        public string messagetemplate { get; set; }
        [Display(Name = "Message")]
        [Required]
        public string message { get; set; }

        public List<ValuePairModel>? stds { get; set; }
        public List<ValuePairModel>? divs { get; set; }
        public List<ValuePairModel>? messagetemplates { get; set; }
    }
}
