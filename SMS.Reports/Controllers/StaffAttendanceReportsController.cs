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
    public class StaffAttendanceReportsController : ApiController
    {
        [HttpPost]
        [Route("StaffAttendanceReports/PresentisomReport")]
        public string InOutReport(StafftAttendanceReportApiModel model)
        {
            string base64Pdf = GetPresentisomReport(model);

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
        [Route("StaffAttendanceReports/AbsentisomReport")]
        public string AbsentisomReport(StafftAttendanceReportApiModel model)
        {
            string base64Pdf = GetAbsentisomReport(model);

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
        [Route("StaffAttendanceReports/LateComers")]
        public string LateComers(StafftAttendanceReportApiModel model)
        {
            string base64Pdf = GetLateComersReport(model);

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
        [Route("StaffAttendanceReports/EarlyGoers")]
        public string EarlyGoers(StafftAttendanceReportApiModel model)
        {
            string base64Pdf = GetEarlyGoersReport(model);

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
        [Route("StaffAttendanceReports/MonthlyReport")]
        public string MonthlyReport(StaffMonthlyReportViewModel model)
        {
            string base64Pdf = GetMonthlyReport(model);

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
        [Route("StaffAttendanceReports/ConsolidatedReport")]
        public string ConsolidatedReport(StafftAttendanceReportApiModel model)
        {
            string base64Pdf = GetConsolidatedReport(model);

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
        [Route("StaffAttendanceReports/MonthlyInOutPunchReport")]
        public string MonthlyInOutPunchReport(StafftAttendanceReportApiModel model)
        {
            string base64Pdf = GetMonthlyInOutPunchReport(model);

            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }

        private string GetPresentisomReport(StafftAttendanceReportApiModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                if (string.IsNullOrEmpty(model.logopath)) model.logopath = string.Empty;
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StaffAttendance\\StaffPresentReport.rpt"));
                report.SetDataSource(model.table);
                //report.SetParameterValue("schoolname", model.schoolname);
                //report.SetParameterValue("address", model.address);
                //report.SetParameterValue("logo", model.logopath);
                report.SetParameterValue("fromdate", model.fromdate);
                report.SetParameterValue("todate", model.todate);
                string path = "\\Reports_Files\\StaffAttendance\\Staff_PresentReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
        }

        private string GetAbsentisomReport(StafftAttendanceReportApiModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                if (string.IsNullOrEmpty(model.logopath)) model.logopath = string.Empty;
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StaffAttendance\\StaffAbsentReport.rpt"));
                report.SetDataSource(model.table);
                //report.SetParameterValue("schoolname", model.schoolname);
                //report.SetParameterValue("address", model.address);
                //report.SetParameterValue("logo", model.logopath);
                report.SetParameterValue("fromdate", model.fromdate);
                report.SetParameterValue("todate", model.todate);
                string path = "\\Reports_Files\\StaffAttendance\\Staff_AbsentisomReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
        }

        private string GetLateComersReport(StafftAttendanceReportApiModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                if (string.IsNullOrEmpty(model.logopath)) model.logopath = string.Empty;
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StaffAttendance\\LateStaffInOut.rpt"));
                report.SetDataSource(model.table);
                //report.SetParameterValue("schoolname", model.schoolname);
                //report.SetParameterValue("address", model.address);
                //report.SetParameterValue("logo", model.logopath);
                report.SetParameterValue("from", model.fromdate);
                report.SetParameterValue("to", model.todate);
                string path = "\\Reports_Files\\StaffAttendance\\Staff_LateComersReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
        }

        private string GetEarlyGoersReport(StafftAttendanceReportApiModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                if (string.IsNullOrEmpty(model.logopath)) model.logopath = string.Empty;
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StudentAttendance\\StudentEarly.rpt"));
                report.SetDataSource(model.table);
                //report.SetParameterValue("schoolname", model.schoolname);
                //report.SetParameterValue("address", model.address);
                //report.SetParameterValue("logo", model.logopath);
                report.SetParameterValue("fromdate", model.fromdate);
                report.SetParameterValue("todate", model.todate);
                string path = "\\Reports_Files\\StaffAttendance\\Staff_EarlyGoersReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
        }

        private string GetMonthlyReport(StaffMonthlyReportViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                if (string.IsNullOrEmpty(model.logopath)) model.logopath = string.Empty;
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StaffAttendance\\StaffMonthlyRegister.rpt"));
                report.SetDataSource(model.table);
                report.SetParameterValue("std", model.std);
                report.SetParameterValue("month", model.month);
                report.SetParameterValue("strength", model.strength);
                string path = "\\Reports_Files\\StaffAttendance\\Staff_MonthlyReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
        }

        private string GetConsolidatedReport(StafftAttendanceReportApiModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                if (string.IsNullOrEmpty(model.logopath)) model.logopath = string.Empty;
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StaffAttendance\\Consolidatedstaffrep.rpt"));
                report.SetDataSource(model.table);
                report.SetParameterValue("dayspar", model.days.ToString());
                string path = "\\Reports_Files\\StaffAttendance\\Staff_ConsolidatedReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
        }

        private string GetMonthlyInOutPunchReport(StafftAttendanceReportApiModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                if (string.IsNullOrEmpty(model.logopath)) model.logopath = string.Empty;
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StaffAttendance\\MonthlyInoutpunchstaff.rpt"));
                report.SetDataSource(model.table);
                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("address", model.address);
                report.SetParameterValue("logo", model.logopath);
                report.SetParameterValue("fromdate", model.fromdate);
                report.SetParameterValue("todate", model.todate);
                string path = "\\Reports_Files\\StaffAttendance\\Staff_MonthlyInOutPunchReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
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
