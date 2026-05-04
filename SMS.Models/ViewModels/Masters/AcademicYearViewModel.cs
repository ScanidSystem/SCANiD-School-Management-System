using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Masters
{
    public class AcademicYearViewModel
    {
        public int id { get; set; }
        public string? AuditKey { get; set; }
        [Display(Name = "Academic Year")]
        [Required]
        [MaxLength(10)]
        [RegularExpression(RegExpression.Year, ErrorMessage = RegExpression.YearError)]
        public string year { get; set; } =string.Empty;
        public string? databasename { get; set; }
        [Display(Name = "Description")]
        [MaxLength(70)]
        [RegularExpression(@"^[a-zA-Z0-9][\w -]*$", ErrorMessage = "Please enter valid string")]
        public string? description { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
       
    }
}
