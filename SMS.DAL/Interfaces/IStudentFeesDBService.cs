using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DAL.Interfaces
{
    public interface IStudentFeesDBService
    {
        void AddFeeParticularColum(string columnname);
        void AddStudetFeeCoulmn(string columnname);
        string GetFeeParticularByStdAndYear(string columnname, string std, string year);
        void RemoveFeeParticularColum(string columnname);
        void RemoveStudetFeeCoulmn(string columnname);
        int CancelReceipt(string status, string reason, string accountname, string receiptdate, string receiptno, string academicyear, string username);
        string GetRecipetStatus(string receiptno, string account, string receiptdate);
        int SetReceiptStatus(string receiptno, string account, string username);
    }
}
