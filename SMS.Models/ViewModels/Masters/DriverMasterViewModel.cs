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
        public string? Name { get; set; }

        [MaxLength(11)]
        public string? MobileNo { get; set; }

        [MaxLength(100)]
        public string? EmailId { get; set; }

        [MaxLength(11)]
        public string? PanNo { get; set; }

        [MaxLength(11)]
        public string? EmergencyContactNo { get; set; }

        [MaxLength(15)]
        public string? AadharNo { get; set; }

        [Column(TypeName = "Date Of Birth")]
        public DateTime? DOB { get; set; }

        [MaxLength(20)]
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
