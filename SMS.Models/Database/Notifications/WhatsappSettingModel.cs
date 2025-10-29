using SMS.Models.IActiveInterface;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.Notifications
{
    [Table("whatsappsettings")]
    public class WhatsappSettingModel:IEntity
    {
        [Key]
        public int id { get; set; }
        public string? AuditKey {  get; set; }
        public int? OrgId { get; set; }
        public string provider { get; set; }
        public string? url { get; set; }
        public string? username { get; set; }
        public string? password { get; set; }
        public bool defaultsender { get; set; }
        public string? authrization { get; set; }
        public string? namespacecode { get; set; }
        public bool isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
    }
}
