using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SMS.DAL.Interfaces;
using SMS.Models.Database.Student;
using SMS.Models.ViewModels.Student;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SMS.DAL
{
    public class StudentNotificationService : BaseDBService, IStudentNotificationService
    {
        private readonly string connectionstring;
        public StudentNotificationService(IConfiguration  configuration) 
        {
            connectionstring=configuration.GetConnectionString("SMSAppDBContext");
        }
        public List<StudentViewModel> GetAbsentStudent(string shift, string standard, string division, DateTime date, string academicyear)
        {
            var students = new List<StudentViewModel>();
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            //string query = "Select smt.[id],sm.[Cardid],sm.[fullname],sm.[std],sm.[Div],sm.[MOBILE],sm.[contact2],smt.[SchoolName] From SchoolMaster as smt," +
            //                   "attendanceEntry ae  Inner Join studentmaster sm on ae.[CardID]=sm.[CARDID] where ae.[Date1]='" + date.ToString("yyyy/MM/dd") + "' and ae.[isStudent]=1 and ae.[att_status]='A' and ae.[Shiftname]='" + shift + "' and ae.[std] ='" + standard + "' and ae.[div] = '" + division + "' and sm.sms=1;";
            string query = "Select smt.[id],sm.[Cardid],sm.[fullname],sm.[std],sm.[Div],sm.[MOBILE],sm.[contact2],smt.[SchoolName] From SchoolMaster as smt," +
                               "attendanceEntry ae  Inner Join studentmaster sm on ae.[CardID]=sm.[CARDID] where ae.[Date1]='" + date.ToString("yyyy/MM/dd") + "' and ae.[isStudent]=1 and ae.[att_status]='A' and ae.[Shiftname]='" + shift + "' and ae.[std] ='" + standard + "' and ae.[div] = '" + division + "' and sm.Academicyear= '" + academicyear + "';";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var student = new StudentViewModel();
                if (reader["id"] != null && !string.IsNullOrEmpty(reader["id"].ToString()))
                    student.Id = Convert.ToInt16(reader["id"].ToString());

                if (reader["fullname"] != null && !string.IsNullOrEmpty(reader["fullname"].ToString()))
                    student.fullname = reader["fullname"].ToString();

                if (reader["Cardid"] != null && !string.IsNullOrEmpty(reader["Cardid"].ToString()))
                    student.cardid = reader["Cardid"].ToString();
                else
                    student.cardid = string.Empty;

                if (reader["std"] != null && !string.IsNullOrEmpty(reader["std"].ToString()))
                    student.std = reader["std"].ToString();
                else
                    student.std = string.Empty;

                if (reader["Div"] != null && !string.IsNullOrEmpty(reader["Div"].ToString()))
                    student.div = reader["Div"].ToString();
                else
                    student.div = string.Empty;

                if (reader["MOBILE"] != null && !string.IsNullOrEmpty(reader["MOBILE"].ToString()))
                    student.mobile = reader["MOBILE"].ToString();
                else
                    student.mobile = string.Empty;

                if (reader["contact2"] != null && !string.IsNullOrEmpty(reader["contact2"].ToString()))
                    student.contact2 = reader["contact2"].ToString();
                else
                    student.contact2 = string.Empty;

                students.Add(student);
            }
            reader.Close();
            con.Close();
            return students;
        }

        public List<StudentViewModel> GetPresentStudent(string shift, string spantime, string gracetime, string endtime
            , string endtime2, bool inpunch, bool outpunch, DateTime date, string academicyear)
        {
            var students = new List<StudentViewModel>();
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query = string.Empty;
            if (inpunch && !outpunch)
            {
                query = "Select sm.[Cardid],sm.[fullname],sm.[std],sm.[Div],sm.[MOBILE],sm.[contact2],smt.[SchoolName],min(ae.[InTime]) From SchoolMaster as smt," +
                                 "attendanceEntry ae  Inner Join studentmaster sm on ae.[CardID]=sm.[CARDID] where ae.[Date1]='" + date.ToString("yyyy/MM/dd") + "' and ae.[isStudent]=1 and ae.[att_status]='P' and ae.[Shiftname]='" + shift + "' and [InTime] Between '" + spantime + "' AND '" + gracetime + "' and sm.Academicyear = '" + academicyear + "'" +
                                 " Group By sm.[Cardid],sm.[fullname],sm.[std],sm.[Div],sm.[MOBILE],sm.[contact2],smt.[SchoolName]";
            }
            else if (!inpunch && outpunch)
            {
                query = "Select sm.[Cardid],sm.[fullname],sm.[std],sm.[Div],sm.[MOBILE],sm.[contact2],smt.[SchoolName],max(ae.[InTime]) From SchoolMaster as smt," +
                                " attendanceEntry ae  Inner Join studentmaster sm on ae.[CardID]=sm.[CARDID] where ae.[Date1]='" + date.ToString("yyyy/MM/dd") + "' and ae.[isStudent]=1 and ae.[att_status]='P' and ae.[Shiftname]='" + shift + "' and [InTime] Between '" + endtime + "' AND '" + endtime2 + "' and sm.Academicyear = '" + academicyear + "'" +
                                " Group By sm.[Cardid],sm.[fullname],sm.[std],sm.[Div],sm.[MOBILE],sm.[contact2],smt.[SchoolName]";
            }
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var student = new StudentViewModel();
                if (reader["id"] != null && !string.IsNullOrEmpty(reader["id"].ToString()))
                    student.Id = Convert.ToInt16(reader["id"].ToString());

                if (reader["fullname"] != null && !string.IsNullOrEmpty(reader["fullname"].ToString()))
                    student.fullname = reader["fullname"].ToString();

                if (reader["Cardid"] != null && !string.IsNullOrEmpty(reader["Cardid"].ToString()))
                    student.cardid = reader["Cardid"].ToString();
                else
                    student.cardid = string.Empty;

                if (reader["std"] != null && !string.IsNullOrEmpty(reader["std"].ToString()))
                    student.std = reader["std"].ToString();
                else
                    student.std = string.Empty;

                if (reader["Div"] != null && !string.IsNullOrEmpty(reader["Div"].ToString()))
                    student.div = reader["Div"].ToString();
                else
                    student.div = string.Empty;

                if (reader["MOBILE"] != null && !string.IsNullOrEmpty(reader["MOBILE"].ToString()))
                    student.mobile = reader["MOBILE"].ToString();
                else
                    student.mobile = string.Empty;

                if (reader["contact2"] != null && !string.IsNullOrEmpty(reader["contact2"].ToString()))
                    student.contact2 = reader["contact2"].ToString();
                else
                    student.contact2 = string.Empty;

                if (reader["InTime"] != null && !string.IsNullOrEmpty(reader["InTime"].ToString()))
                    student.intime = reader["InTime"].ToString();
                else
                    student.intime = string.Empty;

                students.Add(student);
            }
            reader.Close();
            con.Close();
            return students;
        }
    }
}
