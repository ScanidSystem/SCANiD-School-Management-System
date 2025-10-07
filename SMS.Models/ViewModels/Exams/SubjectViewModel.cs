using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace SMS.Models.ViewModels.Exams
{
    public class SubjectViewModel
    {
        public int id { get; set; }
        [Required]
        [Display(Name = "Subject")]
        [MaxLength(200)]
        [RegularExpression(RegExpression.Alphanumeric, ErrorMessage = RegExpression.AlphanumericError)]
        public string subject { get; set; }
        public string? AuditKey { get; set; }

        [Display(Name = "Description")]
        public string? description { get; set; }
        public string? acamdeicyear { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [ScaffoldColumn(false)] // hides it from scaffolding forms

        public string? subjectCode { get; private set; }


    }
}
