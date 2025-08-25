using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.Notifications
{
    [Table("SmsSettings")]
    public class SmsSettingsModel
    {
        [Key]
        public int id { get; set; }
        public string? smsprovider { get; set; }
        public string? smsurl { get; set; }
        public string? smsuser { get; set; }
        public string? smspassword { get; set; }
        public string? smstype { get; set; }
        public string? senderid { get; set; }
        public string? activesms { get; set; }
        public string? entityid { get; set; }
        public bool isactive { get; set; }
        public string? createdby { get; set; }
        public DateTime? createdon { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
    }
}
