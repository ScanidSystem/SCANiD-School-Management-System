using SMS.Models.Database.Masters;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.Users
{
    [Table("UserLogin")]
    public class UserModel
    {
        [Key]
        public int usercode { get; set; }
        public string? username { get; set; }
        public string? password { get; set; }
        public string? personname { get; set; }
        public string? contact { get; set; }
        public string? emailid { get; set; }
        public int org_Id { get; set; }
        public string? OrgnazationCode { get; set; }
        public bool? isactive { get; set; }
        public int RoleId { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        [NotMapped]
        public OrganizationMasterModel? organizationMasterModels { get; set; }
    }
}
