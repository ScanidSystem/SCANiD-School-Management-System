using SMS.Models.ViewModels.Notifications;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DAL.Interfaces
{
    public interface IStaffNotificationReportDBService
    {
        DataTable GetStaffReport(NotificationRequestModel model, int smstype);
    }
}
