using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Services.Interfaces
{
    public interface IStudentNotificationReportService
    {
        string GetPreviewReport(string url, DataTable datatable);
        string GetSMSNotSentReport(string url, DataTable datatable);
        string GetInOutReport(string url, DataTable datatable);
        string GetPunchReport(string url, DataTable datatable, List<string> standards, string schoolname, string address);
        string GetTotalReport(string url, DataTable datatable, string schoolname, string address, string logopath);
        string GetAutoPreviewReport(string url, DataTable datatable);
        string GetAutoInOutReport(string url, DataTable datatable);
    }
}
