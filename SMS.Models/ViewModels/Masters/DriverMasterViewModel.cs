using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Masters
{
    public class DriverMasterViewModel
    {
        public int Id { get; set; }

        public string? AuditKey { get; set; }
        [MaxLength(100)]
        [Required]
        [RegularExpression(RegExpression.Alphanumeric,ErrorMessage =RegExpression.AlphanumericError)]
        public string? Name { get; set; }
        [Required]
        [MaxLength(10)]
        [RegularExpression(RegExpression.PhoneNumber, ErrorMessage = RegExpression.PhoneNumberError)]
        [Display(Name = "Mobile Number")]
        public string? MobileNo { get; set; }

        [MaxLength(100)]
        [RegularExpression(RegExpression.EmailId, ErrorMessage = RegExpression.EmailIdError)]
        [Display(Name = "Email ID")]
        public string? EmailId { get; set; }

        [Required]
        [MaxLength(10)]
        [RegularExpression(RegExpression.PenNo, ErrorMessage = RegExpression.PanNoError)]
        [Display(Name = "PAN Number")]
        public string? PanNo { get; set; }

        [MaxLength(10)]
        [Display(Name = "Emergency Contact Number")]
        public string? EmergencyContactNo { get; set; }

        [Required]
        [MaxLength(12)]
        [RegularExpression(RegExpression.AadharNumber, ErrorMessage = RegExpression.AadharNumberError)]
        [Display(Name = "Aadhar Number")]
        public string? AadharNo { get; set; }

        [Required]
        [Display(Name = "Date of Birth")]
        [DataType(DataType.Date)]
        //[RegularExpression(RegExpression.DateRegex, ErrorMessage = RegExpression.DateError)]
        public DateTime? DOB { get; set; }

        [Required]
        [MaxLength(15)]
        [RegularExpression(RegExpression.LicenseNo, ErrorMessage = RegExpression.LicenseError)]
        [Display(Name = "Licence Number")]
        public string? LicenceNo { get; set; }

        [Display(Name = "Licence Expiry Date")]
        [DataType(DataType.Date)]
        public DateTime? LicenceExpiry { get; set; }
         public bool IsAccidental {  get; set; }

        [Display(Name = "Accident Place Name")]
        public string? AccidentPlaceName { get; set; }

        [Display(Name = "Accident Date")]
        [DataType(DataType.Date)]
        public DateTime? AccidentDate { get; set; }
        [Display(Name = "Accident State")]
        public int? StateId { get; set; }
        [Display(Name = "Accident District")]
        public int? districtId { get; set; }

        [Display(Name = "Accident City Name")]
        public string? CityName { get; set; }
        [Display(Name = "Accident Case Number")]
        public string? CaseNo { get; set; }
        [Display(Name = "Accident Act")]
        public string? Act { get; set; }
      
        public bool? PendingDisposeType{ get; set; }
        public bool? WhileLerrected { get; set; }
        [Display(Name = "Punishment Type")]
        public Typeofpenishment? typeofpenishment { get; set; }
        public string? Remark { get; set; }
        [Display(Name="Current Stage")]
        public string? CurrentStage { get; set; }
        public bool isactive { get; set; } = false;
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
    }
}
