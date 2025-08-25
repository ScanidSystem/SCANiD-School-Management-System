using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Fees
{
    public class FeeMonthViewModel
    {
        public string month { get; set; }
        public string duedate { get; set; }
        public bool tick { get; set; }
        public int order { get; set; }
    }
}
