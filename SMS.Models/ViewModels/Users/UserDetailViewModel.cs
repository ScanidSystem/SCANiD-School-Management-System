using SMS.Models.Database.Masters;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SMS.Models.ViewModels.Users
{
    public class UserDetailViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name ="User Id")]
        //[Remote(action: "CheckUserId", controller: "Validate")]
        public string? UserId { get; set; }

        public string? AuditKey { get; set; }

        [Required]
        [Display(Name ="Password")]
        [DataType(DataType.Password)]
        [RegularExpression(RegExpression.Password,ErrorMessage =RegExpression.PasswordError)]
        [MaxLength(10)]
        public string? Password { get; set; }

        [Required]
        [Display(Name ="Confirm Password")]
        [DataType(DataType.Password)]
        [RegularExpression(RegExpression.Password, ErrorMessage = RegExpression.PasswordError)]
        [System.ComponentModel.DataAnnotations.Compare("Password", ErrorMessage = "Password do not match.")]
        public string? ConfirmPassword { get; set; }
        [Required]
        [Display(Name = "Name")]
        public string? personname { get; set; }
        [Required]
        [DataType(DataType.PhoneNumber)]
        [MaxLength(10)]
        [Display(Name = "Mobile No")]
        public string? contact { get; set; }
        [Required]
        [DataType(DataType.EmailAddress)]
        [MaxLength(50)]
        [Display(Name = "Email Id")]
        public string? emailid { get; set; }
        public int? OrgId { get; set; }
        public string? OrgnazationCode { get; set; }
        public bool? isactive { get; set; }
        public int RoleId { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        [NotMapped]
        public OrganizationMasterModel? organizationMasterModels { get; set; }
        [NotMapped]
        public string? OrgnizationName { get; set; }
    }
}
