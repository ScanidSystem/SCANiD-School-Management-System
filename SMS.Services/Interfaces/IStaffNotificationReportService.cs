using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Services.Interfaces
{
    public interface IStaffNotificationReportService
    {
        string GetStaffReport(string url, DataTable datatable);
    }
}
