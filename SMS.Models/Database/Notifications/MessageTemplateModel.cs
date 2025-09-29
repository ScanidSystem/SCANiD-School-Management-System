using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.Notifications
{
    [Table("SMSTemp")]
    public class MessageTemplateModel
    {
        [Key]
        public int id { get; set; }
        public string? smstext { get; set; }
        public string? dlttempid { get; set; }
        public string? insms { get; set; }
        public string? outsms { get; set; }
        public string? general { get; set; }
        public string? isstudent { get; set; }
        public bool? isactive { get; set; }
        public string? createdby { get; set; }
        public DateTime? createdon { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
    }
}
