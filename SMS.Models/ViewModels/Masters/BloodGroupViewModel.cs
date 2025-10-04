using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Masters
{
    public class BloodGroupViewModel
    {
        public int id { get; set; }
        [Required]
        [MaxLength(50)]
        [Display(Name = "Blood Group")]
        [RegularExpression(RegExpression.BloodGroup, ErrorMessage = RegExpression.BloodGroupError)]
        public string bloodgrp { get; set; }
        [Display(Name = "Description")]
        [MaxLength(50)]
        // [RegularExpression(@"^[a-zA-Z0-9][\w -]*$", ErrorMessage = "Please enter valid string")]
        public string? description { get; set; }
        public string? AuditKey { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
    }
}
