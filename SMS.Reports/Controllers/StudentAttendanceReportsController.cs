using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using SMS.DataTransfer.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;

namespace SMS.Reports.Controllers
{
    public class StudentAttendanceReportsController : ApiController
    {
        [HttpPost]
        [Route("StudentAttendanceReports/InOutReport")]
        public string InOutReport(StudentAttendanceReportApiModel model)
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
        [Route("StudentAttendanceReports/DayBook")]
        public string DayBook(StudentAttendanceReportApiModel model)
        {
            string base64Pdf = GetDayBookReport(model);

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
        [Route("StudentAttendanceReports/StudentWeeklyReport")]
        public string StudentWeeklyReport(StudentAttendanceReportApiModel model)
        {
            string base64Pdf = GetStudentWeeklyReport(model);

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
        [Route("StudentAttendanceReports/StudentEducationalReport")]
        public string StudentEducationalReport(StudentAttendanceReportApiModel model)
        {
            string base64Pdf = GetStudentEducationalReport(model);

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
        [Route("StudentAttendanceReports/StudentAbsentReport")]
        public string StudentAbsentReport(StudentAttendanceReportApiModel model)
        {
            string base64Pdf = GetStudentAbsentReport(model);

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
        [Route("StudentAttendanceReports/StudentLateComersReport")]
        public string StudentLateComersReport(StudentAttendanceReportApiModel model)
        {
            string base64Pdf = GetStudentLateComersReport(model);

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
        [Route("StudentAttendanceReports/StudentEarlyGoersReport")]
        public string StudentEarlyGoersReport(StudentAttendanceReportApiModel model)
        {
            string base64Pdf = GetStudentEarlyGoersReport(model);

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
        [Route("StudentAttendanceReports/StudentConsolidatedReport")]
        public string StudentConsolidatedReport(StudentAttendanceReportApiModel model)
        {
            string base64Pdf = GetStudentConsolidatedReport(model);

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
        [Route("StudentAttendanceReports/StudentMonthlyReport")]
        public string StudentMonthlyReport(StudentAttendanceMonthlyReportViewModel model)
        {
            string base64Pdf = GetStudentMonthlyReport(model);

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
        [Route("StudentAttendanceReports/StudentMonthlyInOutPunchReport")]
        public string StudentMonthlyInOutPunchReport(StudentAttendanceReportApiModel model)
        {
            string base64Pdf = GetStudentMonthlyInOutPunchReport(model);

            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }

        private string GetInOutReport(StudentAttendanceReportApiModel model)
        {
            //ReportDocument report = new ReportDocument();
            //try
            //{
            //    report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StudentAttendance\\Inoutreport.rpt"));
            //    report.Subreports["Report1.rpt"].SetDataSource(model.inoutds1);
            //    report.Subreports["Report1.rpt - 01"].SetDataSource(model.inoutds2);
            //    report.SetParameterValue("schoolname", model.schoolname);
            //    report.SetParameterValue("address", model.address);
            //    report.SetParameterValue("logopath", model.logopath);
            //    report.SetParameterValue("stddiv", model.stddiv);
            //    report.SetParameterValue("date", model.date);
            //    string path = "\\Reports_Files\\StudentAttendance\\InOutReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
            //    string pdfFilePath = HttpContext.Current.Server.MapPath(path);
            //    report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
            //    return path;
            //}
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StudentAttendance\\Inoutreport.rpt"));

                report.Subreports["Report1.rpt"].SetDataSource(model.inoutds1);
                report.Subreports["Report1.rpt - 01"].SetDataSource(model.inoutds2);

                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("address", model.address);
                // report.SetParameterValue("logopath", model.logopath);
                report.SetParameterValue("logopath", model.logopath ?? string.Empty);

                report.SetParameterValue("stddiv", model.stddiv);
                report.SetParameterValue("date", model.date);

                // Define relative and absolute paths
                string relativeFolder = "\\Reports_Files\\StudentAttendance\\";
                string relativeFile = "InOutReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string fullFolderPath = HttpContext.Current.Server.MapPath(relativeFolder);

                // Ensure directory exists
                if (!Directory.Exists(fullFolderPath))
                {
                    Directory.CreateDirectory(fullFolderPath);
                }

                string pdfFilePath = Path.Combine(fullFolderPath, relativeFile);

                // Export to PDF
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);

                // Return relative path for use in URL
                return Path.Combine(relativeFolder, relativeFile).Replace("\\", "/");
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
        }

        private string GetDayBookReport(StudentAttendanceReportApiModel model)
        {
            //ReportDocument report = new ReportDocument();
            //try
            //{
            //    report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StudentAttendance\\DayBookReport.rpt"));
            //    report.SetDataSource(model.table);
            //    string path = "\\Reports_Files\\StudentAttendance\\DayBook_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
            //    string pdfFilePath = HttpContext.Current.Server.MapPath(path);
            //    report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
            //    return path;
            //}

            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StudentAttendance\\DayBookReport.rpt"));
                report.SetDataSource(model.table);

                // Define relative folder and filename
                string relativeFolder = "\\Reports_Files\\StudentAttendance\\";
                string relativeFile = "DayBook_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string fullFolderPath = HttpContext.Current.Server.MapPath(relativeFolder);

                // Ensure the folder exists
                if (!Directory.Exists(fullFolderPath))
                {
                    Directory.CreateDirectory(fullFolderPath);
                }

                // Combine full path
                string pdfFilePath = Path.Combine(fullFolderPath, relativeFile);

                // Export to PDF
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);

                // Return relative web-safe path
                return Path.Combine(relativeFolder, relativeFile).Replace("\\", "/");
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
        }

        private string GetStudentWeeklyReport(StudentAttendanceReportApiModel model)
        {
            //ReportDocument report = new ReportDocument();
            //try
            //{
            //    report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StudentAttendance\\WeeklyReport.rpt"));
            //    report.SetDataSource(model.table);
            //    report.SetParameterValue("schoolname", model.schoolname);
            //    report.SetParameterValue("address", model.address);
            //    report.SetParameterValue("fromdate", model.fromdate);
            //    report.SetParameterValue("todate", model.todate);
            //    report.SetParameterValue("day1", model.dates[0]);
            //    report.SetParameterValue("day2", model.dates[1]);
            //    report.SetParameterValue("day3", model.dates[2]);
            //    report.SetParameterValue("day4", model.dates[3]);
            //    report.SetParameterValue("day5", model.dates[4]);
            //    report.SetParameterValue("day6", model.dates[5]);
            //    report.SetParameterValue("day7", model.dates[6]);

            //    string path = "\\Reports_Files\\StudentAttendance\\WeeklyReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
            //    string pdfFilePath = HttpContext.Current.Server.MapPath(path);
            //    report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
            //    return path;
            //}
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StudentAttendance\\WeeklyReport.rpt"));
                report.SetDataSource(model.table);

                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("address", model.address);
                report.SetParameterValue("fromdate", model.fromdate);
                report.SetParameterValue("todate", model.todate);
                report.SetParameterValue("day1", model.dates[0]);
                report.SetParameterValue("day2", model.dates[1]);
                report.SetParameterValue("day3", model.dates[2]);
                report.SetParameterValue("day4", model.dates[3]);
                report.SetParameterValue("day5", model.dates[4]);
                report.SetParameterValue("day6", model.dates[5]);
                report.SetParameterValue("day7", model.dates[6]);

                // Define folder and filename
                string relativeFolder = "\\Reports_Files\\StudentAttendance\\";
                string relativeFile = "WeeklyReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string fullFolderPath = HttpContext.Current.Server.MapPath(relativeFolder);

                // Ensure the folder exists
                if (!Directory.Exists(fullFolderPath))
                {
                    Directory.CreateDirectory(fullFolderPath);
                }

                // Combine full file path
                string pdfFilePath = Path.Combine(fullFolderPath, relativeFile);

                // Export report
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);

                // Return relative path (web safe)
                return Path.Combine(relativeFolder, relativeFile).Replace("\\", "/");
            }
            

            catch (Exception ex)
            {
                return string.Empty;
            }
        }

        private string GetStudentEducationalReport(StudentAttendanceReportApiModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StudentAttendance\\educationreport.rpt"));
                report.SetDataSource(model.table);
                string path = "\\Reports_Files\\StudentAttendance\\EducationalReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
        }

        private string GetStudentAbsentReport(StudentAttendanceReportApiModel model)
        {
            //ReportDocument report = new ReportDocument();
            //try
            //{
            //    report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StudentAttendance\\AbsentReport.rpt"));
            //    report.SetDataSource(model.table);
            //    report.SetParameterValue("FromDate", model.fromdate);
            //    report.SetParameterValue("ToDate", model.todate);
            //    string path = "\\Reports_Files\\StudentAttendance\\Student_AbsentReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
            //    string pdfFilePath = HttpContext.Current.Server.MapPath(path);
            //    report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
            //    return path;
            //}

            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StudentAttendance\\AbsentReport.rpt"));
                report.SetDataSource(model.table);
                report.SetParameterValue("FromDate", model.fromdate);
                report.SetParameterValue("ToDate", model.todate);

                // Define folder and filename
                string relativeFolder = "\\Reports_Files\\StudentAttendance\\";
                string fileName = "Student_AbsentReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string fullFolderPath = HttpContext.Current.Server.MapPath(relativeFolder);

                // Ensure folder exists
                if (!Directory.Exists(fullFolderPath))
                {
                    Directory.CreateDirectory(fullFolderPath);
                }

                // Combine the full path to the PDF file
                string pdfFilePath = Path.Combine(fullFolderPath, fileName);

                // Export to disk
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);

                // Return relative path (web-friendly)
                return Path.Combine(relativeFolder, fileName).Replace("\\", "/");
            }
           

            catch (Exception ex)
            {
                return string.Empty;
            }
        }

        private string GetStudentLateComersReport(StudentAttendanceReportApiModel model)
        {
            //ReportDocument report = new ReportDocument();
            //try
            //{
            //    report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StudentAttendance\\LateInOut.rpt"));
            //    report.SetDataSource(model.table);
            //    string path = "\\Reports_Files\\StudentAttendance\\Student_LateComersReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
            //    string pdfFilePath = HttpContext.Current.Server.MapPath(path);
            //    report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
            //    return path;
            //}

            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StudentAttendance\\LateInOut.rpt"));
                report.SetDataSource(model.table);

                // Define relative and full paths
                string relativeFolderPath = "\\Reports_Files\\StudentAttendance\\";
                string fileName = "Student_LateComersReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string fullFolderPath = HttpContext.Current.Server.MapPath(relativeFolderPath);

                // Ensure the folder exists
                if (!Directory.Exists(fullFolderPath))
                {
                    Directory.CreateDirectory(fullFolderPath);
                }

                // Combine the full file path
                string pdfFilePath = Path.Combine(fullFolderPath, fileName);

                // Export the report to disk
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);

                // Return the relative path for later use (e.g., web URL)
                return Path.Combine(relativeFolderPath, fileName).Replace("\\", "/");
            }
            
            catch (Exception ex)
            {
                return string.Empty;
            }
        }

