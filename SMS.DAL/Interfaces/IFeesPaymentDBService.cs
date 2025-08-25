using SMS.Models.Database.Fees;
using SMS.Models.ViewModels.Fees;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DAL.Interfaces
{
    public interface IFeesPaymentDBService
    {
        string GetRecipetDateByRecieptNo(string recieptno, string academicyear);
        List<FeesPaymentParticularScreenModel> GetFeesHeaders(string feesaccount, string stdid, string academicyear);
        List<ReceiptReportModel> GetPaidFeesEntriesByGrAndStd(string grno, string std, string academicyear);
        Int64 GetNewAdmissionAmount(string studentstd, string accountname, string academicyear);
        long GenerateReceiptNumber(string accountname, string academicyear);
        int UpdateBouncedChequeStatus(string receiptnumber, string academicyear, string bouncedrecipetnumber);
        int UpdateFeesOutstanding(string grno, string standard, string academicyear);
        DataTable GetBounceEntries(string grno, string std, string academicyear);
        Int64 GetFineAmount(string grno, string std, string account, string academicyear);
        int AddEntryInReceiptReport(string academicyear, string accountname, string receiptno, DataTable feeheaders, ref long conces);
        List<string> GetFeeCategoriesByAccount(string accountname);
        DataTable GetCategoryWiseReceipt(string accountname, string receiptno, string grno, string academicyear);
        long GetConcessionForReceipt(string grno, string receiptno, string accountname, string academicyear);
        long GeAmountPaidByConcession(string grno, string receiptno, string accountname, string academicyear);
        long GetAmountPaid(string grno, string receiptno, string accountname, string academicyear, ref long fineamt);
        int AddStudentFeesRecord(string amountpaid, string fine, string concession, string receiptnumber, string receiptdate,
                                        string studname, string std, string div, string grno, string cardid, string paymentmode, string
                                        cheque, string bank, string branch, string totalamt, string balance, string feesaccount,
                                        string academicyear, string username);
        StudentFeesModel BulkPrintReceipts(string ReceiptNo, string GRNO, string AcademicYear, string AccountName);

    }
}
