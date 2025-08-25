using Microsoft.Data.SqlClient;
using SMS.DAL.Interfaces;
using SMS.DataTransfer.Models.DataSetXsds.Notifications;
using SMS.Models.ViewModels.Notifications;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DAL
{
    public class StaffNotificationReportDBService : BaseDBService, IStaffNotificationReportDBService
    {
        public DataTable GetStaffReport(NotificationRequestModel model, int smstype)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            SqlDataAdapter adap = new SqlDataAdapter("SP_SMSreport_Staff", con);
            adap.SelectCommand.Parameters.AddWithValue("@fromdate", model.FromDate);
            adap.SelectCommand.Parameters.AddWithValue("@todate", model.ToDate);
            adap.SelectCommand.Parameters.AddWithValue("@shiftname", model.Shift);
            adap.SelectCommand.Parameters.AddWithValue("@staffname", model.Staff);
            adap.SelectCommand.Parameters.AddWithValue("@smstype", smstype);
            adap.SelectCommand.CommandType = CommandType.StoredProcedure;
            smsdata sms = new smsdata();
            adap.Fill(sms);
            return sms.Tables[1];
        }
    }
}
