using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using SMS.DataTransfer.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using static System.Net.Mime.MediaTypeNames;

namespace SMS.Reports.Controllers
{
    public class FeesReportsController : ApiController
    {
        [HttpPost]
        [Route("FeesReports/DailyCollection")]
        public string DailyCollection(FeesCollectionDailyReportApiModel model)
        {
            string base64Pdf = GetDailyCollectionReport(model.datatable, model.fromdate, model.todate, model.amtpaid, model.total, model.fine, model.concession, model.logopath);
            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }

        [HttpPost]
        [Route("FeesReports/DailyCollectionByPaymentMode")]
        public string DailyCollectionByPaymentMode(FeesCollectionDailyReportApiModel model)
        {
            string base64Pdf = GetDailyCollectionByPaymentMode(model.datatable, model.receiptheader, model.logopath);
            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }

        [HttpPost]
        [Route("FeesReports/FeesOutstandingReport")]
        public string FeesOutstandingReport(FeesCollectionDailyReportApiModel model)
        {
            string base64Pdf = GetFeesOutstandingReport(model.datatable, model.month, model.logopath);
            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }

        [HttpPost]
        [Route("FeesReports/FeesOutstandingReportByDateFilter")]
        public string FeesOutstandingReportByDateFilter(FeesCollectionDailyReportApiModel model)
        {
            string base64Pdf = GetFeesOutstandingReportByDateFilter(model.datatable, model.month, model.fromdate, model.todate, model.logopath);
            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }

        [HttpPost]
        [Route("FeesReports/DailyRegisterFullReport")]
        public string DailyRegisterFullReport(FeesCollectionDailyReportApiModel model)
        {
            string base64Pdf = GetDailyRegisterFullReport(model.datatable, model.fromdate, model.todate, model.accountname, model.logopath);
            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }

        [HttpPost]
        [Route("FeesReports/DailyRegisterAuditReport")]
        public string DailyRegisterAuditReport(FeesCollectionDailyReportApiModel model)
        {
            string base64Pdf = GetDailyRegisterAuditReport(model.datatable, model.fromdate, model.todate, model.accountname, model.logopath);
            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }

        [HttpPost]
        [Route("FeesReports/SummaryReport")]
        public string SummaryReport(FeesCollectionDailyReportApiModel model)
        {
            string base64Pdf = GetSummaryReport(model.datatable, model.fromdate, model.todate, model.logopath);
            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }

        [HttpPost]
        [Route("FeesReports/DetailedSummaryReport")]
        public string DetailedSummaryReport(FeesCollectionDailyReportApiModel model)
        {
            string base64Pdf = GetDetailedSummaryReport(model.datatable, model.fromdate, model.todate, model.logopath);
            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }


        [HttpPost]
        [Route("FeesReports/CancelledReceiptsReport")]
        public string CancelledReceiptsReport(FeesCollectionDailyReportApiModel model)
        {
            string base64Pdf = GetCancelledReceiptsReport(model.datatable, model.schoolname, model.logopath);
            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }

        [HttpPost]
        [Route("FeesReports/StudentFreeshipReport")]
        public string StudentFreeshipReport(FeesCollectionDailyReportApiModel model)
        {
            string base64Pdf = GetStudentFreeshipReport(model.datatable, model.logopath);
            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }

        [HttpPost]
        [Route("FeesReports/StudentConcessionReport")]
        public string StudentConcessionReport(FeesCollectionDailyReportApiModel model)
        {
            string base64Pdf = GetStudentConcessionReport(model.datatable, model.logopath);
            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }

