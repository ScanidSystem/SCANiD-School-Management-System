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
        [Required]
        [Display(Name = "Exam Name")]
        [MaxLength(200)]
        public string examname { get; set; }
        [Required]
        [Display(Name = "Exam Order")]
        public int examorder { get; set; }
       
        public string? academicyear { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public string? examcode { get; set; }
    }
}