        private string GetStudentEarlyGoersReport(StudentAttendanceReportApiModel model)
        {
            //ReportDocument report = new ReportDocument();
            //try
            //{
            //    report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StudentAttendance\\StudentEarly.rpt"));
            //    report.SetDataSource(model.table);
            //    report.SetParameterValue("FromDate", model.fromdate);
            //    report.SetParameterValue("ToDate", model.todate);
            //    string path = "\\Reports_Files\\StudentAttendance\\Student_EarlyGoersReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
            //    string pdfFilePath = HttpContext.Current.Server.MapPath(path);
            //    report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
            //    return path;
            //}
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StudentAttendance\\StudentEarly.rpt"));
                report.SetDataSource(model.table);
                report.SetParameterValue("FromDate", model.fromdate);
                report.SetParameterValue("ToDate", model.todate);

                // Define relative and full paths
                string relativeFolderPath = "\\Reports_Files\\StudentAttendance\\";
                string fileName = "Student_EarlyGoersReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string fullFolderPath = HttpContext.Current.Server.MapPath(relativeFolderPath);

                // Ensure the folder exists
                if (!Directory.Exists(fullFolderPath))
                {
                    Directory.CreateDirectory(fullFolderPath);
                }

                // Combine the full file path
                string pdfFilePath = Path.Combine(fullFolderPath, fileName);

                // Export the report to disk
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);

