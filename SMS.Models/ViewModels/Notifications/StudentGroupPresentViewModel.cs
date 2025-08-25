using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Notifications
{
    public class StudentGroupPresentViewModel
    {
        [Display(Name = "Shift")]
        [Required]
        public string shift { get; set; }
        [Display(Name = "Punch")]
        [Required]
        public bool punch { get; set; }
        [Display(Name = "In Punch")]
        public string inpunch { get; set; }
        [Display(Name = "Out Punch")]
        public string outpunch { get; set; }
        public bool smsnotsent { get; set; }
        public List<ValuePairModel>? shifts { get; set; }
    }
}
