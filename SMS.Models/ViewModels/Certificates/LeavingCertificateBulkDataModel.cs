using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Certificates
{
    public class LeavingCertificateBulkDataModel
    {
        [Display(Name = "Standard")]
        [Required]
        [MinLength(1)]
        public string std { get; set; }
        [Display(Name = "Progress")]
        public string? progress { get; set; }
        [Display(Name = "Conduct")]
        public string? conduct { get; set; }
        [Display(Name = "Reason Of Leaving")]
        public string? reasonofleaving { get; set; }
        [Display(Name = "Remark")]
        public string? remark { get; set; }
        [Display(Name = "Standard In Which Studying")]
        public string? stdofstudying { get; set; }
        [Display(Name = "Update Date Of Birth In Words")]
        public bool dobupdate { get; set; }
        public List<ValuePairModel>? stds { get; set; }
    }
}
