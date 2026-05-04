using Microsoft.AspNetCore.Http;
using SMS.Models.ViewModels.Attendance;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Notifications;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Student
{
    public class StudentViewModel
    {
        public int Id { get; set; }
        public string? AuditKey { get; set; }
        [Display(Name = "Student Id")]
        //[MaxLength(100)]
        [RegularExpression(RegExpression.Alphanumeric, ErrorMessage = RegExpression.AlphanumericError)]
        public string? studentid { get; set; }
        [Display(Name = "First Name")]
        [Required]
        [RegularExpression(RegExpression.OnlyAlphabets, ErrorMessage = RegExpression.OnlyAlphabetsError)]
       // [MaxLength(50)]
        public string? fname { get; set; }
        [Display(Name = "Middle Name")]
        [Required]
        [RegularExpression(RegExpression.OnlyAlphabets, ErrorMessage = RegExpression.OnlyAlphabetsError)]
       // [MaxLength(50)]
        public string? mname { get; set; }
        [Display(Name = "Last Name")]
        [RegularExpression(RegExpression.OnlyAlphabets, ErrorMessage = RegExpression.OnlyAlphabetsError)]
        [Required]
        //[MaxLength(50)]
        public string? lname { get; set; }

        [Required]
        [Display(Name = "Standard")]
        //[MaxLength(200)]
        public int? StandardId { get; set; }
        public string? std { get; set; }
        [Required]
        [Display(Name = "Division")]
        //[MaxLength(200)]
        public int? DivisionId { get; set; }
        public string? div { get; set; }
        [Required]
        [Display(Name = "Roll No")]
        [RegularExpression(RegExpression.Numeric, ErrorMessage = RegExpression.NumericError)]
        public string? rollno { get; set; }
        [Required]
        [RegularExpression(RegExpression.Alphanumeric, ErrorMessage = RegExpression.AlphanumericError)]
        [Display(Name = "GR No")]
       // [MaxLength(200)]
        public string? grno { get; set; }
        [Required]
        [Display(Name = "Gender")]
        //[MaxLength(10)]
        public string? gender { get; set; }
        [Required]
        [Display(Name = "Date of Birth")]
       // [MaxLength(200)]
        public string? dob { get; set; }
        [Display(Name = "Blood Group")]
        //[MaxLength(100)]
        public int? BloodgroupId { get; set; }
        public string? bloodgroup { get; set; }
        [Display(Name = "Caste")]
        public int? CastId { get; set; }

        [Display(Name = "Sub Caste")]
        public int? SubCastId { get; set; }
        public string? caste { get; set; }
        public string? subcaste { get; set; }
        [Display(Name = "Religion")]
        public int? ReligionId { get; set; }
        public string? religion { get; set; }
        [Display(Name = "Category")]
        public int? CategoryId { get; set; }
        public string? category { get; set; }

        [Display(Name = "Address")]
        //[MaxLength(500)]
        public string? address { get; set; }
       // [MaxLength(100)]
        [RegularExpression(RegExpression.pin, ErrorMessage = RegExpression.pinError)]
        public string? pin { get; set; }
        //[MaxLength(200)]
        public string? fathername { get; set; }

       
        [Display(Name = "Mother Name")]
        //[MaxLength(200)]
        [RegularExpression(RegExpression.OnlyAlphabets, ErrorMessage = RegExpression.OnlyAlphabetsError)]
        public string? mothername { get; set; }
        [Required]
        [Display(Name = "Primary Contact")]
        //[MaxLength(10, ErrorMessage = "Mobile No Should be 10 digit")]
        //[MinLength(10, ErrorMessage = "Mobile No Should be 10 digit")]
        [RegularExpression(RegExpression.PhoneNumber, ErrorMessage = RegExpression.PhoneNumberError)]
        public string? mobile { get; set; }
        [Display(Name = "Secondary Contact")]
        //[MinLength(10, ErrorMessage = "Mobile No Should be 10 digit")]
        //[MaxLength(10, ErrorMessage = "Mobile No Should be 10 digit")]
        [RegularExpression(RegExpression.PhoneNumber, ErrorMessage = RegExpression.PhoneNumberError)]
        public string? contact2 { get; set; }
        [Display(Name = "Email ID")]
        [MaxLength(50)]
        [EmailAddress(ErrorMessage = "Provide valid e-mail address.")]
        [RegularExpression(RegExpression.Email, ErrorMessage = RegExpression.EmailError)]
        public string? email { get; set; }

        [Required]
        [Display(Name = "Shift Name")]
        public int? ShiftId { get; set; }
        public string? shiftname { get; set; }
        //[MaxLength(200)]
        public string? doa { get; set; }
        //[MaxLength(500)]
        public string? photopath { get; set; }

        [Display(Name = "RFID")]
        [RegularExpression(RegExpression.Alphanumeric, ErrorMessage = RegExpression.AlphanumericError)]
        //[MaxLength(500)]
        public string? cardid { get; set; }

        //[MaxLength(200)]
        public string? validfrom { get; set; }
        [MaxLength(200)]
        public string? validto { get; set; }
        [Display(Name = "SMS Service")]
        public bool sms { get; set; }
        [Display(Name = "Whatsapp Service")]
        public bool whatsapp { get; set; }
        [MaxLength(500)]
        public string? fullname { get; set; }


        public byte[]? photo { get; set; }
        [Display(Name = "Is Promoted")]
        [MaxLength(10)]
        public string? ispromoted { get; set; }
        [Display(Name = "Saral ID")]
        [MaxLength(100)]
     
        public string? saralid { get; set; }
        [Display(Name = "Aadhar Card No")]
        //[MaxLength(12, ErrorMessage = "Aadhar No Should be 12 digit")]
        //[MinLength(12, ErrorMessage = "Aadhar No Should be 12 digit")]
        [RegularExpression(RegExpression.AadharNumber, ErrorMessage = RegExpression.AadharNumberError)]
        public string? aadharcard { get; set; }
       // [MaxLength(200)]
        [RegularExpression(RegExpression.Alphanumeric, ErrorMessage = RegExpression.AlphanumericError)]
        public string? bankname { get; set; }
      //  [MaxLength(100)]
        public string? bankacc { get; set; }
       // [MaxLength(100)]
        public string? cid { get; set; }
       // [MaxLength(500)]
        public string? fingerid { get; set; }
        [Display(Name = "Freeship Type")]
       // [MaxLength(500)]
        public string? freeshiptype { get; set; }
        [MaxLength(500)]
        public string? status { get; set; }
       // [MaxLength(500)]
        public string? otp { get; set; }
        [Display(Name = "Admission Type")]
       // [MaxLength(500)]
        public int AdminssionTypeId { get; set; }
        public string? admissiontype { get; set; }
        [Display(Name = "Subjects")]
        //[MaxLength(500)]
        public string? subjects { get; set; }

      
        [Display(Name = "Birth Place")]
       // [MaxLength(500)]
        [RegularExpression(RegExpression.OnlyAlphabets, ErrorMessage = RegExpression.OnlyAlphabetsError)]
        public string? placeofbirth { get; set; }
        [Display(Name = "Birth Taluka")]
        //[MaxLength(500)]
        [RegularExpression(RegExpression.OnlyAlphabets, ErrorMessage = RegExpression.OnlyAlphabetsError)]
        public string? birthtaluka { get; set; }
        [Display(Name = "Birth District")]
       // [MaxLength(500)]
        [RegularExpression(RegExpression.OnlyAlphabets, ErrorMessage = RegExpression.OnlyAlphabetsError)]
        public string? birthdistrict { get; set; }
        [Display(Name = "Birth State")]
        public int? BirthStateId { get; set; }
     
        [Display(Name = "Birth Country")]
        //[MaxLength(500)]
        public int? BirthCountryId { get; set; }

        public string? birthstate { get; set; }
        public string? birthcountry { get; set; }
        [RegularExpression(RegExpression.OnlyAlphabets, ErrorMessage = RegExpression.OnlyAlphabetsError)]
        [Display(Name = "Mother Tongue")]
       /// [MaxLength(500)]
        public string? mothertongue { get; set; }
     
        [Display(Name = "Nationality")]
       // [MaxLength(500)]
        public string? nationality { get; set; }

        [Required]
        [Display(Name = "Country")]
        public int? CountryId { get; set; }

        [Required]
        [Display(Name ="State")]
        public int? StateId { get; set; }
        [Display(Name = "City")]
        public int? CityId { get; set; }

        [Display(Name = "Last School")]
        //[MaxLength(500)]
        public string? lastschool { get; set; }
        //[MaxLength(500)]
        public string? progress { get; set; }
        //[MaxLength(500)]
        public string? dateofleaving { get; set; }
        //[MaxLength(500)]
        public string? reasonforleaving { get; set; }
//[MaxLength(500)]
        public string? lcno { get; set; }
       // [MaxLength(500)]
        public string? conduct { get; set; }
        //MaxLength(500)]
        public string? remark { get; set; }
       // [MaxLength(500)]
        public string? dobwords { get; set; }
        [Display(Name = "Admission Std")]
       // [MaxLength(500)]
        public string? admissionstd { get; set; }
        [Display(Name = "Account Name")]
        //[MaxLength(500)]
        public string? accountname { get; set; }
        /// <summary>
        /// [MaxLength(500)]
        /// </summary>
        public string? iqld { get; set; }
        [Required]
        [Display(Name = "Section")]
        public int schoolsectionId { get; set; }
        public string? schoolsection { get; set; }
       // [MaxLength(500)]
        public string? leftstatus { get; set; }
        [Required]
        [Display(Name = "Academic Year")]
        public string? academicyear { get; set; }
       // [MaxLength(500)]
        public string? stdstudying { get; set; }
        [Display(Name = "House")]
        //[MaxLength(500)]
        public int? HouseId { get; set; }
        [Display(Name = "Fee Installment")]
        //[MaxLength(500)]
        public string? feesinstallment { get; set; }
       // [MaxLength(10)]
        public string? digitaluniform { get; set; }
        //[MaxLength(10)]
        public string? digitalnotebook { get; set; }
       // [MaxLength(10)]
        public string? childtracker { get; set; }
        // [Required]
        [Display(Name = "Admission Date")]
       // [MaxLength(40)]
        public string? entrydate { get; set; }
        //[MaxLength(40)]
        public string? libraryid { get; set; }
        [Display(Name = "Uniform ID")]
       // [MaxLength(500)]
        [RegularExpression(RegExpression.Alphanumeric, ErrorMessage = RegExpression.AlphanumericError)]
        public string? uniformid { get; set; }
        [MaxLength(500)]
        public string? stdstudyinginwords { get; set; }
       // [MaxLength(500)]
        public string? webphotopath { get; set; }
        [Display(Name = "Is Fourth Child")]
        public bool isfourthchild { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public string? ispresent { get; set; }
        public string? intime { get; set; }
        public string? outtime { get; set; }
        public string? studentname { get; set; }
        public string? month { get; set; }
        public List<AttendanceDateDetailViewModel>? intimedetails { get; set; }
        public List<AttendanceDateDetailViewModel>? outtimedetails { get; set; }
        public string? intype { get; set; }
        public string? outtype { get; set; }
        public List<ValuePairModel>? academicyears { get; set; }
        public List<ValuePairModel>? stds { get; set; }
        public List<ValuePairModel>? divs { get; set; }
        public List<ValuePairModel>? shifts { get; set; }
        public List<ValuePairModel>? sections { get; set; }
        public List<ValuePairModel>? genders { get; set; }
        public List<ValuePairModel>? bloodgroups { get; set; }
        public List<ValuePairModel>? religions { get; set; }
        public List<ValuePairModel>? admissiontypes { get; set; }
       
        public List<ValuePairModel>? categories { get; set; }
        public List<ValuePairModel>? states { get; set; }

        public List<ValuePairModel>? subjectslist { get; set; }
        public List<ValuePairModel>? freeshiptypes { get; set; }
        public List<ValuePairModel>? feeinstallments { get; set; }
        public List<ValuePairModel>? ispromotedlist { get; set; }
        public List<ValuePairModel>? admissionstds { get; set; }
        public List<ValuePairModel>? nationalitylist { get; set; }
        public List<ValuePairModel>? houselist { get; set; }
        public List<ValuePairModel>? accountnamelist { get; set; }
        [Display(Name = "Student Photo")]
        public IFormFile? StudentImage { get; set; }
        public int bonafideid { get; set; }
        [NotMapped]
        public int? OrgId { get; set; }
        public int leavingcertificateid { get; set; }
        public int number {  get; set; }
        [NotMapped]
        public string? StateName { get; set; }
        [NotMapped]
        public string? CountryName { get; set; }
        [NotMapped]
        public string? CityName { get; set; }
        [NotMapped]
        public string? house { get; set; }
    }
}
