using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Fees
{
    public class FeesDueDetailsScreenModel
    {
        public string gr { get; set; }
        public string std { get; set; }
        public string div { get; set; }
        public string studentname { get; set; }
        public List<FeesDueParticularsModel>? Details { get; set; }
    }

    public class FeesDueParticularsModel
    {
        public string recipetno { get; set; }
        public string recipetdate { get; set; }
        public string amountpaid { get; set; }
    }
}
