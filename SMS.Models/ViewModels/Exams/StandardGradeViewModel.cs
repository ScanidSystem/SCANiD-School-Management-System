using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Exams
{
    public class StandardGradeViewModel
    {
        public int id { get; set; }
        public string? AuditKey { get; set; }
        [Required]
        [Display(Name = "Minimum Marks")]
        public int minmarks { get; set; }
        [Required]
        [Display(Name = "Max Marks")]
        public int maxmarks { get; set; }
        [Required]
        [Display(Name = "Standard")]
        public int standard { get; set; }
        [Required]
        [Display(Name = "Grade")]
        public int grade { get; set; }
        public string? academicyear { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public string? standardname { get; set; }
        public string? gradename { get; set; }
        public List<ValuePairModel>? standards { get; set; }
        public List<ValuePairModel>? grades { get; set; }
    }
}
