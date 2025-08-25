using SMS.DataTransfer.Models.DataSetXsds.Notifications;
using SMS.Models.ViewModels.Notifications;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DAL.Interfaces
{
    public interface IStudentNotificationReportDBService
    {
        DataTable GetPreviewReport(NotificationRequestModel model, int smstype, string academicyear, string notificationtype);
        monthlysmspunchds GetInOutReport(string Shift, string Standard, string FromDate, string ToDate, string academicyear);
        List<string> GetPunchReport(string shiftname, string spantime, string gracetime, string endtime, string date, string academicyear, ref Punchsmsds punchsms);
        inoutmonthlyds GetTotalReport(string shiftname, string academicyear);
        DataTable GetSMSNotSentReport(NotificationRequestModel model, int smstype, string academicyear, string notificationtype);
        DataTable GetAutoPreviewReport(string Standard, string Div, string Name, string FromDate, string ToDate);
        monthlysmspunchds GetAutoInOutReport(string shift, string std, string fromdate, string todate, string academicyear);
    }
}
