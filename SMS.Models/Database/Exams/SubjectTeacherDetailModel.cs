using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.Exams
{
    [Table("SubjectTeachersDetails")]
    public class SubjectTeacherDetailModel
    {
        [Key]
        public int id { get; set; }
        public string? teachername { get; set; }
        public string? subjectname { get; set; }
        public string? std { get; set;}
        public string? div { get; set; }
        public string? academicyear { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
    }
}
