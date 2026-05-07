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
        [RegularExpression(RegExpression.Alphanumeric, ErrorMessage = RegExpression.AlphanumericError)]
        public string? studentid { get; set; }
        [Display(Name = "First Name")]
        [Required]
        [RegularExpression(RegExpression.OnlyAlphabets, ErrorMessage = RegExpression.OnlyAlphabetsError)]
        public string? fname { get; set; }
        [Display(Name = "Middle Name")]
        [Required]
        [RegularExpression(RegExpression.OnlyAlphabets, ErrorMessage = RegExpression.OnlyAlphabetsError)]
        public string? mname { get; set; }
        [Display(Name = "Last Name")]
        [RegularExpression(RegExpression.OnlyAlphabets, ErrorMessage = RegExpression.OnlyAlphabetsError)]
        [Required]
        public string? lname { get; set; }

        [Required]
        [Display(Name = "Standard")]
        public int? StandardId { get; set; }
        public string? std { get; set; }
        [Required]
        [Display(Name = "Division")]
        public int? DivisionId { get; set; }
        public string? div { get; set; }
        [Required]
        [Display(Name = "Roll No")]
        [RegularExpression(RegExpression.Numeric, ErrorMessage = RegExpression.NumericError)]
        public string? rollno { get; set; }
        [Required]
        [RegularExpression(RegExpression.Alphanumeric, ErrorMessage = RegExpression.AlphanumericError)]
        [Display(Name = "GR No")]
        public string? grno { get; set; }
        [Required]
        [Display(Name = "Gender")]
        public string? gender { get; set; }
        [Required]
        [Display(Name = "Date of Birth")]
        public string? dob { get; set; }
        [Display(Name = "Blood Group")]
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
        public string? address { get; set; }
        [RegularExpression(RegExpression.pin, ErrorMessage = RegExpression.pinError)]
        public string? pin { get; set; }
        public string? fathername { get; set; }

       
        [Display(Name = "Mother Name")]
        [RegularExpression(RegExpression.OnlyAlphabets, ErrorMessage = RegExpression.OnlyAlphabetsError)]
        public string? mothername { get; set; }
        [Required]
        [Display(Name = "Primary Contact")]
        [RegularExpression(RegExpression.PhoneNumber, ErrorMessage = RegExpression.PhoneNumberError)]
        public string? mobile { get; set; }
        [Display(Name = "Secondary Contact")]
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
        public string? doa { get; set; }
        public string? photopath { get; set; }

        [Display(Name = "RFID")]
        [RegularExpression(RegExpression.Alphanumeric, ErrorMessage = RegExpression.AlphanumericError)]
        public string? cardid { get; set; }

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
        [RegularExpression(RegExpression.AadharNumber, ErrorMessage = RegExpression.AadharNumberError)]
        public string? aadharcard { get; set; }
        [RegularExpression(RegExpression.Alphanumeric, ErrorMessage = RegExpression.AlphanumericError)]
        public string? bankname { get; set; }
        public string? bankacc { get; set; }
        public string? cid { get; set; }
        public string? fingerid { get; set; }
        [Display(Name = "Freeship Type")]
        public string? freeshiptype { get; set; }
        [MaxLength(500)]
        public string? status { get; set; }
        public string? otp { get; set; }
        [Display(Name = "Admission Type")]
        public int AdminssionTypeId { get; set; }
        public string? admissiontype { get; set; }
        [Display(Name = "Subjects")]
        public string? subjects { get; set; }

      
        [Display(Name = "Birth Place")]
        [RegularExpression(RegExpression.OnlyAlphabets, ErrorMessage = RegExpression.OnlyAlphabetsError)]
        public string? placeofbirth { get; set; }
        [Display(Name = "Birth Taluka")]
        [RegularExpression(RegExpression.OnlyAlphabets, ErrorMessage = RegExpression.OnlyAlphabetsError)]
        public string? birthtaluka { get; set; }
        [Display(Name = "Birth District")]
        [RegularExpression(RegExpression.OnlyAlphabets, ErrorMessage = RegExpression.OnlyAlphabetsError)]
        public string? birthdistrict { get; set; }
        [Display(Name = "Birth State")]
        public int? BirthStateId { get; set; }
     
        [Display(Name = "Birth Country")]
        public int? BirthCountryId { get; set; }

        public string? birthstate { get; set; }
        public string? birthcountry { get; set; }
        [RegularExpression(RegExpression.OnlyAlphabets, ErrorMessage = RegExpression.OnlyAlphabetsError)]
        [Display(Name = "Mother Tongue")]
        public string? mothertongue { get; set; }
     
        [Display(Name = "Nationality")]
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
        public string? lastschool { get; set; }
        public string? progress { get; set; }
        public string? dateofleaving { get; set; }
        public string? reasonforleaving { get; set; }
        public string? lcno { get; set; }
        public string? conduct { get; set; }
        public string? remark { get; set; }
        public string? dobwords { get; set; }
        [Display(Name = "Admission Std")]
        public string? admissionstd { get; set; }
        [Display(Name = "Account Name")]
        public string? accountname { get; set; }
        public string? iqld { get; set; }
        [Required]
        [Display(Name = "Section")]
        public int schoolsectionId { get; set; }
        public string? schoolsection { get; set; }
        public string? leftstatus { get; set; }
        [Required]
        [Display(Name = "Academic Year")]
        public string? academicyear { get; set; }
        public string? stdstudying { get; set; }
        [Display(Name = "House")]
        public int? HouseId { get; set; }
        [Display(Name = "Fee Installment")]
        public string? feesinstallment { get; set; }
        public string? digitaluniform { get; set; }
        public string? digitalnotebook { get; set; }
        public string? childtracker { get; set; }
        [Display(Name = "Admission Date")]
        public string? entrydate { get; set; }
        public string? libraryid { get; set; }
        [Display(Name = "Uniform ID")]
        [RegularExpression(RegExpression.Alphanumeric, ErrorMessage = RegExpression.AlphanumericError)]
        public string? uniformid { get; set; }
        [MaxLength(500)]
        public string? stdstudyinginwords { get; set; }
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
