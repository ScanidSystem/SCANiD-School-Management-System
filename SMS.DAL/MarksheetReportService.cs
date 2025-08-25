using Microsoft.Data.SqlClient;
using SCANiD.MarksheetModule.Datasetxsd;
using SMS.DAL.Interfaces;
using SMS.DataTransfer.Models;
using SMS.Models.Database.Exams;
using SMS.Models.ViewModels.Exams;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DAL
{
    public class MarksheetDBReportService : BaseDBService, IMarksheetDBReportService
    {
        public DataTable GetStudentAndMarksTableByStandardAndDiv(string std, string div, string academicyear)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            DataTable table = new DataTable();
            var query = "select stm.Grno,stm.fullname as Studentname,stm.std,stm.div,subj.subject as Subjectname,exams.examname as Examname, ISNULL(smk.grandtotal,'') as Total, ISNULL(smk.grade,'') as grade " +
                      "from studentmaster stm " +
                       "Inner Join studentmarksheets smk " +
                        " on stm.academicyear=smk.academicyear and stm.ID=smk.student " +
                        "Inner Join exammaster exams " +
                        " on exams.id = smk.exam " +
                        "Inner Join subjects subj " +
                        " on subj.id = smk.examsubject " +
                        "where  stm.std='" + std + "' and stm.div='" + div + "' and stm.Academicyear='" + academicyear + "'";
            var cmd = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(table);
            con.Close();
            return table;
        }

        public string GetPercentageCountBetween91to100(string std, string div, string academicyear)
        {
            var lessthirty = string.Empty;
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            var query = "select std,div,count(distinct grno) as cnt from StudentPercentage " +
                   "where std='" + std + "' and div='" + div + "' and academicyear='" + academicyear + "' " +
                   "and Cast(percentage as decimal(7,2)) between 90.50 and 100.00  " +
                   "group by std,div ";
            var cmd = new SqlCommand(query, con);
            SqlDataReader three = cmd.ExecuteReader();
            while (three.Read())
            {
                lessthirty = three["cnt"].ToString();
            }
            three.Close();
            con.Close();
            return lessthirty;
        }

        public string GetPercentageCountBetween81to91(string std, string div, string academicyear)
        {
            var lessthirty = string.Empty;
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            var query = "select std,div,count(distinct grno) as cnt from StudentPercentage " +
                   "where std='" + std + "' and div='" + div + "'  and academicyear='" + academicyear + "' " +
                   "and Cast(percentage as decimal(7,2)) between 80.50 and 90.49  " +
                   "group by std,div ";
            var cmd = new SqlCommand(query, con);
            SqlDataReader three = cmd.ExecuteReader();
            while (three.Read())
            {
                lessthirty = three["cnt"].ToString();
            }
            three.Close();
            con.Close();
            return lessthirty;
        }

        public string GetPercentageCountBetween71to81(string std, string div, string academicyear)
        {
            var lessthirty = string.Empty;
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            var query = "select std,div,count(distinct grno) as cnt from StudentPercentage " +
                   "where std='" + std + "' and div='" + div + "' and  academicyear='" + academicyear + "' " +
                   "and Cast(percentage as decimal(7,2)) between 70.50 and 80.49  " +
                   "group by std,div ";
            var cmd = new SqlCommand(query, con);
            SqlDataReader three = cmd.ExecuteReader();
            while (three.Read())
            {
                lessthirty = three["cnt"].ToString();
            }
            three.Close();
            con.Close();
            return lessthirty;
        }

        public string GetPercentageCountBetween61to71(string std, string div, string academicyear)
        {
            var lessthirty = string.Empty;
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            var query = "select std,div,count(distinct grno) as cnt from StudentPercentage " +
                   "where std='" + std + "' and div='" + div + "' and academicyear='" + academicyear + "' " +
                   "and Cast(percentage as decimal(7,2)) between 60.50 and 70.49  " +
                   "group by std,div ";
            var cmd = new SqlCommand(query, con);
            SqlDataReader three = cmd.ExecuteReader();
            while (three.Read())
            {
                lessthirty = three["cnt"].ToString();
            }
            three.Close();
            con.Close();
            return lessthirty;
        }

        public string GetPercentageCountBetween51to61(string std, string div, string academicyear)
        {
            var lessthirty = string.Empty;
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            var query = "select std,div,count(distinct grno) as cnt from StudentPercentage " +
                   "where std='" + std + "' and div='" + div + "' and  academicyear='" + academicyear + "' " +
                   "and Cast(percentage as decimal(7,2)) between 50.50 and 60.49  " +
                   "group by std,div ";
            var cmd = new SqlCommand(query, con);
            SqlDataReader three = cmd.ExecuteReader();
            while (three.Read())
            {
                lessthirty = three["cnt"].ToString();
            }
            three.Close();
            con.Close();
            return lessthirty;
        }

        public string GetPercentageCountBetween41to51(string std, string div, string academicyear)
        {
            var lessthirty = string.Empty;
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            var query = "select std,div,count(distinct grno) as cnt from StudentPercentage " +
                   "where std='" + std + "' and div='" + div + "' and  academicyear='" + academicyear + "' " +
                   "and Cast(percentage as decimal(7,2)) between 40.50 and 50.49  " +
                   "group by std,div ";
            var cmd = new SqlCommand(query, con);
            SqlDataReader three = cmd.ExecuteReader();
            while (three.Read())
            {
                lessthirty = three["cnt"].ToString();
            }
            three.Close();
            con.Close();
            return lessthirty;
        }

        public string GetPercentageCountBetween35to40(string std, string div, string academicyear)
        {
            var lessthirty = string.Empty;
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            var query = "select std,div,count(distinct grno) as cnt from StudentPercentage " +
                   "where std='" + std + "' and div='" + div + "'  and academicyear='" + academicyear + "' " +
                   "and Cast(percentage as decimal(7,2)) between 34.50 and 40.49  " +
                   "group by std,div ";
            var cmd = new SqlCommand(query, con);
            SqlDataReader three = cmd.ExecuteReader();
            while (three.Read())
            {
                lessthirty = three["cnt"].ToString();
            }
            three.Close();
            con.Close();
            return lessthirty;
        }

        public string GetPercentageCountBetween0to35(string std, string div, string academicyear)
        {
            var lessthirty = string.Empty;
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            var query = "select std,div,count(distinct grno) as cnt from StudentPercentage " +
                    "where std='" + std + "' and div='" + div + "'  and academicyear='" + academicyear + "' " +
                    "and Cast(percentage as decimal(7,2)) between 0 and 34.49  " +
                    "group by std,div ";
            var cmd = new SqlCommand(query, con);
            SqlDataReader three = cmd.ExecuteReader();
            while (three.Read())
            {
                lessthirty = three["cnt"].ToString();
            }
            three.Close();
            con.Close();
            return lessthirty;
        }

        public CasteStd GetCastePerecentageDatasetForSchool(string std, string div, string academicyear)
        {
            CasteStd _casteDS = new CasteStd();
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            SqlCommand cmd = new SqlCommand("SP_Caste_Percentage_Report", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@std", SqlDbType.VarChar, 100).Value = std;
            cmd.Parameters.Add("@div", SqlDbType.VarChar, 100).Value = div;
            cmd.Parameters.Add("@academicyear", SqlDbType.VarChar, 100).Value = academicyear;
            SqlDataAdapter adap = new SqlDataAdapter(cmd);
            adap.Fill(_casteDS.Tables["table1"]);
            con.Close();
            return _casteDS;
        }

        public CasteStd GetCastePerecentageDatasetForCollage(string std, string div, string academicyear)
        {
            CasteStd _casteDS = new CasteStd();
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            SqlCommand cmd = new SqlCommand("SP_Caste_Percentage_Report_College", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@std", SqlDbType.VarChar, 100).Value = std;
            cmd.Parameters.Add("@div", SqlDbType.VarChar, 100).Value = div;
            cmd.Parameters.Add("@academicyear", SqlDbType.VarChar, 100).Value = academicyear;
            SqlDataAdapter adap = new SqlDataAdapter(cmd);
            adap.Fill(_casteDS.Tables["table1"]);
            con.Close();
            return _casteDS;
        }

        public GirlAndBoysCountModel GetGirlandBoysCounts(string std, string div, string academicyear)
        {
            var model = new GirlAndBoysCountModel();
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            var query = "select gender,count(Distinct grno) as cnt " +
                   "From studentmaster " +
                   "where academicyear='" + academicyear + "' and std='" + std + "' and div='" + div + "' " +
                   "Group By GENDER";
            var cmd = new SqlCommand(query, con);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                if (reader["gender"].ToString().Equals("F"))
                    model.totalgirls = reader["cnt"].ToString();
                else if (reader["gender"].ToString().Equals("M"))
                    model.totalboys = reader["cnt"].ToString();

            }
            reader.Close();
            con.Close();
            return model;
        }

        public string GetPerformKeyCountByStdAndDiv(string std, string div, string academicyear, string frompercent, string topercent)
        {
            var count = string.Empty;
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            var query = "select std,div,count(distinct grno) as cnt from MarksheetPerformanace " +
                            "where std='" + std + "' and div='" + div + "'  and academicyear='" + academicyear + "' " +
                            "and Cast(percentage as decimal(7,2)) between " + frompercent + " and " + topercent + "  " +
                            "group by std,div ";
            var cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                count = reader["cnt"].ToString();
            }
            reader.Close();
            con.Close();
            return count;
        }

        public DataTable GetPerformKeyRecordsByStdAndDiv(string std, string div, string academicyear, string frompercent, string topercent)
        {
            var perfform_key = new DataTable();
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            var query = "select std,div,Subjectname,count(Distinct grno) as cnt " +
                        "from MarksheetPerformanace " +
                        "where std='" + std + "' and div='" + div + "'  and academicyear='" + academicyear + "' and total <> 0 " +
                        // "and Round(( Cast(total as float)/2),2,0) between 80.50 and 100 " +
                        "and Round(( Cast(total as float)/2),2,0) between " + frompercent + " and " + topercent + " " +
                        "group by std,div,Subjectname ";
            var cmd = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(perfform_key);
            con.Close();
            return perfform_key;
        }

        public void CalcuatePercentageIToVII(string std, string div, string academicyear,
           int stdid, int examid, string examids)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query = "";
            query = "Select (Lname+' '+fname+' '+MNAME) as name ,std,div,rollno,grno, id From studentmaster where std='" + std + "' and div='" + div + "' and academicyear='" + academicyear + "' ";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter adap = new SqlDataAdapter(cmd);
            DataTable stutbl = new DataTable();
            adap.Fill(stutbl);

            var subjects = new List<SubjectModel>();
            query = "select Distinct Cast([srno] as int) as [srno],subject.id, subject.subject From subjectmaster  subjectma INNER JOIN subjects subject ON subjectma.subject = subject.id where std='" + stdid + "' and examname= '" + examid + "' order by srno;";
            cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                subjects.Add(new SubjectModel
                {
                    id = Convert.ToInt16(reader[1]),
                    subject = reader[2].ToString(),
                });
            }
            reader.Close();

            double totla = 0, percentage = 0;
            double total = 0;
            double studtotal = 0;
            double gracetotal = 0;

            if (std == "I" || std == "II")
            {
                foreach (DataRow row in stutbl.Rows)
                {
                    var studentid = Convert.ToInt16(row["id"]);
                    studtotal = 0;
                    foreach (var examsubject in subjects)
                    {
                        totla = 0; total = 0;
                        string grade = "-";
                        if (examsubject.subject.Equals(ResultSubjectLookup.eng))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();

                            total = totla / 2;
                            studtotal = studtotal + totla;

                            query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                            cmd = new SqlCommand(query, con);
                            var gradereader = cmd.ExecuteReader();
                            while (gradereader.Read())
                            {
                                grade = gradereader[0].ToString();
                            }
                            gradereader.Close();
                        }

                        if (examsubject.subject.Equals(ResultSubjectLookup.mar))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();
                            total = totla / 2;
                            studtotal = studtotal + totla;

                            query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                            cmd = new SqlCommand(query, con);
                            var gradereader = cmd.ExecuteReader();
                            while (gradereader.Read())
                            {
                                grade = gradereader[0].ToString();
                            }
                            gradereader.Close();
                        }

                        if (examsubject.subject.Equals(ResultSubjectLookup.maths))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();
                            total = totla / 2;
                            studtotal = studtotal + totla;

                            query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                            cmd = new SqlCommand(query, con);
                            var gradereader = cmd.ExecuteReader();
                            while (gradereader.Read())
                            {
                                grade = gradereader[0].ToString();
                            }
                            gradereader.Close();
                        }

                        if (examsubject.subject.Equals(ResultSubjectLookup.evs))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();
                            total = totla / 2;
                            // studtotal = studtotal + totla;

                            query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                            cmd = new SqlCommand(query, con);
                            var gradereader = cmd.ExecuteReader();
                            while (gradereader.Read())
                            {
                                grade = gradereader[0].ToString();
                            }
                            gradereader.Close();
                        }

                        if (examsubject.subject.Equals(ResultSubjectLookup.we))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();
                            total = totla / 2;
                            studtotal = studtotal + totla;

                            query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                            cmd = new SqlCommand(query, con);
                            var gradereader = cmd.ExecuteReader();
                            while (gradereader.Read())
                            {
                                grade = gradereader[0].ToString();
                            }
                            gradereader.Close();
                        }

                        if (examsubject.subject.Equals(ResultSubjectLookup.pt))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();
                            total = totla / 2;
                            studtotal = studtotal + totla;

                            query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                            cmd = new SqlCommand(query, con);
                            var gradereader = cmd.ExecuteReader();
                            while (gradereader.Read())
                            {
                                grade = gradereader[0].ToString();
                            }
                            gradereader.Close();
                        }

                        if (examsubject.subject.Equals(ResultSubjectLookup.art))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();
                            total = totla / 2;
                            studtotal = studtotal + totla;

                            query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                            cmd = new SqlCommand(query, con);
                            var gradereader = cmd.ExecuteReader();
                            while (gradereader.Read())
                            {
                                grade = gradereader[0].ToString();
                            }
                            gradereader.Close();
                        }

                        query = "Delete from MarksheetPerformanace  where std='" + row["std"].ToString() + "' and grno='" + row["grno"].ToString() + "' and Subjectname='" + examsubject.subject + "' and Academicyear='" + academicyear + "'";
                        cmd = new SqlCommand(query, con);
                        cmd.ExecuteNonQuery();

                        query = " insert into MarksheetPerformanace (Rollno,Grno,std,div,Studentname,Subjectname,Total,finaltotal,Grade,academicyear) " +
                                    "values('" + row["rollno"].ToString() + "','" + row["grno"].ToString() + "','" + row["std"].ToString() + "','" + row["div"].ToString() + "','" + row["name"].ToString() + "','" + examsubject.subject + "','" + totla + "','" + total + "','" + grade + "','" + academicyear + "') ";
                        cmd = new SqlCommand(query, con);
                        cmd.ExecuteNonQuery();

                    }
                    percentage = (Convert.ToDouble(studtotal) * 100) / 1200;
                    string percent_grade = "-";
                    query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                    cmd = new SqlCommand(query, con);
                    var percentgradereader = cmd.ExecuteReader();
                    while (percentgradereader.Read())
                    {
                        percent_grade = percentgradereader[0].ToString();
                    }
                    percentgradereader.Close();
                    query = "update MarksheetPerformanace set [percentage]='" + percentage.ToString("00.00") + "',[percent_grade]='" + percent_grade + "',finaltotal='" + studtotal + "' " +
                            "where std='" + std + "' and div='" + div + "' and  grno='" + row["grno"].ToString() + "' and Academicyear='" + academicyear + "'";
                    cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                }
            }
            else if (std == "III" || std == "IV")
            {
                foreach (DataRow row in stutbl.Rows)
                {
                    var studentid = Convert.ToInt16(row["id"]);
                    studtotal = 0;
                    foreach (var examsubject in subjects)
                    {
                        totla = 0; total = 0; string grade = "-";
                        if (examsubject.subject.Equals(ResultSubjectLookup.eng))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();
                            total = totla / 2;
                            studtotal = studtotal + totla;
                            query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                            cmd = new SqlCommand(query, con);
                            var gradereader = cmd.ExecuteReader();
                            while (gradereader.Read())
                            {
                                grade = gradereader[0].ToString();
                            }
                            gradereader.Close();
                        }

                        if (examsubject.subject.Equals(ResultSubjectLookup.mar))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();
                            total = totla / 2;
                            studtotal = studtotal + totla;
                            query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                            cmd = new SqlCommand(query, con);
                            var gradereader = cmd.ExecuteReader();
                            while (gradereader.Read())
                            {
                                grade = gradereader[0].ToString();
                            }
                            gradereader.Close();
                        }

                        if (examsubject.subject.Equals(ResultSubjectLookup.hindi))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();
                            total = totla / 2;
                            studtotal = studtotal + totla;
                            query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                            cmd = new SqlCommand(query, con);
                            var gradereader = cmd.ExecuteReader();
                            while (gradereader.Read())
                            {
                                grade = gradereader[0].ToString();
                            }
                            gradereader.Close();
                        }

                        if (examsubject.subject.Equals(ResultSubjectLookup.maths))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();
                            total = totla / 2;
                            studtotal = studtotal + totla;
                            query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                            cmd = new SqlCommand(query, con);
                            var gradereader = cmd.ExecuteReader();
                            while (gradereader.Read())
                            {
                                grade = gradereader[0].ToString();
                            }
                            gradereader.Close();
                        }

                        if (examsubject.subject.Equals(ResultSubjectLookup.evs))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();
                            total = totla / 2;
                            studtotal = studtotal + totla;
                            query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                            cmd = new SqlCommand(query, con);
                            var gradereader = cmd.ExecuteReader();
                            while (gradereader.Read())
                            {
                                grade = gradereader[0].ToString();
                            }
                            gradereader.Close();
                        }

                        if (examsubject.subject.Equals(ResultSubjectLookup.we))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();
                            total = totla / 2;
                            studtotal = studtotal + totla;
                            query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                            cmd = new SqlCommand(query, con);
                            var gradereader = cmd.ExecuteReader();
                            while (gradereader.Read())
                            {
                                grade = gradereader[0].ToString();
                            }
                            gradereader.Close();
                        }

                        if (examsubject.subject.Equals(ResultSubjectLookup.art))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();
                            total = totla / 2;
                            studtotal = studtotal + totla;
                            query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                            cmd = new SqlCommand(query, con);
                            var gradereader = cmd.ExecuteReader();
                            while (gradereader.Read())
                            {
                                grade = gradereader[0].ToString();
                            }
                            gradereader.Close();
                        }

                        if (examsubject.subject.Equals(ResultSubjectLookup.pt))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();
                            total = totla / 2;
                            studtotal = studtotal + totla;
                            query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                            cmd = new SqlCommand(query, con);
                            var gradereader = cmd.ExecuteReader();
                            while (gradereader.Read())
                            {
                                grade = gradereader[0].ToString();
                            }
                            gradereader.Close();
                        }

                        query = "Delete from MarksheetPerformanace  where std='" + row["std"].ToString() + "' and grno='" + row["grno"].ToString() + "' and Subjectname='" + examsubject.subject + "' and Academicyear='" + academicyear + "'";
                        cmd = new SqlCommand(query, con);
                        cmd.ExecuteNonQuery();

                        query = " insert into MarksheetPerformanace (Rollno,Grno,std,div,Studentname,Subjectname,Total,finaltotal,Grade,academicyear) " +
                                    "values('" + row["rollno"].ToString() + "','" + row["grno"].ToString() + "','" + row["std"].ToString() + "','" + row["div"].ToString() + "','" + row["name"].ToString() + "','" + examsubject.subject + "','" + totla + "','" + studtotal + "','" + grade + "','" + academicyear + "') ";
                        cmd = new SqlCommand(query, con);
                        cmd.ExecuteNonQuery();

                    }
                    percentage = (Convert.ToDouble(studtotal) * 100) / 1400;

                    string percent_grade = "-";

                    query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                    cmd = new SqlCommand(query, con);
                    var percentgradereader = cmd.ExecuteReader();
                    while (percentgradereader.Read())
                    {
                        percent_grade = percentgradereader[0].ToString();
                    }
                    percentgradereader.Close();

                    query = "update MarksheetPerformanace set [percentage]='" + percentage.ToString("00.00") + "',[percent_grade]='" + percent_grade + "',finaltotal='" + studtotal + "' " +
                            "where std='" + std + "' and div='" + div + "' and  grno='" + row["grno"].ToString() + "' and Academicyear='" + academicyear + "'";
                    cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                }
            }
            else if (std == "V")
            {
                foreach (DataRow row in stutbl.Rows)
                {
                    var studentid = Convert.ToInt16(row["id"]);
                    studtotal = 0;
                    foreach (var examsubject in subjects)
                    {
                        totla = 0; total = 0;
                        string grade = string.Empty;
                        if (examsubject.subject.Equals(ResultSubjectLookup.eng))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();

                            //get grace marks also
                            gracetotal = 0;
                            query = "select ISNULL(gracemrk, 0) as gracemrk From gracemarks where subjectname='" + examsubject.id + "' and student ='" + studentid + "' and examname in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerGraceMarks = cmd.ExecuteReader();
                            while (readerGraceMarks.Read())
                            {
                                gracetotal = gracetotal + Convert.ToDouble(readerGraceMarks["gracemrk"]);
                            }
                            readerGraceMarks.Close();

                            total = totla;
                            total = total + gracetotal;
                            studtotal = studtotal + totla + gracetotal;
                        }

                        if (examsubject.subject.Equals(ResultSubjectLookup.mar))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();

                            //get grace marks also
                            gracetotal = 0;
                            query = "select ISNULL(gracemrk, 0) as gracemrk From gracemarks where subjectname='" + examsubject.id + "' and student ='" + studentid + "' and examname in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerGraceMarks = cmd.ExecuteReader();
                            while (readerGraceMarks.Read())
                            {
                                gracetotal = gracetotal + Convert.ToDouble(readerGraceMarks["gracemrk"]);
                            }
                            readerGraceMarks.Close();

                            total = totla;
                            total = total + gracetotal;
                            studtotal = studtotal + totla + gracetotal;
                        }

                        if (examsubject.subject.Equals(ResultSubjectLookup.hindi))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();

                            //get grace marks also
                            gracetotal = 0;
                            query = "select ISNULL(gracemrk, 0) as gracemrk From gracemarks where subjectname='" + examsubject.id + "' and student ='" + studentid + "' and examname in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerGraceMarks = cmd.ExecuteReader();
                            while (readerGraceMarks.Read())
                            {
                                gracetotal = gracetotal + Convert.ToDouble(readerGraceMarks["gracemrk"]);
                            }
                            readerGraceMarks.Close();

                            total = totla;
                            total = total + gracetotal;
                            studtotal = studtotal + totla + gracetotal;
                        }

                        if (examsubject.subject.Equals(ResultSubjectLookup.maths))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();

                            //get grace marks also
                            gracetotal = 0;
                            query = "select ISNULL(gracemrk, 0) as gracemrk From gracemarks where subjectname='" + examsubject.id + "' and student ='" + studentid + "' and examname in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerGraceMarks = cmd.ExecuteReader();
                            while (readerGraceMarks.Read())
                            {
                                gracetotal = gracetotal + Convert.ToDouble(readerGraceMarks["gracemrk"]);
                            }
                            readerGraceMarks.Close();

                            total = totla;
                            total = total + gracetotal;
                            studtotal = studtotal + totla + gracetotal;
                        }

                        if (examsubject.subject.Equals(ResultSubjectLookup.evs))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();

                            //get grace marks also
                            gracetotal = 0;
                            query = "select ISNULL(gracemrk, 0) as gracemrk From gracemarks where subjectname='" + examsubject.id + "' and student ='" + studentid + "' and examname in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerGraceMarks = cmd.ExecuteReader();
                            while (readerGraceMarks.Read())
                            {
                                gracetotal = gracetotal + Convert.ToDouble(readerGraceMarks["gracemrk"]);
                            }
                            readerGraceMarks.Close();

                            total = totla;
                            total = total + gracetotal;
                            studtotal = studtotal + totla + gracetotal;
                        }

                        if (examsubject.subject.Equals(ResultSubjectLookup.art))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();

                            total = totla;

                            query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                            cmd = new SqlCommand(query, con);
                            var gradereader = cmd.ExecuteReader();
                            while (gradereader.Read())
                            {
                                grade = gradereader[0].ToString();
                            }
                            gradereader.Close();
                        }

                        if (examsubject.subject.Equals(ResultSubjectLookup.pt))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();

                            total = totla;

                            query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                            cmd = new SqlCommand(query, con);
                            var gradereader = cmd.ExecuteReader();
                            while (gradereader.Read())
                            {
                                grade = gradereader[0].ToString();
                            }
                            gradereader.Close();
                        }

                        if (examsubject.subject.Equals(ResultSubjectLookup.we))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();

                            total = totla;

                            query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                            cmd = new SqlCommand(query, con);
                            var gradereader = cmd.ExecuteReader();
                            while (gradereader.Read())
                            {
                                grade = gradereader[0].ToString();
                            }
                            gradereader.Close();
                        }

                        query = "Delete from MarksheetPerformanace  where std='" + row["std"].ToString() + "' and grno='" + row["grno"].ToString() + "' and Subjectname='" + examsubject.subject + "' and Academicyear='" + academicyear + "'";
                        cmd = new SqlCommand(query, con);
                        cmd.ExecuteNonQuery();

                        query = " insert into MarksheetPerformanace (Rollno,Grno,std,div,Studentname,Subjectname,Total,finaltotal,Grade,academicyear) " +
                                    "values('" + row["rollno"].ToString() + "','" + row["grno"].ToString() + "','" + row["std"].ToString() + "','" + row["div"].ToString() + "','" + row["name"].ToString() + "','" + examsubject.subject + "','" + totla + "','" + total + "','" + grade + "','" + academicyear + "') ";
                        cmd = new SqlCommand(query, con);
                        cmd.ExecuteNonQuery();

                    }
                    percentage = (Convert.ToDouble(studtotal) * 100) / 250;
                    string percent_grade = "-";
                    query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                    cmd = new SqlCommand(query, con);
                    var percentgradereader = cmd.ExecuteReader();
                    while (percentgradereader.Read())
                    {
                        percent_grade = percentgradereader[0].ToString();
                    }
                    percentgradereader.Close();
                    query = "update MarksheetPerformanace set [percentage]='" + percentage.ToString("00.00") + "',[percent_grade]='" + percent_grade + "',finaltotal='" + studtotal + "' " +
                            "where std='" + std + "' and div='" + div + "' and  grno='" + row["grno"].ToString() + "' and Academicyear='" + academicyear + "'";
                    cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                }
            }
            else if (std == "VI" || std == "VII")
            {
                foreach (DataRow row in stutbl.Rows)
                {
                    var studentid = Convert.ToInt16(row["id"]);
                    studtotal = 0;
                    foreach (var examsubject in subjects)
                    {
                        totla = 0; total = 0;
                        string grade = "-";
                        if (examsubject.subject.Equals(ResultSubjectLookup.eng))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();
                            total = totla / 2;
                            studtotal = studtotal + totla + gracetotal;
                            query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                            cmd = new SqlCommand(query, con);
                            var gradereader = cmd.ExecuteReader();
                            while (gradereader.Read())
                            {
                                grade = gradereader[0].ToString();
                            }
                            gradereader.Close();
                        }

                        if (examsubject.subject.Equals(ResultSubjectLookup.mar))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();
                            total = totla / 2;
                            studtotal = studtotal + totla + gracetotal;
                            query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                            cmd = new SqlCommand(query, con);
                            var gradereader = cmd.ExecuteReader();
                            while (gradereader.Read())
                            {
                                grade = gradereader[0].ToString();
                            }
                            gradereader.Close();
                        }

                        if (examsubject.subject.Equals(ResultSubjectLookup.hindi))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();
                            total = totla / 2;
                            studtotal = studtotal + totla + gracetotal;
                            query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                            cmd = new SqlCommand(query, con);
                            var gradereader = cmd.ExecuteReader();
                            while (gradereader.Read())
                            {
                                grade = gradereader[0].ToString();
                            }
                            gradereader.Close();
                        }

                        if (examsubject.subject.Equals(ResultSubjectLookup.maths))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();
                            total = totla / 2;
                            studtotal = studtotal + totla + gracetotal;
                            query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                            cmd = new SqlCommand(query, con);
                            var gradereader = cmd.ExecuteReader();
                            while (gradereader.Read())
                            {
                                grade = gradereader[0].ToString();
                            }
                            gradereader.Close();
                        }

                        if (examsubject.subject.Equals(ResultSubjectLookup.sci))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();
                            total = totla / 2;
                            studtotal = studtotal + totla + gracetotal;
                            query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                            cmd = new SqlCommand(query, con);
                            var gradereader = cmd.ExecuteReader();
                            while (gradereader.Read())
                            {
                                grade = gradereader[0].ToString();
                            }
                            gradereader.Close();
                        }

                        if (examsubject.subject.Equals(ResultSubjectLookup.socstudy))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();
                            total = totla / 2;
                            studtotal = studtotal + totla + gracetotal;
                            query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                            cmd = new SqlCommand(query, con);
                            var gradereader = cmd.ExecuteReader();
                            while (gradereader.Read())
                            {
                                grade = gradereader[0].ToString();
                            }
                            gradereader.Close();
                        }

                        if (examsubject.subject.Equals(ResultSubjectLookup.art))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();
                            total = totla / 2;
                            studtotal = studtotal + totla + gracetotal;
                            query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                            cmd = new SqlCommand(query, con);
                            var gradereader = cmd.ExecuteReader();
                            while (gradereader.Read())
                            {
                                grade = gradereader[0].ToString();
                            }
                            gradereader.Close();
                        }

                        if (examsubject.subject.Equals(ResultSubjectLookup.pt))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();
                            total = totla / 2;
                            studtotal = studtotal + totla + gracetotal;
                            query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                            cmd = new SqlCommand(query, con);
                            var gradereader = cmd.ExecuteReader();
                            while (gradereader.Read())
                            {
                                grade = gradereader[0].ToString();
                            }
                            gradereader.Close();
                        }

                        if (examsubject.subject.Equals(ResultSubjectLookup.we))
                        {
                            totla = 0; total = 0;
                            //check for both exams
                            query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                            cmd = new SqlCommand(query, con);
                            var readerMarks = cmd.ExecuteReader();
                            while (readerMarks.Read())
                            {
                                totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                            }
                            readerMarks.Close();
                            total = totla / 2;
                            studtotal = studtotal + totla + gracetotal;
                            query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                            cmd = new SqlCommand(query, con);
                            var gradereader = cmd.ExecuteReader();
                            while (gradereader.Read())
                            {
                                grade = gradereader[0].ToString();
                            }
                            gradereader.Close();
                        }

                        query = "Delete from MarksheetPerformanace  where std='" + row["std"].ToString() + "' and grno='" + row["grno"].ToString() + "' and Subjectname='" + examsubject.subject + "' and Academicyear='" + academicyear + "'";
                        cmd = new SqlCommand(query, con);
                        cmd.ExecuteNonQuery();

                        query = " insert into MarksheetPerformanace (Rollno,Grno,std,div,Studentname,Subjectname,Total,finaltotal,Grade,academicyear) " +
                                    "values('" + row["rollno"].ToString() + "','" + row["grno"].ToString() + "','" + row["std"].ToString() + "','" + row["div"].ToString() + "','" + row["name"].ToString() + "','" + examsubject.subject + "','" + totla + "','" + total + "','" + grade + "','" + academicyear + "') ";
                        cmd = new SqlCommand(query, con);
                        cmd.ExecuteNonQuery();

                    }

                    percentage = (Convert.ToDouble(studtotal) * 100) / 1800;

                    string percent_grade = "-";

                    query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                    cmd = new SqlCommand(query, con);
                    var percentgradereader = cmd.ExecuteReader();
                    while (percentgradereader.Read())
                    {
                        percent_grade = percentgradereader[0].ToString();
                    }
                    percentgradereader.Close();

                    query = "update MarksheetPerformanace set [percentage]='" + percentage.ToString("00.00") + "',[percent_grade]='" + percent_grade + "',finaltotal='" + studtotal + "' " +
                            "where std='" + std + "' and div='" + div + "' and  grno='" + row["grno"].ToString() + "' and Academicyear='" + academicyear + "'";
                    cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                }
            }
            con.Close();
        }

        public Std_Grade_ds GetStandardGradeDatasetForStdIToVII(string std, string div, string academicyear)
        {
            Std_Grade_ds stdds = new Std_Grade_ds();
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            SqlCommand cmd = new SqlCommand("SP_STD_GRADE_REPORT", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@academicyear", SqlDbType.VarChar, 100).Value = academicyear;
            SqlDataAdapter adap = new SqlDataAdapter(cmd);
            adap.Fill(stdds.Tables["DataTable1"]);
            con.Close();
            return stdds;
        }

        public void CalcuatePercentageVIII(string std, string div, string academicyear,
            int stdid, int examid, string examids)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query = "";
            query = "Select (Lname+' '+fname+' '+MNAME) as name ,std,div,rollno,grno, id From studentmaster where std='" + std + "' and div='" + div + "' and academicyear='" + academicyear + "' ";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter adap = new SqlDataAdapter(cmd);
            DataTable stutbl = new DataTable();
            adap.Fill(stutbl);

            var subjects = new List<SubjectModel>();
            query = "select Distinct Cast([srno] as int) as [srno],subject.id, subject.subject From subjectmaster  subjectma INNER JOIN subjects subject ON subjectma.subject = subject.id where std='" + stdid + "' and examname= '" + examid + "' order by srno;";
            cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                subjects.Add(new SubjectModel
                {
                    id = Convert.ToInt16(reader[1]),
                    subject = reader[2].ToString(),
                });
            }
            reader.Close();

            double totla = 0, percentage = 0;
            double total = 0;
            double studtotal = 0;
            double gracetotal = 0;
            string grade = "-";

            foreach (DataRow row in stutbl.Rows)
            {
                var studentid = Convert.ToInt16(row["id"]);
                studtotal = 0;
                foreach (var examsubject in subjects)
                {
                    totla = 0; total = 0;
                    if (examsubject.subject.Equals(ResultSubjectLookup.eng))
                    {
                        totla = 0; total = 0;
                        //check for both exams
                        query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                        cmd = new SqlCommand(query, con);
                        var readerMarks = cmd.ExecuteReader();
                        while (readerMarks.Read())
                        {
                            totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                        }
                        readerMarks.Close();

                        //get grace marks also
                        gracetotal = 0;
                        query = "select ISNULL(gracemrk, 0) as gracemrk From gracemarks where subjectname='" + examsubject.id + "' and student ='" + studentid + "' and examname in(" + examids + ")";
                        cmd = new SqlCommand(query, con);
                        var readerGraceMarks = cmd.ExecuteReader();
                        while (readerGraceMarks.Read())
                        {
                            gracetotal = gracetotal + Convert.ToDouble(readerGraceMarks["gracemrk"]);
                        }
                        readerGraceMarks.Close();

                        total = totla / 2;
                        total = total + gracetotal;
                        studtotal = studtotal + totla + gracetotal;
                    }

                    if (examsubject.subject.Equals(ResultSubjectLookup.mar))
                    {
                        totla = 0; total = 0;
                        //check for both exams
                        query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                        cmd = new SqlCommand(query, con);
                        var readerMarks = cmd.ExecuteReader();
                        while (readerMarks.Read())
                        {
                            totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                        }
                        readerMarks.Close();

                        //get grace marks also
                        gracetotal = 0;
                        query = "select ISNULL(gracemrk, 0) as gracemrk From gracemarks where subjectname='" + examsubject.id + "' and student ='" + studentid + "' and examname in(" + examids + ")";
                        cmd = new SqlCommand(query, con);
                        var readerGraceMarks = cmd.ExecuteReader();
                        while (readerGraceMarks.Read())
                        {
                            gracetotal = gracetotal + Convert.ToDouble(readerGraceMarks["gracemrk"]);
                        }
                        readerGraceMarks.Close();

                        total = totla / 2;
                        total = total + gracetotal;
                        studtotal = studtotal + totla + gracetotal;
                    }

                    if (examsubject.subject.Equals(ResultSubjectLookup.hindi))
                    {
                        totla = 0; total = 0;
                        //check for both exams
                        query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                        cmd = new SqlCommand(query, con);
                        var readerMarks = cmd.ExecuteReader();
                        while (readerMarks.Read())
                        {
                            totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                        }
                        readerMarks.Close();

                        //get grace marks also
                        gracetotal = 0;
                        query = "select ISNULL(gracemrk, 0) as gracemrk From gracemarks where subjectname='" + examsubject.id + "' and student ='" + studentid + "' and examname in(" + examids + ")";
                        cmd = new SqlCommand(query, con);
                        var readerGraceMarks = cmd.ExecuteReader();
                        while (readerGraceMarks.Read())
                        {
                            gracetotal = gracetotal + Convert.ToDouble(readerGraceMarks["gracemrk"]);
                        }
                        readerGraceMarks.Close();

                        total = totla / 2;
                        total = total + gracetotal;
                        studtotal = studtotal + totla + gracetotal;
                    }

                    if (examsubject.subject.Equals(ResultSubjectLookup.maths))
                    {
                        totla = 0; total = 0;
                        //check for both exams
                        query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                        cmd = new SqlCommand(query, con);
                        var readerMarks = cmd.ExecuteReader();
                        while (readerMarks.Read())
                        {
                            totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                        }
                        readerMarks.Close();

                        //get grace marks also
                        gracetotal = 0;
                        query = "select ISNULL(gracemrk, 0) as gracemrk From gracemarks where subjectname='" + examsubject.id + "' and student ='" + studentid + "' and examname in(" + examids + ")";
                        cmd = new SqlCommand(query, con);
                        var readerGraceMarks = cmd.ExecuteReader();
                        while (readerGraceMarks.Read())
                        {
                            gracetotal = gracetotal + Convert.ToDouble(readerGraceMarks["gracemrk"]);
                        }
                        readerGraceMarks.Close();

                        total = totla / 2;
                        total = total + gracetotal;
                        studtotal = studtotal + totla + gracetotal;
                    }

                    if (examsubject.subject.Equals(ResultSubjectLookup.sci))
                    {
                        totla = 0; total = 0;
                        //check for both exams
                        query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                        cmd = new SqlCommand(query, con);
                        var readerMarks = cmd.ExecuteReader();
                        while (readerMarks.Read())
                        {
                            totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                        }
                        readerMarks.Close();

                        //get grace marks also
                        gracetotal = 0;
                        query = "select ISNULL(gracemrk, 0) as gracemrk From gracemarks where subjectname='" + examsubject.id + "' and student ='" + studentid + "' and examname in(" + examids + ")";
                        cmd = new SqlCommand(query, con);
                        var readerGraceMarks = cmd.ExecuteReader();
                        while (readerGraceMarks.Read())
                        {
                            gracetotal = gracetotal + Convert.ToDouble(readerGraceMarks["gracemrk"]);
                        }
                        readerGraceMarks.Close();

                        total = totla / 2;
                        total = total + gracetotal;
                        studtotal = studtotal + totla + gracetotal;
                    }

                    if (examsubject.subject.Equals(ResultSubjectLookup.socstudy))
                    {
                        totla = 0; total = 0;
                        //check for both exams
                        query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                        cmd = new SqlCommand(query, con);
                        var readerMarks = cmd.ExecuteReader();
                        while (readerMarks.Read())
                        {
                            totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                        }
                        readerMarks.Close();

                        //get grace marks also
                        gracetotal = 0;
                        query = "select ISNULL(gracemrk, 0) as gracemrk From gracemarks where subjectname='" + examsubject.id + "' and student ='" + studentid + "' and examname in(" + examids + ")";
                        cmd = new SqlCommand(query, con);
                        var readerGraceMarks = cmd.ExecuteReader();
                        while (readerGraceMarks.Read())
                        {
                            gracetotal = gracetotal + Convert.ToDouble(readerGraceMarks["gracemrk"]);
                        }
                        readerGraceMarks.Close();

                        total = totla / 2;
                        total = total + gracetotal;
                        studtotal = studtotal + totla + gracetotal;
                    }

                    if (examsubject.subject.Equals(ResultSubjectLookup.art))
                    {
                        totla = 0; total = 0;
                        //check for both exams
                        query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                        cmd = new SqlCommand(query, con);
                        var readerMarks = cmd.ExecuteReader();
                        while (readerMarks.Read())
                        {
                            totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                        }
                        readerMarks.Close();

                        total = totla / 2;
                        studtotal = studtotal + totla + gracetotal;

                        query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                        cmd = new SqlCommand(query, con);
                        var gradereader = cmd.ExecuteReader();
                        while (gradereader.Read())
                        {
                            grade = gradereader[0].ToString();
                        }
                        gradereader.Close();
                    }

                    if (examsubject.subject.Equals(ResultSubjectLookup.pt))
                    {
                        totla = 0; total = 0;
                        //check for both exams
                        query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                        cmd = new SqlCommand(query, con);
                        var readerMarks = cmd.ExecuteReader();
                        while (readerMarks.Read())
                        {
                            totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                        }
                        readerMarks.Close();

                        total = totla / 2;
                        studtotal = studtotal + totla + gracetotal;

                        query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                        cmd = new SqlCommand(query, con);
                        var gradereader = cmd.ExecuteReader();
                        while (gradereader.Read())
                        {
                            grade = gradereader[0].ToString();
                        }
                        gradereader.Close();
                    }

                    if (examsubject.subject.Equals(ResultSubjectLookup.we))
                    {
                        totla = 0; total = 0;
                        //check for both exams
                        query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                        cmd = new SqlCommand(query, con);
                        var readerMarks = cmd.ExecuteReader();
                        while (readerMarks.Read())
                        {
                            totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                        }
                        readerMarks.Close();

                        total = totla / 2;
                        studtotal = studtotal + totla + gracetotal;

                        query = "select g.grade AS grade from standardgrades sg inner join grades g ON sg.grade = g.id where CAST('" + total + "' AS float) between minmarks and maxmarks and sg.standard = " + stdid;
                        cmd = new SqlCommand(query, con);
                        var gradereader = cmd.ExecuteReader();
                        while (gradereader.Read())
                        {
                            grade = gradereader[0].ToString();
                        }
                        gradereader.Close();
                    }

                    query = "Delete from MarksheetPerformanace  where std='" + row["std"].ToString() + "' and grno='" + row["grno"].ToString() + "' and Subjectname='" + examsubject.subject + "'";
                    cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();

                    query = " insert into MarksheetPerformanace (Rollno,Grno,std,div,Studentname,Subjectname,Total,finaltotal,academicyear) " +
                                "values('" + row["rollno"].ToString() + "','" + row["grno"].ToString() + "','" + row["std"].ToString() + "','" + row["div"].ToString() + "','" + row["name"].ToString() + "','" + examsubject.subject + "','" + totla + "','" + total + "','" + academicyear + "') ";
                    cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();

                }
                percentage = (Convert.ToDouble(studtotal) * 100) / 1200;

                query = "update MarksheetPerformanace set [percentage]='" + percentage.ToString("00.00") + "',finaltotal='" + studtotal + "' " +
                        "where std='" + std + "' and div='" + div + "' and  grno='" + row["grno"].ToString() + "' ";
                cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
            }
            con.Close();
        }


        public void CalcuatePercentageIX(string std, string div, string academicyear,
            int stdid, int examid, string examids)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query = "";
            query = "Select (Lname+' '+fname+' '+MNAME) as name ,std,div,rollno,grno, id From studentmaster where std='" + std + "' and div='" + div + "' and academicyear='" + academicyear + "' ";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter adap = new SqlDataAdapter(cmd);
            DataTable stutbl = new DataTable();
            adap.Fill(stutbl);

            var subjects = new List<SubjectModel>();
            query = "select Distinct Cast([srno] as int) as [srno],subject.id, subject.subject From subjectmaster  subjectma INNER JOIN subjects subject ON subjectma.subject = subject.id where std='" + stdid + "' and examname= '" + examid + "' order by srno;";
            cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                subjects.Add(new SubjectModel
                {
                    id = Convert.ToInt16(reader[1]),
                    subject = reader[2].ToString(),
                });
            }
            reader.Close();

            double totla = 0, percentage = 0;
            double total = 0;
            double studtotal = 0;
            double gracetotal = 0;

            foreach (DataRow row in stutbl.Rows)
            {
                var studentid = Convert.ToInt16(row["id"]);
                studtotal = 0;
                foreach (var examsubject in subjects)
                {
                    totla = 0; total = 0;
                    if (examsubject.subject.Equals(ResultSubjectLookup.eng))
                    {
                        totla = 0; total = 0;
                        //check for both exams
                        query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                        cmd = new SqlCommand(query, con);
                        var readerMarks = cmd.ExecuteReader();
                        while (readerMarks.Read())
                        {
                            totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                        }
                        readerMarks.Close();

                        //get grace marks also
                        gracetotal = 0;
                        query = "select ISNULL(gracemrk, 0) as gracemrk From gracemarks where subjectname='" + examsubject.id + "' and student ='" + studentid + "' and examname in(" + examids + ")";
                        cmd = new SqlCommand(query, con);
                        var readerGraceMarks = cmd.ExecuteReader();
                        while (readerGraceMarks.Read())
                        {
                            gracetotal = gracetotal + Convert.ToDouble(readerGraceMarks["gracemarks"]);
                        }
                        readerGraceMarks.Close();

                        total = totla / 2;
                        total = total + gracetotal;
                        studtotal = studtotal + totla + gracetotal;
                    }

                    if (examsubject.subject.Equals(ResultSubjectLookup.mar))
                    {
                        totla = 0; total = 0;
                        //check for both exams
                        query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                        cmd = new SqlCommand(query, con);
                        var readerMarks = cmd.ExecuteReader();
                        while (readerMarks.Read())
                        {
                            totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                        }
                        readerMarks.Close();

                        //get grace marks also
                        gracetotal = 0;
                        query = "select ISNULL(gracemrk, 0) as gracemrk From gracemarks where subjectname='" + examsubject.id + "' and student ='" + studentid + "' and examname in(" + examids + ")";
                        cmd = new SqlCommand(query, con);
                        var readerGraceMarks = cmd.ExecuteReader();
                        while (readerGraceMarks.Read())
                        {
                            gracetotal = gracetotal + Convert.ToDouble(readerGraceMarks["gracemarks"]);
                        }
                        readerGraceMarks.Close();

                        total = totla / 2;
                        total = total + gracetotal;
                        studtotal = studtotal + totla + gracetotal;
                    }

                    if (examsubject.subject.Equals(ResultSubjectLookup.hindi))
                    {
                        totla = 0; total = 0;
                        //check for both exams
                        query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                        cmd = new SqlCommand(query, con);
                        var readerMarks = cmd.ExecuteReader();
                        while (readerMarks.Read())
                        {
                            totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                        }
                        readerMarks.Close();

                        //get grace marks also
                        gracetotal = 0;
                        query = "select ISNULL(gracemrk, 0) as gracemrk From gracemarks where subjectname='" + examsubject.id + "' and student ='" + studentid + "' and examname in(" + examids + ")";
                        cmd = new SqlCommand(query, con);
                        var readerGraceMarks = cmd.ExecuteReader();
                        while (readerGraceMarks.Read())
                        {
                            gracetotal = gracetotal + Convert.ToDouble(readerGraceMarks["gracemarks"]);
                        }
                        readerGraceMarks.Close();

                        total = totla / 2;
                        total = total + gracetotal;
                        studtotal = studtotal + totla + gracetotal;
                    }

                    if (examsubject.subject.Equals(ResultSubjectLookup.maths))
                    {
                        totla = 0; total = 0;
                        //check for both exams
                        query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                        cmd = new SqlCommand(query, con);
                        var readerMarks = cmd.ExecuteReader();
                        while (readerMarks.Read())
                        {
                            totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                        }
                        readerMarks.Close();

                        //get grace marks also
                        gracetotal = 0;
                        query = "select ISNULL(gracemrk, 0) as gracemrk From gracemarks where subjectname='" + examsubject.id + "' and student ='" + studentid + "' and examname in(" + examids + ")";
                        cmd = new SqlCommand(query, con);
                        var readerGraceMarks = cmd.ExecuteReader();
                        while (readerGraceMarks.Read())
                        {
                            gracetotal = gracetotal + Convert.ToDouble(readerGraceMarks["gracemarks"]);
                        }
                        readerGraceMarks.Close();

                        total = totla / 2;
                        total = total + gracetotal;
                        studtotal = studtotal + totla + gracetotal;
                    }

                    if (examsubject.subject.Equals(ResultSubjectLookup.sci))
                    {
                        totla = 0; total = 0;
                        //check for both exams
                        query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                        cmd = new SqlCommand(query, con);
                        var readerMarks = cmd.ExecuteReader();
                        while (readerMarks.Read())
                        {
                            totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                        }
                        readerMarks.Close();

                        //get grace marks also
                        gracetotal = 0;
                        query = "select ISNULL(gracemrk, 0) as gracemrk From gracemarks where subjectname='" + examsubject.id + "' and student ='" + studentid + "' and examname in(" + examids + ")";
                        cmd = new SqlCommand(query, con);
                        var readerGraceMarks = cmd.ExecuteReader();
                        while (readerGraceMarks.Read())
                        {
                            gracetotal = gracetotal + Convert.ToDouble(readerGraceMarks["gracemarks"]);
                        }
                        readerGraceMarks.Close();

                        total = totla / 2;
                        total = total + gracetotal;
                        studtotal = studtotal + totla + gracetotal;
                    }

                    if (examsubject.subject.Equals(ResultSubjectLookup.socstudy))
                    {
                        totla = 0; total = 0;
                        //check for both exams
                        query = "select ISNULL(grandtotal, 0) as grandtotal From studentmarksheets where examsubject='" + examsubject.id + "' and student ='" + studentid + "' and exam in(" + examids + ")";
                        cmd = new SqlCommand(query, con);
                        var readerMarks = cmd.ExecuteReader();
                        while (readerMarks.Read())
                        {
                            totla = totla + Convert.ToDouble(readerMarks["grandtotal"]);
                        }
                        readerMarks.Close();

                        //get grace marks also
                        gracetotal = 0;
                        query = "select ISNULL(gracemrk, 0) as gracemrk From gracemarks where subjectname='" + examsubject.id + "' and student ='" + studentid + "' and examname in(" + examids + ")";
                        cmd = new SqlCommand(query, con);
                        var readerGraceMarks = cmd.ExecuteReader();
                        while (readerGraceMarks.Read())
                        {
                            gracetotal = gracetotal + Convert.ToDouble(readerGraceMarks["gracemarks"]);
                        }
                        readerGraceMarks.Close();

                        total = totla / 2;
                        total = total + gracetotal;
                        studtotal = studtotal + totla + gracetotal;
                    }

                    query = "Delete from MarksheetPerformanace  where std='" + row["std"].ToString() + "' and grno='" + row["grno"].ToString() + "' and Subjectname='" + examsubject.subject + "'";
                    cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();

                    query = " insert into MarksheetPerformanace (Rollno,Grno,std,div,Studentname,Subjectname,Total,finaltotal,academicyear) " +
                                "values('" + row["rollno"].ToString() + "','" + row["grno"].ToString() + "','" + row["std"].ToString() + "','" + row["div"].ToString() + "','" + row["name"].ToString() + "','" + examsubject.subject + "','" + totla + "','" + total + "','" + academicyear + "') ";
                    cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();

                }
                percentage = (Convert.ToDouble(studtotal) * 100) / 1200;

                query = "update MarksheetPerformanace set [percentage]='" + percentage.ToString("00.00") + "',finaltotal='" + studtotal + "' " +
                        "where std='" + std + "' and div='" + div + "' and  grno='" + row["grno"].ToString() + "' ";
                cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
            }
            con.Close();
        }

        public void CalcuatePercentageXI(string std, string div, string academicyear)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            DataTable studenttable = new DataTable();
            int total8 = 0, total9 = 0, total1_2 = 0, total3_4 = 0, total5 = 0, total6_7 = 0, totalcollege = 0;
            total8 = 360; total9 = 1200; total1_2 = 1200; total3_4 = 1400; total5 = 250; total6_7 = 1800; totalcollege = 600;
            int total = 0;
            double percentage = 0;
            string query = "";
            query = "select schoolsection,std,div,grno,fullname,gender,Id From studentmaster where std='" + std + "' and div='" + div + "' and academicyear='" + academicyear + "';";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter adap = new SqlDataAdapter(cmd);
            adap.Fill(studenttable);
            foreach (DataRow row in studenttable.Rows)
            {
                total = 0; percentage = 0;
                if (row["std"].ToString().Equals("I") || row["std"].ToString().Equals("II"))
                {
                    query = "select sum(Convert(int,total)) from studentmarksheets where academicyear='" + academicyear + "' and std='" + row["std"].ToString() + "' and grno='" + row["grno"].ToString() + "' and IsNumeric(total) = 1 and Subjectname <> 'EVS';";
                }
                else if (row["std"].ToString().Equals("III") || row["std"].ToString().Equals("IV"))
                {
                    query = "select sum(Convert(int,total)) from studentmarksheets where academicyear='" + academicyear + "' and std='" + row["std"].ToString() + "' and grno='" + row["grno"].ToString() + "' and IsNumeric(total) = 1 and Subjectname <> 'Hindi';";
                }
                else if (row["std"].ToString().Equals("V"))
                {
                    query = "select sum(Convert(int,total)) from studentmarksheets where academicyear='" + academicyear + "' and std='" + row["std"].ToString() + "' and grno='" + row["grno"].ToString() + "' and IsNumeric(total) = 1 and Subjectname not in('Art','P.T.','W.E.');";
                }
                else if (row["std"].ToString().Equals("VI") || row["std"].ToString().Equals("VII"))
                {
                    query = "select sum(Convert(int,total)) from studentmarksheets where academicyear='" + academicyear + "' and std='" + row["std"].ToString() + "' and grno='" + row["grno"].ToString() + "' and IsNumeric(total) = 1 ;";
                }
                else if (row["std"].ToString().Equals("VIII"))
                {
                    query = "select sum(Convert(int,total)) from studentmarksheets where academicyear='" + academicyear + "' and std='" + row["std"].ToString() + "' and grno='" + row["grno"].ToString() + "' and IsNumeric(total) = 1 and Subjectname not in('Art','P.T.','W.E.');";
                }
                else if (row["std"].ToString().Equals("IX"))
                {
                    query = "select sum(Convert(int,total)) from studentmarksheets where academicyear='" + academicyear + "' and std='" + row["std"].ToString() + "' and grno='" + row["grno"].ToString() + "' and IsNumeric(total) = 1;";
                }
                else
                {
                    query = "select sum(A1.total) " +
                           "From ( " +
                           "select examsubject,sum(distinct Convert(float,average)) as total " +
                           "from studentmarksheets " +
                           "where academicyear='" + academicyear + "' and student ='" + row["Id"] + "' and IsNumeric(average) = 1 " +
                           "group by examsubject " +
                           ") as A1";

                }
                cmd = new SqlCommand(query, con);
                object obj = cmd.ExecuteScalar();
                if (DBNull.Value.Equals(obj))
                {
                    total = 0;
                }
                else
                {
                    total = Convert.ToInt32(obj);
                }
                if (row["std"].ToString().Equals("I") || row["std"].ToString().Equals("II"))
                {
                    percentage = Convert.ToDouble((total * 100)) / total1_2;
                }
                else if (row["std"].ToString().Equals("III") || row["std"].ToString().Equals("IV"))
                {
                    percentage = Convert.ToDouble((total * 100)) / total3_4;
                }
                else if (row["std"].ToString().Equals("V"))
                {
                    percentage = Convert.ToDouble((total * 100)) / total5;
                }
                else if (row["std"].ToString().Equals("VI") || row["std"].ToString().Equals("VII"))
                {
                    percentage = Convert.ToDouble((total * 100)) / total6_7;
                }
                else if (row["std"].ToString().Equals("VIII"))
                {
                    percentage = Convert.ToDouble((total * 100)) / total8;
                }
                else if (row["std"].ToString().Equals("IX"))
                {
                    percentage = Convert.ToDouble((total * 100)) / total9;
                }
                else
                {
                    percentage = Convert.ToDouble((total * 100)) / totalcollege;
                }
                if (percentage.ToString().Length == 0)
                {
                    percentage = 0;
                }
                query = "Select Count(*) From StudentPercentage where std='" + row["std"].ToString() + "' and grno='" + row["grno"].ToString() + "' and academicyear='" + academicyear + "';";
                cmd = new SqlCommand(query, con);
                int count = (int)cmd.ExecuteScalar();
                if (count == 0)
                {
                    if (row["std"].ToString().Equals("I") || row["std"].ToString().Equals("II"))
                    {
                        query = "insert into StudentPercentage(section,std,div,grno,studentname,totalmarks,outoff,percentage,academicyear,gender) values('" + row["schoolsection"].ToString() + "','" + row["std"].ToString() + "','" + row["div"].ToString() + "','" + row["grno"].ToString() + "','" + row["fullname"].ToString() + "','" + total.ToString() + "','" + total1_2.ToString() + "','" + percentage.ToString("00.00") + "','" + academicyear + "','" + row["gender"].ToString() + "');";
                    }
                    else if (row["std"].ToString().Equals("III") || row["std"].ToString().Equals("IV"))
                    {
                        query = "insert into StudentPercentage(section,std,div,grno,studentname,totalmarks,outoff,percentage,academicyear,gender) values('" + row["schoolsection"].ToString() + "','" + row["std"].ToString() + "','" + row["div"].ToString() + "','" + row["grno"].ToString() + "','" + row["fullname"].ToString() + "','" + total.ToString() + "','" + total3_4.ToString() + "','" + percentage.ToString("00.00") + "','" + academicyear + "','" + row["gender"].ToString() + "');";
                    }
                    else if (row["std"].ToString().Equals("V"))
                    {
                        query = "insert into StudentPercentage(section,std,div,grno,studentname,totalmarks,outoff,percentage,academicyear,gender) values('" + row["schoolsection"].ToString() + "','" + row["std"].ToString() + "','" + row["div"].ToString() + "','" + row["grno"].ToString() + "','" + row["fullname"].ToString() + "','" + total.ToString() + "','" + total5.ToString() + "','" + percentage.ToString("00.00") + "','" + academicyear + "','" + row["gender"].ToString() + "');";
                    }
                    else if (row["std"].ToString().Equals("VI") || row["std"].ToString().Equals("VII"))
                    {
                        query = "insert into StudentPercentage(section,std,div,grno,studentname,totalmarks,outoff,percentage,academicyear,gender) values('" + row["schoolsection"].ToString() + "','" + row["std"].ToString() + "','" + row["div"].ToString() + "','" + row["grno"].ToString() + "','" + row["fullname"].ToString() + "','" + total.ToString() + "','" + total6_7.ToString() + "','" + percentage.ToString("00.00") + "','" + academicyear + "','" + row["gender"].ToString() + "');";
                    }
                    else if (row["std"].ToString().Equals("VIII"))
                    {
                        query = "insert into StudentPercentage(section,std,div,grno,studentname,totalmarks,outoff,percentage,academicyear,gender) values('" + row["schoolsection"].ToString() + "','" + row["std"].ToString() + "','" + row["div"].ToString() + "','" + row["grno"].ToString() + "','" + row["fullname"].ToString() + "','" + total.ToString() + "','" + total8.ToString() + "','" + percentage.ToString("00.00") + "','" + academicyear + "','" + row["gender"].ToString() + "');";
                    }
                    else if (row["std"].ToString().Equals("IX"))
                    {
                        query = "insert into StudentPercentage(section,std,div,grno,studentname,totalmarks,outoff,percentage,academicyear,gender) values('" + row["schoolsection"].ToString() + "','" + row["std"].ToString() + "','" + row["div"].ToString() + "','" + row["grno"].ToString() + "','" + row["fullname"].ToString() + "','" + total.ToString() + "','" + total9.ToString() + "','" + percentage.ToString("00.00") + "','" + academicyear + "','" + row["gender"].ToString() + "');";
                    }
                    else
                    {
                        query = "insert into StudentPercentage(section,std,div,grno,studentname,totalmarks,outoff,percentage,academicyear,gender) values('" + row["schoolsection"].ToString() + "','" + row["std"].ToString() + "','" + row["div"].ToString() + "','" + row["grno"].ToString() + "','" + row["fullname"].ToString() + "','" + total.ToString() + "','" + totalcollege.ToString() + "','" + percentage.ToString("00.00") + "','" + academicyear + "','" + row["gender"].ToString() + "');";
                    }

                    cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    if (row["std"].ToString().Equals("I") || row["std"].ToString().Equals("II"))
                    {
                        query = "update StudentPercentage set totalmarks='" + total.ToString() + "',outoff='" + total1_2.ToString() + "',percentage='" + percentage.ToString("00.00") + "',div='" + row["div"].ToString() + "',gender='" + row["gender"].ToString() + "' where std='" + row["std"].ToString() + "' and grno='" + row["grno"].ToString() + "' and academicyear='" + academicyear + "';";
                    }
                    else if (row["std"].ToString().Equals("III") || row["std"].ToString().Equals("IV"))
                    {
                        query = "update StudentPercentage set totalmarks='" + total.ToString() + "',outoff='" + total3_4.ToString() + "',percentage='" + percentage.ToString("00.00") + "',div='" + row["div"].ToString() + "',gender='" + row["gender"].ToString() + "' where std='" + row["std"].ToString() + "' and grno='" + row["grno"].ToString() + "' and academicyear='" + academicyear + "';";
                    }
                    else if (row["std"].ToString().Equals("V"))
                    {
                        query = "update StudentPercentage set totalmarks='" + total.ToString() + "',outoff='" + total5.ToString() + "',percentage='" + percentage.ToString("00.00") + "',div='" + row["div"].ToString() + "',gender='" + row["gender"].ToString() + "' where std='" + row["std"].ToString() + "' and grno='" + row["grno"].ToString() + "' and academicyear='" + academicyear + "';";
                    }
                    else if (row["std"].ToString().Equals("VI") || row["std"].ToString().Equals("VII"))
                    {
                        query = "update StudentPercentage set totalmarks='" + total.ToString() + "',outoff='" + total6_7.ToString() + "',percentage='" + percentage.ToString("00.00") + "',div='" + row["div"].ToString() + "',gender='" + row["gender"].ToString() + "' where std='" + row["std"].ToString() + "' and grno='" + row["grno"].ToString() + "' and academicyear='" + academicyear + "';";
                    }
                    else if (row["std"].ToString().Equals("VIII"))
                    {
                        query = "update StudentPercentage set totalmarks='" + total.ToString() + "',outoff='" + total8.ToString() + "',percentage='" + percentage.ToString("00.00") + "',div='" + row["div"].ToString() + "',gender='" + row["gender"].ToString() + "' where std='" + row["std"].ToString() + "' and grno='" + row["grno"].ToString() + "' and academicyear='" + academicyear + "';";
                    }
                    else if (row["std"].ToString().Equals("IX"))
                    {
                        query = "update StudentPercentage set totalmarks='" + total.ToString() + "',outoff='" + total9.ToString() + "',percentage='" + percentage.ToString("00.00") + "',div='" + row["div"].ToString() + "',gender='" + row["gender"].ToString() + "' where std='" + row["std"].ToString() + "' and grno='" + row["grno"].ToString() + "' and academicyear='" + academicyear + "';";
                    }
                    else
                    {
                        query = "update StudentPercentage set totalmarks='" + total.ToString() + "',outoff='" + totalcollege.ToString() + "',percentage='" + percentage.ToString("00.00") + "',div='" + row["div"].ToString() + "',gender='" + row["gender"].ToString() + "' where std='" + row["std"].ToString() + "' and grno='" + row["grno"].ToString() + "' and academicyear='" + academicyear + "';";
                    }
                    cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                }
            }
            con.Close();
        }
    }
}
