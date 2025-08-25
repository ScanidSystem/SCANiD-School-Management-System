using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Attendance
{
    public class ImportAttendanceViewModel
    {
        [Display(Name = "From Date")]
        [Required]
        public DateTime FromDate { get; set; }
        [Display(Name = "To Date")]
        [Required]
        public DateTime ToDate { get; set; }
    }
}
