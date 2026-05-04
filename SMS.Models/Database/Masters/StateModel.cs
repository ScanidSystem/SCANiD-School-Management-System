using SMS.Models.IActiveInterface;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.Masters
{
    [Table("states")]
    public class StateModel:IEntity
    {
        [Key]
        public int id { get; set; }
        public string? AuditKey { get; set; }
        [NotMapped]
        public int? OrgId { get; set; }
        public string state { get; set; }
        public int? CountryId { get; set; }
        public string? description { get; set; }
        public bool isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
    }
}
