using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.Exams
{
    [Table("MarksheetPromotion")]
    public class MarksheetPromotionModel
    {
        [Key]
        public int id { get; set; }
        public int student {  get; set; }
        public int std { get; set; }
        public int div { get; set; }
        public int exam { get; set; }
        public int promotedstd { get; set; }
        public int promoteddiv { get; set; }
        public string? academicyear { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
    }
}
