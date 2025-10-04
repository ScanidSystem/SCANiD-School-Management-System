using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Bus
{
    public class BusStudentViewModel
    {
        public int id { get; set; }

        public string? AuditKey { get; set; }

        [RegularExpression(RegExpression.OnlyAlphabets,ErrorMessage =RegExpression.OnlyAlphabets)]
        public string studentname { get; set; }
        [Display(Name = "Student")]
        [Required]
        [RegularExpression(RegExpression.Alphanumeric, ErrorMessage = RegExpression.Alphanumeric)]
        public int studentid { get; set; }
        [Display(Name = "Bus Stop")]
        [Required]
        public string? address { get; set; }
        [Display(Name = "Mobile")]
        [Required]
        [MaxLength(10)]
        [RegularExpression(RegExpression.PhoneNumber, ErrorMessage = RegExpression.PhoneNumberError)]
        public string? mob { get; set; }
        [Display(Name = "Standard")]
        [Required]
        public int? StanderdId { get; set; }
        public string? std { get; set; }
        [Display(Name = "Division")]
        [Required]
        public int? DivisionId { get; set; }
        public string? div { get; set; }
        [Display(Name = "Section")]
        [Required]
        public int SectionId { get; set; }
        public string? section { get; set; }
        public string? sectionagain { get; set; }
        [Display(Name = "Card Id")]
        public string? cardid { get; set; }
        [Display(Name = "GR No")]
        [Required]
        public string? grno { get; set; }
        [Display(Name = "Alternate Mobile")]
        public string? mobile2 { get; set; }
        [Display(Name = "RFID")]
        public string? rfid { get; set; }
        [Display(Name = "Bus Number")]
        [Required]
        public int BusNumberId { get; set; }
        public string? busnumber { get; set; }
        [Display(Name = "Bus Group")]
        [Required]
        public int BusGroupId { get; set; }
        public string? busgroupname { get; set; }
        [Display(Name = "Academic Year")]
        [Required]
        public string? academicyear { get; set; }
        public bool isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public List<ValuePairModelId>? busnumbers { get; set; }
        public List<ValuePairModelId>? busgroups { get; set; }
        public List<ValuePairModelId>? sections { get; set; }
        public List<ValuePairModelId>? stds { get; set; }
        public List<ValuePairModelId>? divs { get; set; }
        public List<ValuePairModelId>? students { get; set; }

        
    }
}
