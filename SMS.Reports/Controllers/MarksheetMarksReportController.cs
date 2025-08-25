using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using iTextSharp.text.pdf.parser;
using SMS.DataTransfer.Models;
using SMS.Reports.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using static SAPBusinessObjects.WPF.Viewer.DBLogon;
using static System.Net.Mime.MediaTypeNames;

namespace SMS.Reports.Controllers
{
    public class MarksheetMarksReportController : ApiController
    {
        [HttpPost]
        [Route("MarksheetMarksReport/XICommerce")]
        public string XICommerce(MarksheetReportViewModel model)
        {
            string base64Pdf = GetXICommerceReport(model);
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
        [Route("MarksheetMarksReport/XIScience")]
        public string XIScience(MarksheetReportViewModel model)
        {
            string base64Pdf = GetXIScienceReport(model);
            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }

        private string GetXICommerceReport(MarksheetReportViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\MarklistXIComm.rpt"));

                report.SetDataSource(model.table);
                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("academicyear", model.academicyear);
                string path = "\\Reports_Files\\Marksheet\\MarksheetReports_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                string docPath = "\\Reports_Files\\MarksheetReports\\";
                File.WriteAllText(System.IO.Path.Combine(HttpContext.Current.Server.MapPath(docPath), DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt"), ex.Message);
                return null;
            }
        }

        private string GetXIScienceReport(MarksheetReportViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\MarklistXIScience.rpt"));

                report.SetDataSource(model.table);
                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("academicyear", model.academicyear);
                string path = "\\Reports_Files\\Marksheet\\MarksheetReports_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                string docPath = "\\Reports_Files\\MarksheetReports\\";
                File.WriteAllText(System.IO.Path.Combine(HttpContext.Current.Server.MapPath(docPath), DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt"), ex.Message);
                return null;
            }
        }

    }
}
