using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client;
using SMS.DAL.Interfaces;
using SMS.Models.ViewModels.Student;
using System;
using System.Collections.Generic;
using System.Data;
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


        public List<StudentViewModel> GetStudents(string academicyear)
        {
            var students = new List<StudentViewModel>();

            using (SqlConnection conn = new SqlConnection(connectionstring))
            {
                using (SqlCommand cmd = new SqlCommand("GetStudent", conn))
                {
                    conn.Open();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@academicyear", academicyear);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            StudentViewModel st = new StudentViewModel();

                            students.Add(new StudentViewModel
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                studentid = string.IsNullOrEmpty(reader["STUDENTID"].ToString()) ? null : reader["STUDENTID"].ToString(),
                                fname = string.IsNullOrEmpty(reader["FNAME"].ToString()) ? null : reader["FNAME"].ToString(),
                                mname = string.IsNullOrEmpty(reader["MNAME"].ToString()) ? null : reader["MNAME"].ToString(),
                                lname = string.IsNullOrEmpty(reader["LNAME"].ToString()) ? null : reader["LNAME"].ToString(),
                                std = string.IsNullOrEmpty(reader["Standerd"].ToString()) ? null : reader["Standerd"].ToString(),
                                div = string.IsNullOrEmpty(reader["Division"].ToString()) ? null : reader["Division"].ToString(),
                                bloodgroup = string.IsNullOrEmpty(reader["BloodGroup"].ToString()) ? null : reader["BloodGroup"].ToString(),
                                caste = string.IsNullOrEmpty(reader["CasteName"].ToString()) ? null : reader["CasteName"].ToString(),
                                subcaste = string.IsNullOrEmpty(reader["SubCasteName"].ToString()) ? null : reader["SubCasteName"].ToString(),
                                religion = string.IsNullOrEmpty(reader["Religion"].ToString()) ? null : reader["Religion"].ToString(),
                                category = string.IsNullOrEmpty(reader["Category"].ToString()) ? null : reader["Category"].ToString(),
                                StateName = string.IsNullOrEmpty(reader["State"].ToString()) ? null : reader["State"].ToString(),
                                CountryName = string.IsNullOrEmpty(reader["CountryName"].ToString()) ? null : reader["CountryName"].ToString(),
                                CityName = string.IsNullOrEmpty(reader["City"].ToString()) ? null : reader["City"].ToString(),
                                shiftname = string.IsNullOrEmpty(reader["ShiftName"].ToString()) ? null : reader["ShiftName"].ToString(),
                                admissiontype = string.IsNullOrEmpty(reader["AdminssionType"].ToString()) ? null : reader["AdminssionType"].ToString(),
                                birthcountry = string.IsNullOrEmpty(reader["BirthCountryName"].ToString()) ? null : reader["BirthCountryName"].ToString(),
                                birthstate = string.IsNullOrEmpty(reader["BirthStateName"].ToString()) ? null : reader["BirthStateName"].ToString(),
                                schoolsection = string.IsNullOrEmpty(reader["SchoolSelectionMaster"].ToString()) ? null : reader["SchoolSelectionMaster"].ToString(),
                                rollno = string.IsNullOrEmpty(reader["ROLLNO"].ToString()) ? (null) : reader["ROLLNO"].ToString(),
                                grno = string.IsNullOrEmpty(reader["GRNO"].ToString()) ? null : reader["GRNO"].ToString(),
                                mobile = string.IsNullOrEmpty(reader["MOBILE"].ToString()) ? null : reader["MOBILE"].ToString(),
                                email = string.IsNullOrEmpty(reader["EMAIL"].ToString()) ? null : reader["EMAIL"].ToString(),
                                address = string.IsNullOrEmpty(reader["ADDRESS"].ToString()) ? null : reader["ADDRESS"].ToString(),
                                pin = string.IsNullOrEmpty(reader["pin"].ToString()) ? null : reader["pin"].ToString(),
                                fathername = string.IsNullOrEmpty(reader["fatherName"].ToString()) ? null : reader["fatherName"].ToString(),
                                mothername = string.IsNullOrEmpty(reader["MotherName"].ToString()) ? null : reader["MotherName"].ToString(),
                                doa = string.IsNullOrEmpty(reader["DOA"].ToString()) ? null : reader["DOA"].ToString(),
                                photopath = string.IsNullOrEmpty(reader["PhotoPath"].ToString()) ? null : reader["PhotoPath"].ToString(),
                                cardid = string.IsNullOrEmpty(reader["CARDID"].ToString()) ? null : reader["CARDID"].ToString(),
                                validfrom = string.IsNullOrEmpty(reader["ValidFrom"].ToString()) ? null : reader["ValidFrom"].ToString(),
                                validto = string.IsNullOrEmpty(reader["validTo"].ToString()) ? null : reader["validTo"].ToString(),
                                fullname = string.IsNullOrEmpty(reader["fullName"].ToString()) ? null : reader["fullName"].ToString(),
                                contact2 = string.IsNullOrEmpty(reader["contact2"].ToString()) ? null : reader["contact2"].ToString(),
                                aadharcard = string.IsNullOrEmpty(reader["AadharCard"].ToString()) ? null : reader["AadharCard"].ToString(),
                                bankname = string.IsNullOrEmpty(reader["BankName"].ToString()) ? null : reader["BankName"].ToString(),
                                bankacc = string.IsNullOrEmpty(reader["bankacc"].ToString()) ? null : reader["bankacc"].ToString(),
                                fingerid = string.IsNullOrEmpty(reader["fingerid"].ToString()) ? null : reader["fingerid"].ToString(),
                                cid = string.IsNullOrEmpty(reader["cid"].ToString()) ? null : reader["cid"].ToString(),
                                freeshiptype = string.IsNullOrEmpty(reader["freeshiptype"].ToString()) ? null : reader["freeshiptype"].ToString(),
                                status = string.IsNullOrEmpty(reader["status"].ToString()) ? null : reader["status"].ToString(),
                                otp = string.IsNullOrEmpty(reader["otp"].ToString()) ? null : reader["otp"].ToString(),
                                subjects = string.IsNullOrEmpty(reader["subjects"].ToString()) ? null : reader["subjects"].ToString(),
                                libraryid = string.IsNullOrEmpty(reader["libraryid"].ToString()) ? null : reader["libraryid"].ToString(),
                                uniformid = string.IsNullOrEmpty(reader["uniformid"].ToString()) ? null : reader["uniformid"].ToString(),
                                mothertongue = string.IsNullOrEmpty(reader["mothertongue"].ToString()) ? null : reader["mothertongue"].ToString(),
                                lastschool = string.IsNullOrEmpty(reader["Lastschool"].ToString()) ? null : reader["Lastschool"].ToString(),
                                progress = string.IsNullOrEmpty(reader["Progress"].ToString()) ? null : reader["Progress"].ToString(),
                                dateofleaving = string.IsNullOrEmpty(reader["DateofLeaving"].ToString()) ? null : reader["DateofLeaving"].ToString(),
                                lcno = string.IsNullOrEmpty(reader["LCNo"].ToString()) ? null : reader["LCNo"].ToString(),
                                conduct = string.IsNullOrEmpty(reader["conduct"].ToString()) ? null : reader["conduct"].ToString(),
                                remark = string.IsNullOrEmpty(reader["remark"].ToString()) ? null : reader["remark"].ToString(),
                                dobwords = string.IsNullOrEmpty(reader["dobwords"].ToString()) ? null : reader["dobwords"].ToString(),
                                admissionstd = string.IsNullOrEmpty(reader["admissionstd"].ToString()) ? null : reader["admissionstd"].ToString(),
                                iqld = string.IsNullOrEmpty(reader["IQLD"].ToString()) ? null : reader["IQLD"].ToString(),
                                academicyear = string.IsNullOrEmpty(reader["academicyear"].ToString()) ? null : reader["academicyear"].ToString(),
                                stdstudying = string.IsNullOrEmpty(reader["stdstudying"].ToString()) ? null : reader["stdstudying"].ToString(),
                                house = string.IsNullOrEmpty(reader["house"].ToString()) ? null : reader["house"].ToString(),
                                feesinstallment = string.IsNullOrEmpty(reader["feesinstallment"].ToString()) ? null : reader["feesinstallment"].ToString(),
                                digitaluniform = string.IsNullOrEmpty(reader["digitaluniform"].ToString()) ? null : reader["digitaluniform"].ToString(),
                                childtracker = string.IsNullOrEmpty(reader["childtracker"].ToString()) ? null : reader["childtracker"].ToString(),
                                entrydate = string.IsNullOrEmpty(reader["entrydate"].ToString()) ? null : reader["entrydate"].ToString(),
                                stdstudyinginwords = string.IsNullOrEmpty(reader["stdstudyingInWords"].ToString()) ? null : reader["stdstudyingInWords"].ToString(),
                                StandardId = reader["standardId"] != DBNull.Value ? Convert.ToInt32(reader["standardId"]) : 0,
                                DivisionId = reader["DivisionId"] != DBNull.Value ? Convert.ToInt32(reader["DivisionId"]) : 0,
                                CastId = reader["castId"] != DBNull.Value ? Convert.ToInt32(reader["castId"]) : 0,
                                SubCastId = reader["SubCastId"] != DBNull.Value ? Convert.ToInt32(reader["SubCastId"]) : 0,
                                ShiftId = reader["ShiftId"] != DBNull.Value ? Convert.ToInt32(reader["ShiftId"]) : 0,
                                CountryId = reader["CountryId"] != DBNull.Value ? Convert.ToInt32(reader["CountryId"]) : 0,
                                StateId = reader["StateId"] != DBNull.Value ? Convert.ToInt32(reader["StateId"]) : 0,
                                AdminssionTypeId = reader["AdminssionTypeId"] != DBNull.Value ? Convert.ToInt32(reader["AdminssionTypeId"]) : 0,
                                BirthCountryId = reader["BirthCountryId"] != DBNull.Value ? Convert.ToInt32(reader["BirthCountryId"]) : 0,
                                BirthStateId = reader["BirthStateId"] != DBNull.Value ? Convert.ToInt32(reader["BirthStateId"]) : 0,
                                schoolsectionId = reader["schoolsectionId"] != DBNull.Value ? Convert.ToInt32(reader["schoolsectionId"]) : 0,
                                dob = string.IsNullOrEmpty(reader["DOB"].ToString()) ? null : reader["DOB"].ToString(),
                                placeofbirth = string.IsNullOrEmpty(reader["placeofbirth"].ToString()) ? null : reader["placeofbirth"].ToString(),
                                birthtaluka = string.IsNullOrEmpty(reader["birthtaluka"].ToString()) ? null : reader["birthtaluka"].ToString(),
                                gender = string.IsNullOrEmpty(reader["gender"].ToString()) ? null : reader["gender"].ToString(),
                                createdon = reader["createdon"] != DBNull.Value ? Convert.ToDateTime(reader["createdon"]) : (DateTime?)null,
                                lastupdatedon = reader["lastupdatedon"] != DBNull.Value ? Convert.ToDateTime(reader["lastupdatedon"]) : (DateTime?)null,
                                createdby = string.IsNullOrEmpty(reader["createdby"].ToString()) ? null : reader["createdby"].ToString(),
                                lastupdatedby = string.IsNullOrEmpty(reader["lastupdatedby"].ToString()) ? null : reader["lastupdatedby"].ToString(),
                                isactive = reader["isactive"] != DBNull.Value ? Convert.ToBoolean(reader["isactive"]) : null,
                                sms = reader["Sms"] != DBNull.Value ? Convert.ToBoolean(reader["Sms"]) : false,
                                isfourthchild = reader["isfourthchild"] != DBNull.Value ? Convert.ToBoolean(reader["isfourthchild"]) : false,

                            });
                        }
                    }
                    conn.Close();
                }
            }

            return students;
        }

    }
}
