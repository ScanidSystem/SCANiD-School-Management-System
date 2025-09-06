using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SMS.DAL.Interfaces;
using SMS.DataTransfer.Models;
using SMS.DataTransfer.Models.DataSetXsds.Students;
using SMS.Models.ViewModels.Attendance;
using SMS.Models.ViewModels.Student;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DAL
{
    public class StaffAttendanceReportDBService : BaseDBService, IStaffAttendanceReportDBService
    {

        private readonly string connectionstring;
        public StaffAttendanceReportDBService(IConfiguration configuration) 
        {
            connectionstring = configuration.GetConnectionString("SMSAppDBContext");
        }
        public DataTable GetPresentisomReportDataSet(string shift, string staffname, string fromdate, string todate)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query3 = "Delete from AbsentPresentReport;";
            SqlCommand cmd3 = new SqlCommand(query3, con);
            cmd3.ExecuteNonQuery();
            string query = "";
            if (string.IsNullOrEmpty(shift) && string.IsNullOrEmpty(staffname))
            {
                query = "insert into AbsentPresentReport([CardID],[Date1],[Rollno],[FullName],[StdDiv],[InTime]) " +
                        " Select DISTINCT sm.[Cardid],ae.[Date1],sm.[Empcode] as Rollno,sm.[Fname] as fullname,sm.[Shiftname] as [StdDiv],min(ae.[InTime]) as [InTime]" +
                        " From AttendanceEntry as ae Inner Join staffmaster as sm on ae.[CardID]=sm.[CARDID]" +
                        " where  ae.[date1] Between '" + fromdate + "' and '" + todate + "' and ae.att_status='P' and isStudent=0" +
                        " Group By sm.Cardid,ae.Date1,sm.EMPCODE,sm.fname,sm.SHIFTNAME" +
                        " Order By InTime ASC;";
            }
            else if (string.IsNullOrEmpty(staffname))
            {
                query = "insert into AbsentPresentReport([CardID],[Date1],[Rollno],[FullName],[StdDiv],[InTime]) " +
                       " Select DISTINCT sm.[Cardid],ae.[Date1],sm.[Empcode] as Rollno,sm.[Fname] as fullname,sm.[Shiftname] as [StdDiv],min(ae.[InTime]) as [InTime]" +
                       " From AttendanceEntry as ae Inner Join staffmaster as sm on ae.[CardID]=sm.[CARDID]" +
                       " where  ae.[date1] Between '" + fromdate + "' and '" + todate + "' And sm.SHIFTNAME='" + shift + "' and ae.att_status='P' and isStudent=0" +
                       " Group By sm.Cardid,ae.Date1,sm.EMPCODE,sm.fname,sm.SHIFTNAME" +
                       " Order By InTime ASC ;";
            }
            else
            {
                query = "insert into AbsentPresentReport([CardID],[Date1],[Rollno],[FullName],[StdDiv],[InTime]) " +
                        " Select DISTINCT sm.[Cardid],ae.[Date1],sm.[Empcode] as Rollno,sm.[Fname] as fullname,sm.[Shiftname] as [StdDiv],min(ae.[InTime]) as [InTime]" +
                        " From AttendanceEntry as ae Inner Join staffmaster as sm on ae.[CardID]=sm.[CARDID]" +
                        " where  ae.[date1] Between '" + fromdate + "' and '" + todate + "' And sm.SHIFTNAME='" + shift + "' and sm.FNAME='" + staffname + "' and ae.att_status='P' and isStudent=0" +
                        " Group By sm.Cardid,ae.Date1,sm.EMPCODE,sm.fname,sm.SHIFTNAME" +
                        " Order By InTime ASC ;";
            }
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
            //code for outtime entry
            DataTable dbtable = new DataTable();
            SqlDataReader reader = null;
            query = "select Date1,CardID From AbsentPresentReport;";
            cmd = new SqlCommand(query, con);
            SqlDataAdapter adap = new SqlDataAdapter(cmd);
            adap.Fill(dbtable);
            foreach (DataRow row in dbtable.Rows)
            {
                string outtime = "";
                int j = 0;
                query = "select intime From attendanceEntry where Date1='" + row[0].ToString() + "' and cardid='" + row[1].ToString() + "' and att_status='P' order by intime ASC;";
                cmd = new SqlCommand(query, con);
                reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        outtime = reader[0].ToString();
                        j++;
                    }
                    reader.Close();
                    if (j > 1)
                    {
                        query = "update AbsentPresentReport set OutTime='" + outtime + "' where Date1='" + row[0].ToString() + "' and cardid='" + row[1].ToString() + "';";
                        cmd = new SqlCommand(query, con);
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            string query4 = "Select Distinct [StdDiv] From AbsentPresentReport;";
            SqlCommand cmd4 = new SqlCommand(query4, con);
            SqlDataReader reader4 = cmd4.ExecuteReader();
            while (reader4.Read())
            {
                string query5 = "Select Date1,Stddiv,Count(*) From AbsentPresentReport where Date1 Between '" + fromdate + "' and '" + todate + "' and [StdDiv]='" + reader4[0].ToString() + "' Group By Date1,Stddiv";
                SqlCommand cmd5 = new SqlCommand(query5, con);
                SqlDataReader reader5 = cmd5.ExecuteReader();
                while (reader5.Read())
                {
                    string query6 = "update AbsentPresentReport set abstotal='" + reader5[2].ToString() + "' where Date1='" + Convert.ToDateTime(reader5[0]).ToString("yyyy/MM/dd") + "' and stddiv='" + reader5[1].ToString() + "'";
                    SqlCommand cmd6 = new SqlCommand(query6, con);
                    cmd6.ExecuteNonQuery();
                }
            }
            reader4.Close();
            string query7 = "Select Distinct sm.[Shiftname],Count(*) From staffmaster as sm where sm.[Shiftname] IN (Select Distinct stddiv From AbsentPresentReport) Group By sm.[Shiftname];";
            SqlCommand cmd7 = new SqlCommand(query7, con);
            SqlDataReader reader7 = cmd7.ExecuteReader();
            while (reader7.Read())
            {
                String query8 = "update AbsentPresentReport set classtotal='" + reader7[1].ToString() + "' where [Stddiv]='" + reader7[0].ToString() + "';";
                SqlCommand cmd8 = new SqlCommand(query8, con);
                cmd8.ExecuteNonQuery();
            }
            reader7.Close();

            string query2 = "Select ar.[CardId],ar.[Fullname],ar.[StdDiv]+' ('+shm.StartTime+' - '+shm.EndTime+')' as [StdDiv],Convert(int,ar.[Rollno]) as [Rollno],sm.[SchoolName],sm.[Address],ar.[Date1] as [Date],ar.[InTime],sm.[logopath],ar.[abstotal],ar.[classtotal],ar.[OutTime] " +
                            "From AbsentPresentReport ar Inner Join ShiftMaster shm on ar.[StdDiv]=shm.ShiftName,SchoolMaster sm " +
                            "Order By [Rollno] ASC";
            SqlCommand cmd2 = new SqlCommand(query2, con);
            SqlDataReader reader2 = cmd2.ExecuteReader();
            reader2.Close();
            adap = new SqlDataAdapter();
            adap.SelectCommand = cmd2;
            absent ab = new absent();
            adap.Fill(ab);
            con.Close();
            return ab.Tables[1];
        }

        public DataTable GetAbsentisomReportDataSet(string shift, string staffname, string fromdate, string todate)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query3 = "Delete from AbsentPresentReport;";
            SqlCommand cmd3 = new SqlCommand(query3, con);
            cmd3.ExecuteNonQuery();
            String query = "";
            if (string.IsNullOrEmpty(shift) && string.IsNullOrEmpty(staffname))
            {
                query = "insert into AbsentPresentReport([CardID],[Date1],[Rollno],[FullName],[StdDiv],[InTime]) " +
                        " Select DISTINCT sm.[Cardid],ae.[Date1],sm.[Empcode] as Rollno,sm.[Fname] as fullname,sm.[Shiftname] as [StdDiv],min(ae.[InTime]) as [InTime]" +
                        " From AttendanceEntry as ae Inner Join staffmaster as sm on ae.[CardID]=sm.[CARDID]" +
                        " where  ae.[date1] Between '" + fromdate + "' and '" + todate + "' And ae.att_status='A' and isStudent=0" +
                        " Group By sm.Cardid,ae.Date1,sm.EMPCODE,sm.fname,sm.SHIFTNAME" +
                        " Order By InTime ASC ;";
            }
            else if (string.IsNullOrEmpty(staffname))
            {
                query = "insert into AbsentPresentReport([CardID],[Date1],[Rollno],[FullName],[StdDiv],[InTime]) " +
                        " Select DISTINCT sm.[Cardid],ae.[Date1],sm.[Empcode] as Rollno,sm.[Fname] as fullname,sm.[Shiftname] as [StdDiv],min(ae.[InTime]) as [InTime]" +
                        " From AttendanceEntry as ae Inner Join staffmaster as sm on ae.[CardID]=sm.[CARDID]" +
                        " where  ae.[date1] Between '" + fromdate + "' and '" + todate + "' And sm.SHIFTNAME='" + shift + "' and ae.att_status='A' and isStudent=0" +
                        " Group By sm.Cardid,ae.Date1,sm.EMPCODE,sm.fname,sm.SHIFTNAME" +
                        " Order By InTime ASC ;";
            }
            else
            {
                query = "insert into AbsentPresentReport([CardID],[Date1],[Rollno],[FullName],[StdDiv],[InTime]) " +
                        " Select DISTINCT sm.[Cardid],ae.[Date1],sm.[Empcode] as Rollno,sm.[Fname] as fullname,sm.[Shiftname] as [StdDiv],min(ae.[InTime]) as [InTime]" +
                        " From AttendanceEntry as ae Inner Join staffmaster as sm on ae.[CardID]=sm.[CARDID]" +
                        " where  ae.[date1] Between '" + fromdate + "' and '" + todate + "' And sm.SHIFTNAME='" + shift + "' and sm.FNAME='" + staffname + "' and ae.att_status='A' and isStudent=0" +
                        " Group By sm.Cardid,ae.Date1,sm.EMPCODE,sm.fname,sm.SHIFTNAME" +
                        " Order By InTime ASC ;";
            }
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
            string query4 = "Select Distinct [StdDiv] From AbsentPresentReport;";
            SqlCommand cmd4 = new SqlCommand(query4, con);
            SqlDataReader reader4 = cmd4.ExecuteReader();
            while (reader4.Read())
            {
                String query5 = "Select Date1,Stddiv,Count(*) From AbsentPresentReport where Date1 Between '" + fromdate + "' and '" + todate + "' and [StdDiv]='" + reader4[0].ToString() + "' Group By Date1,Stddiv";
                SqlCommand cmd5 = new SqlCommand(query5, con);
                SqlDataReader reader5 = cmd5.ExecuteReader();
                while (reader5.Read())
                {
                    String query6 = "update AbsentPresentReport set abstotal='" + reader5[2].ToString() + "' where Date1='" + Convert.ToDateTime(reader5[0]).ToString("yyyy/MM/dd") + "' and stddiv='" + reader5[1].ToString() + "'";
                    SqlCommand cmd6 = new SqlCommand(query6, con);
                    cmd6.ExecuteNonQuery();
                }
            }
            reader4.Close();
            string query7 = "Select Distinct sm.[Shiftname],Count(*) From staffmaster as sm where sm.[Shiftname] IN (Select Distinct stddiv From AbsentPresentReport) Group By sm.[Shiftname];";
            SqlCommand cmd7 = new SqlCommand(query7, con);
            SqlDataReader reader7 = cmd7.ExecuteReader();
            while (reader7.Read())
            {
                String query8 = "update AbsentPresentReport set classtotal='" + reader7[1].ToString() + "' where [Stddiv]='" + reader7[0].ToString() + "';";
                SqlCommand cmd8 = new SqlCommand(query8, con);
                cmd8.ExecuteNonQuery();
            }
            reader7.Close();
            String query2 = "Select ar.[CardId],ar.[Fullname],ar.[StdDiv],Convert(int,ar.[Rollno]) as [Rollno],sm.[SchoolName],sm.[Address],ar.[Date1] as [Date],ar.[InTime],sm.[logopath],ar.[abstotal],ar.[classtotal] From AbsentPresentReport ar,SchoolMaster sm Order By [Rollno] ASC";
            SqlCommand cmd2 = new SqlCommand(query2, con);
            SqlDataReader reader2 = cmd2.ExecuteReader();
            reader2.Close();
            SqlDataAdapter adap = new SqlDataAdapter();
            adap.SelectCommand = cmd2;
            absent ab = new absent();
            adap.Fill(ab);
            con.Close();
            return ab.Tables[1];
        }

        public DataTable GetLateStaffReportDataSet(string shift, string name, string fromdate, string todate)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string[] punch = new String[6];
            String query = "Delete From InOutReport";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
            String query2 = "";
            if (string.IsNullOrEmpty(shift) && string.IsNullOrEmpty(name))
            {
                query2 = "INSERT INTO INOUTREPORT([CARDID],[SRNO],[INOUTDATE],[FULLNAME])" +
                    " SELECT STM.[CARDID],STM.[EMPCODE] AS SRNO,AE.[DATE1]AS INOUTDATE,STM.[FNAME] AS [FULLNAME]" +
                    " FROM SHIFTMASTER AS SM,ATTENDANCEENTRY AS AE INNER JOIN STAFFMASTER STM ON AE.[CARDID]=STM.[CARDID]" +
                    " WHERE AE.[ISPRESENT]=1 AND AE.[ISSTUDENT]=0 AND AE.[SHIFTNAME]=SM.[SHIFTNAME]" +
                    " GROUP BY STM.[CARDID],STM.[EMPCODE],AE.[DATE1],STM.[FNAME],AE.[SHIFTNAME],sm.[StartTime],sm.[GraceInTime],SM.[Endtime] " +
                    "Having min(AE.[INTIME])>SM.[GRACEINTIME] AND min(AE.[INTIME])<=SM.[Endtime] AND AE.[DATE1] Between '" + fromdate + "' and '" + todate + "' ;";
            }
            else if (string.IsNullOrEmpty(name))
            {
                query2 = "INSERT INTO INOUTREPORT([CARDID],[SRNO],[INOUTDATE],[FULLNAME])" +
                   " SELECT STM.[CARDID],STM.[EMPCODE] AS SRNO,AE.[DATE1]AS INOUTDATE,STM.[FNAME] AS [FULLNAME]" +
                   " FROM SHIFTMASTER AS SM,ATTENDANCEENTRY AS AE INNER JOIN STAFFMASTER STM ON AE.[CARDID]=STM.[CARDID]" +
                   " WHERE AE.[ISPRESENT]=1 AND AE.[ISSTUDENT]=0 AND AE.[SHIFTNAME]=SM.[SHIFTNAME] " +
                    " GROUP BY STM.[CARDID],STM.[EMPCODE],AE.[DATE1],STM.[FNAME],AE.[SHIFTNAME],sm.[StartTime],sm.[GraceInTime],SM.[Endtime] " +
                    "Having min(AE.[INTIME])>SM.[GRACEINTIME] AND min(AE.[INTIME])<=SM.[Endtime] AND AE.[SHIFTNAME]='" + shift + "'AND AE.[DATE1] Between '" + fromdate + "' and '" + todate + "';";
            }
            else
            {
                query2 = "INSERT INTO INOUTREPORT([CARDID],[SRNO],[INOUTDATE],[FULLNAME])" +
                   " SELECT STM.[CARDID],STM.[EMPCODE] AS SRNO,AE.[DATE1]AS INOUTDATE,STM.[FNAME] AS [FULLNAME]" +
                   " FROM SHIFTMASTER AS SM,ATTENDANCEENTRY AS AE INNER JOIN STAFFMASTER STM ON AE.[CARDID]=STM.[CARDID]" +
                   " WHERE AE.[ISPRESENT]=1 AND AE.[ISSTUDENT]=0 AND AE.[SHIFTNAME]=SM.[SHIFTNAME] " +
                   " GROUP BY STM.[CARDID],STM.[EMPCODE],AE.[DATE1],STM.[FNAME],AE.[SHIFTNAME],sm.[StartTime],sm.[GraceInTime],SM.[Endtime] " +
                   "Having min(AE.[INTIME])>SM.[GRACEINTIME] AND min(AE.[INTIME])<=SM.[Endtime] AND AE.[SHIFTNAME]='" + shift + "'AND STM.[FName]='" + name + "' and AE.[DATE1] Between '" + fromdate + "' and '" + todate + "';";
            }

            SqlCommand cmd2 = new SqlCommand(query2, con);
            cmd2.ExecuteNonQuery();
            string query3 = "";
            string query4 = "";

            query4 = "Select [Cardid],[InoutDate] From InOutReport;";
            SqlCommand cmd4 = new SqlCommand(query4, con);
            SqlDataReader reader = cmd4.ExecuteReader();
            while (reader.Read())
            {
                string query5 = "Select min([InTime]) From AttendanceEntry where [Date1]='" + reader[1].ToString() + "' And [Cardid]='" + reader[0].ToString() + "';";
                SqlCommand cmd5 = new SqlCommand(query5, con);
                SqlDataReader reader2 = cmd5.ExecuteReader();
                int j = 0;
                while (reader2.Read())
                {
                    if (j < 6)
                    {
                        punch[j] = reader2[0].ToString();
                        j++;
                    }
                }
                for (int i = 0; i < 6; i++)
                {
                    j = i + 1;
                    query3 = "update InOutReport set [Punch" + j + "]='" + punch[i] + "' where [Cardid]='" + reader[0].ToString() + "' and [InoutDate]='" + reader[1].ToString() + "' ";
                    SqlCommand cmd3 = new SqlCommand(query3, con);
                    cmd3.ExecuteNonQuery();
                }
            }

            string query11 = "Select io.[InOutDate] as [Date],io.[Std]+'/'+io.[Div] as [StdDiv],Convert(int,io.[Srno]) as [Rollno],io.[Fullname] as [Name],io.[Punch1],io.[Punch2],io.[Punch3],io.[Punch4],io.[Punch5],io.[Punch6],sm.[SchoolName],sm.[Address],sm.[logopath] From InOutReport io,SchoolMaster sm Order By [Rollno] ASC";
            SqlCommand cmd11 = new SqlCommand(query11, con);
            SqlDataReader reader11 = cmd11.ExecuteReader();
            reader11.Close();
            SqlDataAdapter adap = new SqlDataAdapter();
            adap.SelectCommand = cmd11;
            StudentInOut inout = new StudentInOut();
            adap.Fill(inout);
            con.Close();
            return inout.Tables[1];
        }

        public DataTable GetEarlyGoersStaffReportDataSet(string shift, string stuname, string fromdate, string todate)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query3 = "Delete from AbsentPresentReport;";
            SqlCommand cmd3 = new SqlCommand(query3, con);
            cmd3.ExecuteNonQuery();
            string query = "";
            if (string.IsNullOrEmpty(stuname))
            {
                query = "insert into AbsentPresentReport([CardID],[Date1],[Rollno],[FullName],[StdDiv],[InTime]) " +
                         "Select DISTINCT sm.Cardid,ae.Date1,sm.Empcode as Rollno,sm.fname,sm.[Shiftname] as [StdDiv],max(ae.[InTime]) as [InTime] From ShiftMaster stm,Staffmaster as sm Inner Join attendanceEntry as ae on ae.Cardid=sm.Cardid " +
                         "where ae.Date1 Between '" + fromdate + "' and '" + todate + "' and ae.[Shiftname]='" + shift + "' and ae.att_Status='P' and ae.[isStudent]=0 and ae.[SHIFTNAME]=stm.[ShiftName] " +
                         "Group By sm.Cardid,ae.Date1,sm.Empcode,sm.fname, sm.[Shiftname],ae.InTime,stm.EndTime" +
                         " Having max(ae.InTime) Between DATEADD(minute,-120,stm.EndTime) and  stm.EndTime;";
            }
            else
            {
                query = "insert into AbsentPresentReport([CardID],[Date1],[Rollno],[FullName],[StdDiv],[InTime]) " +
                        "Select DISTINCT sm.Cardid,ae.Date1,sm.Empcode as Rollno,sm.fname,sm.[Shiftname] as [StdDiv],max(ae.[InTime]) as [InTime] From ShiftMaster stm,Staffmaster as sm Inner Join attendanceEntry as ae on ae.Cardid=sm.Cardid " +
                        "where ae.Date1 Between '" + fromdate + "' and '" + todate + "' and ae.[Shiftname]='" + shift + "' and sm.[fname]='" + stuname + "' and ae.att_Status='P' and ae.[isStudent]=0 and ae.[SHIFTNAME]=stm.[ShiftName] " +
                         "Group By sm.Cardid,ae.Date1,sm.Empcode,sm.fname, sm.[Shiftname],ae.InTime,stm.EndTime" +
                         " Having max(ae.InTime) Between DATEADD(minute,-120,stm.EndTime) and  stm.EndTime;";
            }

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();

            string query4 = "Select Distinct [StdDiv] From AbsentPresentReport;";
            SqlCommand cmd4 = new SqlCommand(query4, con);
            SqlDataReader reader4 = cmd4.ExecuteReader();
            while (reader4.Read())
            {
                string query5 = "Select Date1,Stddiv,Count(*) From AbsentPresentReport where Date1 Between '" + fromdate + "' and '" + todate + "' and [StdDiv]='" + reader4[0].ToString() + "' Group By Date1,Stddiv";
                SqlCommand cmd5 = new SqlCommand(query5, con);
                SqlDataReader reader5 = cmd5.ExecuteReader();
                while (reader5.Read())
                {
                    String query6 = "update AbsentPresentReport set abstotal='" + reader5[2].ToString() + "' where Date1='" + Convert.ToDateTime(reader5[0]).ToString("yyyy/MM/dd") + "' and stddiv='" + reader5[1].ToString() + "'";
                    SqlCommand cmd6 = new SqlCommand(query6, con);
                    cmd6.ExecuteNonQuery();
                }

            }
            reader4.Close();

            string query7 = "Select Distinct sm.[Shiftname],Count(*) From staffmaster as sm where sm.[Shiftname] IN (Select Distinct stddiv From AbsentPresentReport) Group By sm.[Shiftname];";
            SqlCommand cmd7 = new SqlCommand(query7, con);
            SqlDataReader reader7 = cmd7.ExecuteReader();
            while (reader7.Read())
            {
                string query8 = "update AbsentPresentReport set classtotal='" + reader7[1].ToString() + "' where [Stddiv]='" + reader7[0].ToString() + "';";
                SqlCommand cmd8 = new SqlCommand(query8, con);
                cmd8.ExecuteNonQuery();
            }
            reader7.Close();

            string query2 = "Select ar.[CardId],ar.[Fullname],ar.[StdDiv],Convert(int,ar.[Rollno]) as [Rollno],sm.[SchoolName],sm.[Address],ar.[Date1] as [Date],ar.[InTime],sm.[logopath],ar.[abstotal],ar.[classtotal] From AbsentPresentReport ar,SchoolMaster sm Order By [Rollno] ASC";
            SqlCommand cmd2 = new SqlCommand(query2, con);
            SqlDataReader reader2 = cmd2.ExecuteReader();
            reader2.Close();
            SqlDataAdapter adap = new SqlDataAdapter();
            adap.SelectCommand = cmd2;
            absent ab = new absent();
            adap.Fill(ab);
            con.Close();
            return ab.Tables[1];
        }

        public StaffMonthlyReportViewModel GetMonthlyStaffReportDataSet(string shift, string stuname, string month, string year, string fromdate, string todate)
        {
            DataTable dbtable = new DataTable();
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query1 = "DELETE FROM PUPILREGISTER;";
            string query = "";
            SqlCommand cmd1 = new SqlCommand(query1, con);
            cmd1.ExecuteNonQuery();
            if (string.IsNullOrEmpty(shift))
            {
                query = "select [shiftname] From shiftmaster where shiftname <>'ALL';";
            }
            else
            {
                query = "select [shiftname] From shiftmaster where shiftname='" + shift + "'";
            }
            SqlDataAdapter adap = new SqlDataAdapter(query, con);
            adap.Fill(dbtable);
            if (dbtable.Rows.Count > 0)
            {
                foreach (DataRow row in dbtable.Rows)
                {
                    shift = row[0].ToString();
                    UpdateStaffRegister(shift, month, year, fromdate, todate, con);
                }
            }
            var model = GetMonthlyReportDetails(shift, month, year, con);
            con.Close();
            return model;
        }

        public DataTable GetConsolidatedStaffReportDataSet(int day, string shift, string stuname, string from, string to)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            var consol = new List<ConsolidatedStaffViewModel>();
            string query5 = "Delete From Consolidatedstaff;";
            SqlCommand cmd5 = new SqlCommand(query5, con);
            cmd5.ExecuteNonQuery();
            string query = "";
            SqlCommand cmd = null;
            if (string.IsNullOrEmpty(shift))
            {
                query = "Select [fname],[shiftname],[cardid] From staffmaster;";
                cmd = new SqlCommand(query, con);
            }
            else
            {
                query = "Select [fname],[shiftname],[cardid] From staffmaster where SHIFTNAME=@shiftname;";
                cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@shiftname", shift);
            }

            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var cs = new ConsolidatedStaffViewModel();
                cs.staffname = reader[0].ToString();
                cs.shiftname = reader[1].ToString();
                cs.cardid = reader[2].ToString();
                string query2 = "Select COUNT( Distinct Date1) From attendanceEntry where Shiftname=@shiftname and isStudent='0' and [Date1] Between @from And @to ;";
                SqlCommand cmd2 = new SqlCommand(query2, con);
                cmd2.Parameters.AddWithValue("@shiftname", cs.shiftname);
                cmd2.Parameters.AddWithValue("@from", from);
                cmd2.Parameters.AddWithValue("@to", to);
                SqlDataReader reader2 = cmd2.ExecuteReader();
                cs.workingdays = "0";
                while (reader2.Read())
                {
                    cs.workingdays = reader2[0].ToString();
                }
                reader2.Close();
                cmd2.Dispose();
                query2 = "Select Count(Distinct Date1) from attendanceEntry where Shiftname=@shiftname and CardID=@cardid and isStudent='0' and att_status='A' and [Date1] Between @from And @to";
                cmd2 = new SqlCommand(query2, con);
                cmd2.Parameters.AddWithValue("@shiftname", cs.shiftname);
                cmd2.Parameters.AddWithValue("@cardid", cs.cardid);
                cmd2.Parameters.AddWithValue("@from", from);
                cmd2.Parameters.AddWithValue("@to", to);
                reader2 = cmd2.ExecuteReader();
                cs.absent = "0";
                while (reader2.Read())
                {
                    cs.absent = reader2[0].ToString();
                }
                reader2.Close();
                cmd2.Dispose();

                string query4 = "SELECT Count(Distinct ae.Date1) as cnt" +
                                " FROM SHIFTMASTER AS SM,ATTENDANCEENTRY AS AE INNER JOIN STAFFMASTER STM ON AE.[CARDID]=STM.[CARDID]" +
                                " WHERE AE.[ISPRESENT]=1 AND AE.[ISSTUDENT]=0 AND AE.[SHIFTNAME]=SM.[SHIFTNAME]" +
                                " GROUP BY STM.[CARDID],STM.[EMPCODE],AE.[DATE1],STM.[FNAME],AE.[SHIFTNAME],sm.[StartTime],sm.[GraceInTime],sm.[Endtime],ae.[CardID]" +
                                " Having min(AE.[INTIME])>SM.[GRACEINTIME] AND min(AE.[INTIME])<=SM.[EndTime] AND AE.[SHIFTNAME]=@shift AND AE.[DATE1] Between @from And @to and ae.[CardID]=@cardid;";

                SqlCommand cmd4 = new SqlCommand(query4, con);
                cmd4.Parameters.AddWithValue("@shift", cs.shiftname);
                cmd4.Parameters.AddWithValue("@from", from);
                cmd4.Parameters.AddWithValue("@to", to);
                cmd4.Parameters.AddWithValue("@cardid", cs.cardid);
                SqlDataReader reader4 = cmd4.ExecuteReader();
                cs.latedays = "0";
                int late = 0;
                while (reader4.Read())
                {
                    late = late + Convert.ToInt32(reader4[0]);
                }
                cs.latedays = late.ToString();
                reader4.Close();

                query4 = "Select Count(Distinct Date1)" +
                         " From AttendanceEntry as ae Inner Join staffmaster as sm on ae.[CardID]=sm.[CARDID]" +
                        " where  ae.[date1] Between @from and @to And sm.SHIFTNAME=@shift and ae.att_status='P' and isStudent=0 and sm.[Cardid]=@cardid" +
                        " Group By sm.EMPCODE,sm.fname,sm.SHIFTNAME;";
                cmd4 = new SqlCommand(query4, con);
                cmd4.Parameters.AddWithValue("@from", from);
                cmd4.Parameters.AddWithValue("@to", to);
                cmd4.Parameters.AddWithValue("@shift", cs.shiftname);
                cmd4.Parameters.AddWithValue("@cardid", cs.cardid);
                reader4 = cmd4.ExecuteReader();
                cs.present = "0";
                while (reader4.Read())
                {
                    cs.present = reader4[0].ToString();
                }
                reader4.Close();
                int latedays = 0;
                latedays = Convert.ToInt32(cs.latedays);
                int calabsent = 0;
                if (day == 0)
                {
                    calabsent = Convert.ToInt32(cs.absent);
                }
                else
                {
                    calabsent = latedays / day;
                    calabsent = Convert.ToInt32(cs.absent) + calabsent;
                }
                cs.calculatedabsent = calabsent.ToString();
                int calabs = 0;
                calabs = Convert.ToInt32(cs.calculatedabsent);
                int earned = 0;
                earned = Convert.ToInt32(cs.workingdays) - calabs;
                cs.earneddays = earned.ToString();
                cs.fromdate = from;
                cs.todate = to;
                consol.Add(cs);
            }


            foreach (var c in consol)
            {
                String query3 = "insert into Consolidatedstaff([Shiftname],[Staffname],[Cardid],[Workingday],[absent],[latedays],[earneddays],[calculatedabsent],[fromdate],[todate],[present]) " +
                    "values(@shift,@staff,@cardid,@working,@absent,@latedays,@earned,@calabs,@from,@to,@present);";
                SqlCommand cmd3 = new SqlCommand(query3, con);
                cmd3.Parameters.AddWithValue("@shift", c.shiftname);
                cmd3.Parameters.AddWithValue("@staff", c.staffname);
                cmd3.Parameters.AddWithValue("@cardid", c.cardid);
                cmd3.Parameters.AddWithValue("@working", c.workingdays);
                cmd3.Parameters.AddWithValue("@absent", c.absent);
                cmd3.Parameters.AddWithValue("@latedays", c.latedays);
                cmd3.Parameters.AddWithValue("@earned", c.earneddays);
                cmd3.Parameters.AddWithValue("@calabs", c.calculatedabsent);
                cmd3.Parameters.AddWithValue("@from", c.fromdate);
                cmd3.Parameters.AddWithValue("@to", c.todate);
                cmd3.Parameters.AddWithValue("@present", c.present);
                cmd3.ExecuteNonQuery();
            }

            String query6 = "Select cs.[Shiftname],cs.[Staffname],cs.[Cardid],cs.[Workingday],cs.[absent],cs.[latedays],cs.[calculatedabsent],cs.[earneddays],cs.[fromdate],cs.[todate],cs.[present],sm.[Schoolname],sm.[address],sm.[logopath] From ConsolidatedStaff as cs,SchoolMaster as sm;";
            SqlCommand cmd6 = new SqlCommand(query6, con);
            SqlDataAdapter adap = new SqlDataAdapter();
            adap.SelectCommand = cmd6;
            consolidatedstaff css = new consolidatedstaff();
            adap.Fill(css);
            con.Close();
            return css.Tables[1];
        }

        public DataTable GetMonthlyInOutStaffReportDataSet(string shiftname, string staffname, string month, string fromdate, string todate)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            Monthlyinoutds monthinoutds = new Monthlyinoutds();
            List<StudentViewModel> liststud = new List<StudentViewModel>();
            string query = "";

            if (string.IsNullOrEmpty(shiftname) && string.IsNullOrEmpty(staffname))
            {
                query = "Select stf.Empcode,stf.Fname,stf.[cardid],stf.[SHIFTNAME] +' ('+shm.StartTime+' - '+shm.EndTime+')' as ShiftName " +
                                "From staffmaster stf Inner Join ShiftMaster shm on stf.SHIFTNAME=shm.ShiftName;";

            }
            else if (string.IsNullOrEmpty(staffname))
            {
                query = "Select stf.Empcode,stf.Fname,stf.[cardid],stf.[SHIFTNAME] +' ('+shm.StartTime+' - '+shm.EndTime+')' as ShiftName " +
                                "From staffmaster stf Inner Join ShiftMaster shm on stf.SHIFTNAME=shm.ShiftName " +
                                "where stf.SHIFTNAME='" + shiftname + "'";
            }
            else
            {
                query = "Select stf.Empcode,stf.Fname,stf.[cardid],stf.[SHIFTNAME] +' ('+shm.StartTime+' - '+shm.EndTime+')' as ShiftName " +
                                "From staffmaster stf Inner Join ShiftMaster shm on stf.SHIFTNAME=shm.ShiftName " +
                                "where stf.SHIFTNAME='" + shiftname + "' and stf.Fname='" + staffname + "';";
            }

            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                liststud.Add(new StudentViewModel()
                {
                    rollno = reader[0].ToString(),
                    studentname = reader[1].ToString(),
                    cardid = reader[2].ToString(),
                    shiftname = reader[3].ToString(),
                    month = month
                });
            }
            reader.Close();

            foreach (var stud in liststud)
            {
                stud.intimedetails = new List<AttendanceDateDetailViewModel>();
                stud.outtimedetails = new List<AttendanceDateDetailViewModel>();
                var intimedate = new AttendanceDateDetailViewModel();
                var outtimedate = new AttendanceDateDetailViewModel();
                foreach (DateTime day in EachDay(Convert.ToDateTime(fromdate), Convert.ToDateTime(todate)))
                {
                    stud.intype = "Intime";
                    intimedate = new AttendanceDateDetailViewModel();
                    intimedate.date = day.Date.ToString("dd/MM/yyyy");
                    query = "Select [InTime] From AttendanceEntry where Date1='" + day.Date.ToString("yyyy/MM/dd") + "' and CardID='" + stud.cardid + "' and isstudent=0 order by [InTime] ASC;";
                    cmd = new SqlCommand(query, con);
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            intimedate.time = reader[0].ToString();
                            break;
                        }
                    }
                    else
                    {
                        intimedate.time = "-";
                    }
                    stud.intimedetails.Add(intimedate);
                    //outpunch
                    int j = 0;
                    stud.outtype = "OutTime";
                    outtimedate = new AttendanceDateDetailViewModel();
                    outtimedate.date = day.Date.ToString("dd/MM/yyyy");
                    query = "Select [InTime] From AttendanceEntry where Date1='" + day.Date.ToString("yyyy/MM/dd") + "' and CardID='" + stud.cardid + "' and isstudent=0 order by [InTime] ASC;";
                    cmd = new SqlCommand(query, con);
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            outtimedate.time = reader[0].ToString();
                            j = j + 1;
                        }
                    }
                    else
                    {
                        outtimedate.time = "-";
                    }
                    if (j == 1)
                    {
                        outtimedate.time = "-";
                    }
                    stud.outtimedetails.Add(outtimedate);
                }
                if (stud.intimedetails.Count != 31)
                {
                    int k = 31 - stud.intimedetails.Count;
                    for (int i = 0; i < k; i++)
                    {
                        stud.intimedetails.Add(new AttendanceDateDetailViewModel() { date = "", time = "-" });
                    }
                }
                if (stud.outtimedetails.Count != 31)
                {
                    int k = 31 - stud.outtimedetails.Count;
                    for (int i = 0; i < k; i++)
                    {
                        stud.outtimedetails.Add(new AttendanceDateDetailViewModel() { date = "", time = "-" });
                    }

                }
                monthinoutds.Tables[0].Rows.Add(stud.rollno, stud.studentname, stud.std, stud.div, stud.shiftname, stud.month, stud.intimedetails[0].time, stud.intimedetails[1].time, stud.intimedetails[2].time, stud.intimedetails[3].time, stud.intimedetails[4].time, stud.intimedetails[5].time, stud.intimedetails[6].time, stud.intimedetails[7].time, stud.intimedetails[8].time, stud.intimedetails[9].time, stud.intimedetails[10].time, stud.intimedetails[11].time, stud.intimedetails[12].time, stud.intimedetails[13].time, stud.intimedetails[14].time, stud.intimedetails[15].time, stud.intimedetails[16].time, stud.intimedetails[17].time, stud.intimedetails[18].time, stud.intimedetails[19].time, stud.intimedetails[20].time, stud.intimedetails[21].time, stud.intimedetails[22].time, stud.intimedetails[23].time, stud.intimedetails[24].time, stud.intimedetails[25].time, stud.intimedetails[26].time, stud.intimedetails[27].time, stud.intimedetails[28].time, stud.intimedetails[29].time, stud.intimedetails[30].time, stud.intype);
                monthinoutds.Tables[0].Rows.Add(stud.rollno, stud.studentname, stud.std, stud.div, stud.shiftname, stud.month, stud.outtimedetails[0].time, stud.outtimedetails[1].time, stud.outtimedetails[2].time, stud.outtimedetails[3].time, stud.outtimedetails[4].time, stud.outtimedetails[5].time, stud.outtimedetails[6].time, stud.outtimedetails[7].time, stud.outtimedetails[8].time, stud.outtimedetails[9].time, stud.outtimedetails[10].time, stud.outtimedetails[11].time, stud.outtimedetails[12].time, stud.outtimedetails[13].time, stud.outtimedetails[14].time, stud.outtimedetails[15].time, stud.outtimedetails[16].time, stud.outtimedetails[17].time, stud.outtimedetails[18].time, stud.outtimedetails[19].time, stud.outtimedetails[20].time, stud.outtimedetails[21].time, stud.outtimedetails[22].time, stud.outtimedetails[23].time, stud.outtimedetails[24].time, stud.outtimedetails[25].time, stud.outtimedetails[26].time, stud.outtimedetails[27].time, stud.outtimedetails[28].time, stud.outtimedetails[29].time, stud.outtimedetails[30].time, stud.outtype);
            }
            con.Close();
            return monthinoutds.Tables[0];
        }

        private void UpdateStaffRegister(string shift, string month, string year, string fromdate, string todate, SqlConnection con)
        {
            string query = "INSERT INTO PUPILREGISTER([CARDID],[ROLLNO],[DOB],[AGE],[FULLNAME],[GENDER],[ID])" +
                    " SELECT DISTINCT SM.[CARDID],SM.[EMPCODE] as ROLLNO,SM.[DOB],Cast(DATEDIFF(YEAR,SM.[DOB],GETDATE()) as varchar)+'-'+Cast((DateDiff(MONTH,DOB,GETDATE())-(DateDiff(YEAR,DOB,GETDATE())*12)) as varchar) AS [AGE],SM.[FNAME] as FULLNAME,SM.[GENDER],SM.[shiftname] as [ID]" +
                    " FROM STAFFMASTER AS SM INNER JOIN ATTENDANCEENTRY AS AE ON SM.[CARDID]=AE.[CARDID]" +
                    " WHERE AE.[DATE1] BETWEEN '" + fromdate + "' AND '" + todate + "' AND" +
                    " AE.[ISSTUDENT]=0 AND AE.[SHIFTNAME]='" + shift + "';";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();

            string query7 = "Update PupilRegister set [01]='H',[02]='H',[03]='H',[04]='H',[05]='H',[06]='H',[07]='H',[08]='H',[09]='H',[10]='H'," +
                "[11]='H',[12]='H',[13]='H',[14]='H',[15]='H',[16]='H',[17]='H',[18]='H',[19]='H',[20]='H',[21]='H',[22]='H',[23]='H',[24]='H',[25]='H',[26]='H',[27]='H',[28]='H',[29]='H'," +
                "[30]='H',[31]='H',[Pre]='0',[Abs]='0' where [ID]='" + shift + "' ;";
            SqlCommand cmd7 = new SqlCommand(query7, con);
            cmd7.ExecuteNonQuery();

            string query2 = "";
            query2 = "SELECT [CARDID] FROM PUPILREGISTER where [ID]='" + shift + "';";
            SqlCommand cmd2 = new SqlCommand(query2, con);
            SqlDataReader reader2 = cmd2.ExecuteReader();
            while (reader2.Read())
            {
                String query3 = "";
                query3 = "SELECT Distinct [Date1],[att_status] FROM ATTENDANCEENTRY " +
                    "WHERE [CARDID]='" + reader2[0].ToString() + "' AND [ISSTUDENT]=0 AND [DATE1] BETWEEN '" + fromdate + "' AND '" + todate + "' AND " +
                    "[SHIFTNAME]='" + shift + "'";
                SqlCommand cmd3 = new SqlCommand(query3, con);
                SqlDataReader reader3 = cmd3.ExecuteReader();
                int present = 1;
                int absent = 1;
                while (reader3.Read())
                {
                    String query4 = "";
                    if (reader3[1].ToString() == "P")
                    {
                        String cardid = reader2[0].ToString();
                        String day = Convert.ToDateTime(reader3[0]).ToString("dd");
                        query4 = "UPDATE PUPILREGISTER SET [" + day + "]='P',[Pre]='" + present.ToString() + "' WHERE [CARDID]='" + cardid + "' and [ID]='" + shift + "';";
                        SqlCommand cmd4 = new SqlCommand(query4, con);
                        cmd4.ExecuteNonQuery();
                        present = present + 1;

                    }
                    else if (reader3[1].ToString() == "A")
                    {
                        String cardid = reader2[0].ToString();
                        String day = Convert.ToDateTime(reader3[0]).ToString("dd");
                        query4 = "UPDATE PUPILREGISTER SET [" + day + "]='A',[Abs]='" + absent.ToString() + "' WHERE [CARDID]='" + cardid + "' and [ID]='" + shift + "';";
                        SqlCommand cmd4 = new SqlCommand(query4, con);
                        cmd4.ExecuteNonQuery();
                        absent = absent + 1;
                    }
                }
            }
        }

        private StaffMonthlyReportViewModel GetMonthlyReportDetails(string shift, string month, string year, SqlConnection con)
        {
            int count = 0;
            MonthlyRegister mr = new MonthlyRegister();
            string query5 = "Select Convert(int,pr.[Rollno]) as [Rollno],pr.[Grno],Convert(varchar(10),Cast(pr.[Dob] as Date),103) as Dob,pr.[Age],pr.[fullname],pr.[01],pr.[02],pr.[03],pr.[04],pr.[05],pr.[06],pr.[07],pr.[08],pr.[09],pr.[10]," +
                           "pr.[11],pr.[12],pr.[13],pr.[14],pr.[15],pr.[16],pr.[17],pr.[18],pr.[19],pr.[20],pr.[21],pr.[22],pr.[23],pr.[24],pr.[25],pr.[26],pr.[27],pr.[28],pr.[29]," +
                            "pr.[30],pr.[31],pr.[Pre],pr.[Abs],sm.[SchoolName],sm.[Address],sm.[logopath],pr.[ID] +' ('+shm.StartTime+' - '+shm.EndTime+')' as [ID] " +
                            "From PupilRegister pr Inner Join ShiftMaster shm on pr.id=shm.ShiftName,SchoolMaster sm " +
                            "Order By [Rollno]";

            SqlCommand cmd5 = new SqlCommand(query5, con);
            SqlDataReader reader5 = cmd5.ExecuteReader();
            reader5.Close();
            SqlDataAdapter adap = new SqlDataAdapter();
            adap.SelectCommand = cmd5;
            adap.Fill(mr);
            count = mr.Tables[1].Rows.Count;
            string stddiv = shift;
            string month2 = month + "-" + year;
            return new StaffMonthlyReportViewModel { table = mr.Tables[1], std = stddiv, month = month2, strength = count.ToString() };
        }

        private IEnumerable<DateTime> EachDay(DateTime fromdate, DateTime todate)
        {
            for (var day = fromdate.Date; day.Date <= todate.Date; day = day.AddDays(1))
                yield return day;
        }
    }
}
