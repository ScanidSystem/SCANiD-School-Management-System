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
    public class StaffNotificationController : ApiController
    {
        [HttpPost]
        [Route("StaffNotification/StaffReport")]
        public string InOutReport(StudentNotificationReportApiModel model)
        {
            string base64Pdf = GetStaffReport(model);

            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }

        private string GetStaffReport(StudentNotificationReportApiModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\StaffNotification\\smsreportStaff.rpt"));
                report.SetDataSource(model.datatable);
                string path = "\\Reports_Files\\StaffNotification\\StaffNotification_StaffReport_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                string docPath = "\\Reports_Files\\StaffNotification\\";
                File.WriteAllText(Path.Combine(HttpContext.Current.Server.MapPath(docPath), DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt"), ex.Message);
                return null;
            }
        }
    }
}