using SMS.Models.IActiveInterface;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.StudentPromotion
{
    [Table("stdpromotion")]
    public class PromotedStandardModel:IEntity
    {
        [Key]
        public int id { get; set; }
        public string? AuditKey { get; set; }
        public string? std { get; set; }
        public string? promotedstd { get; set; }
        public int? promotedstdId { get; set; }
        public int? StdId { get; set; }
        public bool isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public int? OrgId { get; set; }
    }
}
