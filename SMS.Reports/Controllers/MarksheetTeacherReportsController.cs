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
    public class MarksheetTeacherReportsController : ApiController
    {
        [HttpPost]
        [Route("MarksheetTeacherReports/TeacherReportStd8")]
        public string TeacherReportStd8(MarksheetReportViewModel model)
        {
            string base64Pdf = GetTeacherReportStd8(model);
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
        [Route("MarksheetTeacherReports/TeacherReportStd6_7")]
        public string TeacherReportStd6_7(MarksheetReportViewModel model)
        {
            string base64Pdf = GetTeacherReportStd6_7(model);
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
        [Route("MarksheetTeacherReports/TeacherReportStd6_7_Final")]
        public string TeacherReportStd6_7_Final(MarksheetReportViewModel model)
        {
            string base64Pdf = GetTeacherReportStd6_7_Final(model);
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
        [Route("MarksheetTeacherReports/TeacherReportStd5")]
        public string TeacherReportStd5(MarksheetReportViewModel model)
        {
            string base64Pdf = GetTeacherReportStd5(model);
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
        [Route("MarksheetTeacherReports/TeacherReportStd5Final")]
        public string TeacherReportStd5Final(MarksheetReportViewModel model)
        {
            string base64Pdf = GetTeacherReportStd5Final(model);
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
        [Route("MarksheetTeacher/TeacherReportStd3_4")]
        public string TeacherReportStd3_4(MarksheetReportViewModel model)
        {
            string base64Pdf = GetTeacherReportStd3_4(model);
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
        [Route("MarksheetTeacherReports/TeacherReportStd3_4Final")]
        public string TeacherReportStd3_4Final(MarksheetReportViewModel model)
        {
            string base64Pdf = GetTeacherReportStd3_4Final(model);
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
        [Route("MarksheetTeacherReports/TeacherReportStd1_2")]
        public string TeacherReportStd1_2(MarksheetReportViewModel model)
        {
            string base64Pdf = GetTeacherReportStd1_2(model);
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
        [Route("MarksheetTeacherReports/TeacherReportStd1_2Final")]
        public string TeacherReportStd1_2Final(MarksheetReportViewModel model)
        {
            string base64Pdf = GetTeacherReportStd1_2Final(model);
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
        [Route("MarksheetTeacherReports/XICommerce")]
        public string XICommerce(MarksheetReportViewModel model)
        {
            string base64Pdf = GetTeacherReport_XICommerce(model);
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
        [Route("MarksheetTeacherReports/XISCIENCE")]
        public string XISCIENCE(MarksheetReportViewModel model)
        {
            string base64Pdf = GetTeacherReport_XISCIENCE(model);
            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }
        
        private string GetTeacherReport_XISCIENCE(MarksheetReportViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\StdXISciAvgList.rpt"));

                report.SetDataSource(model.table);
                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("academicyear", model.academicyear);
                report.SetParameterValue("outoftotal", model.outoftotal.ToString());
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


        private string GetTeacherReport_XICommerce(MarksheetReportViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\StdXICommAvgList.rpt"));

                report.SetDataSource(model.table);
                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("academicyear", model.academicyear);
                report.SetParameterValue("outoftotal", model.outoftotal.ToString());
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

        private string GetTeacherReportStd1_2Final(MarksheetReportViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\Std1_2Teachersheet_final.rpt"));

                report.SetDataSource(model.table);
                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("academicyear", model.academicyear);
                report.SetParameterValue("hm_name", string.Empty);
                report.SetParameterValue("tachername", model.teachername);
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

        private string GetTeacherReportStd1_2(MarksheetReportViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\Std1_2Teachersheet.rpt"));

                report.SetDataSource(model.table);
                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("academicyear", model.academicyear);
                report.SetParameterValue("hm_name", string.Empty);
                report.SetParameterValue("tachername", model.teachername);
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

        private string GetTeacherReportStd3_4Final(MarksheetReportViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\Std3_4Teachersheet_final.rpt"));

                report.SetDataSource(model.table);
                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("academicyear", model.academicyear);
                report.SetParameterValue("hm_name", string.Empty);
                report.SetParameterValue("tachername", model.teachername);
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

        private string GetTeacherReportStd3_4(MarksheetReportViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\Std3_4Teachersheet.rpt"));

                report.SetDataSource(model.table);
                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("academicyear", model.academicyear);
                report.SetParameterValue("hm_name", string.Empty);
                report.SetParameterValue("tachername", model.teachername);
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

        private string GetTeacherReportStd5Final(MarksheetReportViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\Std5Teachersheet_final_new.rpt"));

                report.SetDataSource(model.table);
                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("academicyear", model.academicyear);
                report.SetParameterValue("hm_name", string.Empty);
                report.SetParameterValue("teachername", model.teachername);
                report.SetParameterValue("reexam", string.Empty);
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

        private string GetTeacherReportStd5(MarksheetReportViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\Std5Teachersheet.rpt"));

                report.SetDataSource(model.table);
                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("academicyear", model.academicyear);
                report.SetParameterValue("hm_name", string.Empty);
                report.SetParameterValue("tachername", model.teachername);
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

        private string GetTeacherReportStd6_7(MarksheetReportViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\Std6_7Teachersheet.rpt"));

                report.SetDataSource(model.table);
                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("academicyear", model.academicyear);
                report.SetParameterValue("hm_name", string.Empty);
                report.SetParameterValue("tachername", model.teachername);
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

        private string GetTeacherReportStd6_7_Final(MarksheetReportViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\Std6_7Teachersheet_final.rpt"));

                report.SetDataSource(model.table);
                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("academicyear", model.academicyear);
                report.SetParameterValue("hm_name", string.Empty);
                report.SetParameterValue("tachername", model.teachername);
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

        private string GetTeacherReportStd8(MarksheetReportViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\Std8Teachersheet_final_new.rpt"));

                report.SetDataSource(model.table);
                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("academicyear", model.academicyear);
                report.SetParameterValue("hm_name", string.Empty);
                report.SetParameterValue("teachername", model.teachername);
                report.SetParameterValue("reexam", string.Empty);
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