using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.Masters
{
    public class OrganizationMasterModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Organization Name")]
        public string? Name { get; set; }
        [Required]
        [Display(Name = "Organization Code")]
        public string? Code { get; set; }

        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }

    }
}
