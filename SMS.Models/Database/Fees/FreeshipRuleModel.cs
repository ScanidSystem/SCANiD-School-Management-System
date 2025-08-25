using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.Fees
{
    [Table("FreeshipRules")]
    public class FreeshipRuleModel
    {
        [Key]
        public int id { get; set; }
        public string? rulename { get; set; }
        public string? accountname { get; set; }
        public string? feeheadername { get; set; }
        public string? feecategory { get; set; }
        public string? amount { get; set; }
        public string? percent { get; set; }
        public string? percentamt { get; set; }
        public string? partial { get; set; }
        public bool? isactive { get; set; }
        public string? createdby { get; set; }
        public DateTime? createdon { get; set; }
        public string? lastupdatedby { get; set; }
        public DateTime? lastupdatedon { get; set; }
    }
}
