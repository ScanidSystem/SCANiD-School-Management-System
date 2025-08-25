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
    public class StudentNotificationController : ApiController
    {
        [HttpPost]
        [Route("StudentNotification/PreviewReport")]
        public string DailyCollection(StudentNotificationReportApiModel model)
        {
            string base64Pdf = GetPreviewReport(model);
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
        [Route("StudentNotification/SMSNotSentReport")]
        public string SMSNotSentReport(StudentNotificationReportApiModel model)
        {
            string base64Pdf = GetSMSNotSentReport(model);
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
        [Route("StudentNotification/InOutReport")]
        public string InOutReport(StudentNotificationReportApiModel model)
        {
            string base64Pdf = GetInOutReport(model);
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
        [Route("StudentNotification/PunchReport")]
        public string PunchReport(StudentNotificationReportApiModel model)
        {
            string base64Pdf = GetPunchReport(model);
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
        [Route("StudentNotification/TotalReport")]
        public string TotalReport(StudentNotificationReportApiModel model)
        {
            string base64Pdf = GetTotalReport(model);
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
        [Route("StudentNotification/AutoPreviewReport")]
        public string AutoPreviewReport(StudentNotificationReportApiModel model)
        {
            string base64Pdf = GetAutoPreviewReport(model);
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
        [Route("StudentNotification/AutoInOutReport")]
        public string AutoInOutReport(StudentNotificationReportApiModel model)
        {
            string base64Pdf = GetAutoInOutReport(model);
            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }

        private string GetAutoInOutReport(StudentNotificationReportApiModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StudentNotification\\Monthlysmspunchreport.rpt"));
                report.SetDataSource(model.datatable);
                string path = "\\Reports_Files\\StudentNotification\\StudentNotification_AutoInOutReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                string docPath = "\\Reports_Files\\StudentNotificationReports\\";
                File.WriteAllText(Path.Combine(HttpContext.Current.Server.MapPath(docPath), DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt"), ex.Message);
                return null;
            }
        }

        private string GetAutoPreviewReport(StudentNotificationReportApiModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StudentNotification\\smsreport.rpt"));
                report.SetDataSource(model.datatable);
                string path = "\\Reports_Files\\StudentNotification\\StudentNotification_AutoPreviewReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                string docPath = "\\Reports_Files\\StudentNotificationReports\\";
                File.WriteAllText(Path.Combine(HttpContext.Current.Server.MapPath(docPath), DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt"), ex.Message);
                return null;
            }
        }

        private string GetTotalReport(StudentNotificationReportApiModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StudentNotification\\Inoutmonthlysmsreport.rpt"));
                report.SetDataSource(model.datatable);
                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("address", model.address);
                report.SetParameterValue("logo", model.logopath);
                string path = "\\Reports_Files\\StudentNotification\\StudentNotification_Total_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                string docPath = "\\Reports_Files\\StudentNotificationReports\\";
                File.WriteAllText(Path.Combine(HttpContext.Current.Server.MapPath(docPath), DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt"), ex.Message);
                return null;
            }
        }

        private string GetPunchReport(StudentNotificationReportApiModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StudentNotification\\PunchSmsCount.rpt"));
                report.SetDataSource(model.datatable);
                for (int i = 0; i < 12; i++)
                {
                    if (i < model.standards.Count)
                    {
                        report.SetParameterValue(i.ToString(), model.standards[i]);
                    }
                    else
                    {
                        report.SetParameterValue(i.ToString(), "-");
                    }
                }
                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("address", model.address);
                string path = "\\Reports_Files\\StudentNotification\\StudentNotification_PunchReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                string docPath = "\\Reports_Files\\StudentNotificationReports\\";
                File.WriteAllText(Path.Combine(HttpContext.Current.Server.MapPath(docPath), DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt"), ex.Message);
                return null;
            }
        }

        private string GetInOutReport(StudentNotificationReportApiModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StudentNotification\\Monthlysmspunchreport.rpt"));
                report.SetDataSource(model.datatable);
                string path = "\\Reports_Files\\StudentNotification\\StudentNotification_InOutReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                string docPath = "\\Reports_Files\\StudentNotificationReports\\";
                File.WriteAllText(Path.Combine(HttpContext.Current.Server.MapPath(docPath), DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt"), ex.Message);
                return null;
            }
        }

        private string GetSMSNotSentReport(StudentNotificationReportApiModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StudentNotification\\Smsnotsent.rpt"));
                report.SetDataSource(model.datatable);
                //report.SetParameterValue("schoolname", (string.IsNullOrEmpty(model.schoolname) ? string.Empty : model.schoolname));
                //report.SetParameterValue("address", (string.IsNullOrEmpty(model.address) ? string.Empty : model.address));
                //report.SetParameterValue("logopath", (string.IsNullOrEmpty(model.logopath) ? string.Empty : model.logopath));
                string path = "\\Reports_Files\\StudentNotification\\StudentNotification_SMSNotSentReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                string docPath = "\\Reports_Files\\StudentNotificationReports\\";
                File.WriteAllText(Path.Combine(HttpContext.Current.Server.MapPath(docPath), DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt"), ex.Message);
                return null;
            }
        }

        private string GetPreviewReport(StudentNotificationReportApiModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StudentNotification\\smsreport.rpt"));
                report.SetDataSource(model.datatable);
                string path = "\\Reports_Files\\StudentNotification\\StudentNotification_PreviewReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                string docPath = "\\Reports_Files\\StudentNotificationReports\\";
                File.WriteAllText(Path.Combine(HttpContext.Current.Server.MapPath(docPath), DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt"), ex.Message);
                return null;
            }
        }
    }
}