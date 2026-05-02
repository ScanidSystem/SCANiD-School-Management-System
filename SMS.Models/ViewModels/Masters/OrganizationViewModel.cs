using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Masters
{
    public class OrganizationViewModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Organization Name")]
        [RegularExpression(RegExpression.Alphanumeric,ErrorMessage =RegExpression.AlphanumericError)]
        public string? Name { get; set; }
        [Required]
        [Display(Name = "Organization Code")]
        [MaxLength(4)]
        [RegularExpression(RegExpression.OnlyAlphabets, ErrorMessage = RegExpression.OnlyAlphabetsError)]
        public string? Code { get; set; }
        public string? AuditKey { get; set; }

        [Display(Name="Organization Type")]
        [Required]
        public string? Org_Type { get; set; }

        [MaxLength(22)]
        [Display(Name = "Registration No")]
        [Required]
        public string? Registration_no { get; set; }

        [Display(Name = "GST No")]
        [Required]
        [MaxLength(15)]
        [RegularExpression(RegExpression.GstNo,ErrorMessage=RegExpression.GstNoError)]
        public string? Tax_no { get; set; }

        [Required]
        [Display(Name = "Email Id ")]
        [DataType(DataType.EmailAddress)]
        public string? Email { get; set; }

        [Display(Name = "TelePhone No ")]
        [DataType(DataType.PhoneNumber)]
        public string? Phone_no { get; set; }

        [Required]
        [MaxLength(10)]
        [Display(Name = "Mobile No ")]
        [DataType(DataType.PhoneNumber)]
        public string? Contact_Person { get; set; }
        [MaxLength(10)]
        [Display(Name = "Alternate Mobile No ")]
        [DataType(DataType.PhoneNumber)]
        public string? Alternate_No { get; set; }


        [Display(Name = "Address ")]
        public string? Address_Line1 { get; set; }
        [Display(Name = "Address 2 ")]
        public string? Address_Line2 { get; set; }

        [Display(Name = "City")]
        public int CityId { get; set; }
        [Display(Name = "State ")]
        public int StateId { get; set; }
        [Display(Name = "Country ")]
        public int CountryId { get; set; }

        [Display(Name = "Pin code ")]
        [DataType(DataType.PostalCode)]
        [MaxLength(6)]
        public string? Pincode { get; set; }


        [Display(Name = "Website Url ")]
        [DataType(DataType.Url)]
        [MaxLength(150)]
        public string? Website { get; set; }

        [Display(Name = "Logo")]
        [DataType(DataType.ImageUrl)]
        public string? Logo_Path { get; set; }
        public bool Status { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }

    }

    public class OrganizationSearchViewModel
    {
        public string? NameSearch { get; set; }
    }
}
