using Microsoft.Data.SqlClient;
using SMS.DAL.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DAL
{
    public class FeeParticularDBService : BaseDBService, IFeeParticularDBService
    {
        public List<string> GetFeeParticularColumns()
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            List<string> columnames = new List<string>();
            string query = "select Column_Name from INFORMATION_SCHEMA.COLUMNS where TABLE_NAME='FeeParticular';";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                columnames.Add(reader[0].ToString());
            }
            reader.Close();
            con.Close();
            return columnames;
        }

        public DataTable GetParticularDetails(string builder, string academicyear)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            DataTable feeparticular = new DataTable();
            var query = "Select " + builder + " From FeeParticular where academicyear='" + academicyear + "';";
            var cmd = new SqlCommand(query, con);
            SqlDataAdapter adap = new SqlDataAdapter(cmd);
            adap.Fill(feeparticular);
            con.Close();
            return feeparticular;
        }

        public void RemoveParticularDetails(string academicyear)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            var query = "Delete from FeeParticular where academicyear='" + academicyear + "';";
            var cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void AddParticular(string colbuilder, string valbuilder)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            var query = "insert into FeeParticular(" + colbuilder + ") values(" + valbuilder + ");";
            var cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public int GetFeeParticularDetailsByStandardAndAcademicYear(string stdanard, string academicyear)
        {
            var count = 0;
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            String query = "Select Count(*) From FeeParticular where [Std-Div]=@stddiv2 and [academicyear]='" + academicyear + "'";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@stddiv2", stdanard);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                count = Convert.ToInt32(reader[0]);
            }
            reader.Close();
            con.Close();
            return count;
        }

        public void SaveParticularStandard(string standard, string academicyear,string username)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            String query = "insert into FeeParticular([Std-Div],[academicyear],[createdon],[createdby]) values(@stddiv,@academicyear,@createdon,@createdby);";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@stddiv", standard);
            cmd.Parameters.AddWithValue("@academicyear", academicyear);
            cmd.Parameters.AddWithValue("@createdon", DateTime.Now);
            cmd.Parameters.AddWithValue("@createdby", username);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void SaveParticularHeader(string fees, string feesheader, string standardcolumnname, string standard, string academicyear, string Total, string username)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            String query = "update FeeParticular set lastupdatedon = @lastupdatedon, lastupdatedby = @lastupdatedby, Total = '" + Total + "',  [" + feesheader + "] = @celltext where [" + standardcolumnname + "]='" + standard + "' and [academicyear]='" + academicyear + "';";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@celltext", fees);
            cmd.Parameters.AddWithValue("@lastupdatedon", DateTime.Now);
            cmd.Parameters.AddWithValue("@lastupdatedby", username);
            cmd.ExecuteNonQuery();
            con.Close();
        }
    }
}
