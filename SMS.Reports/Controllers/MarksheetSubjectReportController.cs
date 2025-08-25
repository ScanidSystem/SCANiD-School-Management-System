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
    public class MarksheetSubjectReportController : ApiController
    {
        [HttpPost]
        [Route("MarksheetSubjectReport/STD_1To7")]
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

        [HttpPost]
        [Route("MarksheetSubjectReport/STD_9")]
        public string STD_9(MarksheetReportViewModel model)
        {
            string base64Pdf = GetSTD9(model);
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
        [Route("MarksheetSubjectReport/Collage")]
        public string Collage(MarksheetReportViewModel model)
        {
            string base64Pdf = GetCollageReport(model);
            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }

        private string GetCollageReport(MarksheetReportViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\CollegeSubjectSheet.rpt"));
                report.SetDataSource(model.table);
                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("academicyear", model.academicyear);
                report.SetParameterValue("tachername", model.teachername);
                report.SetParameterValue("subjteacher", model.subjectteacher);
                report.SetParameterValue("hm_name", string.Empty);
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

        private string GetSTD9(MarksheetReportViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\STDIX_subjsheet.rpt"));
                report.SetDataSource(model.table);
                report.SetParameterValue("std", model.std);
                report.SetParameterValue("div", model.div);
                report.SetParameterValue("subjname", model.subjectname);
                report.SetParameterValue("tachername", model.teachername);
                report.SetParameterValue("academicyear", model.academicyear);
                report.SetParameterValue("examname", model.examname);
                report.SetParameterValue("hm_name", string.Empty);
                report.SetParameterValue("schoolname", model.schoolname);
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
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\STDI_VIII_SUBJjsheet.rpt"));
                report.SetDataSource(model.table);
                report.SetParameterValue("std", model.std);
                report.SetParameterValue("div", model.div);
                report.SetParameterValue("subjname", model.subjectname);
                report.SetParameterValue("tachername", model.teachername);
                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("hm_name", string.Empty);
                report.SetParameterValue("examtype", model.examname);
                report.SetParameterValue("year", model.academicyear);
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
