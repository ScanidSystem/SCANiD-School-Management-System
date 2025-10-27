using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Exams
{
    public class SubjectTeacherDetailViewModel
    {
        public int id { get; set; }
        public string? AuditKey { get; set; }
        [Required]
        [Display(Name = "Teacher")]
        public int TeacheId { get; set; }
        public string? teachername { get; set; }
        [Required]
        [Display(Name = "Subject")]
        public int SubjectId { get; set; }
        public string? subjectname { get; set; }
        [Required]
        [Display(Name = "Standard")]
        public int StanderdId { get; set; }
        public string? std { get; set; }
        [Required]
        [Display(Name = "Division")]
        public int divisionId { get; set; }
        public string? div { get; set; }
        public string? academicyear { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }

        public List<ValuePairModel>? teachernames { get; set; }
        public List<ValuePairModel>? subjectnames { get; set; }
        public List<ValuePairModel>? stds { get; set; }
        public List<ValuePairModel>? divs { get; set; }
    }
}
