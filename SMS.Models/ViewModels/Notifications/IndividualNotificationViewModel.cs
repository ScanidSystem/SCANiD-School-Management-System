using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Notifications
{
    public class IndividualNotificationViewModel
    {
        [Display(Name = "Standard")]
        [Required]
        public string std { get; set; }
        [Display(Name = "Division")]
        [Required]
        public string div { get; set; }
        [Display(Name = "Student Name")]
        [Required]
        public int name { get; set; }
        [Display(Name = "CARD / RFID")]
        public string cardid { get; set; }
        [Display(Name = "Mobile")]
        public string mobile { get; set; }
        public bool contact1selected { get; set; }
        [Display(Name = "Alternate Mobile")]
        public string alternatemobile { get; set; }
        [Display(Name = "Email")]
        public string email { get; set; }
        public bool contact2selected { get; set; }
        public bool emailselected { get; set; }
        [Display(Name = "Message Template")]
        [Required]
        public string messagetemplate { get; set; }
        [Display(Name = "Message")]
        [MaxLength(140)]
        [Required]
        public string message { get; set; }

        public List<ValuePairModel>? stds { get; set; }
        public List<ValuePairModel>? divs { get; set; }
        public List<ValuePairModel>? names { get; set; }
        public List<ValuePairModel>? messagetemplates { get; set; }
    }
}
