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
    public class ExamViewModel
    {
        public int id { get; set; }
        public string? AuditKey { get; set; }
        [Required]
        [Display(Name = "Exam Name")]
        [MaxLength(200)]
        [RegularExpression(RegExpression.Alphanumeric,ErrorMessage =RegExpression.AlphanumericError)]
        public string examname { get; set; }
        [Required]
        [Display(Name = "Exam Order")]
        public int? examorder { get; set; }
        [Required]
        [Display(Name = "Standard")]
        public int? std { get; set; }
        [Required]
        [Display(Name = "Month")]
        public string month { get; set; }
        [Display(Name = "Written")]
        public bool writeen { get; set; }
        [Display(Name = "Oral")]
        public bool oral { get; set; }
        [Display(Name = "Practical")]
        public bool practical { get; set; }
        [Display(Name = "Project")]
        public bool project { get; set; }
        [Display(Name = "Daily Observation")]
        public bool dailyobservation { get; set; }
        [Display(Name = "Activity")]
        public bool activity { get; set; }
        [Display(Name = "Self Study")]
        public bool selfstudy { get; set; }
        [Display(Name = "Summative Written")]
        public bool summativewriteen { get; set; }
        [Display(Name = "Summative Oral")]
        public bool summativeoral { get; set; }
        [Display(Name = "Other")]
        public bool other { get; set; }
        [Display(Name = "Unit Test")]
        public bool unittest { get; set; }
        [Display(Name = "Formative Total")]
        public bool formativetotal { get; set; }
        [Display(Name = "Summative Total")]
        public bool summativetotal { get; set; }
        [Display(Name = "Grand total")]
        public bool grandtotal { get; set; }
        [Display(Name = "Grade")]
        public bool grade { get; set; }
        [Display(Name = "Average")]
        public bool average { get; set; }
        public string? academicyear { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public List<ValuePairModel>? months { get; set; }
        public List<ValuePairModel>? stds { get; set; }

        public List<ValuePairModel> ExamList { get; set; } = new List<ValuePairModel>();

        public string? standard { get; set; }
     
        public string? examcode { get; set; }
    }
}
