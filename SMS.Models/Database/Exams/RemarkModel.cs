using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.Exams
{
    [Table("remarks")]
    public class RemarkModel
    {
        [Key]
        public int id { get; set; }
        public int student { get; set; }
        public int std { get; set; }
        public int div { get; set; }
        public int exam { get; set; }
        public string? specialprogress { get; set; }
        public string? likingshobbies { get; set; }
        public string? needimprovments { get; set; }
        public string? academicyear { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
    }
}
