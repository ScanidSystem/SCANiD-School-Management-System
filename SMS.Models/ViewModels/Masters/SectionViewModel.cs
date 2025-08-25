using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Masters
{
    public class SectionViewModel
    {
        [Key]
        public int id { get; set; }
        [Display(Name = "School Section")]
        [Required]
        [RegularExpression(@"^[a-zA-Z0-9][\w -]*$", ErrorMessage = "Please enter valid string")]
        [MaxLength(100)]
        public string sectionname { get; set; }
        [Display(Name = "Sr No")]
        public string? srno { get; set; }
        [Display(Name = "Description")]
        [MaxLength(50)]
        [RegularExpression(@"^[a-zA-Z0-9][\w -]*$", ErrorMessage = "Please enter valid string")]
        public string? description { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
    }
}
