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
    public class FeesReceiptsController : ApiController
    {
        [HttpGet]
        [Route("FeesReceipts/Test")]
        public string Test()
        {
            return "test";
        }

        [HttpPost]
        [Route("FeesReceipts/CashReceipt")]
        public string CashReceipt(CashRecipetApiModel model)
        {
            string base64Pdf = GetCashReceipt(model.datatable, model.total, model.balance, model.receiptname, model.logopath);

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
        [Route("FeesReceipts/ChqeueReceipt")]
        public string ChqeueReceipt(CashRecipetApiModel model)
        {
            string base64Pdf = GetChqeueReceipt(model.datatable, model.total, model.receiptname, model.logopath);

            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }

        private string GetChqeueReceipt(DataTable dataTable, string Total, string ReceiptName, string LogoPath)
        {
            ReportDocument report = new ReportDocument();

            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\FeesReports\\Cheque_receipt.rpt"));
                report.SetDataSource(dataTable);
                report.SetParameterValue("Total", Total);
                report.SetParameterValue("receiptname", ReceiptName);
                report.SetParameterValue("SchoolLogo", LogoPath);
                string path = "\\Reports_Files\\FeesReports\\Cheque_Receipts_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        private string GetCashReceipt(DataTable dataTable, string Total, string Balance, string ReceiptName, string LogoPath)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\FeesReports\\Cash_receipt.rpt"));
                report.SetDataSource(dataTable);
                report.SetParameterValue("Total", Total);
                report.SetParameterValue("balance", Balance);
                report.SetParameterValue("receiptname", ReceiptName);
                report.SetParameterValue("SchoolLogo", LogoPath);
                string path = "\\Reports_Files\\FeesReports\\Cash_Receipts_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                report.Close();
                report.Dispose();
                GC.Collect();
                return path;
            }
            catch (Exception ex)
            {
                string docPath = "\\Reports_Files\\FeesReports\\";
                File.WriteAllText(Path.Combine(HttpContext.Current.Server.MapPath(docPath), DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt"), ex.Message);
                return null;
            }
        }

        private static string ConvertLocalPdfToBase64(string filePath)
        {
            try
            {
                // Read the PDF file as bytes
                byte[] pdfBytes = File.ReadAllBytes(filePath);

                // Convert the PDF bytes to a base64 string
                string base64Pdf = Convert.ToBase64String(pdfBytes);

                return base64Pdf;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error converting PDF to base64: " + ex.Message);
                return null;
            }
        }

    }
}
