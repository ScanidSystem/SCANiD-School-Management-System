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
    public class MarksheetGradeReportController : ApiController
    {
        [HttpPost]
        [Route("MarksheetGradeReport/STD8")]
        public string STD8(MarksheetReportViewModel model)
        {
            string base64Pdf = GetSTD8(model);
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
        [Route("MarksheetGradeReport/STD_1To7")]
        public string STD_1To7(MarksheetReportViewModel model)
        {
            string base64Pdf = GetSTD_1To7(model);
            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }

        private string GetSTD8(MarksheetReportViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\EGradeReport.rpt"));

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

        private string GetSTD_1To7(MarksheetReportViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\EGradeReport.rpt"));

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