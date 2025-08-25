using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Notifications
{
    public class SmsSettingsViewModel
    {
        public int id { get; set; }
        [Display(Name = "Provider")]
        [Required]
        [MaxLength(500)]
        public string? smsprovider { get; set; }
        [Display(Name = "Url")]
        // [Required]
        [MaxLength(500)]
        public string? smsurl { get; set; }
        [Display(Name = "Username")]
        // [Required]
        [MaxLength(100)]
        public string? smsuser { get; set; }
        [Display(Name = "Password")]
        // [Required]
        [MaxLength(100)]
        public string? smspassword { get; set; }
        [Display(Name = "SMS Type")]
        [MaxLength(100)]
        public string? smstype { get; set; }
        [Display(Name = "Sender Id")]
        [Required]
        [MaxLength(100)]
        public string? senderid { get; set; }
        public string? activesms { get; set; }
        [Display(Name = "Entity Id / Api Key")]
        [Required]
        [MaxLength(100)]
        public string? entityid { get; set; }
        public bool isactive { get; set; }
        public string? createdby { get; set; }
        public DateTime? createdon { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        [Display(Name ="Default SMS Sender")]
        public bool isactivesms { get; set; }
        public List<ValuePairModel>? smsproviders { get; set; } 
    }
}
