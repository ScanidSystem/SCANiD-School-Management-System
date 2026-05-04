using SMS.Models.IActiveInterface;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.Fees
{
    [Table("fourthchildmaster")]
    public class FourthChildModel:IEntity
    {
        [Key]
        public int id { get; set; }
        public string? AuditKey { get; set; }
        public int? OrgId { get; set; }
        public string std { get; set; }
        public string? feeparticular { get; set; }
        public string academicyear { get; set; }
        public bool isactive { get; set; }
        public string? createdby { get; set; }
        public DateTime? createdon { get; set; }
        public string? lastupdatedby { get; set; }
        public DateTime? lastupdatedon { get; set; }
    }
}
