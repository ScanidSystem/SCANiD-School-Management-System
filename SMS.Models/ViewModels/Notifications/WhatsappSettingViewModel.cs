using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Notifications
{
    public class WhatsappSettingViewModel
    {
        public int id { get; set; }
        public string? AuditKey { get; set; }
        [Display(Name = "Provider")]
        [Required]
        public string provider { get; set; }
        [Display(Name = "Url")]
        [Required]
        [MaxLength(500)]
        public string? url { get; set; }
        [Display(Name = "Username")]
        [MaxLength(50)]
        public string? username { get; set; }
        [Display(Name = "Password")]
        [MaxLength(50)]
        [DataType(DataType.Password)]
        [RegularExpression(RegExpression.Password,ErrorMessage =RegExpression.PasswordError)]
        public string? password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [MaxLength(50)]
        [Compare("password",ErrorMessage = "Passwords are not matching")]
        public string? Confirmpassword {  get; set; }

        [Display(Name = "Default Provider")]
        public bool defaultsender { get; set; }
        [Display(Name = "Authrization Code")]
        [Required]
        [MaxLength(100)]
        public string? authrization { get; set; }
        [Display(Name = "Namespace Code")]
        [Required]
        [MaxLength(100)]
        public string? namespacecode { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public List<ValuePairModel>? whatsappproviders { get; set; }
    }
}
