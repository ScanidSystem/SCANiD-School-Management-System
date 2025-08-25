using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Fees
{
    public class FeesParticularScreenViewModel
    {
        public List<ValuePairModel>? FeesAccounts { get; set; }
        public List<ValuePairModel>? AcademicYears { get; set; }
        public DataTable? Particulars { get; set; }
    }
}
