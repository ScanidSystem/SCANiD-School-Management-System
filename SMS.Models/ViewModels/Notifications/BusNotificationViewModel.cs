using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Notifications
{
    public class BusNotificationViewModel
    {
        [Display(Name = "Section")]
        [Required]
        public string section { get; set; }
        [Display(Name = "Bus Group")]
        [Required]
        public string busgroup { get; set; }
        [Display(Name = "Message Template")]
        [Required]
        public string messagetemplate { get; set; }
        [Display(Name = "Message")]
        [MaxLength(140)]
        [Required]
        public string message { get; set; }

        public List<ValuePairModel>? sections { get; set; }
        public List<ValuePairModel>? busgroups { get; set; }
        public List<ValuePairModel>? messagetemplates { get; set; }
    }
}
