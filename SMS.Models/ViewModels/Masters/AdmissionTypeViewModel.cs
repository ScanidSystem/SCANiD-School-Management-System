using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Masters
{
    public class AdmissionTypeViewModel
    {
        public int id { get; set; }
        [Required]
        [DataType(DataType.Text)]
        [RegularExpression(@"^[a-zA-Z ]*$", ErrorMessage = "Please enter valid string")]
        [Display(Name = "Admission Type")]
        [MaxLength(50)]
        public string admissiontype { get; set; } = string.Empty;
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
