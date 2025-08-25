using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using CrystalDecisions.Web;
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
    public class CertificatesController : ApiController
    {
        [HttpPost]
        [Route("Certificates/BonafideReport")]
        public string DailyCollection(CertificateReportApiModel model)
        {
            string base64Pdf = GetBonafideReport(model);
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
        [Route("Certificates/BulkBonafideReport")]
        public string BulkBonafideReport(CertificateReportApiModel model)
        {
            string base64Pdf = GetBulkBonafideReport(model);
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
        [Route("Certificates/LeavingCertificateReport")]
        public string LeavingCertificateReport(CertificateReportApiModel model)
        {
            string base64Pdf = GetLeavingCertificateReport(model);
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
        [Route("Certificates/BulkLeavingCertificateReport")]
        public string BulkLeavingCertificateReport(CertificateReportApiModel model)
        {
            string base64Pdf = GetBulkLeavingCertificateReport(model);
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
        [Route("Certificates/LeavingCertificateGenerationReport")]
        public string LeavingCertificateGenerationReport(CertificateReportApiModel model)
        {
            string base64Pdf = GetLeavingCertificateGenerationReport(model);
            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }

        //private string GetLeavingCertificateGenerationReport(CertificateReportApiModel model)
        //{
        //    ReportDocument report = new ReportDocument();
        //    try
        //    {
        //        report.Load(HttpContext.Current.Server.MapPath("\\Reports\\Certificates\\Lcregister.rpt"));
        //        report.SetDataSource(model.datatable);
        //        report.SetParameterValue("schoolname", model.schoolname);
        //        report.SetParameterValue("academicyear", model.academicyear);
        //        string path = "\\Reports_Files\\Certificates\\Certificates_LeavingCertificateGenerationReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
        //        string pdfFilePath = HttpContext.Current.Server.MapPath(path);
        //        report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
        //        return path;
        //    }
        //    catch (Exception ex)
        //    {
        //        string docPath = "\\Reports_Files\\Certificates\\";
        //        File.WriteAllText(Path.Combine(HttpContext.Current.Server.MapPath(docPath), DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt"), ex.Message);
        //        return null;
        //    }
        //}
        private string GetLeavingCertificateGenerationReport(CertificateReportApiModel model)
        {
            ReportDocument report = new ReportDocument();
            string folderPath = "\\Reports_Files\\Certificates\\";
            try
            {
                string absoluteFolderPath = HttpContext.Current.Server.MapPath(folderPath);

                // Ensure directory exists
                if (!Directory.Exists(absoluteFolderPath))
                {
                    Directory.CreateDirectory(absoluteFolderPath);
                }

                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\Certificates\\Lcregister.rpt"));
                report.SetDataSource(model.datatable);
                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("academicyear", model.academicyear);

                string fileName = "Certificates_LeavingCertificateGenerationReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = Path.Combine(absoluteFolderPath, fileName);

                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return folderPath + fileName;
            }
            catch (Exception ex)
            {
                try
                {
                    string absoluteFolderPath = HttpContext.Current.Server.MapPath(folderPath);

                    // Ensure directory exists before writing error
                    if (!Directory.Exists(absoluteFolderPath))
                    {
                        Directory.CreateDirectory(absoluteFolderPath);
                    }

                    string errorFile = DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt";
                    File.WriteAllText(Path.Combine(absoluteFolderPath, errorFile), ex.Message);
                }
                catch { }

                return null;
            }
        }

        private string GetBulkLeavingCertificateReport(CertificateReportApiModel model)
        {
            try
            {
                if (model.datatables.Count > 0)
                {
                    string ReportPath = "\\Reports_Files\\Certificates\\Certificates_BulkLeavingCertificateReport_File_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                    List<string> paths = new List<string>();
                    foreach (var datatable in model.datatables)
                    {
                        ReportDocument report = new ReportDocument();
                        report.Load(HttpContext.Current.Server.MapPath(string.Format("\\Reports\\Certificates\\{0}.rpt", model.reportname)));
                        report.SetDataSource(datatable);
                        string path = "\\Reports_Files\\Certificates\\Certificates_BulkLeavingCertificateReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                        string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                        report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                        paths.Add(path);
                        report.Close();
                        report.Dispose();

                    }
                    // merge pdf
                    if (paths.Count > 0)
                    {
                        PdfMerger merger = new PdfMerger();
                        merger.MergePDF(ReportPath, paths);
                    }
                    return ReportPath;
                 
                }
                return string.Empty;
            }
            catch (Exception ex)
            {

                string docPath = "\\Reports_Files\\Certificates\\";
                File.WriteAllText(Path.Combine(HttpContext.Current.Server.MapPath(docPath), DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt"), ex.Message);
                File.WriteAllText(Path.Combine(HttpContext.Current.Server.MapPath(docPath), DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt"), model.reportname);

                return null;

            }
        }

        private string GetLeavingCertificateReport(CertificateReportApiModel model)
        {
            ReportDocument report = new ReportDocument();
            //try
            //{
            //    report.Load(HttpContext.Current.Server.MapPath(string.Format("\\Reports\\Certificates\\{0}.rpt", model.reportname)));
            //    report.SetDataSource(model.datatable);
            //    string path = "\\Reports_Files\\Certificates\\Certificates_LeavingCertificateReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
            //    string pdfFilePath = HttpContext.Current.Server.MapPath(path);
            //    report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
            //    return path;
            //}
            //catch (Exception ex)
            //{
            //    string docPath = "\\Reports_Files\\Certificates\\";
            //    File.WriteAllText(Path.Combine(HttpContext.Current.Server.MapPath(docPath), DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt"), ex.Message);
            //    return null;
            //}

            string folderPath = "\\Reports_Files\\Certificates\\";
            try
            {
                string absoluteFolderPath = HttpContext.Current.Server.MapPath(folderPath);

                // Ensure directory exists
                if (!Directory.Exists(absoluteFolderPath))
                {
                    Directory.CreateDirectory(absoluteFolderPath);
                }

                // Load the report using the given report name
                report.Load(HttpContext.Current.Server.MapPath(string.Format("\\Reports\\Certificates\\{0}.rpt", model.reportname)));

                // Set the data source for the report
                report.SetDataSource(model.datatable);

                // Build the full PDF file path
                string fileName = "Certificates_LeavingCertificateReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = Path.Combine(absoluteFolderPath, fileName);

                // Export the report to PDF
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);

                // Return the relative path for use elsewhere
                return folderPath + fileName;
            }
            catch (Exception ex)
            {
                try
                {
                    string absoluteFolderPath = HttpContext.Current.Server.MapPath(folderPath);

                    // Ensure directory exists for logging as well
                    if (!Directory.Exists(absoluteFolderPath))
                    {
                        Directory.CreateDirectory(absoluteFolderPath);
                    }

                    // Save the error message to a .txt file
                    string errorFileName = DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt";
                    File.WriteAllText(Path.Combine(absoluteFolderPath, errorFileName), ex.Message);
                }
                catch
                {
                    // Suppress any error in error-logging
                }

                return null;
            }

        }

        private string GetBulkBonafideReport(CertificateReportApiModel model)
        {
            try
            {
                if (model.datatables.Count > 0)
                {
                    string ReportPath = "\\Reports_Files\\Certificates\\Certificates_BulkBonafideReport_File_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                    List<string> paths = new List<string>();
                    foreach (var datatable in model.datatables)
                    {
                        ReportDocument report = new ReportDocument();
                        report.Load(HttpContext.Current.Server.MapPath("\\Reports\\Certificates\\BonafideRep.rpt"));
                        report.SetDataSource(datatable);
                        string path = "\\Reports_Files\\Certificates\\Certificates_BulkBonafideReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                        string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                        report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                        paths.Add(path);
                    }
                    // merge pdf
                    if (paths.Count > 0)
                    {
                        PdfMerger merger = new PdfMerger();
                        merger.MergePDF(ReportPath, paths);
                    }
                    return ReportPath;
                }
                return string.Empty;
            }
            catch (Exception ex)
            {
                string docPath = "\\Reports_Files\\Certificates\\";
                File.WriteAllText(Path.Combine(HttpContext.Current.Server.MapPath(docPath), DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt"), ex.Message);
                return null;
            }
        }

        private string GetBonafideReport(CertificateReportApiModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\Certificates\\BonafideRep.rpt"));
                report.SetDataSource(model.datatable);
                string path = "\\Reports_Files\\Certificates\\Certificates_BonafideReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                string docPath = "\\Reports_Files\\Certificates\\";
                File.WriteAllText(Path.Combine(HttpContext.Current.Server.MapPath(docPath), DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt"), ex.Message);
                return null;
            }
        }
    }
}