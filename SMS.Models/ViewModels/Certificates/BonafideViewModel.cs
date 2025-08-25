using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Certificates
{
    public class BonafideViewModel
    {
        public int id { get; set; }
        [Display(Name ="Serial No")]
        public string? serialno { get; set; }
        [Display(Name = "Card Id")]
        public string? cardid { get; set; }
        [Display(Name = "Gr No")]
        public string? grno { get; set; }
        [Display(Name = "Surname")]
        public string? lname { get; set; }
        [Display(Name = "First Name")]
        public string? fname { get; set; }
        [Display(Name = "Middle Name")]
        public string? mname { get; set; }
        [Display(Name = "Mother Name")]
        [Required]
        [MinLength(1)]
        [MaxLength(50)]
        public string? mothername { get; set; }
        [Display(Name = "Religion")]
        public string? religion { get; set; }
        [Display(Name = "Caste")]
        public string? caste { get; set; }
        [Display(Name = "Sub Caste")]
        public string? subcaste { get; set; }
        [Display(Name = "Nationality")]
        public string? nationality { get; set; }
        [Display(Name = "Date Of Birth")]
        public string? dob { get; set; }
        [Display(Name = "Place Of Birth")]
        public string? placeofbirth { get; set; }
        public string? academic { get; set; }
        [Display(Name = "Saral Id")]
        public string? saralid { get; set; }
        [Display(Name = "Aadhar Number")]
        public string? aadharcard { get; set; }
        public string? issuedate { get; set; }
        [Display(Name = "Shift")]
        public string? shiftname { get; set; }
        [Display(Name = "Standard")]
        public string? std { get; set; }
        [Display(Name = "Division")]
        public string? div { get; set; }
        public string? photopath { get; set; }
        [Display(Name = "Account Name")]
        public string? accountname { get; set; }
        [Display(Name = "Full Name")]
        public string? fullname { get; set; }
        [Display(Name = "Date Of Birth In Words")]
        public string? dobwords { get; set; }
        [Display(Name = "Academic Year")]
        public string? academicyear { get; set; }
        [Required]
        [MaxLength(200)]
        [MinLength(1)]
        [Display(Name = "Remark")]
        public string? remark { get; set; }
        public string? admissionstd { get; set; }
        public string? IQLD { get; set; }
        [Display(Name = "School Section")]
        public string? schoolsection { get; set; }
        public string? leftstatus { get; set; }
        [Display(Name = "Date Of Admission")]
        public string? doa { get; set; }
        [Display(Name = "Category")]
        public string? category { get; set; }
        public bool isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
    }
}
