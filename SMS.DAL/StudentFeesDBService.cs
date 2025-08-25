using Microsoft.Data.SqlClient;
using SMS.DAL.Interfaces;
using SMS.Models.Lookups;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DAL
{
    public class StudentFeesDBService : BaseDBService, IStudentFeesDBService
    {
        public void AddFeeParticularColum(string columnname)
        {
            try
            {
                SqlConnection con = new SqlConnection(connectionstring);
                con.Open();
                String query = "alter table FeeParticular add [" + columnname + "] nvarchar(500) not null default 0;";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch (Exception ex)
            {

            }
        }

        public void AddStudetFeeCoulmn(string columnname)
        {
            try
            {
                SqlConnection con = new SqlConnection(connectionstring);
                con.Open();
                String query = "alter table StudentFees add [" + columnname + "] nvarchar(500) not null Default 0;";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch (Exception ex)
            {

            }
        }

        public string GetFeeParticularByStdAndYear(string columnname, string std, string year)
        {
            try
            {
                var amount = "0";
                SqlConnection con = new SqlConnection(connectionstring);
                con.Open();
                String query = "Select [" + columnname + "] From FeeParticular where [std-div]='" + std + "' and [academicyear]='" + year + "';";
                SqlCommand cmd = new SqlCommand(query, con);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    amount = reader[0].ToString();
                }
                con.Close();
                return amount;
            }
            catch (Exception ex)
            {
                return "0";
            }
        }

        public void RemoveFeeParticularColum(string columnname)
        {
            try
            {
                String query = "declare @table_name nvarchar(256) " +
                                    "declare @col_name nvarchar(256) " +
                                    "declare @command nvarchar(1000) " +
                                    "set @table_name=N'FeeParticular' " +
                                    "set @col_name=N'" + columnname + "' " +
                                    "Select @command='Alter Table '+ @table_name +' drop constraint '+d.name " +
                                    "from sys.tables t " +
                                    "join sys.default_constraints d " +
                                    "on d.parent_object_id=t.object_id " +
                                    "join sys.columns c " +
                                    "on c.object_id=t.object_id " +
                                    "and c.column_id=d.parent_column_id " +
                                    "where t.name=@table_name and c.name=@col_name " +
                                    "execute (@command); " +
                                    "Alter table FeeParticular drop column " + columnname + ";";
                SqlConnection con = new SqlConnection(connectionstring);
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch { }
        }

        public void RemoveStudetFeeCoulmn(string columnname)
        {
            try
            {
                String query = "declare @table_name nvarchar(256) " +
                                  "declare @col_name nvarchar(256) " +
                                  "declare @command nvarchar(1000) " +
                                  "set @table_name=N'StudentFees' " +
                                  "set @col_name=N'" + columnname + "' " +
                                  "Select @command='Alter Table '+ @table_name +' drop constraint '+d.name " +
                                  "from sys.tables t " +
                                  "join sys.default_constraints d " +
                                  "on d.parent_object_id=t.object_id " +
                                  "join sys.columns c " +
                                  "on c.object_id=t.object_id " +
                                  "and c.column_id=d.parent_column_id " +
                                  "where t.name=@table_name and c.name=@col_name " +
                                  "execute (@command); " +
                                  "Alter table StudentFees drop column " + columnname + ";";

                SqlConnection con = new SqlConnection(connectionstring);
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch(Exception ex)
            {

            }
        }

        public int CancelReceipt(string status, string reason, string accountname, string receiptdate, string receiptno, string academicyear, string username)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            String query = "Update StudentFees set [lastupdatedon] = @lastupdatedon, [lastupdatedby] = @lastupdatedby, ReceiptStatus = '" + status + "', Reason ='" + reason + "',chequecleardate='" + DateTime.Now.ToString("yyyy/MM/dd") + "',fullfees='0' where [Receiptno]=@receipt and [accountname]='" + accountname + "';";
            SqlCommand cmd5 = new SqlCommand(query, con);
            cmd5.Parameters.AddWithValue("@receipt", receiptno);
            cmd5.Parameters.AddWithValue("@lastupdatedon", DateTime.Now);
            cmd5.Parameters.AddWithValue("@lastupdatedby", username);
            cmd5.ExecuteNonQuery();

            query = "update receiptreport set receiptstatus='" + status + "' where receiptno='" + receiptno + "' and [accountname]='" + accountname + "' and academicyear='" + academicyear + "';";
            cmd5 = new SqlCommand(query, con);
            var result = cmd5.ExecuteNonQuery();
            con.Close();
            return result;
        }

        public string GetRecipetStatus(string receiptno, string account, string receiptdate)
        {
            var status = string.Empty;
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query = "select receiptno,receiptstatus From StudentFees where Receiptno='" + receiptno + "' and [accountname]='" + account + "' and (receiptstatus='" + ChequeStatusTypes.ChequeBounce + "' or receiptstatus='" + ChequeStatusTypes.Cancel + "' or receiptstatus='" + ChequeStatusTypes.ChequeCleared + "');";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                status = reader[1].ToString();
            }
            reader.Close();
            con.Close();
            return status;
        }

        public int SetReceiptStatus(string receiptno, string account,string username)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            String query = "Update StudentFees set [lastupdatedon]=@lastupdatedon, [lastupdatedby] =@lastupdatedby, ReceiptStatus = '" + ChequeStatusTypes.ChequeCleared + "',reason='',chequecleardate='" + DateTime.Now.ToString("yyyy/MM/dd") + "' where [Receiptno]=@receipt and [accountname]='" + account + "'";
            SqlCommand cmd5 = new SqlCommand(query, con);
            cmd5.Parameters.AddWithValue("@receipt", receiptno);
            cmd5.Parameters.AddWithValue("@lastupdatedon", DateTime.Now);
            cmd5.Parameters.AddWithValue("@lastupdatedby", username);
            cmd5.ExecuteNonQuery();

            query = "update receiptreport set receiptstatus='" + ChequeStatusTypes.ChequeCleared + "' where receiptno='" + receiptno + "' and [accountname]='" + account + "';";
            cmd5 = new SqlCommand(query, con);
            var result = cmd5.ExecuteNonQuery();
            con.Close();
            return result;
        }
    }
}