                // Return the relative path (suitable for appending to base URL later)
                return Path.Combine(relativeFolderPath, fileName).Replace("\\", "/");
            }
            
            catch (Exception ex)
            {
                return string.Empty;
            }
        }

        private string GetStudentConsolidatedReport(StudentAttendanceReportApiModel model)
        {
            //ReportDocument report = new ReportDocument();
            //try
            //{
            //    report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StudentAttendance\\Consolidatedstudrep.rpt"));
            //    report.SetDataSource(model.table);
            //    string path = "\\Reports_Files\\StudentAttendance\\Student_ConsolidatedReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
            //    string pdfFilePath = HttpContext.Current.Server.MapPath(path);
            //    report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
            //    return path;
            //}

            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StudentAttendance\\Consolidatedstudrep.rpt"));
                report.SetDataSource(model.table);

                // Define folder and filename
                string relativeFolderPath = "\\Reports_Files\\StudentAttendance\\";
                string fileName = "Student_ConsolidatedReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string fullFolderPath = HttpContext.Current.Server.MapPath(relativeFolderPath);

                // Create folder if it doesn't exist
                if (!Directory.Exists(fullFolderPath))
                {
                    Directory.CreateDirectory(fullFolderPath);
                }

                // Generate the full file path
                string pdfFilePath = Path.Combine(fullFolderPath, fileName);

                // Export report to PDF
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);

                // Return relative path
                return Path.Combine(relativeFolderPath, fileName).Replace("\\", "/");
            }
            
            catch (Exception ex)
            {
                return string.Empty;
            }
        }

        private string GetStudentMonthlyReport(StudentAttendanceMonthlyReportViewModel model)
        {
            //ReportDocument report = new ReportDocument();
            //try
            //{
            //    report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StudentAttendance\\PupilRegister.rpt"));
            //    report.SetDataSource(model.table);
            //    report.SetParameterValue("std", model.std);
            //    report.SetParameterValue("month", model.month);
            //    report.SetParameterValue("strength", model.strength);
            //    if (model.galist.Any())
            //    {
            //        foreach (var gaitem in model.galist)
            //        {
            //            report.SetParameterValue(gaitem.name, gaitem.value);
            //        }
            //    }
            //    if (model.gplist.Any())
            //    {
            //        foreach (var gpitem in model.gplist)
            //        {
            //            report.SetParameterValue(gpitem.name, gpitem.value);
            //        }
            //    }
            //    if (model.balist.Any())
            //    {
            //        foreach (var baitem in model.balist)
            //        {
            //            report.SetParameterValue(baitem.name, baitem.value);
            //        }
            //    }
            //    if (model.bplist.Any())
            //    {
            //        foreach (var bpitem in model.bplist)
            //        {
            //            report.SetParameterValue(bpitem.name, bpitem.value);
            //        }
            //    }
            //    report.SetParameterValue("btotal", model.btotal);
            //    report.SetParameterValue("gtotal", model.gtotal);
            //    string path = "\\Reports_Files\\StudentAttendance\\Student_MonthlyReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
            //    string pdfFilePath = HttpContext.Current.Server.MapPath(path);
            //    report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
            //    return path;
            //}

            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StudentAttendance\\PupilRegister.rpt"));
                report.SetDataSource(model.table);
                report.SetParameterValue("std", model.std);
                report.SetParameterValue("month", model.month);
                report.SetParameterValue("strength", model.strength);

                if (model.galist != null && model.galist.Any())
                {
                    foreach (var gaitem in model.galist)
                    {
                        report.SetParameterValue(gaitem.name, gaitem.value);
                    }
                }

                if (model.gplist != null && model.gplist.Any())
                {
                    foreach (var gpitem in model.gplist)
                    {
                        report.SetParameterValue(gpitem.name, gpitem.value);
                    }
                }

                if (model.balist != null && model.balist.Any())
                {
                    foreach (var baitem in model.balist)
                    {
                        report.SetParameterValue(baitem.name, baitem.value);
                    }
                }

                if (model.bplist != null && model.bplist.Any())
                {
                    foreach (var bpitem in model.bplist)
                    {
                        report.SetParameterValue(bpitem.name, bpitem.value);
                    }
                }

                report.SetParameterValue("btotal", model.btotal);
                report.SetParameterValue("gtotal", model.gtotal);

                string relativeFolderPath = "\\Reports_Files\\StudentAttendance\\";
                string fileName = "Student_MonthlyReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string fullFolderPath = HttpContext.Current.Server.MapPath(relativeFolderPath);

                // Ensure directory exists
                if (!Directory.Exists(fullFolderPath))
                {
                    Directory.CreateDirectory(fullFolderPath);
                }

                string pdfFilePath = Path.Combine(fullFolderPath, fileName);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);

                // Return relative path for web access
                return Path.Combine(relativeFolderPath, fileName).Replace("\\", "/");
            }
            

            catch (Exception ex)
            {
                return string.Empty;
            }
        }

        private string GetStudentMonthlyInOutPunchReport(StudentAttendanceReportApiModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                if (string.IsNullOrEmpty(model.logopath)) model.logopath = string.Empty;
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StudentAttendance\\MonthlyInoutpunch.rpt"));
                report.SetDataSource(model.table);
                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("address", model.address);
                report.SetParameterValue("logo", model.logopath);
                report.SetParameterValue("fromdate", model.fromdate);
                report.SetParameterValue("todate", model.todate);
                string path = "\\Reports_Files\\StudentAttendance\\Student_MonthlyInOutPunchReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
        }

    }
}
