using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.Notifications
{
    [Table("EmailSettings")]
    public class EmailSettingsModel
    {
        [Key]
        public int id { get; set; }
        public string email { get; set; }
        public string password { get; set; }
        public string smtpserver { get; set; }
        public string port { get; set; }
        public bool isactive { get; set; }
        public string? createdby { get; set; }
        public DateTime? createdon { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
    }
}
