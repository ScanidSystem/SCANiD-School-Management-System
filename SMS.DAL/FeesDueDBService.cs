using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using SMS.DAL.Interfaces;
using SMS.Models.Infrastucture;
using SMS.Models.Lookups;
using SMS.Models.ViewModels.Fees;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DAL
{
    public class FeesDueDBService : BaseDBService, IFeesDueDBService
    {
        public Int64 GetPaidTotal(string std, string grno, string academicyear)
        {
            Int64 paidtotal = 0;
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            String query = "Select receiptno,receiptdate,amtpaid From studentfees where std='" + std + "' and grno='" + grno + "' and (ReceiptStatus IS NULL or Receiptstatus='" + ChequeStatusTypes.ChequeCleared + "') and academicyear='" + academicyear + "';";
            SqlCommand cmd = new SqlCommand(query, con);

            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                paidtotal = paidtotal + Convert.ToInt64(reader[2]);
            }
            reader.Close();
            con.Close();
            return paidtotal;
        }

        public Int64 GetConcessionTotal(string std, string grno, string academicyear)
        {
            Int64 concessionamt = 0;
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            var query = "select SUM(Cast(Concession as int)) as concession From studentfees where std='" + std + "' and grno='" + grno + "' and (ReceiptStatus IS NULL or Receiptstatus='" + ChequeStatusTypes.ChequeCleared + "') and academicyear='" + academicyear + "';";
            var cmd = new SqlCommand(query, con);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                if (reader["concession"].ToString().Length != 0)
                {
                    concessionamt = Convert.ToInt64(reader["concession"]);
                }

            }
            reader.Close();
            con.Close();
            return concessionamt;
        }

        public List<FreeshipRuleViewModel> CalcualteFeeWaveamt(string accountname, string std, string academicyear, string rulename)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            String query = "select rulename,accountname,feeheadername,feecategory,[percent],[month] From View_Freeship_FeeHeader where accountname='" + accountname + "' and partial='1' and rulename='" + rulename + "';";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter adap = new SqlDataAdapter(cmd);
            DataTable dbtable = new DataTable();
            adap.Fill(dbtable);

            List<FreeshipRuleViewModel> _listfreeship = new List<FreeshipRuleViewModel>();
            SqlDataReader reader = null;

            foreach (DataRow row in dbtable.Rows)
            {
                int particularamt = 0, totalamt = 0, percentamt = 0;
                FreeshipRuleViewModel freeship = new FreeshipRuleViewModel();
                freeship.rulename = row[0].ToString();
                freeship.accountname = row[1].ToString();
                freeship.feeheadername = row[2].ToString();
                freeship.feecategory = row[3].ToString();
                freeship.percent = row[4].ToString();
                freeship.freeshipamt = 0;
                freeship.month = row[5].ToString();
                query = "select [" + freeship.feeheadername + "],total From FeeParticular where [std-div]='" + std + "' and academicyear='" + academicyear + "';";
                cmd = new SqlCommand(query, con);
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    particularamt = Convert.ToInt32(reader[0]);
                    totalamt = Convert.ToInt32(reader[1]);
                }
                reader.Close();
                freeship.particularamt = particularamt;
                percentamt = (particularamt * Convert.ToInt16(freeship.percent)) / 100;
                freeship.freeshipamt = percentamt;
                _listfreeship.Add(freeship);
            }
            con.Close();
            return _listfreeship;
        }

        public Int64 GetStandanrdTotal(string std, string academicyear)
        {
            Int64 stdtotal = 0;
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            var balancequery = "Select Total From FeeParticular where [Std-Div]='" + std + "' and academicyear='" + academicyear + "';";
            SqlCommand balcmd = new SqlCommand(balancequery, con);
            SqlDataReader balreader = balcmd.ExecuteReader();
            while (balreader.Read())
            {
                stdtotal = Convert.ToInt64((balreader[0] == null || string.IsNullOrEmpty(balreader[0].ToString())) ? "0" : balreader[0]);
            }
            balreader.Close();
            con.Close();
            return stdtotal;
        }

        public string GetDueFrom(string grno, string std, string academicyear)
        {
            string lastperiod = "", nextmonth = "";
            SqlConnection con = new SqlConnection(connectionstring);
            AcademicMonthClass academic = AcademicMonthClass.Instance();
            con.Open();
            var query = "select Top 1 receiptno,receiptdate,period " +
                       "from studentfees " +
                       "where grno ='" + grno + "' and std='" + std + "' and (receiptstatus is null or receiptstatus='" + ChequeStatusTypes.ChequeCleared + "') and academicyear='" + academicyear + "' " +
                       "order by Cast(Receiptno as int) desc;";
            var cmd = new SqlCommand(query, con);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lastperiod = reader[2].ToString();
            }
            reader.Close();
            con.Close();

            if (lastperiod.Contains('-') && lastperiod.Length > 0)
            {
                nextmonth = academic.getNextAcademicMonth(lastperiod.Split('-')[1], academicyear);
            }
            else if (lastperiod.Length > 0)
            {
                nextmonth = academic.getNextAcademicMonth(lastperiod, academicyear);
            }
            else
            {
                nextmonth = academic.getNextAcademicMonth("", academicyear);
            }
            return nextmonth;
        }

        public List<FeesDueParticularsModel> GetDueDetails(string grno, string studname, string std, string div, string academicyear)
        {
            var dues = new List<FeesDueParticularsModel>();
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();

            string freeshiptype = "", accountname = "";
            long paidtotal = 0, concessionamt = 0;
            String query = "Select receiptno,receiptdate,amtpaid From studentfees where std='" + std + "' and grno='" + grno + "' and (ReceiptStatus IS NULL or Receiptstatus='" + ChequeStatusTypes.ChequeCleared + "') and academicyear='" + academicyear + "';";
            SqlCommand cmd = new SqlCommand(query, con);

            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var receipt = new FeesDueParticularsModel
                {
                    recipetno = reader[0].ToString(),
                    recipetdate = reader[1].ToString(),
                    amountpaid = reader[2].ToString(),
                };
                dues.Add(receipt);
                paidtotal = paidtotal + Convert.ToInt64(reader[2]);
            }
            reader.Close();

            //calculate concession amount
            query = "select SUM(Cast(Concession as int)) as concession From studentfees where std='" + std + "' and grno='" + grno + "' and (ReceiptStatus IS NULL or Receiptstatus='" + ChequeStatusTypes.ChequeCleared + "') and academicyear='" + academicyear + "';";
            cmd = new SqlCommand(query, con);
            reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                if (reader["concession"].ToString().Length != 0)
                {
                    concessionamt = Convert.ToInt64(reader["concession"]);
                }
            }
            reader.Close();

            var due = new FeesDueParticularsModel
            {
                recipetno = string.Empty,
                recipetdate = "Concession",
                amountpaid = concessionamt.ToString(),
            };
            dues.Add(due);

            //freeship
            query = "select freeshiptype,accountname From studentmaster where std='" + std + "' and grno='" + grno + "' and academicyear='" + academicyear + "';";
            cmd = new SqlCommand(query, con);
            reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                freeshiptype = reader["freeshiptype"].ToString();
                accountname = reader["accountname"].ToString();
            }
            reader.Close();

            List<FreeshipRuleViewModel> _listfreeship = CalcualteFeeWaveamt(accountname, std, academicyear, freeshiptype);
            long freeshiptotal = 0;
            var datalist = _listfreeship.Where(x => x.rulename.Equals(freeshiptype));
            foreach (var fd in datalist)
            {
                freeshiptotal = freeshiptotal + fd.freeshipamt;
            }

            var duefreeshiptype = new FeesDueParticularsModel
            {
                recipetno = string.Empty,
                recipetdate = "Freeship Amount",
                amountpaid = freeshiptotal.ToString(),
            };
            dues.Add(duefreeshiptype);

            //total
            var paiddue = new FeesDueParticularsModel
            {
                recipetno = string.Empty,
                recipetdate = "Paid Amount",
                amountpaid = paidtotal.ToString(),
            };
            dues.Add(paiddue);

            //balance
            long stdtotal = 0;
            String balancequery = "Select Total From FeeParticular where [Std-Div]='" + std + "' and academicyear='" + academicyear + "';";
            SqlCommand balcmd = new SqlCommand(balancequery, con);
            SqlDataReader balreader = balcmd.ExecuteReader();
            while (balreader.Read())
            {
                stdtotal = Convert.ToInt64(balreader[0]);
            }
            balreader.Close();

            long balance = stdtotal - paidtotal - concessionamt - freeshiptotal;
            var amountdue = new FeesDueParticularsModel
            {
                recipetno = string.Empty,
                recipetdate = "Amount Balance",
                amountpaid = balance.ToString(),
            };
            dues.Add(amountdue);

            var totaldue = new FeesDueParticularsModel
            {
                recipetno = string.Empty,
                recipetdate = "Total Amount",
                amountpaid = stdtotal.ToString(),
            };
            dues.Add(totaldue);

            con.Close();
            return dues;
        }

    }
}
