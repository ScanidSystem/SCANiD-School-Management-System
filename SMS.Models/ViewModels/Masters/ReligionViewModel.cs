using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SMS.Models.ViewModels.Masters
{
    public class ReligionViewModel
    {
        public int id { get; set; }
        [Display(Name = "Religion")]
        [Required]
        [RegularExpression(RegExpression.OnlyAlphabets, ErrorMessage = RegExpression.OnlyAlphabetsError)]
        [MaxLength(50)]
        [DataType(DataType.Text)]
        public string religion { get; set; }
        [Display(Name = "Description")]
        [MaxLength(50)]
        [RegularExpression(@"^[a-zA-Z0-9][\w -]*$", ErrorMessage = "Please enter valid string")]
        public string? description { get; set; }
        public string? AuditKey { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
    }
}
