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
    [Table("ptamaster")]
    public class PTAMasterModel:IEntity
    {
        [Key]
        public int id { get; set; }
        public string parentname { get; set; }
        public string? address { get; set; }
        public string? mob { get; set; }
        public string? offno { get; set; }
        public string? childname { get; set; }

        public int StdId { get; set; }
        public int DivId { get; set; }
        public int SectionId { get; set; }

        public string? std { get; set; }
        public string? div { get; set; }
        public string? section { get; set; }
        public string? photopath { get; set; }
        public string? grno { get; set; }
        public string? academicyear { get; set; }
        public bool isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public string? AuditKey { get; set; }
        public int? OrgId { get; set; }
    }
}
