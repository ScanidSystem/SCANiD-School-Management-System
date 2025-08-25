using SMS.Models.ViewModels.Fees;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DAL.Interfaces
{
    public interface IFeesDueDBService
    {
        Int64 GetPaidTotal(string std, string grno, string academicyear);
        public Int64 GetConcessionTotal(string std, string grno, string academicyear);
        public List<FreeshipRuleViewModel> CalcualteFeeWaveamt(string accountname, string std, string academicyear, string rulename);
        public Int64 GetStandanrdTotal(string std, string academicyear);
        public string GetDueFrom(string grno, string std, string academicyear);
        public List<FeesDueParticularsModel> GetDueDetails(string grno, string studname, string std, string div, string academicyear);

    }
}
