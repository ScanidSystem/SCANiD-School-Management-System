using Microsoft.Data.SqlClient;
using SMS.DAL.Interfaces;
using SMS.DataTransfer.Models.DataSetXsds.Notifications;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Notifications;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SMS.DAL
{
    public class StudentNotificationReportDBService : BaseDBService, IStudentNotificationReportDBService
    {
        public DataTable GetAutoPreviewReport(string Standard, string Div, string Name, string FromDate, string ToDate)
        {
            string query = string.Empty;
            if (Standard == "ALL" && Div == "ALL" && Name == "ALL")
            {
                query = "Select sl.[sms_date] as Date,sl.[std],sl.[div],sl.[studentname],sl.[mob] as Contact,sl.[message],sm.[schoolname],sm.[address],sm.[logopath],Convert(nvarchar(5),sl.[smstime],108) as smstime From smslog as sl , Schoolmaster as sm where sl.sms_date Between '" + FromDate + "' and '" + ToDate + "'";
            }
            else if (Div == "ALL" && Name == "ALL")
            {
                query = "Select sl.[sms_date] as Date,sl.[std],sl.[div],sl.[studentname],sl.[mob] as Contact,sl.[message],sm.[schoolname],sm.[address],sm.[logopath],Convert(nvarchar(5),sl.[smstime],108) as smstime From smslog as sl , Schoolmaster as sm where sl.sms_date Between '" + FromDate + "' and '" + ToDate + "' and sl.std='" + Standard + "'";
            }
            else if (Name == "ALL")
            {
                query = "Select sl.[sms_date] as Date,sl.[std],sl.[div],sl.[studentname],sl.[mob] as Contact,sl.[message],sm.[schoolname],sm.[address],sm.[logopath],Convert(nvarchar(5),sl.[smstime],108) as smstime From smslog as sl , Schoolmaster as sm where sl.sms_date Between '" + FromDate + "' and '" + ToDate + "' and sl.std='" + Standard + "' and sl.div='" + Div + "'";
            }
            else
            {
                query = "Select sl.[sms_date] as Date,sl.[std],sl.[div],sl.[studentname],sl.[mob] as Contact,sl.[message],sm.[schoolname],sm.[address],sm.[logopath],Convert(nvarchar(5),sl.[smstime],108) as smstime From smslog as sl , Schoolmaster as sm where sl.sms_date Between '" + FromDate + "' and '" + ToDate + "' and sl.std='" + Standard + "' and sl.div='" + Div + "' and sl.StudentName='" + checkApostrophee(Name) + "'";
            }
            SqlConnection con = new SqlConnection(connectionstring);
            SqlDataAdapter adap = new SqlDataAdapter(query, con);
            smsdata sms = new smsdata();
            adap.Fill(sms);
            return sms.Tables[1];
        }

        private string checkApostrophee(string textname)
        {
            string text = "";
            char[] arrtext = textname.ToCharArray();
            for (int i = 0; i < arrtext.Length; i++)
            {
                if (arrtext[i].Equals('\''))
                {
                    text += "''";
                }
                else
                {
                    text += arrtext[i];
                }
            }
            return text;
        }

        public monthlysmspunchds GetAutoInOutReport(string shift, string std, string fromdate, string todate, string academicyear)
        {
            monthlysmspunchds mspds = new monthlysmspunchds();
            DataTable dt = null;
            string endtime = "";
            string spantime = "";
            string gracetime = "";
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query8 = "Select SpanInTime,GraceInTime,Endtime From Shiftmaster where shiftname='" + shift + "';";
            SqlCommand cmd8 = new SqlCommand(query8, con);
            SqlDataReader reader8 = cmd8.ExecuteReader();
            while (reader8.Read())
            {
                spantime = reader8[0].ToString();
                gracetime = reader8[1].ToString();
                endtime = reader8[2].ToString();
            }
            reader8.Close();
            string query = "";
            SqlCommand cmd = null;
            if (std == "ALL" || std == "All")
            {
                query = "Select Distinct Std,Div from studentmaster where isactive=1 and [shiftname]='" + shift + "' and [academicyear]='" + academicyear + "';";
            }
            else
            {
                query = "Select Distinct Std,Div from studentmaster where isactive=1 and [std]='" + std + "' and [academicyear]='" + academicyear + "';";
            }

            cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                NotificationPunchModel smsp = new NotificationPunchModel();
                smsp.std = reader[0].ToString();
                smsp.div = reader[1].ToString();
                // smsp.month = month;
                smsp.fromdate = fromdate;
                smsp.todate = todate;
                smsp.section = shift;
                string query2 = "Select Count(*) From smsLog where punchtype=1 and std=@std and div=@div and sms_date Between @from and @to;";
                SqlCommand cmd2 = new SqlCommand(query2, con);
                cmd2.Parameters.AddWithValue("@std", smsp.std);
                cmd2.Parameters.AddWithValue("@div", smsp.div);
                cmd2.Parameters.AddWithValue("@from", fromdate);
                cmd2.Parameters.AddWithValue("@to", todate);
                SqlDataReader reader2 = cmd2.ExecuteReader();
                while (reader2.Read())
                {
                    smsp.totalinsms = reader2[0].ToString();
                }
                reader2.Close();

                string query3 = "Select Count(*) From smsLog where punchtype=2 and std=@std and div=@div and sms_date Between @from and @to;";
                SqlCommand cmd3 = new SqlCommand(query3, con);
                cmd3.Parameters.AddWithValue("@std", smsp.std);
                cmd3.Parameters.AddWithValue("@div", smsp.div);
                cmd3.Parameters.AddWithValue("@from", fromdate);
                cmd3.Parameters.AddWithValue("@to", todate);
                SqlDataReader reader3 = cmd3.ExecuteReader();
                while (reader3.Read())
                {
                    smsp.totaloutsms = reader3[0].ToString();
                }
                reader3.Close();

                dt = new DataTable();
                string query4 = "Select min(intime) From AttendanceEntry where Date1 Between @from and @to and att_status='P' and std=@std and div=@div and [intime] Between @spantime and @endtime Group By [Date1],[Cardid],[StuName],[att_Status],[std],[div] Order By StuName;";
                SqlCommand cmd4 = new SqlCommand(query4, con);
                cmd4.Parameters.AddWithValue("@from", fromdate);
                cmd4.Parameters.AddWithValue("@to", todate);
                cmd4.Parameters.AddWithValue("@std", smsp.std);
                cmd4.Parameters.AddWithValue("@div", smsp.div);
                cmd4.Parameters.AddWithValue("@spantime", spantime);
                cmd4.Parameters.AddWithValue("@endtime", endtime);
                SqlDataAdapter adap = new SqlDataAdapter();
                adap.SelectCommand = cmd4;
                adap.Fill(dt);
                smsp.totalinpunch = dt.Rows.Count.ToString();

                dt = new DataTable();
                string query5 = "Select max(intime) From AttendanceEntry where Date1 Between @from and @to and att_status='P' and std=@std and div=@div and [intime]>=@endtime Group By [Date1],[Cardid],[StuName],[att_Status],[std],[div] Order By StuName;";
                SqlCommand cmd5 = new SqlCommand(query5, con);
                cmd5.Parameters.AddWithValue("@from", fromdate);
                cmd5.Parameters.AddWithValue("@to", todate);
                cmd5.Parameters.AddWithValue("@std", smsp.std);
                cmd5.Parameters.AddWithValue("@div", smsp.div);
                cmd5.Parameters.AddWithValue("@endtime", endtime);
                SqlDataAdapter adap2 = new SqlDataAdapter();
                adap2.SelectCommand = cmd5;
                adap2.Fill(dt);
                smsp.totaloutpunch = dt.Rows.Count.ToString();

                string query6 = "Select Count(*) From studentmaster  where isactive=1 and std=@std and div=@div and academicyear=@academicyear;";
                SqlCommand cmd6 = new SqlCommand(query6, con);
                cmd6.Parameters.AddWithValue("@std", smsp.std);
                cmd6.Parameters.AddWithValue("@div", smsp.div);
                cmd6.Parameters.AddWithValue("@academicyear", academicyear);
                SqlDataReader reader6 = cmd6.ExecuteReader();
                while (reader6.Read())
                {
                    smsp.classstrength = reader6[0].ToString();
                }
                reader6.Close();

                string query7 = "Select [Schoolname],[Address],[logopath] From SchoolMaster;";
                SqlCommand cmd7 = new SqlCommand(query7, con);
                SqlDataReader reader7 = cmd7.ExecuteReader();
                while (reader7.Read())
                {
                    smsp.schoolname = reader7[0].ToString();
                    smsp.address = reader7[1].ToString();
                    smsp.logopath = reader7[2].ToString();
                }
                reader7.Close();
                mspds.Tables["smspunch"].Rows.Add(smsp.month, smsp.fromdate, smsp.todate, smsp.section, smsp.std, smsp.div, smsp.classstrength, smsp.totalinpunch, smsp.totaloutpunch, smsp.totalinsms, smsp.totaloutsms, smsp.schoolname, smsp.address, smsp.logopath);
            }
            reader.Close();
            con.Close();
            return mspds;
        }

        public DataTable GetPreviewReport(NotificationRequestModel model, int smstype, string academicyear, string notificationtype)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            SqlDataAdapter adap = new SqlDataAdapter("SP_SMSreport1", con);
            adap.SelectCommand.Parameters.AddWithValue("@fromdate", model.FromDate);
            adap.SelectCommand.Parameters.AddWithValue("@todate", model.ToDate);
            adap.SelectCommand.Parameters.AddWithValue("@shiftname", model.Shift);
            adap.SelectCommand.Parameters.AddWithValue("@std", model.Standard);
            adap.SelectCommand.Parameters.AddWithValue("@div", model.Division);
            adap.SelectCommand.Parameters.AddWithValue("@studentname", model.StudentId);
            adap.SelectCommand.Parameters.AddWithValue("@smstype", smstype);
            adap.SelectCommand.CommandType = CommandType.StoredProcedure;
            smsdata sms = new smsdata();
            adap.Fill(sms);
            return sms.Tables[1];
        }

        public DataTable GetSMSNotSentReport(NotificationRequestModel model, int smstype, string academicyear, string notificationtype)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            SqlDataAdapter adap = new SqlDataAdapter("SP_SMSNotSent", con);
            adap.SelectCommand.Parameters.AddWithValue("@fromdate", model.FromDate);
            adap.SelectCommand.Parameters.AddWithValue("@todate", model.ToDate);
            adap.SelectCommand.Parameters.AddWithValue("@shiftname", model.Shift);
            adap.SelectCommand.Parameters.AddWithValue("@std", model.Standard);
            adap.SelectCommand.Parameters.AddWithValue("@div", model.Division);
            adap.SelectCommand.Parameters.AddWithValue("@studname", model.StudentId);
            adap.SelectCommand.Parameters.AddWithValue("@punchtype", smstype);
            adap.SelectCommand.CommandType = CommandType.StoredProcedure;
            smsdata sms = new smsdata();
            adap.Fill(sms);
            return sms.Tables[1];
        }

        public monthlysmspunchds GetInOutReport(string Shift, string Standard, string FromDate, string ToDate,
            string academicyear)
        {
            monthlysmspunchds mspds = new monthlysmspunchds();
            DataTable dt = null;
            string endtime = "";
            string spantime = "";
            string gracetime = "";
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string queryShift = "Select SpanInTime,GraceInTime,Endtime From Shiftmaster where shiftname='" + Shift + "';";
            SqlCommand cmdShift = new SqlCommand(queryShift, con);
            cmdShift.CommandTimeout = 20000;
            SqlDataReader reader8 = cmdShift.ExecuteReader();
            while (reader8.Read())
            {
                spantime = reader8[0].ToString();
                gracetime = reader8[1].ToString();
                endtime = reader8[2].ToString();
            }
            reader8.Close();

            string query = "";
            if (Standard == "ALL" || Standard == "All")
            {
                query = "Select Distinct Std,Div from studentmaster where isactive =1 and [shiftname]='" + Shift + "' and academicyear = '" + academicyear + "';";
            }
            else
            {
                query = "Select Distinct Std,Div from studentmaster where isactive =1 and [std]='" + Standard + "' and academicyear = '" + academicyear + "';";
            }
            var cmd = new SqlCommand(query, con);
            cmd.CommandTimeout = 20000;
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                NotificationPunchModel smsp = new NotificationPunchModel();
                smsp.std = reader[0].ToString();
                smsp.div = reader[1].ToString();
                smsp.month = "";
                smsp.fromdate = FromDate;
                smsp.todate = ToDate;
                smsp.section = Shift;
                // for insms and inpunch
                string query2 = "Select Count(*) From sms_log where punchtype=1 and std=@std and div=@div and smsdate Between @from and @to and smsstatus=1;";
                SqlCommand cmd2 = new SqlCommand(query2, con);
                cmd2.Parameters.AddWithValue("@std", smsp.std);
                cmd2.Parameters.AddWithValue("@div", smsp.div);
                cmd2.Parameters.AddWithValue("@from", FromDate);
                cmd2.Parameters.AddWithValue("@to", ToDate);
                cmd2.CommandTimeout = 20000;
                SqlDataReader reader2 = cmd2.ExecuteReader();
                while (reader2.Read())
                {
                    smsp.totalinsms = reader2[0].ToString();
                }
                reader2.Close();
                //for outsms and outpunch
                string query3 = "Select Count(*) From sms_log where punchtype=2 and std=@std and div=@div and smsdate Between @from and @to and smsstatus=1;";
                SqlCommand cmd3 = new SqlCommand(query3, con);
                cmd3.Parameters.AddWithValue("@std", smsp.std);
                cmd3.Parameters.AddWithValue("@div", smsp.div);
                cmd3.Parameters.AddWithValue("@from", FromDate);
                cmd3.Parameters.AddWithValue("@to", ToDate);
                cmd3.Parameters.AddWithValue("@academicyear", academicyear);
                cmd3.CommandTimeout = 20000;
                SqlDataReader reader3 = cmd3.ExecuteReader();
                while (reader3.Read())
                {
                    smsp.totaloutsms = reader3[0].ToString();
                }
                reader3.Close();
                dt = new DataTable();
                string query4 = "Select min(intime) From AttendanceEntry where Date1 Between @from and @to and att_status='P' and std=@std and div=@div and [intime] Between @spantime and @endtime Group By [Date1],[Cardid],[StuName],[att_Status],[std],[div] Order By StuName;";
                SqlCommand cmd4 = new SqlCommand(query4, con);
                cmd4.Parameters.AddWithValue("@from", FromDate);
                cmd4.Parameters.AddWithValue("@to", ToDate);
                cmd4.Parameters.AddWithValue("@std", smsp.std);
                cmd4.Parameters.AddWithValue("@div", smsp.div);
                cmd4.Parameters.AddWithValue("@spantime", spantime);
                cmd4.Parameters.AddWithValue("@endtime", endtime);
                cmd4.CommandTimeout = 20000;
                SqlDataAdapter adap = new SqlDataAdapter();
                adap.SelectCommand = cmd4;
                adap.Fill(dt);
                smsp.totalinpunch = dt.Rows.Count.ToString();
                dt = new DataTable();
                string query5 = "Select max(intime) From AttendanceEntry where Date1 Between @from and @to and att_status='P' and std=@std and div=@div and [intime]>=@endtime Group By [Date1],[Cardid],[StuName],[att_Status],[std],[div] Order By StuName;";
                SqlCommand cmd5 = new SqlCommand(query5, con);
                cmd5.Parameters.AddWithValue("@from", FromDate);
                cmd5.Parameters.AddWithValue("@to", ToDate);
                cmd5.Parameters.AddWithValue("@std", smsp.std);
                cmd5.Parameters.AddWithValue("@div", smsp.div);
                cmd5.Parameters.AddWithValue("@endtime", endtime);
                cmd5.CommandTimeout = 20000;
                SqlDataAdapter adap2 = new SqlDataAdapter();
                adap2.SelectCommand = cmd5;
                adap2.Fill(dt);
                smsp.totaloutpunch = dt.Rows.Count.ToString();
                string query6 = "Select Count(*) From studentmaster where isactive =1 and std=@std and div=@div and academicyear = @academicyear";
                SqlCommand cmd6 = new SqlCommand(query6, con);
                cmd6.Parameters.AddWithValue("@std", smsp.std);
                cmd6.Parameters.AddWithValue("@div", smsp.div);
                cmd6.Parameters.AddWithValue("@academicyear", academicyear);
                cmd6.CommandTimeout = 20000;
                SqlDataReader reader6 = cmd6.ExecuteReader();
                while (reader6.Read())
                {
                    smsp.classstrength = reader6[0].ToString();
                }
                reader6.Close();
                string query7 = "Select [Schoolname],[Address],[logopath] From SchoolMaster;";
                SqlCommand cmd7 = new SqlCommand(query7, con);
                cmd7.CommandTimeout = 20000;
                SqlDataReader reader7 = cmd7.ExecuteReader();
                while (reader7.Read())
                {
                    smsp.schoolname = reader7[0].ToString();
                    smsp.address = reader7[1].ToString();
                    smsp.logopath = reader7[2].ToString();
                }
                reader7.Close();
                mspds.Tables["smspunch"].Rows.Add(smsp.month, smsp.fromdate, smsp.todate, smsp.section, smsp.std, smsp.div, smsp.classstrength, smsp.totalinpunch, smsp.totaloutpunch, smsp.totalinsms, smsp.totaloutsms, smsp.schoolname, smsp.address, smsp.logopath);
            }
            con.Close();
            return mspds;
        }

        public List<string> GetPunchReport(string shiftname, string spantime, string gracetime, string endtime,
            string date, string academicyear, ref Punchsmsds punchsms)
        {
            List<string> stdlist = new List<string>();
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            DataTable shiftstddb = new DataTable();
            string totalinsms = "0", totaloutsms = "0", totalinpunch = "0", totaloutpunch = "0";
            string query = "Select [shiftname],[std] From studentmaster where isactive =1 and shiftname='" + shiftname + "' and academicyear = '" + academicyear + "' Group By shiftname,std Order By std;";
            SqlDataAdapter adap = new SqlDataAdapter(query, con);
            adap.Fill(shiftstddb);
            //for totalinsms

            if (shiftstddb.Rows.Count > 0)
            {
                foreach (DataRow row in shiftstddb.Rows)
                {
                    var std = row["std"].ToString();
                    query = "Select Count(*) From sms_log where smsdate='" + date + "' and std='" + std + "' and smsstatus=1 and punchtype=1;";
                    SqlCommand cmdIn = new SqlCommand(query, con);
                    SqlDataReader readerIn = cmdIn.ExecuteReader();
                    while (readerIn.Read())
                    {
                        totalinsms = (Convert.ToInt64(totalinsms) + Convert.ToInt64(readerIn[0].ToString())).ToString();
                    }
                    readerIn.Close();
                }
            }

            if (shiftstddb.Rows.Count > 0)
            {
                foreach (DataRow row in shiftstddb.Rows)
                {
                    var std = row["std"].ToString();
                    query = "Select Count(*) From sms_log where smsdate='" + date + "' and std='" + std + "' and smsstatus=1 and punchtype=2;";
                    SqlCommand cmdOut = new SqlCommand(query, con);
                    SqlDataReader readerOut = cmdOut.ExecuteReader();
                    while (readerOut.Read())
                    {
                        totaloutsms = (Convert.ToInt64(totaloutsms) + Convert.ToInt64(readerOut[0].ToString())).ToString();
                    }
                    readerOut.Close();
                }
            }

            //for totalinpunch
            query = "Select Count(*) from AttendanceEntry where Date1='" + date + "' and shiftname='" + shiftname + "' and isstudent=1 and att_status='P' and InTime Between '" + spantime + "' and '" + gracetime + "';";
            var cmd = new SqlCommand(query, con);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                totalinpunch = reader[0].ToString();
            }
            reader.Close();
            //for totaloutpunch
            query = "Select Count(*) from AttendanceEntry where Date1='" + date + "' and shiftname='" + shiftname + "' and isstudent=1 and att_status='P' and InTime >='" + endtime + "';";
            cmd = new SqlCommand(query, con);
            reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                totaloutpunch = reader[0].ToString();
            }
            reader.Close();
            foreach (DataRow row in shiftstddb.Rows)
            {
                stdlist.Add(row[1].ToString());
            }
            for (int i = 0; i < 2; i++)
            {
                if (i == 0)
                {
                    string[] arr = new string[12];
                    for (int j = 0; j < stdlist.Count; j++)
                    {
                        //for inpunch
                        query = "Select Count(*) from AttendanceEntry where Date1='" + date + "' and std='" + stdlist[j] + "' and isstudent=1 and att_status='P' and InTime Between '" + spantime + "' and '" + gracetime + "';";
                        cmd = new SqlCommand(query, con);
                        reader = cmd.ExecuteReader();
                        while (reader.Read())
                        {
                            //punchsms.Tables[0].Rows.Add(date, "In Punch", reader[0].ToString(), "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", totalinpunch, totalinsms, "-", "-");
                            arr[j] = reader[0].ToString();
                        }
                        reader.Close();
                    }
                    punchsms.Tables[0].Rows.Add(Convert.ToDateTime(date).ToString("dd/MM/yyyy"), "In Punch", arr[0], arr[1], arr[2], arr[3], arr[4], arr[5], arr[6], arr[7], arr[8], arr[9], arr[10], arr[11], totalinpunch, totalinsms, "-", "-", shiftname);
                }
                else if (i == 1)
                {
                    string[] arr = new string[12];
                    for (int j = 0; j < stdlist.Count; j++)
                    {
                        //for Outpunch
                        query = "Select Count(*) from AttendanceEntry where Date1='" + date + "' and std='" + stdlist[j] + "' and isstudent=1 and att_status='P' and InTime >='" + endtime + "';";
                        cmd = new SqlCommand(query, con);
                        reader = cmd.ExecuteReader();
                        while (reader.Read())
                        {
                            arr[j] = reader[0].ToString();
                        }
                        reader.Close();
                    }
                    punchsms.Tables[0].Rows.Add(Convert.ToDateTime(date).ToString("dd/MM/yyyy"), "Out Punch", arr[0], arr[1], arr[2], arr[3], arr[4], arr[5], arr[6], arr[7], arr[8], arr[9], arr[10], arr[11], "-", "-", totaloutpunch, totaloutsms, shiftname);
                }
            }
            con.Close();
            return stdlist;
        }

        public inoutmonthlyds GetTotalReport(string shiftname, string academicyear)
        {
            List<ValuePairModel> shiftlist = new List<ValuePairModel>();
            string[] month = new string[] { "June", "July", "August", "September", "October", "November", "December", "January", "February", "March", "April", "May" };
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            SqlCommand cmd = null;
            SqlDataReader reader = null;
            string query = "";
            inoutmonthlyds inoutds = new inoutmonthlyds();
            if (shiftname == "ALL")
            {
                // query = "Select shiftname From shiftmaster where shiftname <> 'ALL';";
                query = "Select [shiftname],[std] From studentmaster where isactive =1 and shiftname <> 'ALL' and academicyear = '" + academicyear + "' Group By shiftname,std Order By std;";
                cmd = new SqlCommand(query, con);
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    shiftlist.Add(new ValuePairModel { Value = reader[1].ToString(), Name = reader[0].ToString() });
                }
                reader.Close();
            }
            else
            {
                query = "Select [shiftname],[std] From studentmaster where isactive =1 and shiftname='" + shiftname + "' and academicyear = '" + academicyear + "' Group By shiftname,std Order By std;";
                cmd = new SqlCommand(query, con);
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    shiftlist.Add(new ValuePairModel { Value = reader[1].ToString(), Name = reader[0].ToString() });
                }
                reader.Close();
            }

            for (int i = 0; i < month.Length; i++)
            {
                string firstdate = "";
                string lastdate = "";
                int month2 = 0;
                switch (month[i])
                {
                    case "January":
                        month2 = 01;
                        break;
                    case "February":
                        month2 = 02;
                        break;
                    case "March":
                        month2 = 03;
                        break;
                    case "April":
                        month2 = 04;
                        break;
                    case "May":
                        month2 = 05;
                        break;
                    case "June":
                        month2 = 06;
                        break;
                    case "July":
                        month2 = 07;
                        break;
                    case "August":
                        month2 = 08;
                        break;
                    case "September":
                        month2 = 09;
                        break;
                    case "October":
                        month2 = 10;
                        break;
                    case "November":
                        month2 = 11;
                        break;
                    case "December":
                        month2 = 12;
                        break;
                    default:
                        break;
                }

                firstdate = Convert.ToDateTime("01/" + month2.ToString() + "/" + DateTime.Now.ToString("yyyy")).ToString("yyyy/MM/dd");
                lastdate = Convert.ToDateTime(firstdate).AddMonths(1).AddDays(-1).ToString("yyyy/MM/dd");

                foreach (var model in shiftlist)
                {
                    //insms count
                    long insmscount = 0, outsmscount = 0;
                    query = "Select Count(*) from sms_log where smsdate between '" + firstdate + "' and '" + lastdate + "' and std='" + model.Value + "' and punchtype=1 and smsstatus=1;";
                    cmd = new SqlCommand(query, con);
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        insmscount = Convert.ToInt64(reader[0]);
                    }
                    reader.Close();

                    //outsms count
                    query = "Select Count(*) from sms_log where smsdate between '" + firstdate + "' and '" + lastdate + "' and std='" + model.Value + "' and punchtype=2 and smsstatus=1;";
                    cmd = new SqlCommand(query, con);
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        outsmscount = Convert.ToInt64(reader[0]);
                    }
                    reader.Close();
                    inoutds.Tables[0].Rows.Add(month[i], model.Name, insmscount.ToString(), outsmscount.ToString());
                }
            }
            con.Close();
            return inoutds;
        }

    }
}
