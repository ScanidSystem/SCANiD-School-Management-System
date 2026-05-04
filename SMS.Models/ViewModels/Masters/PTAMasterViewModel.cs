using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Masters
{
    public class PTAMasterViewModel
    {
        public int id { get; set; }
        [Display(Name = "Parent Name")]
        [Required]
        [MaxLength(100)]
        [RegularExpression(RegExpression.OnlyAlphabets, ErrorMessage = RegExpression.OnlyAlphabetsError)]
        public string parentname { get; set; } = string.Empty;
        [Display(Name = "Address")]
        [Required]
        public string? address { get; set; }
        [Display(Name = "Mobile")]
        [Required]
        [DataType(DataType.PhoneNumber)]
        [MaxLength(10)]
        [RegularExpression(RegExpression.PhoneNumber, ErrorMessage = RegExpression.PhoneNumberError)]
        public string? mob { get; set; }
        [Display(Name = "Office No.")]
        public string? offno { get; set; }
        [Display(Name = "Child Name")]
        [Required]
        public string? childname { get; set; }
        [Display(Name = "Standard")]
        [Required]
        public int StdId { get; set; }
       
       
        public string? std { get; set; }
        [Display(Name = "Division")]
        [Required]
        public int DivId { get; set; }
        public string? div { get; set; }
        [Display(Name = "Section")]
        [Required]
        public int SectionId { get; set; }
        public string? section { get; set; }
        [Display(Name = "Student")]
        [Required]
        public int studentid { get; set; }
        public string? photopath { get; set; }
        [Display(Name = "Gr No")]
        [Required]
        public string? grno { get; set; }
        [Display(Name = "Academic Year")]
        [Required]
        public string? academicyear { get; set; }
        public bool isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public string? AuditKey { get; set; }
        public List<ValuePairModel>? sections { get; set; }
        public List<ValuePairModel>? stds { get; set; }
        public List<ValuePairModel>? divs { get; set; }
        public List<ValuePairModel>? parents { get; set; }
        public List<ValuePairModel>? mobiles { get; set; }
        public List<ValuePairModel>? students { get; set; }
    }
}
