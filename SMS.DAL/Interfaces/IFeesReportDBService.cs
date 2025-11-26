using SMS.DataTransfer.Models.DataSetXsds;
using SMS.Models.ViewModels.Fees;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SMS.DAL.Interfaces
{
    public interface IFeesReportDBService
    {
        Task<List<MonthAndAmountViewModel>> GetFeesDetailsByAcademicYearAsync(string academicyear);
        //  List<MonthAndAmountViewModel> GetFeesDetailsByAcademicYear(string academicyear);
        DataTable GetFeesCollectionExcelData();
        void GetStudentConcessions(string std, string div, string academicyear, ref ConcessionStudentds concessiondataset);
        void GetStudentsWithFreeship(string freeship, string standard, string division, string academicyear, ref FreeshipStudds freeshipdataset);
        void GetCancelledReceipts(string fromdate, string todate, string accountname, ref CancellationReceiptds cancellationReceips);
        long GetRecipetTotalsByStudent(string fromdate, string todate, string std, string grno, string accountname, string academicyear);
        void GetStudentWithSrNo(string accountname, string academicyear, ref FeeSummaryDs2 dataset);
        long GetTotalAmountCollected(string accountname, string fromdate, string todate, string academicyear);
        long GetParticularAmountByParticularName(string feeheadername, string std, string academicyear);
        DataTable GetFresships(string accountname, string std, string rulename);
        long GetParticularTotalByStandard(string std, string academicyear);
        long GetConcessionByRecipetNo(string receiptno, string grno, string feesconcession);
        long GetLateFeesByReceiptNo(string receiptno, string grno, string FeeCollectionLateFees);
        DataTable GetFeeHeaderAndRecipetRecords(string fromdate, string todate, string grno, string std, string receiptno, string subtype);
        DataTable GetStudentWithFeesAndRecipetsTables(string std, string div, string accountname, string academicyear);
        public string GetLastRecipetPeriod(string gr, string std, string account, string academicyear, bool datefilter = false, string fromdate = "", string todate = "");
        void GetParticularTotalByHeader(string feeheadername, string std, string academicyear, ref long particularamt, ref long totalamt);
        DataTable GetHeaderByFreeshipPartial(string accountname);
        StringBuilder GetTermFeeAndTutionFee(string std, string months);
        StringBuilder GetCategoriesByAccountForOtehrThanJuneMonth(string accountname, string std, StringBuilder categorybuilder);
        StringBuilder GetCategoriesByAccountForJune(string accountname);
        long GetFeeParticularTotal(StringBuilder headerlist, string std, string academicyear);
        StringBuilder GetFeeHeadsByStandardAndMonth(string std, string months);
        void ClearFeesCollectionTable();
        void FillFeesCollectionTable(string accountname, string fromdate, string todate, string academicyear);
        void GetFeesCollectionTotals(ref string amtpaid, ref string total, ref string fine, ref string concession, ref string balance);
        void GetFeesCollectionData(ref SCANiD.DataSetxsd.DSFeesReport.FeeCollect feecollect);
        DataTable GetFeesRecordsByPaymentMode(string paymode, string accountname, string fromdate, string todate, string academicyear);
        StringBuilder GetFeesHeadersByStandard(string accountname, string std);
        void GetStudentsByAccountAndAcademicYear(ref FeeBalanceds _feesbalancds, string fullnameformat, string account, string academicyear, string std,
            string div);
        DataTable GetStaffList();
     

    }
}
