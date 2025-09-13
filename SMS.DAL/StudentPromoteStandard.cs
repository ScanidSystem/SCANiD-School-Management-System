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
    public class StudentPromoteStandard: IStudentPromoteStandard
    {
        private readonly string _connectionString;

        public StudentPromoteStandard(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("SMSAppDBContext");
        }
        public DataTable GetPromotedList()
        {
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            SqlCommand cmd = new SqlCommand("GetPromotedlist", con);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter adap = new SqlDataAdapter(cmd);
            DataTable dbtable = new DataTable();
            adap.Fill(dbtable);
            con.Close();
            return dbtable;
        }
    }
}
