using Microsoft.AspNetCore.Http;
using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Staff
{
    public class StaffMasterViewModel
    {
        public int id { get; set; }
        public string? AuditKey { get; set; }

        [Display(Name = "Full Name")]
        [Required]
        [MaxLength(50)]
        [RegularExpression(RegExpression.OnlyAlphabets, ErrorMessage = RegExpression.OnlyAlphabetsError)]
        public string? fname { get; set; }
        [Display(Name = "Designation")]
        [Required]
        public int? DesignationId { get; set; }
        public string? designation { get; set; }
        [Display(Name = "Employee Code")]
        [Required]
        [MaxLength(50)]
        public string? empcode { get; set; }
        [Display(Name = "Standanrd")]
        //[Required]
        [MaxLength(50)]
        public string? std { get; set; }
        [Display(Name = "Division")]
        //[Required]
        [MaxLength(50)]
        public string? div { get; set; }
        [Display(Name = "Class Teacher")]
        public string? isclassteacher { get; set; }
        [NotMapped]
        [Display(Name = "Class Teacher")]
        public bool classteacher { get; set; }
        [Display(Name = "Gender")]
        [Required]
        [MaxLength(50)]
        public string? gender { get; set; }
        [Display(Name = "Date Of Birth")]
        [Required]
        [MaxLength(50)]
        [DataType(DataType.Date)]
        public string? dob { get; set; }
        [Display(Name = "Bloodgroup")]
        public int? BloodgroupId { get; set; }
        public string? bloodgroup { get; set; }
        [Display(Name = "Caste")]
        public int? CastId { get; set; }
        public string? caste { get; set; }
        [Display(Name = "Religion")]
        public int? ReligionId { get; set; }
        public string? religion { get; set; }


        [Display(Name = "Category")]
        public int? CategoryId { get; set; }
        public string? category { get; set; }
        [Display(Name = "Address")]
        [Required]
        [MaxLength(200)]
        public string? address { get; set; }
        
        [Display(Name = "Pin")]
        [Required]
        [MaxLength(7)]
        public string? pin { get; set; }
        [Required]
        [Display(Name ="Country")]
        public int CountryId { get; set; }
       
        [Required]
        [Display(Name = "State")]
        public int StateId { get; set; }
        [Required]
        [Display(Name = "City")]
        public int CityId { get; set; }

        [Display(Name = "Mobile")]
        [Required, MaxLength(10)]
        [RegularExpression(RegExpression.PhoneNumber, ErrorMessage = RegExpression.PhoneNumberError)]
        public string? mobile { get; set; }
        [Display(Name = "Password")]
        [Required]
        [RegularExpression(RegExpression.Password, ErrorMessage = RegExpression.PasswordError)]
        public string? password { get; set; }
        public string? passwordsalt { get; set; }
        [Display(Name = "Role")]
        [Required]
        public int? roleid { get; set; }
        [Display(Name = "Email")]
        [DataType(DataType.EmailAddress)]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        [RegularExpression(RegExpression.EmailId, ErrorMessage = RegExpression.EmailIdError)]
        public string? email { get; set; }
        [Display(Name = "Shift")]
        [Required]
        public int? ShiftId { get; set; }
        public string? shiftname { get; set; }
        [Display(Name = "DOA")]
        public string? doa { get; set; }
        public string? photopath { get; set; }
        public byte[]? photo { get; set; }
        public string? webphotopath { get; set; }
        [Display(Name = "Card Id")]
        //[Required]
        [MaxLength(24)]
        public string? cardid { get; set; }
        public string? validfrom { get; set; }
        public string? validto { get; set; }
        public string? subcaste { get; set; }
        [Display(Name = "Alternate Mobile No")]
        [MaxLength(10)]
        public string? contact2 { get; set; }
        public string? retirement { get; set; }
        [Display(Name = "Initials")]
        [Required]
        [MaxLength(20)]
        public string? initials { get; set; }

        [Display(Name = "Date Of Joining")]
        public string? dateofjoining { get; set; }
        [Display(Name = "Date Of Retirement")]
        public string? dateofretirement { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        [NotMapped]
        [Display(Name = "Staff Photo")]
        public IFormFile? StudentImage { get; set; }
        [NotMapped]
        public List<ValuePairModel>? Stds { get; set; }
        [NotMapped]
        public List<ValuePairModel>? Castes { get; set; }
        [NotMapped]
        public List<ValuePairModel>? Categories { get; set; }
        [NotMapped]
        public List<ValuePairModel>? Religions { get; set; }
        [NotMapped]
        public List<ValuePairModel>? Divs { get; set; }
        [NotMapped]
        public List<ValuePairModel>? States { get; set; }
        [NotMapped]
        public List<ValuePairModel>? Shifts { get; set; }
        [NotMapped]
        public List<ValuePairModel>? BloodGroups { get; set; }
        [NotMapped]
        public List<ValuePairModel>? InitialsList { get; set; }
        [NotMapped]
        public List<ValuePairModel>? Genders { get; set; }
        [NotMapped]
        public List<ValuePairModel>? Designations { get; set; }
        [NotMapped]
        public List<ValuePairModel>? Roles { get; set; }


        [NotMapped]
        public string? CountryName { get; set; }
        [NotMapped]
        public string? CityName { get; set; }
        [NotMapped]
        public string? stateName { get; set; }
        [NotMapped]
        public string? RoleName { get; set; }
    }
}
