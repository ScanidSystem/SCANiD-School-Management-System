using SMS.Models.IActiveInterface;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Reports
{
    [Table("reportsettings")]
    public class ReportSettingsModel:IEntity
    {
        [Key]
        public int id { get; set; }
        public string? AuditKey {  get; set; }
        public string report { get; set; }
        public string reporttype { get; set; }
        public bool isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public int? OrgId { get; set; }


    }
}
