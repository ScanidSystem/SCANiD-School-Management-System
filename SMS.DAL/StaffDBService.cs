using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SMS.DAL.Interfaces;
using SMS.Models.Database.Audite;
using SMS.Models.ViewModels.Audit;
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

        public async Task<List<AuditLogViewModel>> AuditAsync(string tblName, string id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
               
                List<AuditLogViewModel> auditLogs = new List<AuditLogViewModel>();
                DataTable dt = new DataTable();
                if (!string.IsNullOrEmpty(tblName)==true)
                {
                    //connection.Open();
                    string query = $"select * from AuditLog where AuditKey = @Id";
                    var command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Id", id);
                    SqlDataAdapter sqlData = new SqlDataAdapter(command);
                    sqlData.Fill(dt);  
                    await connection.OpenAsync();
                    // returns number of rows affected
                    //connection.Close();

                }
                foreach (DataRow row in dt.Rows)
                {
                    AuditLogViewModel auditLog = new AuditLogViewModel()
                    {
                        TableName = row["TableName"]?.ToString(),
                        ActionType = row["ActionType"]?.ToString(),
                        UserId = row["UserId"]?.ToString(),
                        CreateDate = row["CreateDate"] != DBNull.Value  ? Convert.ToDateTime(row["CreateDate"])  : DateTime.MinValue,
                        AuditKey= row["AuditKey"]==DBNull.Value ? null : row["AuditKey"].ToString(),
                        NewValues = row["NewValues"]==DBNull.Value?null: row["NewValues"].ToString(),
                        OldValues = row["OldValues"] ==DBNull.Value?null: row["OldValues"].ToString(),
                        KeyId = row["KeyId"] ==DBNull.Value?0:Convert.ToInt32(row["KeyId"]),

                    };
                    auditLogs.Add(auditLog);
                }
                return auditLogs.ToList();
            }
        }


        public async Task<int> DeleteAsync(string tblName, int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                int count = 0;
                if (!string.IsNullOrEmpty(tblName) == true)
                {
                    //connection.Open();
                    string query = $"UPDATE [{tblName}] SET isactive = 0 WHERE ID = @Id";
                    var command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Id", id);
                    await connection.OpenAsync();
                    count = await command.ExecuteNonQueryAsync(); // returns number of rows affected
                   // connection.Close();
                }

                return count;
            }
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
