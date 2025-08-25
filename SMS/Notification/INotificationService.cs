using SMS.Models.Infrastucture;
using SMS.Models.Lookups;

namespace SMS.Notification
{
    public interface INotificationService
    {
        NotificationResultModel StudentNotification(string schoolname, int studentid, string mobile, string alternamemobile,
            string email, string messagetemplate, string message, string sentby, string academicyear, string Log_Type = Notification_Log_Type.Student,int punchtype = 0);
    }
}