        private string GetStudentConcessionReport(DataTable dataTable, string logopath)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\FeesReports\\ConscessionStudReport.rpt"));
                report.SetDataSource(dataTable);
                report.SetParameterValue("SchoolLogo", logopath);
                string path = "\\Reports_Files\\FeesReports\\FeesReports_Conscession_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        private string GetStudentFreeshipReport(DataTable dataTable, string logopath)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\FeesReports\\FreeshipStudReport.rpt"));
                report.SetDataSource(dataTable);
                report.SetParameterValue("SchoolLogo", logopath);
                string path = "\\Reports_Files\\FeesReports\\FeesReports_StudentFreeship_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        private string GetCancelledReceiptsReport(DataTable dataTable, string schoolname,string logopath)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\FeesReports\\CancellationReport.rpt"));
                report.SetDataSource(dataTable);
                report.SetParameterValue("schoolname", schoolname);
                report.SetParameterValue("SchoolLogo", logopath);
                string path = "\\Reports_Files\\FeesReports\\FeesReports_CancelledReceipts_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        private string GetDetailedSummaryReport(DataTable dataTable, string fromdate, string todate, string logopath)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\FeesReports\\FeesSummaryReport2.rpt"));
                report.SetDataSource(dataTable);
                report.SetParameterValue("fromdate", fromdate);
                report.SetParameterValue("todate", todate);
                report.SetParameterValue("SchoolLogo", logopath);
                string path = "\\Reports_Files\\FeesReports\\FeesReports_SummaryReportDetailed_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        private string GetSummaryReport(DataTable dataTable, string fromdate, string todate, string logopath)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\FeesReports\\FeesSummaryReport1.rpt"));
                report.SetDataSource(dataTable);
                report.SetParameterValue("fromdate", fromdate);
                report.SetParameterValue("todate", todate);
                report.SetParameterValue("SchoolLogo", logopath);
                string path = "\\Reports_Files\\FeesReports\\FeesReports_SummaryReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        private string GetDailyRegisterAuditReport(DataTable dataTable, string fromdate, string todate, string accountname, string logopath)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\FeesReports\\PrimaryReportpartial.rpt"));
                report.SetDataSource(dataTable);
                report.SetParameterValue("from", fromdate);
                report.SetParameterValue("to", todate);
                report.SetParameterValue("primary", accountname);
                report.SetParameterValue("SchoolLogo", logopath);
                string path = "\\Reports_Files\\FeesReports\\FeesReports_DailyRegisterAuditReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        private string GetDailyRegisterFullReport(DataTable dataTable, string fromdate, string todate, string accountname, string logopath)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\FeesReports\\PrimaryReport.rpt"));
                report.SetDataSource(dataTable);
                report.SetParameterValue("from", fromdate);
                report.SetParameterValue("to", todate);
                report.SetParameterValue("primary", accountname);
                report.SetParameterValue("SchoolLogo", logopath);
                string path = "\\Reports_Files\\FeesReports\\FeesReports_DailyRegisterFullReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        private string GetFeesOutstandingReportByDateFilter(DataTable dataTable, string month, string fromdate, string todate, string logopath)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\FeesReports\\FeeBalanceReportDatewise.rpt"));
                report.SetDataSource(dataTable);
                report.SetParameterValue("month", month);
                report.SetParameterValue("fromdate", fromdate);
                report.SetParameterValue("todate", todate);
                report.SetParameterValue("SchoolLogo", logopath);
                string path = "\\Reports_Files\\FeesReports\\FeesReports_FeesOutstandingReportByDateFilter_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        private string GetFeesOutstandingReport(DataTable dataTable, string month, string logopath)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\FeesReports\\FeeBalanceReport.rpt"));
                report.SetDataSource(dataTable);
                report.SetParameterValue("month", month);
                report.SetParameterValue("SchoolLogo", logopath);
                string path = "\\Reports_Files\\FeesReports\\FeesReports_FeesOutstandingReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        private string GetDailyCollectionByPaymentMode(DataTable dataTable, string receiptheader, string logopath)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\FeesReports\\FeesCollection2.rpt"));
                report.SetDataSource(dataTable);
                report.SetParameterValue("schoolname", receiptheader);
                report.SetParameterValue("SchoolLogo", logopath);
                string path = "\\Reports_Files\\FeesReports\\FeesReports_DailyCollectionReportByPayementMode_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        private string GetDailyCollectionReport(DataTable dataTable, string fromdate, string todate, string amtpaid, 
            string total, string fine, string concession, string logopath)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\FeesReports\\Feescollection.rpt"));
                report.SetDataSource(dataTable);
                report.SetParameterValue("from", fromdate);
                report.SetParameterValue("to", todate);
                report.SetParameterValue("totalpaid", amtpaid);
                report.SetParameterValue("total", total);
                report.SetParameterValue("finetotal", fine);
                report.SetParameterValue("concesiontotal", concession);
                report.SetParameterValue("SchoolLogo", logopath);
                string path = "\\Reports_Files\\FeesReports\\FeesReports_DailyCollectionReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                string docPath = "\\Reports_Files\\FeesReports\\";
                File.WriteAllText(Path.Combine(HttpContext.Current.Server.MapPath(docPath), DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt"), ex.Message);
                return null;
            }
        }

    }
}
