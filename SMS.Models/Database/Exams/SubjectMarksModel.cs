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
    [Table("SubjectMaster")]
    public class SubjectMarksModel:IEntity
    {
        [Key]
        public int id { get; set; }
        public string? AuditKey { get; set; }
        public int? OrgId { get; set; }
        public string srno { get; set; }
        public int subject { get; set; }
        public int std { get; set; }
        public int examname { get; set; }
        public string minmarks { get; set; }
        public string maxmarks { get; set; }
        public int check { get; set; }
        public int grade { get; set; }
        public int scholastic_academic { get; set; }
        public int scholastic_nonacademic { get; set; }
        public string academicyear { get; set; }
        public bool isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
    }
}
