using Microsoft.Data.SqlClient;
using SMS.DAL.Interfaces;
using SMS.DataTransfer.Models;
using SMS.DataTransfer.Models.DataSetXsds.Students;
using SMS.Models.Lookups;
using SMS.Models.ViewModels.Attendance;
using SMS.Models.ViewModels.Student;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SMS.DAL
{
    public class StudentAttendanceReportDBService : BaseDBService, IStudentAttendanceReportDBService
    {
        public void GetStudentInOutFirstDataset(bool first, string shiftname, string std, string div, string academicyear,
            string datevall, ref Inoutds inoutds)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query = string.Empty;
            if (first == true)
            {
                query = "select Top 50 Cast(ROLLNO as int) as Rollno,cardid " +
                        "from studentmaster where std='" + std + "' and div='" + div + "' and academicyear='" + academicyear + "' " +
                        "order by Cast(ROLLNO as int) asc";
            }
            else
            {
                query = "SELECT Cast(ROLLNO as int) as Rollno,cardid " +
                        "FROM studentmaster where std='" + std + "' and div='" + div + "' and academicyear='" + academicyear + "' " +
                        "ORDER BY Cast(ROLLNO as int) asc " +
                        "OFFSET (50) ROWS FETCH NEXT (51) ROWS ONLY";
            }
            var cmd = new SqlCommand(query, con);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var rollno = string.Empty;
                var fullname = string.Empty;
                var attstatus = string.Empty;
                var inpunch = string.Empty;
                var outpunch = string.Empty;
                DateTime dt = DateTime.ParseExact(datevall, "dd/MM/yyyy", CultureInfo.InvariantCulture);

                // now convert to string in "yyyy/MM/dd" format
                string dateval = dt.ToString("yyyy/MM/dd");


                query = "Select [ROLLNO],[fullname],min([InTime]),[att_status] From View_Studentmaster_attendanceentry where std='" + std + "' and div='" + div + "' and Date1='" + dateval + "' and cardid='" + reader[1].ToString() + "' Group By date1,std,div,rollno,fullname,cardid,att_status;";
                cmd = new SqlCommand(query, con);
                SqlDataReader reader2 = cmd.ExecuteReader();
                while (reader2.Read())
                {
                    rollno = reader2[0].ToString();
                    fullname = reader2[1].ToString();
                    inpunch = reader2[2].ToString();
                    attstatus = reader2[3].ToString();
                }
                reader2.Close();




                   query = "Select [ROLLNO],[fullname],max([InTime]),[att_status] From View_Studentmaster_attendanceentry where std='" + std + "' and div='" + div + "' and Date1='" + dateval + "' and cardid='" + reader[1].ToString() + "' Group By date1,std,div,rollno,fullname,cardid,att_status;";

                cmd = new SqlCommand(query, con);
                reader2 = cmd.ExecuteReader();

                while (reader2.Read())
                {
                    rollno = reader2[0].ToString();
                    fullname = reader2[1].ToString();
                    outpunch = reader2[2].ToString();
                    attstatus = reader2[3].ToString();
                }
                reader2.Close();



                var count = 0;
                query = "Select Count(*) From shiftmaster where shiftname='" + shiftname + "' and Endtime <='" + outpunch + "';";
                cmd = new SqlCommand(query, con);
                reader2 = cmd.ExecuteReader();
                while (reader2.Read())
                {
                    count = Convert.ToInt32(reader2[0]);
                }
                reader2.Close();
                if (count == 0)
                {
                    outpunch = "";
                }
                if (!string.IsNullOrEmpty(rollno) && !string.IsNullOrEmpty(fullname))
                    inoutds.Tables[0].Rows.Add(rollno, fullname, inpunch, outpunch, attstatus);
            }
            reader.Close();
            con.Close();
        }

        public DataTable GetStudentDayBookDataSet(string Shift, string datee)
        {
            List<string> stdlist = new List<string>();
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query12 = "Delete From DayBook;";
            SqlCommand cmd12 = new SqlCommand(query12, con);
            cmd12.ExecuteNonQuery();
            string query = "";
            DateTime dt = DateTime.ParseExact(datee, "dd/MM/yyyy", CultureInfo.InvariantCulture);

            // now convert to string in "yyyy/MM/dd" format
            string date = dt.ToString("yyyy/MM/dd");
            SqlCommand cmd = null;
            if (string.IsNullOrEmpty(Shift))
            {
                query = "Select Distinct [StdDiv] From AttendanceEntry Order By [StdDiv] ASC;";
                cmd = new SqlCommand(query, con);
            }
            else
            {
                query = "Select Distinct [StdDiv] From AttendanceEntry where [Shiftname]=@shift Order By [StdDiv] ASC;";
                cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@shift", Shift);
            }
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                stdlist.Add(reader[0].ToString());
            }
            int count = stdlist.Count;
            reader.Close();
            for (int i = 0; i < stdlist.Count; i++)
            {
                string stddiv = stdlist[i];
                if (stddiv == "NONE-NONE")
                {
                }
                else
                {
                    int totalStud = 0;
                    int presentstud = 0;
                    int absentstud = 0;
                    string query3 = "Select Count(Distinct [CardId]) From AttendanceEntry where [Date1]='" + date + "' and [StdDiv]='" + stddiv + "' and [att_status]='P' and [isStudent]=1";
                    SqlCommand cmd3 = new SqlCommand(query3, con);
                    SqlDataReader reader3 = cmd3.ExecuteReader();
                    while (reader3.Read())
                    {
                        presentstud = Convert.ToInt32(reader3[0]);

                    }
                    reader3.Close();
                    string query4 = "Select Count(Distinct [CardId]) From AttendanceEntry where [Date1]='" + date + "' and [StdDiv]='" + stddiv + "' and [att_status]='A' and [isStudent]=1";
                    SqlCommand cmd4 = new SqlCommand(query4, con);
                    SqlDataReader reader4 = cmd4.ExecuteReader();
                    while (reader4.Read())
                    {
                        absentstud = Convert.ToInt32(reader4[0]);
                    }
                    reader4.Close();
                    totalStud = presentstud + absentstud;
                    int percentatt = 0;
                    if (totalStud == 0 || presentstud == 0)
                    {
                        percentatt = 0;
                    }
                    else
                    {
                        percentatt = (presentstud * 100) / totalStud;
                    }
                    string query5 = "insert into DayBook([Date11],[StdDiv],[present],[absent],[total1],[percentageatt]) values('" + date + "','" + stddiv + "','" + presentstud.ToString() + "','" + absentstud.ToString() + "','" + totalStud.ToString() + "','" + percentatt.ToString() + "');";
                    SqlCommand cmd5 = new SqlCommand(query5, con);
                    cmd5.ExecuteNonQuery();
                    int reportVal = 0;
                    reportVal = reportVal + 1;
                }
            }
            StudentDayBook daybook = new StudentDayBook();
            string query11 = "Select sm.[SchoolName],sm.[address],Convert(nvarchar(10),dbr.[Date11]) as [Date1],dbr.[StdDiv] as [Std/Div],dbr.[present],dbr.[absent],dbr.[total1] as [total],dbr.[percentageatt] as [attendance],sm.[logopath] From DayBook dbr,SchoolMaster sm";
            SqlCommand cmd11 = new SqlCommand(query11, con);
            SqlDataAdapter adap = new SqlDataAdapter();
            adap.SelectCommand = cmd11;
            adap.Fill(daybook);
            con.Close();
            return daybook.Tables[1];
        }

        private IEnumerable<DateTime> EachDay(DateTime fromdate, DateTime todate)
        {
            for (var day = fromdate.Date; day.Date <= todate.Date; day = day.AddDays(1))
                yield return day;
        }

        public StudentAttendanceWeeklyReportViewModel GetStudentWeeklyReportDataSet(string shift, string fromdatee, string todatee)
        {
            var model = new StudentAttendanceWeeklyReportViewModel();
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            DataTable totalStudents = new DataTable();
            DataTable AttendanceTable = new DataTable();
            WeeklyDs wds = new WeeklyDs();
            // change here fromdate and to date beacuse in table it in yyyy/mm/dd format
            DateTime fromDateParsed = DateTime.ParseExact(fromdatee, "dd/MM/yyyy", null);
            DateTime toDateParsed = DateTime.ParseExact(todatee, "dd/MM/yyyy", null);

            // Format safely for SQL Server
            string fromdate = fromDateParsed.ToString("yyyy/MM/dd");
            string todate = toDateParsed.ToString("yyyy/MM/dd");
            var query = "";
            var schoolname = "";
            var address = "";
            var fromdate1 = "";
            var todate1 = "";
            string[] dates = new string[7];
            SqlCommand cmd = null;
            if (string.IsNullOrEmpty(shift))
            {
                query = "select std,div,count(*) as [totalstud] from studentmaster  Group by std,div Order by std,div;";
                cmd = new SqlCommand(query, con);
            }
            else
            {
                query = "select std,div,count(*) as [totalstud] from studentmaster where [Shiftname]='" + shift + "'  Group by std,div Order by std,div;";
                cmd = new SqlCommand(query, con);

            }
            cmd = new SqlCommand(query, con);
            SqlDataAdapter adap = new SqlDataAdapter(cmd);
            adap.Fill(totalStudents);
            query = "select Date1,std,div,att_status,count(Distinct cardid) as [totalcount] " +
                    "from AttendanceEntry " +
                    "where Date1 Between '" + fromdate + "' and '" + todate + "' and [isStudent]=1 " +
                    "Group by Date1,std,div,att_status " +
                    "order by Date1,std,div";
           

            cmd = new SqlCommand(query, con);
            adap = new SqlDataAdapter(cmd);
            adap.Fill(AttendanceTable);
            foreach (DataRow ro in totalStudents.Rows)
            {
                string std = "", div = "";
                int totalStud = Convert.ToInt32(ro["totalstud"]);
                std = ro["std"].ToString();
                div = ro["div"].ToString();
                int j = 1;
                model.std = std;
                model.div = div;
                foreach (DateTime day in EachDay(DateTime.Parse(fromdate), DateTime.Parse(todate)))
                {
                    string weekday = day.DayOfWeek.ToString();
                    if (j == 1)
                    {
                        fromdate1 = day.ToString(DateFormat_Lookup.IST);
                    }
                    int presentstud = 0, absentstud = 0, percentatt = 0;
                    var presentdatarow = AttendanceTable.AsEnumerable().Where(x => x.Field<string>("Date1").Equals(day.ToString("yyyy/MM/dd")) && x.Field<string>("std").Equals(std) && x.Field<string>("div").Equals(div) && x.Field<string>("att_status").Equals("P")).FirstOrDefault();
                    //var presentdatarow = AttendanceTable.AsEnumerable().Where(x => x.Field<string>("Date1").Equals(day.ToString("dd/MM/yyyy")) && x.Field<string>("std").Equals(std) && x.Field<string>("div").Equals(div) && x.Field<string>("att_status").Equals("P")).FirstOrDefault();

                    if (presentdatarow != null)
                    {
                        presentstud = Convert.ToInt32(presentdatarow["totalcount"]);
                    }
                     var absentdatarow = AttendanceTable.AsEnumerable().Where(x => x.Field<string>("Date1").Equals(day.ToString("yyyy/MM/dd")) && x.Field<string>("std").Equals(std) && x.Field<string>("div").Equals(div) && x.Field<string>("att_status").Equals("A")).FirstOrDefault();
                   // var absentdatarow = AttendanceTable.AsEnumerable().Where(x => x.Field<string>("Date1").Equals(day.ToString("yyyy/MM/dd")) && x.Field<string>("std").Equals(std) && x.Field<string>("div").Equals(div) && x.Field<string>("att_status").Equals("A")).FirstOrDefault();
                    if (absentdatarow != null)
                    {
                        absentstud = Convert.ToInt32(absentdatarow["totalcount"]);
                    }
                    if (totalStud == 0 || presentstud == 0)
                    {
                        percentatt = 0;
                    }
                    else
                    {
                        percentatt = (presentstud * 100) / totalStud;
                    }
                    switch (j)
                    {
                        case 1:
                            dates[0] = day.ToString(DateFormat_Lookup.IST) + " " + weekday;
                            model.day1 = percentatt.ToString("00") + " %"; j = j + 1;
                            break;
                        case 2:
                            dates[1] = day.ToString("dd/MM/yyyy") + " " + weekday;
                            model.day2 = percentatt.ToString("00") + " %"; j = j + 1;
                            break;
                        case 3:
                            dates[2] = day.ToString("dd/MM/yyyy") + " " + weekday;
                            model.day3 = percentatt.ToString("00") + " %"; j = j + 1;
                            break;
                        case 4:
                            dates[3] = day.ToString("dd/MM/yyyy") + " " + weekday;
                            model.day4 = percentatt.ToString("00") + " %"; j = j + 1;
                            break;
                        case 5:
                            dates[4] = day.ToString("dd/MM/yyyy") + " " + weekday;
                            model.day5 = percentatt.ToString("00") + " %"; j = j + 1;
                            break;
                        case 6:
                            dates[5] = day.ToString("dd/MM/yyyy") + " " + weekday;
                            model.day6 = percentatt.ToString("00") + " %"; j = j + 1;
                            break;
                        case 7:
                            dates[6] = day.ToString("dd/MM/yyyy") + " " + weekday;
                            model.day7 = percentatt.ToString("00") + " %"; j = j + 1;
                            break;
                    }
                    if (j > 7)
                    {
                        todate1 = day.ToString("dd/MM/yyyy");
                        wds.Tables[0].Rows.Add(model.std + " " + model.div, model.day1, model.day2, model.day3, model.day4, model.day5, model.day6, model.day7);
                        break;
                    }
                }
            }
            con.Close();
            model.dataTable = wds.Tables[0];
            model.dates = dates;
            return model;
        }

        public DataTable GetStudentEducationalReportDataSet(string shiftname, string datee)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query6 = "Delete From Edureport;";
            SqlCommand cmd6 = new SqlCommand(query6, con);
            cmd6.ExecuteNonQuery();
            string query = "";
            string date = DateTime.Parse(datee).ToString("yyyy/MM/dd");

            if (string.IsNullOrEmpty(shiftname))
            {
                query = "Select Distinct [std],[shiftname] From stddivmapping;";
            }
            else
            {
                query = "Select Distinct [std],[shiftname] From stddivmapping where shiftname='" + shiftname + "';";
            }

            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                if (reader[0].ToString() == "ALL" || reader[0].ToString() == "LEFT")
                {
                }
                else
                {
                    string query2 = "Select Distinct [div] From stddivmapping where std='" + reader[0].ToString() + "' and shiftname='" + reader[1].ToString() + "';";
                    SqlCommand cmd2 = new SqlCommand(query2, con);
                    SqlDataReader reader2 = cmd2.ExecuteReader();
                    while (reader2.Read())
                    {
                        if (reader2[0].ToString() == "ALL")
                        {
                        }
                        else
                        {
                            int count1 = 0;
                            int count2 = 0;
                            int count3 = 0;
                            int count4 = 0;
                            int count5 = 0;
                            int count6 = 0;
                            string query3 = "Select Count(*) From studentmaster where [std]='" + reader[0].ToString() + "' and [div]='" + reader2[0].ToString() + "' and [Gender]='M';";
                            string query4 = "Select Count(*) From studentmaster where [std]='" + reader[0].ToString() + "' and [div]='" + reader2[0].ToString() + "' and [Gender]='F';";
                            string query7 = "Select Count(DISTINCT [Cardid]) From AttendanceEntry where [Date1]='" + date + "' And [att_Status]='P' And [std]='" + reader[0].ToString() + "' And [Div]='" + reader2[0].ToString() + "' And [Gender]='M';";
                            string query8 = "Select Count(DISTINCT [Cardid]) From AttendanceEntry where [Date1]='" + date + "' And [att_Status]='P' And [std]='" + reader[0].ToString() + "' And [Div]='" + reader2[0].ToString() + "' And [Gender]='F';";
                            string query9 = "Select Count(DISTINCT [Cardid]) From AttendanceEntry where [Date1]='" + date + "' And [att_Status]='A' And [std]='" + reader[0].ToString() + "' And [Div]='" + reader2[0].ToString() + "' And [Gender]='M';";
                            // string query9 = "Select Count(DISTINCT [Cardid]) From AttendanceEntry where [Date1]='" + formattedDate + "' And [att_Status]='A' And [std]='" + reader[0].ToString() + "' And [Div]='" + reader2[0].ToString() + "' And [Gender]='M';";
                            string query10 = "Select Count(DISTINCT [Cardid]) From AttendanceEntry where [Date1]='" + date + "' And [att_Status]='A' And [std]='" + reader[0].ToString() + "' And [Div]='" + reader2[0].ToString() + "' And [Gender]='F';";
                            // string query10 = "Select Count(DISTINCT [Cardid]) From AttendanceEntry where [Date1]='" + formattedDate + "' And [att_Status]='A' And [std]='" + reader[0].ToString() + "' And [Div]='" + reader2[0].ToString() + "' And [Gender]='F';";
                            SqlCommand cmd3 = new SqlCommand(query3, con);
                            SqlCommand cmd4 = new SqlCommand(query4, con);
                            SqlCommand cmd7 = new SqlCommand(query7, con);
                            SqlCommand cmd8 = new SqlCommand(query8, con);
                            SqlCommand cmd9 = new SqlCommand(query9, con);
                            SqlCommand cmd10 = new SqlCommand(query10, con);
                            SqlDataReader reader3 = cmd3.ExecuteReader();
                            while (reader3.Read())
                            {
                                count1 = Convert.ToInt32(reader3[0]);
                            }
                            reader3.Close();
                            SqlDataReader reader4 = cmd4.ExecuteReader();
                            while (reader4.Read())
                            {
                                count2 = Convert.ToInt32(reader4[0]);
                            }
                            reader4.Close();

                            SqlDataReader reader7 = cmd7.ExecuteReader();
                            while (reader7.Read())
                            {
                                count3 = Convert.ToInt32(reader7[0]);
                            }
                            reader7.Close();

                            SqlDataReader reader8 = cmd8.ExecuteReader();
                            while (reader8.Read())
                            {
                                count4 = Convert.ToInt32(reader8[0]);
                            }
                            reader8.Close();
                            SqlDataReader reader9 = cmd9.ExecuteReader();
                            while (reader9.Read())
                            {
                                count5 = Convert.ToInt32(reader9[0]);
                            }
                            reader9.Close();
                            SqlDataReader reader10 = cmd10.ExecuteReader();
                            while (reader10.Read())
                            {
                                count6 = Convert.ToInt32(reader10[0]);
                            }
                            reader10.Close();

                            string query5 = "insert into edureport([stddiv],[regmale],[Regfemale],[TotReg],[PreMale],[Prefemale],[TotPre],[AbsMale],[AbsFemale],[TotAbs],[TotalStu],[date11]) " +
                                "values('" + reader[0].ToString() + "-" + reader2[0].ToString() + "','" + count1.ToString() + "','" + count2.ToString() + "','0','" + count3.ToString() + "','" + count4.ToString() + "','0','" + count5.ToString() + "','" + count6.ToString() + "','0','0','" + date + "');";
                            SqlCommand cmd5 = new SqlCommand(query5, con);
                            cmd5.ExecuteNonQuery();
                        }
                    }
                }
            }

            edureport edr = new edureport();
            string query11 = "Select io.[StdDiv],io.[Regmale] as [regismale],io.[Regfemale] as [regisfemale],io.[Premale] as [presentmale],io.[Prefemale] as [presentfemale],io.[Absmale] as [absentmale],io.[absfemale] as [absentfemale],Convert(nvarchar(10),io.[date11]) as [dateval],sm.[schoolName],sm.[address],sm.[logopath] From Edureport io,SchoolMaster sm";
            SqlCommand cmd11 = new SqlCommand(query11, con);
            SqlDataAdapter adap = new SqlDataAdapter();
            adap.SelectCommand = cmd11;
            adap.Fill(edr);
            con.Close();
            return edr.Tables[1];
        }

        public DataTable GetStudentAbsentReportDataSet(string shift, string std, string div, string stuname,
            string fromdatee, string todatee, string academicyear)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query3 = "Delete from AbsentPresentReport;";
            SqlCommand cmd3 = new SqlCommand(query3, con);
            cmd3.ExecuteNonQuery();
            string query = "";

            // change here fromdate and to date beacuse in table it in yyyy/mm/dd format
            DateTime fromDateParsed = DateTime.ParseExact(fromdatee, "dd/MM/yyyy", null);
            DateTime toDateParsed = DateTime.ParseExact(todatee, "dd/MM/yyyy", null);

            // Format safely for SQL Server
            string fromdate = fromDateParsed.ToString("yyyy/MM/dd");
            string todate = toDateParsed.ToString("yyyy/MM/dd");
            if (string.IsNullOrEmpty(std) && string.IsNullOrEmpty(div) && string.IsNullOrEmpty(stuname))
            {
                query = "insert into AbsentPresentReport([CardID],[Date1],[Rollno],[FullName],[StdDiv],[InTime]) " +
                        " Select DISTINCT sm.Cardid,ae.Date1,sm.Rollno,sm.fullname,sm.[Std]+'-'+sm.[Div] as [StdDiv],min(ae.InTime) as InTime" +
                        " From AttendanceEntry as ae Inner Join studentmaster as sm on ae.[CardID]=sm.[CARDID]" +
                        " where sm.academicyear='" + academicyear + "' and  ae.[date1] Between '" + fromdate + "' and '" + todate + "' And  ae.att_status='A' and ae.[isStudent]=1 and ae.[Shiftname]='" + shift + "'" +
                        " Group By sm.Cardid,ae.Date1,sm.Rollno,sm.fullname,sm.[Std]+'-'+sm.[Div]" +
                        " Order By InTime ASC ;";
            }
            else if (string.IsNullOrEmpty(div) && string.IsNullOrEmpty(stuname))
            {
                query = "insert into AbsentPresentReport([CardID],[Date1],[Rollno],[FullName],[StdDiv],[InTime]) " +
                        " Select DISTINCT sm.Cardid,ae.Date1,sm.Rollno,sm.fullname,sm.[Std]+'-'+sm.[Div] as [StdDiv],min(ae.InTime) as InTime" +
                        " From AttendanceEntry as ae Inner Join studentmaster as sm on ae.[CardID]=sm.[CARDID]" +
                        " where sm.academicyear='" + academicyear + "' and ae.[date1] Between '" + fromdate + "' and '" + todate + "' And sm.STD='" + std + "' and ae.att_status='A' and ae.[isStudent]=1" +
                        " Group By sm.Cardid,ae.Date1,sm.Rollno,sm.fullname,sm.[Std]+'-'+sm.[Div] " +
                        " Order By InTime ASC ;";
            }
            else if (string.IsNullOrEmpty(stuname))
            {
                query = "insert into AbsentPresentReport([CardID],[Date1],[Rollno],[FullName],[StdDiv],[InTime]) " +
                        " Select DISTINCT sm.Cardid,ae.Date1,sm.Rollno,sm.fullname,sm.[Std]+'-'+sm.[Div] as [StdDiv],min(ae.InTime) as InTime" +
                        " From AttendanceEntry as ae Inner Join studentmaster as sm on ae.[CardID]=sm.[CARDID]" +
                        " where sm.academicyear='" + academicyear + "' and ae.[date1] Between '" + fromdate + "' and '" + todate + "' And sm.STD='" + std + "' and sm.DIV='" + div + "' and ae.att_status='A' and ae.[isStudent]=1" +
                        " Group By sm.Cardid,ae.Date1,sm.Rollno,sm.fullname,sm.[Std]+'-'+sm.[Div]" +
                        " Order By InTime ASC ;";
            }
            else
            {
                query = "insert into AbsentPresentReport([CardID],[Date1],[Rollno],[FullName],[StdDiv],[InTime]) " +
                        " Select DISTINCT sm.Cardid,ae.Date1,sm.Rollno,sm.fullname,sm.[Std]+'-'+sm.[Div] as [StdDiv],min(ae.InTime) as InTime" +
                        " From AttendanceEntry as ae Inner Join studentmaster as sm on ae.[CardID]=sm.[CARDID]" +
                        " where sm.academicyear='" + academicyear + "' and ae.[date1] Between '" + fromdate + "' and '" + todate + "' And sm.STD='" + std + "' and sm.DIV='" + div + "' and sm.fullname='" + stuname + "' and ae.att_status='A' and ae.[isStudent]=1" +
                        " Group By sm.Cardid,ae.Date1,sm.Rollno,sm.fullname,sm.[Std]+'-'+sm.[Div]" +
                        " Order By InTime ASC ;";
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
                    string query6 = "update AbsentPresentReport set abstotal='" + reader5[2].ToString() + "' where Date1='" + Convert.ToDateTime(reader5[0]).ToString("yyyy/MM/dd") + "' and stddiv='" + reader5[1].ToString() + "'";
                    SqlCommand cmd6 = new SqlCommand(query6, con);
                    cmd6.ExecuteNonQuery();
                }

            }
            reader4.Close();

            string query7 = "Select Distinct sm.[Std]+'-'+sm.[Div],Count(*) From studentmaster as sm where sm.academicyear='" + academicyear + "' and sm.[Std]+'-'+sm.[Div] IN (Select Distinct stddiv From AbsentPresentReport) Group By sm.[Std]+'-'+sm.[Div];";
            SqlCommand cmd7 = new SqlCommand(query7, con);
            SqlDataReader reader7 = cmd7.ExecuteReader();
            while (reader7.Read())
            {
                string query8 = "update AbsentPresentReport set classtotal='" + reader7[1].ToString() + "' where [Stddiv]='" + reader7[0].ToString() + "';";
                SqlCommand cmd8 = new SqlCommand(query8, con);
                cmd8.ExecuteNonQuery();
            }
            reader7.Close();

            string query2 = "Select ar.[CardId],ar.[Fullname],ar.[StdDiv],ar.[Rollno],sm.[SchoolName],sm.[Address],Convert(varchar(10),Cast(ar.[Date1] as Date),103) as [Date],ar.[InTime],sm.[logopath],ar.[abstotal],ar.[classtotal] From AbsentPresentReport ar,SchoolMaster sm Order By StdDiv,Rollno";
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

        public DataTable GetStudentLateReportDataSet(string shift, string std, string div, string name, string fromdatee, string todate)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query = "Delete From InOutReport";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();

            // change here fromdate and to date beacuse in table it in yyyy/mm/dd format
            DateTime fromDateParsed = DateTime.ParseExact(fromdatee, "dd/MM/yyyy", null);
            //   DateTime toDateParsed = DateTime.ParseExact(todatee, "dd/MM/yyyy", null);

            // Format safely for SQL Server
            string fromdate = fromDateParsed.ToString("yyyy/MM/dd");
            //  string todate = toDateParsed.ToString("yyyy/MM/dd");

            string query2 = "";
            if (string.IsNullOrEmpty(shift) && string.IsNullOrEmpty(std) && string.IsNullOrEmpty(div) && string.IsNullOrEmpty(name))
            {
                query2 = "INSERT INTO INOUTREPORT([CARDID],[SRNO],[INOUTDATE],[FULLNAME],[STD],[DIV])" +
                  " SELECT STM.[CARDID],STM.[ROLLNO] AS SRNO,AE.[DATE1]AS INOUTDATE,STM.[FULLNAME],STM.[STD],STM.[DIV]" +
                  " FROM SHIFTMASTER AS SM,ATTENDANCEENTRY AS AE INNER JOIN STUDENTMASTER STM ON AE.[CARDID]=STM.[CARDID]" +
                  " WHERE AE.[ISPRESENT]=1 AND AE.[ISSTUDENT]=1 AND AE.[SHIFTNAME]=SM.[SHIFTNAME] AND AE.[DATE1]='" + fromdate + "'" +
                  " GROUP BY STM.[CARDID],STM.[ROLLNO],AE.[DATE1],STM.[FULLNAME],STM.[STD],STM.[DIV],AE.[SHIFTNAME],sm.[STARTTIME],sm.[GRACEINTIME]" +
                " Having min(AE.[INTIME])>SM.[GRACEINTIME] AND min(AE.[INTIME])<=DATEADD(HH,1,SM.[GRACEINTIME]); ";
            }
            else if (string.IsNullOrEmpty(std) && string.IsNullOrEmpty(div) && string.IsNullOrEmpty(name))
            {
                query2 = "INSERT INTO INOUTREPORT([CARDID],[SRNO],[INOUTDATE],[FULLNAME],[STD],[DIV])" +
                    " SELECT STM.[CARDID],STM.[ROLLNO] AS SRNO,AE.[DATE1]AS INOUTDATE,STM.[FULLNAME],STM.[STD],STM.[DIV]" +
                    " FROM SHIFTMASTER AS SM,ATTENDANCEENTRY AS AE INNER JOIN STUDENTMASTER STM ON AE.[CARDID]=STM.[CARDID]" +
                    " WHERE AE.[ISPRESENT]=1 AND AE.[ISSTUDENT]=1 AND AE.[SHIFTNAME]=SM.[SHIFTNAME] AND AE.[Shiftname]='" + shift + "' and  AE.[DATE1]='" + fromdate + "'" +
                     " GROUP BY STM.[CARDID],STM.[ROLLNO],AE.[DATE1],STM.[FULLNAME],STM.[STD],STM.[DIV],AE.[SHIFTNAME],sm.[STARTTIME],sm.[GRACEINTIME]" +
                " Having min(AE.[INTIME])>SM.[GRACEINTIME] AND min(AE.[INTIME])<=DATEADD(HH,1,SM.[GRACEINTIME]); ";
            }
            else if (string.IsNullOrEmpty(div) && string.IsNullOrEmpty(name))
            {
                query2 = "INSERT INTO INOUTREPORT([CARDID],[SRNO],[INOUTDATE],[FULLNAME],[STD],[DIV])" +
                   " SELECT STM.[CARDID],STM.[ROLLNO] AS SRNO,AE.[DATE1]AS INOUTDATE,STM.[FULLNAME],STM.[STD],STM.[DIV]" +
                   " FROM SHIFTMASTER AS SM,ATTENDANCEENTRY AS AE INNER JOIN STUDENTMASTER STM ON AE.[CARDID]=STM.[CARDID]" +
                   " WHERE AE.[ISPRESENT]=1 AND AE.[ISSTUDENT]=1 AND AE.[SHIFTNAME]=SM.[SHIFTNAME] AND AE.[Shiftname]='" + shift + "' and AE.[std]='" + std + "' and AE.[DATE1]='" + fromdate + "'" +
                   " GROUP BY STM.[CARDID],STM.[ROLLNO],AE.[DATE1],STM.[FULLNAME],STM.[STD],STM.[DIV],AE.[SHIFTNAME],sm.[STARTTIME],sm.[GRACEINTIME] " +
                " Having min(AE.[INTIME])>SM.[GRACEINTIME] AND min(AE.[INTIME])<=DATEADD(HH,1,SM.[GRACEINTIME]); ";
            }
            else if (string.IsNullOrEmpty(name))
            {
                query2 = "INSERT INTO INOUTREPORT([CARDID],[SRNO],[INOUTDATE],[FULLNAME],[STD],[DIV])" +
                   " SELECT STM.[CARDID],STM.[ROLLNO] AS SRNO,AE.[DATE1]AS INOUTDATE,STM.[FULLNAME],STM.[STD],STM.[DIV]" +
                   " FROM SHIFTMASTER AS SM,ATTENDANCEENTRY AS AE INNER JOIN STUDENTMASTER STM ON AE.[CARDID]=STM.[CARDID]" +
                   " WHERE AE.[ISPRESENT]=1 AND AE.[ISSTUDENT]=1 AND AE.[SHIFTNAME]=SM.[SHIFTNAME] AND AE.[Shiftname]='" + shift + "' and AE.[STD]='" + std + "' AND AE.[DIV]='" + div + "'AND AE.[DATE1]='" + fromdate + "' " +
                    " GROUP BY STM.[CARDID],STM.[ROLLNO],AE.[DATE1],STM.[FULLNAME],STM.[STD],STM.[DIV],AE.[SHIFTNAME],sm.[STARTTIME],sm.[GRACEINTIME] " +
                " Having min(AE.[INTIME])>SM.[GRACEINTIME] AND min(AE.[INTIME])<=DATEADD(HH,1,SM.[GRACEINTIME]); ";
            }
            else
            {
                query2 = "INSERT INTO INOUTREPORT([CARDID],[SRNO],[INOUTDATE],[FULLNAME],[STD],[DIV])" +
                   " SELECT STM.[CARDID],STM.[ROLLNO] AS SRNO,AE.[DATE1]AS INOUTDATE,STM.[FULLNAME],STM.[STD],STM.[DIV]" +
                   " FROM SHIFTMASTER AS SM,ATTENDANCEENTRY AS AE INNER JOIN STUDENTMASTER STM ON AE.[CARDID]=STM.[CARDID]" +
                   " WHERE AE.[ISPRESENT]=1 AND AE.[ISSTUDENT]=1 AND AE.[SHIFTNAME]=SM.[SHIFTNAME] AND AE.[Shiftname]='" + shift + "' and AE.[STD]='" + std + "' AND AE.[DIV]='" + div + "' AND AE.[Stuname]='" + name + "' AND AE.[DATE1]='" + fromdate + "'" +
                    " GROUP BY STM.[CARDID],STM.[ROLLNO],AE.[DATE1],STM.[FULLNAME],STM.[STD],STM.[DIV],AE.[SHIFTNAME],sm.[STARTTIME],sm.[GRACEINTIME] " +
                " Having min(AE.[INTIME])>SM.[GRACEINTIME] AND min(AE.[INTIME])<=DATEADD(HH,1,SM.[GRACEINTIME]); ";
            }
            SqlCommand cmd2 = new SqlCommand(query2, con);
            cmd2.ExecuteNonQuery();
            string query3 = "";
            string query4 = "";
            query4 = "Select [Cardid] From InOutReport;";
            SqlCommand cmd4 = new SqlCommand(query4, con);
            SqlDataReader reader = cmd4.ExecuteReader();
            while (reader.Read())
            {
                string[] punch = new string[6];
                string query5 = "Select  Convert(varchar(5),[InTime],108) From AttendanceEntry where [Date1]='" + fromdate + "' And [Cardid]='" + reader[0].ToString() + "' Order By [InTime];";
                SqlCommand cmd5 = new SqlCommand(query5, con);
                SqlDataReader reader2 = cmd5.ExecuteReader();
                int j = 0;
                while (reader2.Read())
                {
                    if (j < 6)
                    {
                        punch[j] = Convert.ToDateTime(reader2[0]).ToString("HH:mm");
                        j++;
                    }
                }
                for (int i = 0; i < 6; i++)
                {
                    j = i + 1;
                    query3 = "update InOutReport set [Punch" + j + "]='" + punch[i] + "' where [Cardid]='" + reader[0].ToString() + "' ";
                    SqlCommand cmd3 = new SqlCommand(query3, con);
                    cmd3.ExecuteNonQuery();
                }
            }
            string query11 = "Select io.[InOutDate] as [Date],io.[Std]+'/'+io.[Div] as [StdDiv],io.[Srno] as [Rollno],io.[Fullname] as [Name],io.[Punch1],io.[Punch2],io.[Punch3],io.[Punch4],io.[Punch5],io.[Punch6],sm.[SchoolName],sm.[Address],sm.[logopath] From InOutReport io,SchoolMaster sm Order By io.[Std]+'/'+io.[Div] ";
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

        public DataTable GetStudentEarlyGoersReportDataSet(string shift, string std, string div, string stuname, string fromdatee, string todatee)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query3 = "Delete from AbsentPresentReport;";
            SqlCommand cmd3 = new SqlCommand(query3, con);
            cmd3.ExecuteNonQuery();
            string query = "";

            // change here fromdate and to date beacuse in table it in yyyy/mm/dd format
            DateTime fromDateParsed = DateTime.ParseExact(fromdatee, "dd/MM/yyyy", null);
            DateTime toDateParsed = DateTime.ParseExact(todatee, "dd/MM/yyyy", null);

            // Format safely for SQL Server
            string fromdate = fromDateParsed.ToString("yyyy/MM/dd");
            string todate = toDateParsed.ToString("yyyy/MM/dd");
            if (string.IsNullOrEmpty(std) && string.IsNullOrEmpty(div) && string.IsNullOrEmpty(stuname))
            {
                query = "insert into AbsentPresentReport([CardID],[Date1],[Rollno],[FullName],[StdDiv],[InTime]) " +
                         "Select DISTINCT sm.Cardid,ae.Date1,sm.Rollno,sm.fullname,sm.[Std]+'-'+sm.[Div] as [StdDiv],max(ae.[InTime]) as [InTime] From ShiftMaster stm,studentmaster as sm Inner Join attendanceEntry as ae on ae.Cardid=sm.Cardid " +
                         "where ae.Date1 Between '" + fromdate + "' and '" + todate + "' and ae.att_Status='P' and ae.[SHIFTNAME]=stm.[ShiftName] " +
                         "Group By sm.Cardid,ae.Date1,sm.Rollno,sm.fullname, sm.[Std]+'-'+sm.[Div],ae.[InTime],stm.EndTime,stm.[LunchEnd] " +
                         "Having max(ae.InTime)Between DATEADD(minute,-120,stm.EndTime) and  stm.EndTime;";
            }
            else if (string.IsNullOrEmpty(div) && string.IsNullOrEmpty(stuname))
            {
                query = "insert into AbsentPresentReport([CardID],[Date1],[Rollno],[FullName],[StdDiv],[InTime]) " +
                         "Select DISTINCT sm.Cardid,ae.Date1,sm.Rollno,sm.fullname,sm.[Std]+'-'+sm.[Div] as [StdDiv],max(ae.[InTime]) as [InTime] From ShiftMaster stm,studentmaster as sm Inner Join attendanceEntry as ae on ae.Cardid=sm.Cardid " +
                         "where ae.Date1 Between '" + fromdate + "' and '" + todate + "' and ae.[std]='" + std + "' and ae.att_Status='P' and ae.[SHIFTNAME]=stm.[ShiftName] " +
                         "Group By sm.Cardid,ae.Date1,sm.Rollno,sm.fullname, sm.[Std]+'-'+sm.[Div],ae.[InTime],stm.EndTime,stm.[LunchEnd] " +
                         "Having max(ae.InTime)Between DATEADD(minute,-120,stm.EndTime) and  stm.EndTime;";
            }

            else if (string.IsNullOrEmpty(stuname))
            {
                query = "insert into AbsentPresentReport([CardID],[Date1],[Rollno],[FullName],[StdDiv],[InTime]) " +
                         "Select DISTINCT sm.Cardid,ae.Date1,sm.Rollno,sm.fullname,sm.[Std]+'-'+sm.[Div] as [StdDiv],max(ae.[InTime]) as [InTime] From ShiftMaster stm,studentmaster as sm Inner Join attendanceEntry as ae on ae.Cardid=sm.Cardid " +
                         "where ae.Date1 Between '" + fromdate + "' and '" + todate + "' and ae.[std]='" + std + "' and ae.[div]='" + div + "' and ae.att_Status='P' and ae.[SHIFTNAME]=stm.[ShiftName] " +
                          "Group By sm.Cardid,ae.Date1,sm.Rollno,sm.fullname, sm.[Std]+'-'+sm.[Div],ae.[InTime],stm.EndTime,stm.[LunchEnd] " +
                          "Having max(ae.InTime)Between DATEADD(minute,-120,stm.EndTime) and  stm.EndTime;";
            }
            else if (string.IsNullOrEmpty(std) && string.IsNullOrEmpty(div))
            {
                query = "insert into AbsentPresentReport([CardID],[Date1],[Rollno],[FullName],[StdDiv],[InTime]) " +
                         "Select DISTINCT sm.Cardid,ae.Date1,sm.Rollno,sm.fullname,sm.[Std]+'-'+sm.[Div] as [StdDiv],max(ae.[InTime]) as [InTime] From ShiftMaster stm,studentmaster as sm Inner Join attendanceEntry as ae on ae.Cardid=sm.Cardid " +
                         "where ae.Date1 Between '" + fromdate + "' and '" + todate + "' and sm.[fullname]='" + stuname + "' and ae.att_Status='P' and ae.[SHIFTNAME]=stm.[ShiftName] " +
                         "Group By sm.Cardid,ae.Date1,sm.Rollno,sm.fullname, sm.[Std]+'-'+sm.[Div],ae.[InTime],stm.EndTime,stm.[LunchEnd] " +
                         "Having max(ae.InTime)Between DATEADD(minute,-120,stm.EndTime) and  stm.EndTime;";
            }
            else if (string.IsNullOrEmpty(div))
            {
                query = "insert into AbsentPresentReport([CardID],[Date1],[Rollno],[FullName],[StdDiv],[InTime]) " +
                        "Select DISTINCT sm.Cardid,ae.Date1,sm.Rollno,sm.fullname,sm.[Std]+'-'+sm.[Div] as [StdDiv],max(ae.[InTime]) as [InTime] From ShiftMaster stm,studentmaster as sm Inner Join attendanceEntry as ae on ae.Cardid=sm.Cardid " +
                        "where ae.Date1 Between '" + fromdate + "' and '" + todate + "' and ae.[std]='" + std + "' and sm.[fullname]='" + stuname + "' and ae.att_Status='P' and ae.[SHIFTNAME]=stm.[ShiftName] " +
                        "Group By sm.Cardid,ae.Date1,sm.Rollno,sm.fullname, sm.[Std]+'-'+sm.[Div],ae.[InTime],stm.EndTime,stm.[LunchEnd] " +
                        "Having max(ae.InTime) Between DATEADD(minute,-120,stm.EndTime) and  stm.EndTime;";
            }
            else
            {
                query = "insert into AbsentPresentReport([CardID],[Date1],[Rollno],[FullName],[StdDiv],[InTime]) " +
                        "Select DISTINCT sm.Cardid,ae.Date1,sm.Rollno,sm.fullname,sm.[Std]+'-'+sm.[Div] as [StdDiv],max(ae.[InTime]) as [InTime] From ShiftMaster stm,studentmaster as sm Inner Join attendanceEntry as ae on ae.Cardid=sm.Cardid " +
                        "where ae.Date1 Between '" + fromdate + "' and '" + todate + "' and ae.[std]='" + std + "' and ae.[div]='" + div + "' and sm.[fullname]='" + stuname + "' and ae.att_Status='P' and ae.[SHIFTNAME]=stm.[ShiftName] " +
                         "Group By sm.Cardid,ae.Date1,sm.Rollno,sm.fullname, sm.[Std]+'-'+sm.[Div],ae.[InTime],stm.EndTime,stm.[LunchEnd] " +
                         "Having max(ae.InTime) Between DATEADD(minute,-120,stm.EndTime) and  stm.EndTime;";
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
                    string query6 = "update AbsentPresentReport set abstotal='" + reader5[2].ToString() + "' where Date1='" + Convert.ToDateTime(reader5[0]).ToString("yyyy/MM/dd") + "' and stddiv='" + reader5[1].ToString() + "'";
                    SqlCommand cmd6 = new SqlCommand(query6, con);
                    cmd6.ExecuteNonQuery();
                }

            }
            reader4.Close();

            string query7 = "Select Distinct sm.[Std]+'-'+sm.[Div],Count(*) From studentmaster as sm where sm.[Std]+'-'+sm.[Div] IN (Select Distinct stddiv From AbsentPresentReport) Group By sm.[Std]+'-'+sm.[Div];";
            SqlCommand cmd7 = new SqlCommand(query7, con);
            SqlDataReader reader7 = cmd7.ExecuteReader();
            while (reader7.Read())
            {
                string query8 = "update AbsentPresentReport set classtotal='" + reader7[1].ToString() + "' where [Stddiv]='" + reader7[0].ToString() + "';";
                SqlCommand cmd8 = new SqlCommand(query8, con);
                cmd8.ExecuteNonQuery();
            }
            reader7.Close();


            string query2 = "Select ar.[CardId],ar.[Fullname],ar.[StdDiv],ar.[Rollno],sm.[SchoolName],sm.[Address],ar.[Date1] as [Date],ar.[InTime],sm.[logopath],ar.[abstotal],ar.[classtotal] From AbsentPresentReport ar,SchoolMaster sm";
            SqlCommand cmd2 = new SqlCommand(query2, con);
            SqlDataReader reader2 = cmd2.ExecuteReader();
            reader2.Close();
            SqlDataAdapter adap = new SqlDataAdapter();
            adap.SelectCommand = cmd2;
            absent dataset = new absent();
            adap.Fill(dataset);
            con.Close();
            return dataset.Tables[1];
        }

        public DataTable GetStudentConsolidatedReportDataSet(string shift, string std, string div, string fromdatee,
            string todatee)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            var consol = new List<ConsolidatedReportViewModel>();
            string query5 = "Delete From Consolidatedstudent;";
            SqlCommand cmd5 = new SqlCommand(query5, con);
            cmd5.ExecuteNonQuery();
            string query = "";
            // change here fromdate and to date beacuse in table it in yyyy/mm/dd format
            DateTime fromDateParsed = DateTime.ParseExact(fromdatee, "dd/MM/yyyy", null);
            DateTime toDateParsed = DateTime.ParseExact(todatee, "dd/MM/yyyy", null);

            // Format safely for SQL Server
            string fromdate = fromDateParsed.ToString("yyyy/MM/dd");
            string todate = toDateParsed.ToString("yyyy/MM/dd");
            SqlCommand cmd = null;
            if (string.IsNullOrEmpty(shift) && string.IsNullOrEmpty(std) && string.IsNullOrEmpty(div))
            {
                query = "Select [fullname],[shiftname],[cardid],[std],[div] From studentmaster;";
                cmd = new SqlCommand(query, con);
            }
            else if (string.IsNullOrEmpty(std) && string.IsNullOrEmpty(div))
            {
                query = "Select [fullname],[shiftname],[cardid],[std],[div] From studentmaster where SHIFTNAME=@shiftname;";
                cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@shiftname", shift);
            }
            else if (string.IsNullOrEmpty(div))
            {
                query = "Select [fullname],[shiftname],[cardid],[std],[div] From studentmaster where SHIFTNAME=@shiftname and Std=@std;";
                cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@shiftname", shift);
                cmd.Parameters.AddWithValue("@std", std);
            }
            else
            {
                query = "Select [fullname],[shiftname],[cardid],[std],[div] From studentmaster where SHIFTNAME=@shiftname and Std=@std and Div=@div;";
                cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@shiftname", shift);
                cmd.Parameters.AddWithValue("@std", std);
                cmd.Parameters.AddWithValue("@div", div);
            }
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var cs = new ConsolidatedReportViewModel();
                cs.staffname = reader[0].ToString();
                cs.shiftname = reader[1].ToString();
                cs.cardid = reader[2].ToString();
                cs.std = reader[3].ToString();
                cs.div = reader[4].ToString();
                string query2 = "Select COUNT( Distinct Date1) From attendanceEntry where Shiftname=@shiftname and isStudent='1' and [Date1] Between @from And @to ;";
                SqlCommand cmd2 = new SqlCommand(query2, con);
                cmd2.Parameters.AddWithValue("@shiftname", cs.shiftname);
                cmd2.Parameters.AddWithValue("@from", fromdate);
                cmd2.Parameters.AddWithValue("@to", todate);
                SqlDataReader reader2 = cmd2.ExecuteReader();
                while (reader2.Read())
                {
                    cs.workingdays = reader2[0].ToString();
                }
                reader2.Close();
                cmd2.Dispose();

                query2 = "Select Count(*) from attendanceEntry where Shiftname=@shiftname and CardID=@cardid and isStudent='1' and att_status='A' and [Date1] Between @from And @to";
                cmd2 = new SqlCommand(query2, con);
                cmd2.Parameters.AddWithValue("@shiftname", cs.shiftname);
                cmd2.Parameters.AddWithValue("@cardid", cs.cardid);
                cmd2.Parameters.AddWithValue("@from", fromdate);
                cmd2.Parameters.AddWithValue("@to", todate);
                reader2 = cmd2.ExecuteReader();
                while (reader2.Read())
                {
                    cs.absent = reader2[0].ToString();
                }
                reader2.Close();
                cmd2.Dispose();

                string query4 = "SELECT Count(*) as cnt" +
                                " FROM SHIFTMASTER AS SM,ATTENDANCEENTRY AS AE INNER JOIN Studentmaster STM ON AE.[CARDID]=STM.[CARDID]" +
                                " WHERE AE.[ISPRESENT]=1 AND AE.[ISSTUDENT]=1 AND AE.[SHIFTNAME]=SM.[SHIFTNAME]" +
                                " GROUP BY STM.[CARDID],AE.[DATE1],STM.[Fullname],AE.[SHIFTNAME],sm.[StartTime],sm.[GraceInTime],ae.[CardID]" +
                                " Having min(AE.[INTIME])>SM.[GRACEINTIME] AND min(AE.[INTIME])<=DATEADD(HH,1,SM.[GRACEINTIME]) AND AE.[SHIFTNAME]=@shift AND AE.[DATE1] Between @from And @to and ae.[CardID]=@cardid;";

                SqlCommand cmd4 = new SqlCommand(query4, con);
                cmd4.Parameters.AddWithValue("@shift", cs.shiftname);
                cmd4.Parameters.AddWithValue("@from", fromdate);
                cmd4.Parameters.AddWithValue("@to", todate);
                cmd4.Parameters.AddWithValue("@cardid", cs.cardid);
                SqlDataReader reader4 = cmd4.ExecuteReader();
                cs.latedays = "0";
                while (reader4.Read())
                {
                    cs.latedays = reader4[0].ToString();
                }
                reader4.Close();

                query4 = "Select Count(Distinct(ae.Date1))" +
                         " From AttendanceEntry as ae Inner Join studentmaster as sm on ae.[CardID]=sm.[CARDID]" +
                        " where  ae.[date1] Between @from and @to And sm.SHIFTNAME=@shift and ae.att_status='P' and isStudent=1 and sm.[Cardid]=@cardid;";

                cmd4 = new SqlCommand(query4, con);
                cmd4.Parameters.AddWithValue("@from", fromdate);
                cmd4.Parameters.AddWithValue("@to", todate);
                cmd4.Parameters.AddWithValue("@shift", cs.shiftname);
                cmd4.Parameters.AddWithValue("@cardid", cs.cardid);
                reader4 = cmd4.ExecuteReader();
                cs.earneddays = "0";
                while (reader4.Read())
                {
                    cs.earneddays = reader4[0].ToString();
                }
                reader4.Close();
                cs.fromdate = fromdate;
                cs.todate = todate;
                consol.Add(cs);
            }

            foreach (var c in consol)
            {
                string query3 = "insert into Consolidatedstudent([Shiftname],[fullname],[Cardid],[Workingday],[absent],[latedays],[earneddays],[fromdate],[todate],[std],[div]) " +
                    "values(@shift,@staff,@cardid,@working,@absent,@latedays,@earned,@from,@to,@std,@div);";
                SqlCommand cmd3 = new SqlCommand(query3, con);
                cmd3.Parameters.AddWithValue("@shift", c.shiftname);
                cmd3.Parameters.AddWithValue("@staff", c.staffname);
                cmd3.Parameters.AddWithValue("@cardid", c.cardid);
                cmd3.Parameters.AddWithValue("@working", c.workingdays);
                cmd3.Parameters.AddWithValue("@absent", c.absent);
                cmd3.Parameters.AddWithValue("@latedays", c.latedays);
                cmd3.Parameters.AddWithValue("@earned", c.earneddays);
                cmd3.Parameters.AddWithValue("@from", c.fromdate);
                cmd3.Parameters.AddWithValue("@to", c.todate);
                cmd3.Parameters.AddWithValue("@std", c.std);
                cmd3.Parameters.AddWithValue("@div", c.div);
                cmd3.ExecuteNonQuery();
            }

            string query6 = "Select cs.[Shiftname],cs.[fullname],cs.[Cardid],cs.[Workingday],cs.[absent],cs.[latedays],cs.[earneddays],cs.[fromdate],cs.[todate],cs.[std],cs.[div],sm.[Schoolname],sm.[address],sm.[logopath] From ConsolidatedStudent as cs,SchoolMaster as sm;";
            SqlCommand cmd6 = new SqlCommand(query6, con);
            SqlDataAdapter adap = new SqlDataAdapter();
            adap.SelectCommand = cmd6;
            consolidatedstudds css = new consolidatedstudds();
            adap.Fill(css);
            con.Close();
            return css.Tables[1];
        }

        public StudentAttendanceMonthlyReportViewModel GetStudentMonthlyReportDataSet(string shift, string std, string div, string month, string fromdatee,
            string todatee, string year)
        {
            var model = new StudentAttendanceMonthlyReportViewModel();
            int count = 0;
            int present = 0;
            int absent = 0;
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query1 = "DELETE FROM PUPILREGISTER;";
            string query = "";
            // change here fromdate and to date beacuse in table it in yyyy/mm/dd format
            DateTime fromDateParsed = DateTime.ParseExact(fromdatee, "dd/MM/yyyy", null);
            DateTime toDateParsed = DateTime.ParseExact(todatee, "dd/MM/yyyy", null);

            // Format safely for SQL Server
            string fromdate = fromDateParsed.ToString("yyyy/MM/dd");
            string todate = toDateParsed.ToString("yyyy/MM/dd");
            SqlCommand cmd1 = new SqlCommand(query1, con);
            cmd1.ExecuteNonQuery();
            query = "INSERT INTO PUPILREGISTER([CARDID],[ROLLNO],[GRNO],[DOB],[AGE],[FULLNAME],[GENDER])" +
                    " SELECT DISTINCT SM.[CARDID],SM.[ROLLNO],SM.[GRNO],SM.[DOB],Cast(DATEDIFF(YEAR,SM.[DOB],GETDATE()) as varchar)+'-'+Cast((DateDiff(MONTH,DOB,GETDATE())-(DateDiff(YEAR,DOB,GETDATE())*12)) as varchar) AS [AGE],SM.[FULLNAME],SM.[GENDER]" +
                    " FROM STUDENTMASTER AS SM INNER JOIN ATTENDANCEENTRY AS AE ON SM.[CARDID]=AE.[CARDID]" +
                    " WHERE AE.[DATE1] BETWEEN '" + fromdate + "' AND '" + todate + "' AND" +
                    " AE.[ISSTUDENT]=1 AND AE.[STD]='" + std + "' AND AE.[DIV]='" + div + "';";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();

            string query7 = "Update PupilRegister set [01]='H',[02]='H',[03]='H',[04]='H',[05]='H',[06]='H',[07]='H',[08]='H',[09]='H',[10]='H'," +
                "[11]='H',[12]='H',[13]='H',[14]='H',[15]='H',[16]='H',[17]='H',[18]='H',[19]='H',[20]='H',[21]='H',[22]='H',[23]='H',[24]='H',[25]='H',[26]='H',[27]='H',[28]='H',[29]='H'," +
                "[30]='H',[31]='H',[Pre]='0',[Abs]='0';";
            SqlCommand cmd7 = new SqlCommand(query7, con);
            cmd7.ExecuteNonQuery();

            string query2 = "";
            query2 = "SELECT [CARDID] FROM PUPILREGISTER;";

            SqlCommand cmd2 = new SqlCommand(query2, con);
            SqlDataReader reader2 = cmd2.ExecuteReader();

            while (reader2.Read())
            {
                present = 0;
                absent = 0;
                string query3 = "";
                query3 = "SELECT Distinct [Date1],[att_status] FROM ATTENDANCEENTRY " +
                    "WHERE [CARDID]='" + reader2[0].ToString() + "' AND [ISSTUDENT]=1 AND [DATE1] BETWEEN '" + fromdate + "' AND '" + todate + "' AND " +
                    "[STD]='" + std + "' AND [DIV]='" + div + "' ";

                SqlCommand cmd3 = new SqlCommand(query3, con);
                SqlDataReader reader3 = cmd3.ExecuteReader();

                while (reader3.Read())
                {
                    string query4 = "";
                    if (reader3[1].ToString() == "P")
                    {
                        present = present + 1;
                        string cardid = reader2[0].ToString();
                        string day = Convert.ToDateTime(reader3[0]).ToString("dd");
                        query4 = "UPDATE PUPILREGISTER SET [" + day + "]='P',[Pre]='" + present.ToString() + "' WHERE [CARDID]='" + cardid + "'";
                        SqlCommand cmd4 = new SqlCommand(query4, con);
                        cmd4.ExecuteNonQuery();
                    }
                    else if (reader3[1].ToString() == "A")
                    {
                        absent = absent + 1;
                        string cardid = reader2[0].ToString();
                        string day = Convert.ToDateTime(reader3[0]).ToString("dd");
                        query4 = "UPDATE PUPILREGISTER SET [" + day + "]='A',[Abs]='" + absent.ToString() + "' WHERE [CARDID]='" + cardid + "'";

                        SqlCommand cmd4 = new SqlCommand(query4, con);
                        cmd4.ExecuteNonQuery();
                    }
                }
            }

            string query6 = "Select Count(*) From StudentMaster where [std]='" + std + "' And [div]='" + div + "';";
            SqlCommand cmd6 = new SqlCommand(query6, con);
            SqlDataReader reader6 = cmd6.ExecuteReader();

            while (reader6.Read())
            {
                count = Convert.ToInt32(reader6[0]);
            }

            bool record = false;
            MonthlyRegister mr = new MonthlyRegister();
            string query5 = "Select pr.[Rollno],pr.[Grno],Convert(varchar(10),Cast(pr.[DOB] as Date),103) as DOB,pr.[Age],pr.[Fullname],pr.[01],pr.[02],pr.[03],pr.[04],pr.[05],pr.[06],pr.[07],pr.[08],pr.[09],pr.[10]," +
                "pr.[11],pr.[12],pr.[13],pr.[14],pr.[15],pr.[16],pr.[17],pr.[18],pr.[19],pr.[20],pr.[21],pr.[22],pr.[23],pr.[24],pr.[25],pr.[26],pr.[27],pr.[28],pr.[29]," +
                "pr.[30],pr.[31],pr.[Pre],pr.[Abs],sm.[schoolname],sm.[address],sm.[logopath] From PupilRegister pr,SchoolMaster sm Order by CAST(pr.[Rollno] as int) ASC;";
            SqlCommand cmd5 = new SqlCommand(query5, con);
            SqlDataReader reader5 = cmd5.ExecuteReader();
            if (reader5.HasRows)
            {
                record = true;
            }
            else
            {
            }
            reader5.Close();
            if (record)
            {

                SqlDataAdapter adap = new SqlDataAdapter();
                adap.SelectCommand = cmd5;
                adap.Fill(mr);
                model.table = mr.Tables[1];
                string stddiv = std + "-" + div;
                string month2 = month + "-" + year;
                model.std = stddiv;
                model.month = count.ToString();
                model.strength = month2;
                var galist = new List<MonthlyReportParameters>();
                for (int i = 1; i <= 31; i++)
                {
                    string j = "0" + i.ToString();
                    if (i >= 10)
                    {
                        j = j.Substring(1, 2);
                    }
                    string query8 = "Select Count(*) From PupilRegister where [Gender]='F' AND [" + j + "]='A';";
                    SqlCommand cmd8 = new SqlCommand(query8, con);
                    SqlDataReader reader8 = cmd8.ExecuteReader();
                    while (reader8.Read())
                    {
                        galist.Add(new MonthlyReportParameters { name = "ga" + j, value = reader8[0].ToString() });
                    }
                }
                model.galist = galist;
                var gplist = new List<MonthlyReportParameters>();
                for (int i = 1; i <= 31; i++)
                {
                    string j = "0" + i.ToString();
                    if (i >= 10)
                    {
                        j = j.Substring(1, 2);
                    }
                    string query8 = "Select Count(*) From PupilRegister where [Gender]='F' AND [" + j + "]='P';";
                    SqlCommand cmd8 = new SqlCommand(query8, con);
                    SqlDataReader reader8 = cmd8.ExecuteReader();
                    while (reader8.Read())
                    {
                        gplist.Add(new MonthlyReportParameters { name = "gp" + j, value = reader8[0].ToString() });
                    }
                }
                model.gplist = gplist;
                var balist = new List<MonthlyReportParameters>();
                for (int i = 1; i <= 31; i++)
                {
                    string j = "0" + i.ToString();
                    if (i >= 10)
                    {
                        j = j.Substring(1, 2);
                    }
                    string query8 = "Select Count(*) From PupilRegister where [Gender]='M' AND [" + j + "]='A';";
                    SqlCommand cmd8 = new SqlCommand(query8, con);
                    SqlDataReader reader8 = cmd8.ExecuteReader();
                    while (reader8.Read())
                    {
                        balist.Add(new MonthlyReportParameters { name = "ba" + j, value = reader8[0].ToString() });
                    }
                }
                model.balist = balist;
                var bplist = new List<MonthlyReportParameters>();
                for (int i = 1; i <= 31; i++)
                {
                    string j = "0" + i.ToString();
                    if (i >= 10)
                    {
                        j = j.Substring(1, 2);
                    }
                    string query8 = "Select Count(*) From PupilRegister where [Gender]='M' AND [" + j + "]='P';";
                    SqlCommand cmd8 = new SqlCommand(query8, con);
                    SqlDataReader reader8 = cmd8.ExecuteReader();
                    while (reader8.Read())
                    {
                        bplist.Add(new MonthlyReportParameters { name = "bp" + j, value = reader8[0].ToString() });
                    }
                }
                model.bplist = bplist;
                string query9 = "Select Count(*) From PupilRegister where [Gender]='M'";
                SqlCommand cmd9 = new SqlCommand(query9, con);
                SqlDataReader reader9 = cmd9.ExecuteReader();
                while (reader9.Read())
                {
                    model.btotal = reader9[0].ToString();
                }
                string query10 = "Select Count(*) From PupilRegister where [Gender]='F'";
                SqlCommand cmd10 = new SqlCommand(query10, con);
                SqlDataReader reader10 = cmd10.ExecuteReader();
                while (reader10.Read())
                {
                    // pr.SetParameterValue("gtotal", reader10[0].ToString());
                    model.gtotal = reader10[0].ToString();
                }
            }
            con.Close();
            return model;
        }

        public DataTable GetStudentMonthlyInOutPunchDataset(string std, string div, string month, string startdatee, string enddatee, string academicyear)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            // change here fromdate and to date beacuse in table it in yyyy/mm/dd format
            DateTime fromDateParsed = DateTime.ParseExact(startdatee, "dd/MM/yyyy", null);
            DateTime toDateParsed = DateTime.ParseExact(enddatee, "dd/MM/yyyy", null);

            // Format safely for SQL Server
            string startdate = fromDateParsed.ToString("yyyy/MM/dd");
            string enddate = toDateParsed.ToString("yyyy/MM/dd");
            var monthinoutds = new Monthlyinoutds();
            var liststud = new List<StudentViewModel>();
            var schoolname = string.Empty;
            var address = string.Empty;
            var logopath = string.Empty;
            string query = "Select ROLLNO,[Fname]+' '+[Lname],[cardid],[SHIFTNAME],[std],[div] From studentmaster where std='" + std + "' and div='" + div + "' and academicyear='" + academicyear + "' ;";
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
                    std = reader[4].ToString(),
                    div = reader[5].ToString(),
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
                foreach (DateTime day in EachDay(Convert.ToDateTime(startdate), Convert.ToDateTime(enddate)))
                {
                    //inpunch
                    stud.intype = "Intime";
                    intimedate = new AttendanceDateDetailViewModel();
                    intimedate.date = day.Date.ToString("dd/MM/yyyy");
                    query = "Select [InTime] From AttendanceEntry where Date1='" + day.Date.ToString("yyyy/MM/dd") + "' and CardID='" + stud.cardid + "' and std='" + stud.std + "' order by [InTime] ASC;";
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
                    query = "Select [InTime] From AttendanceEntry where Date1='" + day.Date.ToString("yyyy/MM/dd") + "' and CardID='" + stud.cardid + "' and std='" + stud.std + "' order by [InTime] ASC;";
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
            reader.Close();
            con.Close();
            return monthinoutds.Tables[0];
        }
    }
}
