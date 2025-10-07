using Microsoft.AspNetCore.Mvc.ModelBinding;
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
    public class ExamMasterViewModel
    {
        public int id { get; set; }
        public string? AuditKey { get; set; }
        [Required]
        [Display(Name = "Exam Name")]
        [MaxLength(200)]
        public string examname { get; set; }
        [Required]
        [Display(Name = "Exam Order")]
        public int? examorder { get; set; }
        public int? std { get; set; }
        public string? academicyear { get; set; }
        public string? month { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public string? examcode { get; set; }
        public string? standard { get; set; }
        public List<ValuePairModel>? months { get; set; }
        public List<ValuePairModel>? stds { get; set; }
        [Display(Name = "Grand total")]
        public bool grandtotal { get; set; }
    }
}
