using SMS.Models.IActiveInterface;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.Bus
{
    [Table("BusStudentMaster")]
    public class BusStudentModel:IEntity
    {
        [Key]
        public int id { get; set; }
        public string? AuditKey { get; set; }
        public string studentname { get; set; }
        public string? address { get; set; }
        public string? mob { get; set; }

        public int? StanderdId { get; set; }
        public string? std { get; set; }
        public int? DivisionId { get; set; }
        public string? div { get; set; }
        public int? SectionId { get; set; }
        public string? section { get; set; }
        public string? sectionagain { get; set; }
        public string? cardid { get; set; }
        public string? grno { get; set; }
        public string? mobile2 { get; set; }
        public string? rfid { get; set;}
        public int? BusNumberId { get; set; }
        public string? busnumber { get; set; }
        public int? BusGroupId { get; set; }
        public string? busgroupname { get; set;}
        public string? academicyear { get; set; }
        public bool isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public int? OrgId { get; set; }

    }
}
