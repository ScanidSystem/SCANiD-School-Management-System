using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.IdCards
{
    public class IdCardImageSettingsViewModel
    {
        public int id { get; set; }
        [Display(Name = "Prefix")]
        [Required]
        [MaxLength(100)]
        public string? prefix { get; set; }
        [Display(Name = "Image Extension")]
        [Required]
        [MaxLength(100)]
        public string? imageextension { get; set; }
        public bool? isactive { get; set; }
        public string? createdby { get; set; }
        public DateTime? createdon { get; set; }
        public string? lastupdatedby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public List<ValuePairModel>? ImageExtensions { get; set; }
    }
}
