using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Certificates
{
    public class LeavingCertificateViewModel
    {
        public int id { get; set; }
        public string? AuditKey { get; set; }

        [Display(Name ="Leaving Certificate No.")]
        public string? lcno { get; set; }
        [Display(Name = "First Name")]
        public string? fname { get; set; }
        [Display(Name = "Middle Name")]
        public string? mname { get; set; }
        [Display(Name = "Surname")]
        public string? lname { get; set; }
        public string? fullname { get; set; }
        [Display(Name = "Standard")]
        public string? std { get; set; }
        [Display(Name = "Division")]
        public string? div { get; set; }
        [Display(Name = "Roll No")]
        public string? rollno { get; set; }
        [Display(Name = "Gr No")]
        public string? grno { get; set; }
        public string? gender { get; set; }
        [Display(Name = "Date Of Birth")]
        public string? dob { get; set; }
        public string? bloodgroup { get; set; }
        [Display(Name = "Caste")]
        public string? caste { get; set; }
        [Display(Name = "Religion")]
        public string? religion { get; set; }
        [Display(Name = "Category")]
        public string? category { get; set; }
        public string? address { get; set; }
        public string? city { get; set; }
        public string? pin { get; set; }
        public string? state { get; set; }
        public string? fathername { get; set; }
        [Display(Name = "Mother Name")]
        public string? mothername { get; set; }
        public string? mobile { get; set; }
        public string? email { get; set; }
        public string? shiftname { get; set; }
        [Display(Name = "Date Of Admission")]
        [Required]
        [MinLength(1)]
        public string? doa { get; set; }
        public string? photopath { get; set; }
        [Display(Name = "Card Id")]
        public string? cardid { get; set; }
        public string? validfrom { get; set; }
        public string? validto { get; set; }
        public string? sms { get; set; }
        [Display(Name = "Sub Caste")]
        public string? subcaste { get; set; }
        public string? contact2 { get; set; }
        public byte[]? photo { get; set; }
        public string? ispromoted { get; set; }
        [Display(Name = "Saral Id")]
        public string? saralid { get; set; }
        [Display(Name = "Aadhar Card No.")]
        public string? aadharcard { get; set; }
        public string? bankname { get; set; }
        public string? bankacc { get; set; }
        public string? cid { get; set; }
        public string? fingerid { get; set; }
        [Display(Name = "Freeship Type")]
        public string? freeshiptype { get; set; }
        public string? status { get; set; }
        public string? otp { get; set; }
        public string? admissiontype { get; set; }
        public string? subjects { get; set; }
        [Display(Name = "Place Of Birth")]
        public string? placeofbirth { get; set; }
        [Display(Name = "Birth Taluka")]
        public string? birthtaluka { get; set; }
        [Display(Name = "Birth District")]
        public string? birthdistrict { get; set; }
        [Display(Name = "Birth State")]
        public string? birthstate { get; set; }
        [Display(Name = "Birth Country")]
        public string? birthcountry { get; set; }
        [Display(Name = "Mother Tongue")]
        public string? mothertongue { get; set; }
        [Display(Name = "Nationality")]
        public string? nationality { get; set; }
        public string? lastschool { get; set; }
        [Display(Name = "Progress")]
        [Required]
        [MinLength(1)]
        [MaxLength(200)]
        public string? progress { get; set; }
        [Display(Name = "Date Of Leaving")]
        [Required]
        [MinLength(1)]
        public string? dateofleaving { get; set; }
        [Display(Name = "Reasong For Leaving")]
        [Required]
        [MinLength(1)]
        public string? reasonforleaving { get; set; }
        [Display(Name = "Conduct")]
        [Required]
        [MinLength(1)]
        [MaxLength(200)]
        public string? conduct { get; set; }
        [Display(Name = "Remark")]
        [Required]
        [MinLength(1)]
        [MaxLength(200)]
        public string? remark { get; set; }
        [Display(Name = "Date Of Birth In Words")]
        public string? dobwords { get; set; }
        public string? admissionstd { get; set; }
        public string? accountname { get; set; }
        public string? iqld { get; set; }
        [Display(Name = "School Section")]
        public string? schoolsection { get; set; }
        public string? leftstatus { get; set; }
        public string? academicyear { get; set; }
        [Display(Name = "Standard Studying In")]
        [Required]
        [MinLength(1)]
        [MaxLength(200)]
        public string? stdstudying { get; set; }
        public string? lcstatus { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
    }
}
