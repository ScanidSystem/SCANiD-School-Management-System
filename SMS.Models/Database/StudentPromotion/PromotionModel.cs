using SMS.Models.IActiveInterface;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.StudentPromotion
{
    [Table("promotion")]
    public class PromotionModel:IEntity
    {
        [Key]
        public int id { get; set; }
        public string rollno { get; set; }
        public string grno { get; set; }
        public string studentname { get; set; }
        public string std { get; set; }
        public string div { get; set; }
        public string examname { get; set; }
        public string newstd { get; set; }
        public string newdiv { get; set; }
        public string academicyear { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public bool isactive { get; set; }
        public string? AuditKey { get; set; }
        public int? OrgId { get; set; }
    }
}
