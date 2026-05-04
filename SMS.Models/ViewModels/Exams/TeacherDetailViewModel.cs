using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Exams
{
    public class TeacherDetailViewModel
    {
        public int id { get; set; }

        [Required]
        [Display(Name = "Teacher")]
        public int? TeacherId { get; set; }
        [NotMapped]
        public string? teachername { get; set; }
        [Required]
        [Display(Name = "Designation")]
        public int? DesignationId { get; set; }
        public string? designation { get; set; }
        [Required]
        [Display(Name = "Standard")]
        public int StanderdId { get; set; }
        public string? std { get; set; }
        [Required]
        [Display(Name = "Division")]
        public int? DivisionId { get; set; }
        public string? div { get; set; }
        public string? AuditKey { get; set; }
        public string? academicyear { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public List<ValuePairModel>? teachernames { get; set; }
        public List<ValuePairModel>? stds { get; set; }
        public List<ValuePairModel>? divs { get; set; }
        public List<ValuePairModel>? designations { get; set; }

       
      
     
    }
}
