using SMS.Models.Database.Users;
using SMS.Models.IActiveInterface;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.Masters
{
    [Table("OrganizationMaster")]
    public class OrganizationMasterModel:IEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Organization Name")]
        public string? Name { get; set; }
      
        [Display(Name = "Organization Code")]
        public string? Code { get; set; }
        public int? OrgId { get; set; }
        public string? AuditKey { get; set; }
        public string? Org_Type { get; set; }
        public string? Registration_no { get; set; }
        public string? Tax_no { get; set; }
        public string? Address_Line1 { get; set; }
        public string? Address_Line2 { get; set; }
        public int? CityId { get; set; }
        public int? StateId { get; set; }
        public int? CountryId { get; set; }
        public string? Pincode { get; set; }
        public string? Email { get; set; }
        public string? Phone_no { get; set; }
        public string? Website { get; set; }
        public string? Logo_Path { get; set; }
        public string ?Contact_Person { get; set; }
        public string? Alternate_No { get; set; }
        public bool? Status { get; set; }
        public bool isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public ICollection<UserModel>? Users { get; set; }

    }
}
