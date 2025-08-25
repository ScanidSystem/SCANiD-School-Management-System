using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.StudentPromotion
{
    public class PromotedDivViewModel
    {
        public int id { get; set; }
        public string grno { get; set; }
        public string studentname { get; set; }
        public string std { get; set; }
        public string div { get; set; }
        public string newstd { get; set; }
        public string newdiv { get; set; }
        public string remark { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
    }
}
