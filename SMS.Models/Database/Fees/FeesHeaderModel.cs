using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.Fees
{
    [Table("feeheader")]
    public class FeesHeaderModel
    {
        [Key]
        public int id { get; set; }
        public string? fee_code { get; set; }
        public string fee_header { get; set; }
        public string? month { get; set; }
        public string? duedate { get; set; }
        public string? tick { get; set; }
        public string feecategory { get; set; }
        public string? accountname { get; set; }
        public bool? isactive { get; set; }
        public string? createdby { get; set; }
        public DateTime? createdon { get; set; }
        public string? lastupdatedby { get; set; }
        public DateTime? lastupdatedon { get; set; }
    }
}
