using Newtonsoft.Json;
using SMS.DataTransfer.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Services.Interfaces
{
    public interface IFeesReportService
    {
        string GetConcessionReport(string url, DataTable datatable, string logopath);
        string GetFreeshipReport(string url, DataTable datatable, string logopath);
        string GetFeesCollectionDailyReport(string url, DataTable datatable, string fromdate, string todate, string amtpaid, string total,
                                                   string fine, string concession, string logopath);
        string GetFeesCollectionDailyByPayemntModeReport(string url, DataTable datatable, string receiptheader, string logopath);
        string GetOutstandingReport(string url, DataTable datatable, string month, string logopath);
        string GetOutstandingReportWithDateFilter(string url, DataTable datatable, string month, string fromdate, string todate, string logopath);
        string GetFeesDailyRegisterFullReport(string url, DataTable datatable, string fromdate, string todate, string accountname, string logopath);
        string GetFeesDailyRegisterAuditReport(string url, DataTable datatable, string fromdate, string todate, string accountname, string logopath);
        string GetSummaryReport(string url, DataTable datatable, string fromdate, string todate, string logopath);
        string GetDetailedSummaryReport(string url, DataTable datatable, string fromdate, string todate, string logopath);
        string GetFeesReceiptsCancelledReport(string url, DataTable datatable, string schoolname, string logopath);
    }
}
