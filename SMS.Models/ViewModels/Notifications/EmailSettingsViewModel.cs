using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Notifications
{
    public class EmailSettingsViewModel
    {
        public int id { get; set; }
        [Required]
        [Display(Name = "Email")]
        [DataType(DataType.EmailAddress)]
        [MaxLength(200)]
        public string email { get; set; }
        [Required]
        [Display(Name = "Password")]
        [MaxLength(50)]
        public string password { get; set; }
        [Required]
        [Display(Name = "SMTP Server")]
        [MaxLength(200)]
        public string smtpserver { get; set; }
        [Required]
        [Display(Name = "SMTP Port")]
        [MaxLength(10)]
        public string port { get; set; }
        public bool isactive { get; set; }
        public string? createdby { get; set; }
        public DateTime? createdon { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
    }
}
