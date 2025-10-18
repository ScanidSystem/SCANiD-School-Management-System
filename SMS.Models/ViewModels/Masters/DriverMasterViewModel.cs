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

        [MaxLength(100)]
        [Required]
        [RegularExpression(RegExpression.Alphanumeric,ErrorMessage =RegExpression.AlphanumericError)]
        public string? Name { get; set; }
        [Required]
        [MaxLength(10)]
        [RegularExpression(RegExpression.PhoneNumber, ErrorMessage = RegExpression.PhoneNumberError)]
        public string? MobileNo { get; set; }

        [MaxLength(100)]
        [RegularExpression(RegExpression.EmailId, ErrorMessage = RegExpression.EmailIdError)]
        public string? EmailId { get; set; }

        [Required]
        [MaxLength(10)]
        [RegularExpression(RegExpression.PenNo, ErrorMessage = RegExpression.PanNoError)]
        public string? PanNo { get; set; }

        [MaxLength(10)]
        public string? EmergencyContactNo { get; set; }

        [Required]
        [MaxLength(12)]
        [RegularExpression(RegExpression.AadharNumber, ErrorMessage = RegExpression.AadharNumberError)]
        public string? AadharNo { get; set; }

        [Required]
        [Column(TypeName = "Date Of Birth")]
        [DataType(DataType.Date)]
        //[RegularExpression(RegExpression.DateRegex, ErrorMessage = RegExpression.DateError)]
        public DateTime? DOB { get; set; }

        [Required]
        [MaxLength(15)]
        [RegularExpression(RegExpression.LicenseNo, ErrorMessage = RegExpression.LicenseError)]
        public string? LicenceNo { get; set; }

        [Column(TypeName = "Licence Expire Date")]
        public DateTime? LicenceExpiry { get; set; }

        public string? AuditKey { get; set; }
        public bool isactive { get; set; } = false;
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
    }
}
