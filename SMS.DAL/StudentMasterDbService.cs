using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SMS.DAL.Interfaces;
using SMS.Models.ViewModels.Student;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DAL
{
    public class StudentMasterDbService: IStudentMasterDbService
    {
       private readonly  string _connectionString;
       public StudentMasterDbService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("SMSAppDBContext");
        }







    

        public List<StudentViewModel> GetStudents(string academicyear, int OrgId)
        {
            var students = new List<StudentViewModel>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("GetStudent", conn))
                {
                    conn.Open();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@academicyear", academicyear);
                    cmd.Parameters.AddWithValue("@OrgId", OrgId);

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
                                BloodgroupId = reader["BloodgroupId"] != DBNull.Value ? Convert.ToInt32(reader["BloodgroupId"]) : 0,
                                ReligionId = reader["ReligionId"] != DBNull.Value ? Convert.ToInt32(reader["ReligionId"]) : 0,
                                CategoryId = reader["CategoryId"] != DBNull.Value ? Convert.ToInt32(reader["CategoryId"]) : 0,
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
                                AuditKey = string.IsNullOrEmpty(reader["AuditKey"].ToString()) ? null : reader["AuditKey"].ToString(),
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
