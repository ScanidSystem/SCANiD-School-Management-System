using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Notifications
{
    public class StaffNotificationViewModel
    {

        [Display(Name = "Shift")]
        [Required]
        public string shift { get; set; }
        [Display(Name = "Staff")]
        public string staff { get; set; }
        [Display(Name = "Message Template")]
        [Required]
        public string messagetemplate { get; set; }
        [Display(Name = "Message")]
        [MaxLength(140)]
        [Required]
        public string message { get; set; }
        public List<ValuePairModel>? shifs { get; set; }
        public List<ValuePairModel>? staffs { get; set; }
        public List<ValuePairModel>? messagetemplates { get; set; }
    }
}
