using Microsoft.EntityFrameworkCore.ChangeTracking;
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
    [Table("DriverMaster")]
    public class DriverMasterModel:IEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public string? AuditKey { get; set; }
        public int? OrgId { get; set; }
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

        [Column(TypeName = "date")]
        public DateTime? DOB { get; set; }

        [MaxLength(20)]
        public string? LicenceNo { get; set; }

        [Column(TypeName = "date")]
        public DateTime? LicenceExpiry { get; set; }
        public bool? IsAccidental { get; set; }
        public string? AccidentPlaceName { get; set; }
        [DataType(DataType.Date)]
        public DateTime? AccidentDate { get; set; }
        public int? districtId { get; set; }
        public string? CityName { get; set; }
        public string? CaseNo { get; set; }
        public string? Act { get; set; }

        public bool? PendingDisposeType { get; set; }
        public bool? WhileLerrected { get; set; }
        public Typeofpenishment? typeofpenishment { get; set; }
        public string? Remark { get; set; }
        [Display(Name = "Current Stage")]
        public string? CurrentStage { get; set; }

        public bool isactive { get; set; } = false;
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public int? StateId { get; set; }
    }
}
