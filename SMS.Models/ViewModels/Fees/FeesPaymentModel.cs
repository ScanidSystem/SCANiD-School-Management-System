using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Student;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Fees
{
    public class FeesPaymentModel
    {
        public StudentViewModel? Student { get; set; }
        public List<ValuePairModel> FeesAccounts { get; set; }
        public List<ValuePairModel> PaymentModes { get; set; }
        public int LateFees { get; set; }
    }
}
