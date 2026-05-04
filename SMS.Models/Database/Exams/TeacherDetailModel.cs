using SMS.Models.IActiveInterface;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.Exams
{
    [Table("TeachersDetails")]
    public class TeacherDetailModel:IEntity
    {
        [Key]
        public int id { get; set; }
        public string? AuditKey { get; set; }
        public int? OrgId { get; set; }
        public int TeacherId { get; set; }
        public int? DesignationId { get; set; }
        public int? StanderdId { get; set; }
        public int? DivisionId { get; set; }
        public string? academicyear { get; set; }
        public bool isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }

        [NotMapped]
        public string? teachername { get; set; }
        [NotMapped]
        public string? designation { get; set; }
        [NotMapped]
        public string? std { get; set; }
        [NotMapped]
        public string? div { get; set; }
    }
}
