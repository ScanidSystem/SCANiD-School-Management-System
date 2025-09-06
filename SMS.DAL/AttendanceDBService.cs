using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client;
using SMS.DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SMS.DAL
{
    public class AttendanceDBService : BaseDBService, IAttendanceDBService
    {


        private readonly string connectionstring;

        public AttendanceDBService(IConfiguration configuration)
        {
            connectionstring = configuration.GetConnectionString("SMSAppDBContext");
           // connectionstring = configuration.GetConnectionString("SMSAppDBContext");
        }

        public void MoveStudentAttendanceEntriesFromTempToTable(string date)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query = "Delete From AttendanceEntry where [date1]='" + Convert.ToDateTime(date).ToString("yyyy/MM/dd") + "' and [isStudent]='1';";
            SqlCommand cmd21 = new SqlCommand(query, con);
            cmd21.CommandTimeout = 2000;
            cmd21.ExecuteNonQuery();

            string query_insert = "insert into AttendanceEntry (cardid,date1,intime,outtime,ispresent,isstudent,att_status,std,div,stddiv,gender,stuName,shiftname,devid,verifytype,att_cardid,cardtype,ismanualattendance,reason,studentid,staffid,createdon,createdby) Select cardid,date1,intime,outtime,ispresent,isstudent,att_status,std,div,stddiv,gender,stuName,shiftname,devid,verifytype,att_cardid,cardtype,ismanualattendance,reason,studentid,staffid,createdon,createdby From temp_AttendanceEntry;";
            cmd21 = new SqlCommand(query_insert, con);
            cmd21.ExecuteNonQuery();
            con.Close();
        }

        public void MoveStaffAttendanceEntriesFromTempToTable(string date)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query = "Delete From AttendanceEntry where [date1]='" + Convert.ToDateTime(date).ToString("yyyy/MM/dd") + "';";
            SqlCommand cmd21 = new SqlCommand(query, con);
            cmd21.CommandTimeout = 2000;
            cmd21.ExecuteNonQuery();

            string query_insert = "insert into AttendanceEntry (cardid,date1,intime,outtime,ispresent,isstudent,att_status,std,div,stddiv,gender,stuName,shiftname,devid,verifytype,att_cardid,cardtype,ismanualattendance,reason,studentid,staffid,createdon,createdby) Select cardid,date1,intime,outtime,ispresent,isstudent,att_status,std,div,stddiv,gender,stuName,shiftname,devid,verifytype,att_cardid,cardtype,ismanualattendance,reason,studentid,staffid,createdon,createdby From temp_AttendanceEntry;";
            cmd21 = new SqlCommand(query_insert, con);
            cmd21.ExecuteNonQuery();
            con.Close();
        }

        public int CheckIfStaffIsPresent(string cardid, string date)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            int count = 0;
            string query = "Select Count(*) From temp_AttendanceEntry where [cardid]='" + cardid + "' And [Date1]='" + Convert.ToDateTime(date).ToString("yyyy/MM/dd") + "';";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader reader17 = cmd.ExecuteReader();
            while (reader17.Read())
            {
                count = Convert.ToInt32(reader17[0]);
            }
            reader17.Close();
            reader17.Dispose();
            con.Close();
            return count;
        }

        public int CheckIfStudentIsPresent(string cardid, string date)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            int count = 0;
            string query = "Select Count(*) From temp_AttendanceEntry where [cardid]='" + cardid + "' And [Date1]='" + Convert.ToDateTime(date).ToString("yyyy/MM/dd") + "';";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader reader17 = cmd.ExecuteReader();
            while (reader17.Read())
            {
                count = Convert.ToInt32(reader17[0]);
            }
            reader17.Close();
            reader17.Dispose();
            con.Close();
            return count;
        }

        public void UpdateAttendancePresentStatus(string date, string cardid)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query23 = "update temp_AttendanceEntry set [isPresent]=1,[att_status]='P' where Date1='" + Convert.ToDateTime(date).ToString("yyyy/MM/dd") + "' and Cardid='" + cardid + "';";
            SqlCommand cmd23 = new SqlCommand(query23, con);
            cmd23.CommandTimeout = 2000;
            cmd23.ExecuteNonQuery();
            con.Close();
        }

        public void UpdateStaffAttendancePresentStatus(string date, string cardid)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query23 = "update temp_AttendanceEntry set [isPresent]=1,[att_status]='P' where Date1='" + Convert.ToDateTime(date).ToString("yyyy/MM/dd") + "' and Cardid='" + cardid + "' and [isStudent]=0;";
            SqlCommand cmd23 = new SqlCommand(query23, con);
            cmd23.CommandTimeout = 2000;
            cmd23.ExecuteNonQuery();
            con.Close();
        }

        public int GetShiftCountBySpanTime(string section, string time)
        {
            int count = 0;
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query7 = "Select Count(*) From ShiftMaster where Shiftname='" + section + "' and SpanIntime > '" + time + "'";
            SqlCommand cmd7 = new SqlCommand(query7, con);
            cmd7.CommandTimeout = 2000;
            SqlDataReader reader7 = cmd7.ExecuteReader();
            while (reader7.Read())
            {
                count = Convert.ToInt32(reader7[0]);
            }
            reader7.Close();
            reader7.Dispose();
            con.Close();
            return count;
        }

        public int GetShiftCountByEndTime(string section, string time)
        {
            int count = 0;
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query7 = "Select Count(*) From ShiftMaster where Shiftname='" + section + "' and EndTime < '" + time + "'";
            SqlCommand cmd7 = new SqlCommand(query7, con);
            cmd7.CommandTimeout = 2000;
            SqlDataReader reader7 = cmd7.ExecuteReader();
            while (reader7.Read())
            {
                count = Convert.ToInt32(reader7[0]);
            }
            reader7.Close();
            reader7.Dispose();
            con.Close();
            return count;
        }

        public int GetShiftCountsByGraceTime(string section, string time)
        {
            int acount = 0;
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query4 = "Select Count(*) From ShiftMaster where Shiftname='" + section + "' and DateAdd(HH,1,GraceInTime) < '" + time + "' and EndTime >= '" + time + "';";
            SqlCommand cmd4 = new SqlCommand(query4, con);
            cmd4.CommandTimeout = 2000;
            SqlDataReader reader4 = cmd4.ExecuteReader();
            while (reader4.Read())
            {
                acount = Convert.ToInt32(reader4[0]);
            }
            reader4.Close();
            reader4.Dispose();
            con.Close();
            return acount;
        }

        public int GetShiftCountsByGraceAndEndTime(string section, string time)
        {
            int pcount = 0;
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query2 = "Select Count(*) From ShiftMaster where Shiftname='" + section + "' and GraceInTime < '" + time + "' and  EndTime >= '" + time + "';";
            SqlCommand cmd2 = new SqlCommand(query2, con);
            cmd2.CommandTimeout = 2000;
            SqlDataReader reader22 = cmd2.ExecuteReader();
            while (reader22.Read())
            {
                pcount = Convert.ToInt32(reader22[0]);
            }
            reader22.Close();
            reader22.Dispose();
            con.Close();
            return pcount;
        }

        public int GetShiftCountsBySpanAndGraceTime(string section, string time)
        {
            int pcount = 0;
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query2 = "Select Count(*) From ShiftMaster where Shiftname='" + section + "' and SpanInTime <= '" + time + "' and GraceInTime >= '" + time + "';";
            SqlCommand cmd2 = new SqlCommand(query2, con);
            cmd2.CommandTimeout = 2000;
            SqlDataReader reader22 = cmd2.ExecuteReader();
            while (reader22.Read())
            {
                pcount = Convert.ToInt32(reader22[0]);
            }
            reader22.Close();
            reader22.Dispose();
            con.Close();
            return pcount;
        }

        public int GetShiftCounts(string section, string time)
        {
            int pcount = 0;
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query2 = "Select Count(*) From ShiftMaster where Shiftname='" + section + "' and SpanInTime <= '" + time + "' and DateAdd(HH,1,GraceInTime) >= '" + time + "'";
            SqlCommand cmd2 = new SqlCommand(query2, con);
            cmd2.CommandTimeout = 2000;
            SqlDataReader reader22 = cmd2.ExecuteReader();
            while (reader22.Read())
            {
                pcount = Convert.ToInt32(reader22[0]);
            }
            reader22.Close();
            reader22.Dispose();
            con.Close();
            return pcount;
        }

        public void AddEntryToTempAttendanceTable(string cardid, string date, string time, int ispresent, int isStudent, string attstatus, string std, string div, string stddiv, string gender, string fullname, string shiftname, string grno, string _deviceid, int studentid, string createdby)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string formattedCreatedOn = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            //string query = "insert into temp_AttendanceEntry([Cardid],[Date1],[InTime],[IsPresent],[isStudent],[att_Status],[std],[div],[stddiv],[Gender],[StuName],[Shiftname],[devid],[studentid],[createdby],[createdon]) " +
            //                                                 "values('" + cardid + "','" + date + "','" + time + "','" + ispresent + "','" + isStudent + "','" + attstatus + "','" + std + "','" + div + "','" + stddiv + "','" + gender + "','" + fullname + "','" + shiftname + "','" + _deviceid + "','" + studentid + "','" + createdby + "','" + DateTime.Now + "');";
            string query = "insert into temp_AttendanceEntry([Cardid],[Date1],[InTime],[IsPresent],[isStudent],[att_Status],[std],[div],[stddiv],[Gender],[StuName],[Shiftname],[devid],[studentid],[createdby],[createdon]) " +
                     "values('" + cardid + "','" + date + "','" + time + "','" + ispresent + "','" + isStudent + "','" + attstatus + "','" + std + "','" + div + "','" + stddiv + "','" + gender + "','" + fullname + "','" + shiftname + "','" + _deviceid + "','" + studentid + "','" + createdby + "','" + formattedCreatedOn + "');";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.CommandTimeout = 2000;
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void AddStaffEntryToTempAttendanceTable(string cardid, string date, string time, int ispresent, int isStudent, string attstatus, string std, string div, string stddiv, string gender, string fullname, string shiftname, string empcode, string _deviceid, int staffid, string createdby)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query = "insert into temp_AttendanceEntry([Cardid],[Date1],[InTime],[IsPresent],[isStudent],[att_Status],[std],[div],[stddiv],[Gender],[StuName],[Shiftname],[devid],[staffid],[createdby],[createdon]) " +
                                                                 "values('" + cardid + "','" + date + "','" + time
                                                                 + "','" + ispresent + "','" + isStudent + "','" + attstatus + "','" + std + "','" + div + "','" + stddiv + "','" + gender
                                                                 + "','" + fullname + "','" + shiftname + "','" + _deviceid + "','" + staffid + "','" + createdby + "','" + DateTime.Now + "');";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.CommandTimeout = 2000;
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void GetAttendanceStatusWithIntime(string cardid, string date, ref string minintime)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query13 = "Select min(InTime) as InTime,att_status From temp_AttendanceEntry where [cardid]='" + cardid + "' And [date1]='" + date + "'  Group By att_status Order By InTime ASC";
            SqlCommand cmd13 = new SqlCommand(query13, con);
            cmd13.CommandTimeout = 2000;
            SqlDataReader reader13 = cmd13.ExecuteReader();
            while (reader13.Read())
            {
                minintime = reader13[1].ToString();
                break;
            }
            reader13.Close();
            reader13.Dispose();
            con.Close();
        }

        public void GetAttendanceStatus(string cardid, string date, ref int carddate)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query = "Select Count(*) From temp_AttendanceEntry where [cardid]='" + cardid + "' And [date1]='" + date + "'";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.CommandTimeout = 2000;
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                carddate = Convert.ToInt32(reader[0]);
            }
            reader.Close();
            reader.Dispose();
            con.Close();
        }

        public int GetAttendanceEntryCounts(string cardid, string date, string intime)
        {
            int count = 0;
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string checkquery = "Select Count(*) From temp_AttendanceEntry where [cardid]='" + cardid
                                            + "' And [date1]='" + Convert.ToDateTime(date).ToString("yyyy/MM/dd")
                                            + "' And [InTime]='" + intime + "';";
            SqlCommand checkcmd = new SqlCommand(checkquery, con);
            checkcmd.CommandTimeout = 2000;
            SqlDataReader checkreader = checkcmd.ExecuteReader();
            while (checkreader.Read())
            {
                count = Convert.ToInt32(checkreader[0]);
            }
            checkreader.Close();
            checkreader.Dispose();
            con.Close();
            return count;
        }

        public int GetAttendanceEntryCountsByCardAndDate(string cardid, string date)
        {
            int count = 0;
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query10 = "Select Count(*) From temp_AttendanceEntry where [cardid]='" + cardid + "' And [date1]='" + Convert.ToDateTime(date).ToString("yyyy/MM/dd") + "'";
            SqlCommand cmd10 = new SqlCommand(query10, con);
            cmd10.CommandTimeout = 2000;
            SqlDataReader reader10 = cmd10.ExecuteReader();
            while (reader10.Read())
            {
                count = Convert.ToInt32(reader10[0]);
            }
            reader10.Close();
            reader10.Dispose();
            con.Close();
            return count;
        }

        public void GetStaffRfIdDetails(string cardid, string academicyear, ref int rfidcount2, ref string staffsection,
           ref string empcode, ref int isStudent)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query = "Select Count([CARDID]) as Count,[Shiftname],EMPCODE From staffmaster where [CARDID]='" + cardid + "' Group By [ShiftName],EMPCODE;";
            SqlCommand cmd12 = new SqlCommand(query, con);
            cmd12.CommandTimeout = 2000;
            SqlDataReader reader12 = cmd12.ExecuteReader();
            while (reader12.Read())
            {
                rfidcount2 = Convert.ToInt32(reader12[0]);
                staffsection = reader12[1].ToString();
                empcode = reader12[2].ToString();
                isStudent = 0;
            }
            reader12.Close();
            reader12.Dispose();
            con.Close();
        }

        public void GetStudentRfIdDetails(string cardid, string academicyear, ref int rfidcount, ref string section,
            ref string grno, ref int isStudent)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query = "Select Count([CARDID]) as Count,[Shiftname],grno From studentmaster where [CARDID]='"
                                         + cardid + "' and academicyear='" + academicyear + "' Group By [ShiftName],grno;";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.CommandTimeout = 2000;
            SqlDataReader reader2 = cmd.ExecuteReader();
            while (reader2.Read())
            {
                rfidcount = Convert.ToInt32(reader2[0]);
                section = reader2[1].ToString();
                grno = reader2[2].ToString();
                isStudent = 1;
            }
            reader2.Close();
            reader2.Dispose();
            con.Close();
        }

        public void ClearTempAttendance()
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query = "Delete From temp_AttendanceEntry;";
            SqlCommand cmd11 = new SqlCommand(query, con);
            cmd11.CommandTimeout = 5000;
            cmd11.ExecuteNonQuery();
            con.Close();
        }

        public string GetMinInTimeByCardAndDate(string cardid, string date)
        {
            string minTime = string.Empty;
            string query = "Select min(InTime) as InTime,att_status From temp_AttendanceEntry where [cardid]='" + cardid + "' And [date1]='" + Convert.ToDateTime(date).ToString("yyyy/MM/dd") + "'  Group By att_status Order By InTime ASC";
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            SqlCommand cmd13 = new SqlCommand(query, con);
            cmd13.CommandTimeout = 2000;
            SqlDataReader reader = cmd13.ExecuteReader();
            while (reader.Read())
            {
                minTime = reader[1].ToString();
                break;
            }
            reader.Close();
            reader.Dispose();
            con.Close();
            return minTime;
        }
    }
}
