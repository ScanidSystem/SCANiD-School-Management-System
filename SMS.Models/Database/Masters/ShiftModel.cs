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
    [Table("shiftmaster")]
    public class ShiftModel:IEntity
    {
        [Key]
        public int id { get; set; }
        public string shiftname { get; set; }
        public string? isoutpunch { get; set; }

        public string? starttime { get; set; }
        public string? endtime { get; set; }
        public string? graceintime { get; set; }
        public string? spanintime { get; set; }
        public string? lunchstart { get; set; }
        public string? lunchend { get; set; }
        public string? srno { get; set; }
        public string? description { get; set; }
        public bool isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public string? AuditKey { get; set; }
        public int? OrgId { get; set; }


    }
}
