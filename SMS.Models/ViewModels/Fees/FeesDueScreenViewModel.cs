using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Fees
{
    public class FeesDueScreenViewModel
    {
        public string std { get; set; }
        public string div { get; set; }
        public string grno { get; set; }
        public string studentname { get; set; }
        public string contact { get; set; }
        public Int64 outstandingamount { get; set; }
        public string pendingfrom { get; set; }
        public int id { get; set; }
    }
}
