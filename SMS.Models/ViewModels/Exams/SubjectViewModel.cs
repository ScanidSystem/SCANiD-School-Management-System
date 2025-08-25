using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Exams
{
    public class SubjectViewModel
    {
        public int id { get; set; }
        [Required]
        [Display(Name = "Subject")]
        [MaxLength(200)]
        public string subject { get; set; }
        [Display(Name = "Description")]
        public string? description { get; set; }
        public string? acamdeicyear { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
    }
}
