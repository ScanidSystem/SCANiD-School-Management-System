using Microsoft.AspNetCore.Http;
using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.IdCards
{
    public class IdCardSettingViewModel
    {
        public int id { get; set; }
        public string? AuditKey { get; set; }
        [Required]
        [Display(Name ="Standard")]
        public string? std { get; set; }
        [Display(Name ="Background Image")]
        public string? backgroundimage { get; set; }
        [Required]
        [Display(Name = "Orientation")]
        public string? orientation { get; set; }
        [Required]
        [Display(Name = "Font")]
        public string? font { get; set; }
        [Required]
        [Display(Name = "Font Size")]
        public int? fontsize { get; set; }
        [Required]
        [Display(Name = "Color")]
        public string? color { get; set; }
        public int schoolid { get; set; }
        public bool? isactive { get; set; }
        public string? createdby { get; set; }
        public DateTime? createdon { get; set; }
        public string? lastupdateby { get; set; }
        public DateTime lastupdatedon { get; set; }
        public List<ValuePairModel>? stds { get; set; }
        public List<ValuePairModel>? orientations { get; set; }
        public List<ValuePairModel>? fonts { get; set; }
        public List<ValuePairModel>? fontsizes { get; set; }
        public IFormFile? IDCardBackgroundImage { get; set; }
        public string? webcardbackgroundpath { get; set; }
    }
}
