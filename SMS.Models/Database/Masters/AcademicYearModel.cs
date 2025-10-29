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
    [Table("academicyear")]
    public class AcademicYearModel : IEntity
    {
        [Key]
        public int id { get; set; }
        public string? AuditKey { get; set; }
        public string year { get; set; }
        public int? OrgId { get; set; }
        public string? databasename { get; set; }
        public string? description { get; set; }
        public bool isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
      

    }
}
