using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Fees
{
    public class MonthlyCollectionViewModel
    {
        public string academicyear { get; set; }
        public List<MonthAndAmountViewModel> months { get; set; }
        public decimal total { get; set; }
        public string lastmonth { get; set; }
        public string monthstring { get; set; }
        public string amountstring { get; set; }
    }

    public class MonthAndAmountViewModel
    {
        public string monthname { get; set; }
        public string amount { get; set; }
        public string month { get; set; }
    }
}
