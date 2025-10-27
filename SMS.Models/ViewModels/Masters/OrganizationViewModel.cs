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
        [RegularExpression(RegExpression.OnlyAlphabets, ErrorMessage = RegExpression.OnlyAlphabets)]
        public string? Code { get; set; }
        public string? AuditKey { get; set; }

        [Display(Name="Orgnization Type")]
        [Required]
        public string? Org_Type { get; set; }

        [Display(Name = "Registration No")]
        [Required]
        public string? Registration_no { get; set; }
        [Display(Name = "Gst No")]
        [Required]
        [RegularExpression(RegExpression.gst)]
        public string? Tax_no { get; set; }
        [Display(Name = "Address 1")]
     
        public string? Address_Line1 { get; set; }
        [Display(Name = "Address 2 ")]
        public string? Address_Line2 { get; set; }

        [Display(Name = "City")]
        public int CityId { get; set; }
        [Display(Name = "State ")]
        public int StateId { get; set; }
        [Display(Name = "Country ")]
        public int CountryId { get; set; }

        [Display(Name = "Pincode ")]
        [DataType(DataType.PostalCode)]
        public string? Pincode { get; set; }

        [Display(Name = "Email Id ")]
        [DataType(DataType.EmailAddress)]
        public string? Email { get; set; }

        [Display(Name = "Phone No ")]
        [DataType(DataType.PhoneNumber)]
        public string? Phone_no { get; set; }

        [Display(Name = "Web site Url ")]
        [DataType(DataType.Url)]
        public string? Website { get; set; }

        [Display(Name = "Logo")]
        [DataType(DataType.ImageUrl)]
        public string? Logo_Path { get; set; }

        [Required]
        [Display(Name = "Mobile No ")]
        [DataType(DataType.PhoneNumber)]
        public string? Contact_Person { get; set; }
        
        [Display(Name = "Mobile No ")]
        [DataType(DataType.PhoneNumber)]
        public string? Alternate_No { get; set; }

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
