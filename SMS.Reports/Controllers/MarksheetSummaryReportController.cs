using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using CrystalDecisions.Web;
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
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Http;
using static iTextSharp.text.pdf.events.IndexEvents;
using System.Web.UI.WebControls.WebParts;
using static SAPBusinessObjects.WPF.Viewer.DBLogon;
using static System.Net.Mime.MediaTypeNames;
using System.Security.Policy;

namespace SMS.Reports.Controllers
{
    public class MarksheetSummaryReportController : ApiController
    {
        [HttpPost]
        [Route("MarksheetSummaryReport/VLearningOutcome")]
        public string VLearningOutcome(MarksheetReportViewModel model)
        {
            string base64Pdf = GetVLearningOutcome(model);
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
        [Route("MarksheetSummaryReport/ItoVIILearningOutcome")]
        public string ItoVIILearningOutcome(MarksheetReportViewModel model)
        {
            string base64Pdf = GetItoVIILearningOutcome(model);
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
        [Route("MarksheetSummaryReport/ItoVIIClassTeacherReport")]
        public string VIToVIIOverallItoVIIClassTeacherReportSummaryReport(MarksheetOverallSummmaryReportViewModel model)
        {
            string base64Pdf = GetItoVIIClassTeacherReport(model);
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
        [Route("MarksheetSummaryReport/VIToVIIOverallSummaryReport")]
        public string VIToVIIOverallSummaryReport(MarksheetOverallSummmaryReportViewModel model)
        {
            string base64Pdf = GetVIToVIIOverallSummaryReport(model);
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
        [Route("MarksheetSummaryReport/IIIToVOverallSummaryReport")]
        public string IIIToVOverallSummaryReport(MarksheetOverallSummmaryReportViewModel model)
        {
            string base64Pdf = GetIIIToVOverallSummaryReport(model);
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
        [Route("MarksheetSummaryReport/IToIIOverallSummaryReport")]
        public string IToIIOverallSummaryReport(MarksheetOverallSummmaryReportViewModel model)
        {
            string base64Pdf = GetIToIIOverallSummaryReport(model);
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
        [Route("MarksheetSummaryReport/IToVIICasteReport")]
        public string IToVIICasteReport(MarksheetReportViewModel model)
        {
            string base64Pdf = GetIToVIICasteReport(model);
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
        [Route("MarksheetSummaryReport/IToVIIStandardGradeReport")]
        public string IToVIIStandardGradeReport(MarksheetReportViewModel model)
        {
            string base64Pdf = GetIToVIIStandardGradeReport(model);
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
        [Route("MarksheetSummaryReport/VIIICasteReport")]
        public string VIIICasteReport(MarksheetReportViewModel model)
        {
            string base64Pdf = GetVIIICasteReport(model);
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
        [Route("MarksheetSummaryReport/VIIIOverallSummaryReport")]
        public string VIIIOverallSummaryReport(MarksheetOverallSummmaryReportViewModel model)
        {
            string base64Pdf = GetVIIIOverallSummaryReport(model);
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
        [Route("MarksheetSummaryReport/VIIILearningOutcomeReport")]
        public string VIIILearningOutcomeReport(MarksheetReportViewModel model)
        {
            string base64Pdf = GetVIIILearningOutcomeReport(model);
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
        [Route("MarksheetSummaryReport/VIIIClassTeacherReport")]
        public string VIIIClassTeacherReport(MarksheetReportViewModel model)
        {
            string base64Pdf = GetVIIIClassTeacherReport(model);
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
        [Route("MarksheetSummaryReport/IXLearningOutcome")]
        public string IXLearningOutcome(MarksheetReportViewModel model)
        {
            string base64Pdf = GetIXLearningOutcomeReport(model);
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
        [Route("MarksheetSummaryReport/IXPerformanceKeySubjectReport")]
        public string IXPerformanceKeySubjectReport(MarksheetPerformanceReportViewModel model)
        {
            string base64Pdf = GetIXPerformanceKeySubjectReport(model);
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
        [Route("MarksheetSummaryReport/IXCasteReport")]
        public string IXCasteReport(MarksheetReportViewModel model)
        {
            string base64Pdf = GetIXCasteReport(model);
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
        [Route("MarksheetSummaryReport/XICasteReport")]
        public string XICasteReport(MarksheetReportViewModel model)
        {
            string base64Pdf = GetXICasteReport(model);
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
        [Route("MarksheetSummaryReport/XILearningOutcome")]
        public string XILearningOutcome(MarksheetReportViewModel model)
        {
            string base64Pdf = GetXILearningOutcomeReport(model);
            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }

        private string GetIToVIIStandardGradeReport(MarksheetReportViewModel model)
        {
            try
            {
                ReportDocument report = new ReportDocument();
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\Std_Grade_Rep.rpt"));

                report.SetDataSource(model.table);
                report.SetParameterValue("academicyear", model.academicyear);
                report.SetParameterValue("hm_name", model.hm_name);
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

        private string GetItoVIIClassTeacherReport(MarksheetOverallSummmaryReportViewModel model)
        {
            try
            {
                ReportDocument report = new ReportDocument();
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\STD1to8_ClassTeacher.rpt"));
                report.SetDataSource(model.table);
                report.SetParameterValue("std", model.std);
                report.SetParameterValue("div", model.div);
                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("tachername", model.teachername);
                report.SetParameterValue("hm_name", model.hm_name);
                report.SetParameterValue("year", model.academicyear);
                report.SetParameterValue("examtype", string.Empty);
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

        private string GetVIToVIIOverallSummaryReport(MarksheetOverallSummmaryReportViewModel model)
        {
            try
            {
                ReportDocument report = new ReportDocument();
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\VI_VII_SummeryReport.rpt"));
                report.SetDataSource(model.table);
                report.SetParameterValue("std", model.std);
                report.SetParameterValue("div", model.div);
                report.SetParameterValue("tachername", model.teachername);
                report.SetParameterValue("supervisorname", string.Empty);
                report.SetParameterValue("ahm_name", string.Empty);
                report.SetParameterValue("hm_name", model.hm_name);
                // report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("scitr", model.scitr);
                report.SetParameterValue("sstr", model.sstr);
                report.SetParameterValue("pttr", model.pttr);
                report.SetParameterValue("hintr", model.hintr);
                report.SetParameterValue("martr", model.martr);
                report.SetParameterValue("engtr", model.engtr);
                report.SetParameterValue("mathtr", model.mathtr);
                report.SetParameterValue("wrktr", model.wrktr);
                report.SetParameterValue("arttr", model.arttr);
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


        private string GetIIIToVOverallSummaryReport(MarksheetOverallSummmaryReportViewModel model)
        {
            try
            {
                ReportDocument report = new ReportDocument();
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\III_IV_SummeryReport.rpt"));
                report.SetDataSource(model.table);
                report.SetParameterValue("std", model.std);
                report.SetParameterValue("div", model.div);
                report.SetParameterValue("tachername", model.teachername);
                report.SetParameterValue("supervisorname", string.Empty);
                report.SetParameterValue("ahm_name", string.Empty);
                report.SetParameterValue("hm_name", model.hm_name);
                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("pttr", model.pttr);
                report.SetParameterValue("hintr", model.hintr);
                report.SetParameterValue("martr", model.martr);
                report.SetParameterValue("engtr", model.engtr);
                report.SetParameterValue("mathtr", model.mathtr);
                report.SetParameterValue("evstr", model.evstr);
                report.SetParameterValue("wrktr", model.wrktr);
                report.SetParameterValue("arttr", model.arttr);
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

        private string GetIToIIOverallSummaryReport(MarksheetOverallSummmaryReportViewModel model)
        {
            try
            {
                ReportDocument report = new ReportDocument();
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\I_II_SummeryReport.rpt"));
                report.SetDataSource(model.table);
                report.SetParameterValue("std", model.std);
                report.SetParameterValue("div", model.div);
                report.SetParameterValue("tachername", model.teachername);
                report.SetParameterValue("supervisorname", string.Empty);
                report.SetParameterValue("ahm_name", string.Empty);
                report.SetParameterValue("hm_name", model.hm_name);
                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("pttr", model.pttr);
                report.SetParameterValue("martr", model.martr);
                report.SetParameterValue("engtr", model.engtr);
                report.SetParameterValue("mathtr", model.mathtr);
                report.SetParameterValue("evstr", model.evstr);
                report.SetParameterValue("wrktr", model.wrktr);
                report.SetParameterValue("arttr", model.arttr);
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

        private string GetVIIIOverallSummaryReport(MarksheetOverallSummmaryReportViewModel model)
        {
            try
            {
                ReportDocument report = new ReportDocument();
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\VIII_SummeryReport.rpt"));
                report.SetDataSource(model.table);
                report.SetParameterValue("std", model.std);
                report.SetParameterValue("div", model.div);
                report.SetParameterValue("tachername", model.teachername);
                report.SetParameterValue("supervisorname", string.Empty);
                report.SetParameterValue("ahm_name", string.Empty);
                report.SetParameterValue("hm_name", string.Empty);
                report.SetParameterValue("scitr", model.scitr);
                report.SetParameterValue("sstr", model.sstr);
                report.SetParameterValue("pttr", model.pttr);
                report.SetParameterValue("hintr", model.hintr);
                report.SetParameterValue("martr", model.martr);
                report.SetParameterValue("engtr", model.engtr);
                report.SetParameterValue("mathtr", model.mathtr);
                report.SetParameterValue("evstr", model.santr);
                report.SetParameterValue("wrktr", model.wrktr);
                report.SetParameterValue("arttr", model.arttr);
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

        private string GetIXPerformanceKeySubjectReport(MarksheetPerformanceReportViewModel model)
        {
            try
            {
                ReportDocument report = new ReportDocument();
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\Performance_keysubject_mkes.rpt"));
                report.SetParameterValue("std", model.std);
                report.SetParameterValue("div", model.div);
                report.SetParameterValue("totalstudents", model.classstrenth);
                report.SetParameterValue("lang1a", model.lang1a);
                report.SetParameterValue("lang2a", model.lang2a);
                report.SetParameterValue("lang3a", model.lang3a);
                report.SetParameterValue("scia", model.scia);
                report.SetParameterValue("ssa", model.ssa);
                report.SetParameterValue("matha", model.matha);
                report.SetParameterValue("lang1b", model.lang1b);
                report.SetParameterValue("lang2b", model.lang2b);
                report.SetParameterValue("lang3b", model.lang3b);
                report.SetParameterValue("scib", model.scib);
                report.SetParameterValue("ssb", model.ssb);
                report.SetParameterValue("mathb", model.mathb);
                report.SetParameterValue("lang1c", model.lang1c);
                report.SetParameterValue("lang2c", model.lang2c);
                report.SetParameterValue("lang3c", model.lang3c);
                report.SetParameterValue("scic", model.scic);
                report.SetParameterValue("ssc", model.ssc);
                report.SetParameterValue("mathc", model.mathc);
                report.SetParameterValue("lang1d", model.lang1d);
                report.SetParameterValue("lang2d", model.lang2d);
                report.SetParameterValue("lang3d", model.lang3d);
                report.SetParameterValue("scid", model.scid);
                report.SetParameterValue("ssd", model.ssd);
                report.SetParameterValue("mathd", model.mathd);
                report.SetParameterValue("lang1e", model.lang1e);
                report.SetParameterValue("lang2e", model.lang2e);
                report.SetParameterValue("lang3e", model.lang3e);
                report.SetParameterValue("scie", model.scie);
                report.SetParameterValue("sse", model.sse);
                report.SetParameterValue("mathe", model.mathe);
                report.SetParameterValue("tachername", model.teachername);
                report.SetParameterValue("hm_name", model.hm_name);
                report.SetParameterValue("year", model.year);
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

        private string GetIToVIICasteReport(MarksheetReportViewModel model)
        {
            try
            {
                ReportDocument report = new ReportDocument();
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\CastePercentage.rpt"));

                report.SetDataSource(model.table);
                report.SetParameterValue("std", model.std);
                report.SetParameterValue("div", model.div);
                report.SetParameterValue("teachername", model.teachername);
                report.SetParameterValue("totalgirls", model.totalgirls);
                report.SetParameterValue("totalboys", model.totalboys);
                report.SetParameterValue("totalstuds", model.totalstud);
                report.SetParameterValue("academicyear", model.academicyear);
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

        private string GetVIIICasteReport(MarksheetReportViewModel model)
        {
            try
            {
                ReportDocument report = new ReportDocument();
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\CastePercentage.rpt"));

                report.SetDataSource(model.table);
                report.SetParameterValue("std", model.std);
                report.SetParameterValue("div", model.div);
                report.SetParameterValue("teachername", model.teachername);
                report.SetParameterValue("totalgirls", model.totalgirls);
                report.SetParameterValue("totalboys", model.totalboys);
                report.SetParameterValue("totalstuds", model.totalstud);
                report.SetParameterValue("academicyear", model.academicyear);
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

        private string GetIXCasteReport(MarksheetReportViewModel model)
        {
            try
            {
                ReportDocument report = new ReportDocument();
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\CastePercentage.rpt"));

                report.SetDataSource(model.table);
                report.SetParameterValue("std", model.std);
                report.SetParameterValue("div", model.div);
                report.SetParameterValue("teachername", model.teachername);
                report.SetParameterValue("totalgirls", model.totalgirls);
                report.SetParameterValue("totalboys", model.totalboys);
                report.SetParameterValue("totalstuds", model.totalstud);
                report.SetParameterValue("academicyear", model.academicyear);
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

        private string GetXICasteReport(MarksheetReportViewModel model)
        {
            try
            {
                ReportDocument report = new ReportDocument();
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\CastePercentage.rpt"));

                report.SetDataSource(model.table);
                report.SetParameterValue("std", model.std);
                report.SetParameterValue("div", model.div);
                report.SetParameterValue("teachername", model.teachername);
                report.SetParameterValue("totalgirls", model.totalgirls);
                report.SetParameterValue("totalboys", model.totalboys);
                report.SetParameterValue("totalstuds", model.totalstud);
                report.SetParameterValue("academicyear", model.academicyear);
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

        private string GetItoVIILearningOutcome(MarksheetReportViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\Learning_Outcomes_Annual11.rpt"));
                report.SetParameterValue("std", model.std);
                report.SetParameterValue("div", model.div);
                report.SetParameterValue("totalstudents", model.classstrenth);
                report.SetParameterValue("year", model.academicyear);

                report.SetParameterValue("lessthirty", model.lessthirty);
                report.SetParameterValue("thirtythee", model.thirtythee);
                report.SetParameterValue("fourtyione", model.fourtyone);
                report.SetParameterValue("fiftyone", model.fiftyone);
                report.SetParameterValue("sixtyone", model.sixtyone);
                report.SetParameterValue("seventyone", model.seventyone);
                report.SetParameterValue("eightyone", model.eightyone);
                report.SetParameterValue("nintyone", model.nintyone);

                report.SetParameterValue("tachername", model.teachername);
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

        private string GetVLearningOutcome(MarksheetReportViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\Learning_Outcomes_Annual_Std5.rpt"));
                report.SetParameterValue("std", model.std);
                report.SetParameterValue("div", model.div);
                report.SetParameterValue("totalstudents", model.classstrenth);
                report.SetParameterValue("year", model.academicyear);

                report.SetParameterValue("less33", model.lessthirty);
                report.SetParameterValue("33to40", model.thirtythee);
                report.SetParameterValue("41to50", model.fourtyone);
                report.SetParameterValue("51to60", model.fiftyone);
                report.SetParameterValue("61to70", model.sixtyone);
                report.SetParameterValue("71to80", model.seventyone);
                report.SetParameterValue("81to90", model.eightyone);
                report.SetParameterValue("91to100", model.nintyone);

                report.SetParameterValue("teachername", model.teachername);
                report.SetParameterValue("hm_name", string.Empty);
                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("supervisor_name", " ");
                report.SetParameterValue("ahm_name", " ");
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

        private string GetVIIILearningOutcomeReport(MarksheetReportViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\Learning_Outcomes_Annual_Std8.rpt"));
                report.SetParameterValue("std", model.std);
                report.SetParameterValue("div", model.div);
                report.SetParameterValue("year", model.academicyear);

                report.SetParameterValue("less33", model.lessthirty);
                report.SetParameterValue("33to40", model.thirtythee);
                report.SetParameterValue("41to50", model.fourtyone);
                report.SetParameterValue("51to60", model.fiftyone);
                report.SetParameterValue("61to70", model.sixtyone);
                report.SetParameterValue("71to80", model.seventyone);
                report.SetParameterValue("81to90", model.eightyone);
                report.SetParameterValue("91to100", model.nintyone);

                report.SetParameterValue("teachername", model.teachername);
                report.SetParameterValue("supervisorname", string.Empty);
                report.SetParameterValue("ahm_name", string.Empty);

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

        private string GetIXLearningOutcomeReport(MarksheetReportViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\Learning_Outcomes_Annual11_College.rpt"));
                report.SetParameterValue("std", model.std);
                report.SetParameterValue("div", model.div);
                report.SetParameterValue("totalstudents", model.classstrenth.ToString());
                report.SetParameterValue("tachername", model.teachername);
                report.SetParameterValue("lessthirty", model.lessthirty);
                report.SetParameterValue("thirtythee", model.thirtythee);
                report.SetParameterValue("fourtyione", model.fourtyone);
                report.SetParameterValue("fiftyone", model.fiftyone);
                report.SetParameterValue("sixtyone", model.sixtyone);
                report.SetParameterValue("seventyone", model.seventyone);
                report.SetParameterValue("eightyone", model.eightyone);
                report.SetParameterValue("nintyone", model.nintyone);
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

        private string GetXILearningOutcomeReport(MarksheetReportViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\Learning_Outcomes_Annual11_College.rpt"));
                // report.SetDataSource(model.table);
                report.SetParameterValue("std", model.std);
                report.SetParameterValue("div", model.div);
                report.SetParameterValue("totalstudents", model.classstrenth.ToString());
                report.SetParameterValue("tachername", model.teachername);
                report.SetParameterValue("lessthirty", model.lessthirty);
                report.SetParameterValue("thirtythee", model.thirtythee);
                report.SetParameterValue("fourtyione", model.fourtyone);
                report.SetParameterValue("fiftyone", model.fiftyone);
                report.SetParameterValue("sixtyone", model.sixtyone);
                report.SetParameterValue("seventyone", model.seventyone);
                report.SetParameterValue("eightyone", model.eightyone);
                report.SetParameterValue("nintyone", model.nintyone);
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

        private string GetVIIIClassTeacherReport(MarksheetReportViewModel model)
        {
            try
            {
                ReportDocument report = new ReportDocument();
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\MarksheetReports\\STD1to8_ClassTeacher.rpt"));
                report.SetDataSource(model.table);
                report.SetParameterValue("std", model.std);
                report.SetParameterValue("div", model.div);
                report.SetParameterValue("tachername", model.teachername);
                report.SetParameterValue("year", model.academicyear);
                report.SetParameterValue("examtype", string.Empty);
                report.SetParameterValue("schoolname", model.schoolname);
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
    }
}
