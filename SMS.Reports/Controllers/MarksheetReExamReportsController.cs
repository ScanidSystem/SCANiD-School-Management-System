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
    public class MarksheetReExamReportsController : ApiController
    {
        [HttpPost]
        [Route("MarksheetReExamReports/ReExamVTeacherReport")]
        public string ReExamVTeacherReport(MarksheetReportViewModel model)
        {
            string base64Pdf = GetReExamVTeacherReport(model);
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
        [Route("MarksheetReExamReports/ReExamVIIITeacherReport")]
        public string ReExamVIIITeacherReport(MarksheetReportViewModel model)
        {
            string base64Pdf = GetReExamVIIITeacherReport(model);
            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }


        private string GetReExamVIIITeacherReport(MarksheetReportViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\Std8Teachersheet_final_new.rpt"));
                report.SetDataSource(model.table);

                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("academicyear", model.academicyear);
                report.SetParameterValue("teachername", model.teachername);
                report.SetParameterValue("hm_name", (!string.IsNullOrEmpty(model.hm_name)) ? model.hm_name : string.Empty);
                report.SetParameterValue("reexam", "Re-Exam");

                string path = "\\Reports_Files\\Marksheet\\Marksheet_ReExamReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                string docPath = "\\Reports_Files\\Marksheet\\";
                File.WriteAllText(System.IO.Path.Combine(HttpContext.Current.Server.MapPath(docPath), DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt"), ex.Message);
                return null;
            }
        }

        private string GetReExamVTeacherReport(MarksheetReportViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\Std5Teachersheet_final_new.rpt"));
                report.SetDataSource(model.table);

                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("academicyear", model.academicyear);
                report.SetParameterValue("teachername", model.teachername);
                report.SetParameterValue("hm_name", (!string.IsNullOrEmpty(model.hm_name)) ? model.hm_name : string.Empty);
                report.SetParameterValue("reexam", "Re-Exam");

                string path = "\\Reports_Files\\Marksheet\\Marksheet_ReExamReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                string docPath = "\\Reports_Files\\Marksheet\\";
                File.WriteAllText(System.IO.Path.Combine(HttpContext.Current.Server.MapPath(docPath), DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt"), ex.Message);
                return null;
            }
        }

    }
}