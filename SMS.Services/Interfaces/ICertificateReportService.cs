using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Services.Interfaces
{
    public interface ICertificateReportService
    {
        string GetBulkLeavingCertificateReport(string url, List<DataTable> datatables, string reportname);
        string GetLeavingCertificateReport(string url, DataTable datatable, string reportname);
        string GetBonafideReport(string url, DataTable datatable);
        string GetBulkBonafideReport(string url, List<DataTable> datatables);
        string GetLeavingCertificateGenerationReport(string url, DataTable datatable, string schoolname, string academicyear);
    }
}
