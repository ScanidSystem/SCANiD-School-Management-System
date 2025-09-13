using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SMS.DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DAL
{
    public class StaffDBService: IStaffDBService
    {
        private readonly string _connectionString;
        public StaffDBService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("SMSAppDBContext");
        }

        public DataTable GetById(int id)
        {
            throw new NotImplementedException();
        }

        public DataTable GetStaffList()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("GetStaffList", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }


        public int Delete(string tblName, int id)
        {
            // Map short name "staff" to actual table name
            //string tableName = tblName.ToLower() switch
            //{
            //    "staff" => "staffmaster",
            //    _ => throw new ArgumentException("Invalid table name.")
            //};

            int result = 0;

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();

                string query = $"UPDATE [{tblName}] SET isactive = 0 WHERE ID = @Id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    result = cmd.ExecuteNonQuery();
                }

                con.Close();
            }

            return result;
        }

        public DataTable Search(string q)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("GetStaffList", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@q", q);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
                con.Close();
            }

            return dt;
        }

        
    }
}
