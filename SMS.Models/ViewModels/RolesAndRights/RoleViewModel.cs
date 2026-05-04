using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.RolesAndRights
{
    public class RoleViewModel
    {
        public int id { get; set; }
        public string? AuditKey { get; set; }
        [Required]
        [Display(Name = "Role")]
        [MaxLength(50)]
        public string? role { get; set; }
        [Required]
        [Display(Name = "Description")]
        [MaxLength(50)]
        public string? description { get; set; }
        public bool isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
    }
}
