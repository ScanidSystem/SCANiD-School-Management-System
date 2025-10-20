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
        [Required]
        [Display(Name = "Organization Code")]
        public string Code { get; set; }
        public string? AuditKey { get; set; }
        public bool isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public ICollection<UserModel> Users { get; set; }
    }
}
