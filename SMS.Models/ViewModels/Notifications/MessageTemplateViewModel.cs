using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Notifications
{
    public class MessageTemplateViewModel
    {
        public Int64 id { get; set; }
        [Required]
        [Display(Name = "Message Template")]
        [MaxLength(140)]
        public string? smstext { get; set; }
        [Required]
        [Display(Name = "DLT Template Id")]
        [MaxLength(140)]
        public string dlttempid { get; set; }
        [Display(Name = "In Message")]
        [MaxLength(10)]
        public string insms { get; set; }
        [Display(Name = "Out Message")]
        [MaxLength(10)]
        public string outsms { get; set; }
        [Display(Name = "General Message")]
        [MaxLength(10)]
        public string general { get; set; }
        [Required]
        [Display(Name = "Message For")]
        [MaxLength(50)]
        public string isstudent { get; set; }
        public bool isactive { get; set; }
        public string? createdby { get; set; }
        public DateTime? createdon { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        [Display(Name = "In SMS")]
        public bool isinsms { get; set; }
        [Display(Name = "Out SMS")]
        public bool isoutsms { get; set; }
        [Display(Name = "General SMS")]
        public bool isgenerasms { get; set; }
        public List<ValuePairModel>? SmsTypes { get; set; }
    }
}
