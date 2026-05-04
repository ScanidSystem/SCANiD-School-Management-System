using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;
using SCANiD.DataSetxsd.DSFeesReport;
using SMS.DAL.Interfaces;
using SMS.DataTransfer.Models.DataSetXsds;
using SMS.Models.Lookups;
using SMS.Models.ViewModels.Fees;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Reflection.PortableExecutable;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SMS.DAL
{
    public class FeesReportDBService : BaseDBService, IFeesReportDBService
    {
        private readonly string _connectionString;

        public FeesReportDBService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("SMSAppDBContext");
        }
        //public async List<MonthAndAmountViewModel> GetFeesDetailsByAcademicYear(string academicyear)
        //{
        //    var monthAndAmounts = new List<MonthAndAmountViewModel>();
        //    //var sql = "select month(receiptdate) as [Month],sum(Cast(Amtpaid as int)) from studentfees where " +
        //    //          "academicyear='" + academicyear + "' and (receiptstatus is null or receiptstatus='ChequeCleared') " +
        //    //          "Group By month(receiptdate) order by [Month]";
        //    var sql = "select MONTH(CONVERT(date, studentfees.Receiptdate ,"+ DateFormat_Lookup.SQLDateFormat + ")) as [Month],sum(Cast(Amtpaid as int)) from studentfees where " +
        //              "academicyear='" + academicyear + "' and (receiptstatus is null or receiptstatus='ChequeCleared') " +
        //              "Group By MONTH(CONVERT(date, studentfees.Receiptdate ,"+ DateFormat_Lookup.SQLDateFormat + ")) order by [Month]";
        //    SqlConnection con = new SqlConnection(_connectionString);
        //    con.Open();
        //    var cmd = new SqlCommand(sql, con);
        //    var reader = cmd.ExecuteReader();
        //    while (reader.Read())
        //    {
        //        var monthAndAmount = new MonthAndAmountViewModel();
        //        monthAndAmount.month = reader[0].ToString();
        //        monthAndAmount.amount = reader[1].ToString();
        //        monthAndAmounts.Add(monthAndAmount);
        //    }
        //    con.Close();
        //    return monthAndAmounts;
        //}

        public async Task<List<MonthAndAmountViewModel>> GetFeesDetailsByAcademicYearAsync(string academicyear)
        {
            var monthAndAmounts = new List<MonthAndAmountViewModel>();

            var sql = @"
        SELECT 
            MONTH(CONVERT(date, studentfees.Receiptdate, " + DateFormat_Lookup.SQLDateFormat + @")) AS [Month],
            SUM(CAST(Amtpaid AS INT)) 
        FROM studentfees
        WHERE academicyear = @academicyear
          AND (receiptstatus IS NULL OR receiptstatus = 'ChequeCleared')
        GROUP BY MONTH(CONVERT(date, studentfees.Receiptdate, " + DateFormat_Lookup.SQLDateFormat + @"))
        ORDER BY [Month]";

            using (var con = new SqlConnection(_connectionString))
            {
                await con.OpenAsync();

                using (var cmd = new SqlCommand(sql, con))
                {
                    // use SQL parameter
                    cmd.Parameters.AddWithValue("@academicyear", academicyear);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            monthAndAmounts.Add(new MonthAndAmountViewModel
                            {
                                month = reader[0].ToString(),
                                amount = reader[1].ToString()
                            });
                        }
                    }
                }
            }

            return monthAndAmounts;
        }





        public DataTable GetFeesCollectionExcelData()
        {
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            DataTable table = new DataTable();
            // string query3 = "Select ROW_NUMBER() OVER (ORDER BY fc.Receiptdate) AS srno,fc.[Grno],fc.[Receiptno],''+CONVERT(varchar(20), cast(fc.[Receiptdate] as date),103) as [Receiptdate],fc.[std],fc.[div],fc.[Studentname],fc.[Amtpaid],fc.[TotalAmt],sm.[SchoolName],sm.[Address],sm.[logopath] From FeesCollection as fc, SchoolMaster as sm Order by fc.[Receiptdate],fc.[Receiptno] ASC;";
            string query3 = "Select ROW_NUMBER() OVER (ORDER BY fc.Receiptdate) AS srno,fc.[Grno],fc.[Receiptno],''+fc.[Receiptdate] as [Receiptdate],fc.[std],fc.[div],fc.[Studentname],fc.[Amtpaid],fc.[TotalAmt],sm.[SchoolName],sm.[Address],sm.[logopath] From FeesCollection as fc, SchoolMaster as sm Order by fc.[Receiptdate],fc.[Receiptno] ASC;";
            SqlCommand cmd3 = new SqlCommand(query3, con);
            SqlDataAdapter adap = new SqlDataAdapter();
            adap.SelectCommand = cmd3;
            adap.Fill(table);
            con.Close();
            return table;
        }

        public void GetStudentConcessions(string std, string div, string academicyear, ref ConcessionStudentds concessiondataset)
        {
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            string query = string.Empty;
            if (string.IsNullOrEmpty(std) && string.IsNullOrEmpty(div))
            {
                query = "select stm.std,stm.div,stm.grno,stm.fullname,stf.concession as concessionamt,stf.receiptno,stf.receiptdate " +
                       "From studentfees as stf Inner Join studentmaster as stm on stf.std=stm.std and stf.grno=stm.grno and stf.academicyear=stm.academicyear " +
                       "where stf.concession<>'0' and stm.academicyear='" + academicyear + "';";
            }
            else if (string.IsNullOrEmpty(div))
            {
                query = "select stm.std,stm.div,stm.grno,stm.fullname,stf.concession as concessionamt,stf.receiptno,stf.receiptdate " +
                       "From studentfees as stf Inner Join studentmaster as stm on stf.std=stm.std and stf.grno=stm.grno and stf.academicyear=stm.academicyear " +
                       "where stf.concession<>'0' and stm.std='" + std + "' and stm.academicyear='" + academicyear + "';";
            }
            else
            {
                query = "select stm.std,stm.div,stm.grno,stm.fullname,stf.concession as concessionamt,stf.receiptno,stf.receiptdate " +
                        "From studentfees as stf Inner Join studentmaster as stm on stf.std=stm.std and stf.grno=stm.grno and stf.academicyear=stm.academicyear " +
                        "where stf.concession<>'0' and stm.std='" + std + "' and stm.div='" + div + "' and stm.academicyear='" + academicyear + "';";
            }
            var cmd = new SqlCommand(query, con);
            SqlDataAdapter adap = new SqlDataAdapter(cmd);
            adap.Fill(concessiondataset.Tables[0]);
            con.Close();
        }

        public void GetStudentsWithFreeship(string freeship, string standard, string division, string academicyear, ref FreeshipStudds freeshipdataset)
        {
            string query = string.Empty;
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            if (!string.IsNullOrEmpty(freeship))
            {
                if (string.IsNullOrEmpty(standard) && string.IsNullOrEmpty(division))
                {
                    query = "Select std,div,grno,fullname,freeshiptype From studentmaster where freeshiptype='" + freeship + "' and academicyear='" + academicyear + "' order by std,div;";
                }
                else if (string.IsNullOrEmpty(division))
                {
                    query = "Select std,div,grno,fullname,freeshiptype From studentmaster where freeshiptype='" + freeship + "' and std='" + standard + "' and academicyear='" + academicyear + "' order by std,div;";
                }
                else
                {
                    query = "Select std,div,grno,fullname,freeshiptype From studentmaster where freeshiptype='" + freeship + "' and std='" + standard + "' and div='" + division + "' and academicyear='" + academicyear + "';";
                }
            }
            else
            {
                query = "Select std,div,grno,fullname,freeshiptype From studentmaster where std='" + standard + "' and div='" + division + "' and academicyear='" + academicyear + "';";
            }
            var cmd = new SqlCommand(query, con);
            SqlDataAdapter adap = new SqlDataAdapter(cmd);
            adap.Fill(freeshipdataset.Tables[0]);
            con.Close();
        }


        public void GetCancelledReceipts(string fromdate, string todate, string accountname, ref CancellationReceiptds cancellationReceips)
        {
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            string query = "select std,div,grno,studentname,Receiptno,receiptdate,chequecleardate as canceldate,amtpaid as amount,reason,accountname " +
                           "From studentfees where receiptstatus='Cancel' and CAST(chequecleardate AS datetime) Between CAST('" + fromdate + "' AS datetime) and CAST('" + todate + "' AS datetime) and accountname='" + accountname + "';";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter adap = new SqlDataAdapter(cmd);
            adap.Fill(cancellationReceips.Tables[0]);
            con.Close();
        }

        public long GetRecipetTotalsByStudent(string fromdate, string todate, string std, string grno, string accountname, string academicyear)
        {
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            long totalamount = 0;
            var query = "select SUM(Convert(int,Amtpaid)) From studentfees " +
                   "where receiptdate Between '" + fromdate + "' and '" + todate + "' and (receiptstatus is null OR receiptstatus='ChequeCleared') and accountname='" + accountname + "' and std='" + std + "' and grno='" + grno + "' and academicyear ='" + academicyear + "';";
            var cmd = new SqlCommand(query, con);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                if (reader[0].ToString().Length > 0 && reader[0].ToString() != "")
                {
                    totalamount = Convert.ToInt32(reader[0]);
                }
            }
            reader.Close();
            con.Close();
            return totalamount;
        }

        public void GetStudentWithSrNo(string accountname, string academicyear, ref FeeSummaryDs2 dataset)
        {
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            string query = string.Empty;
            if (accountname == "ALL")
            {
                query = "select ROW_NUMBER() Over (Order by std,grno) As [srno],std,grno,fullname as studentname,accountname,admissiontype,freeshiptype From studentmaster " +
               "where academicyear='" + academicyear + "' " +
               "order by std,grno asc";
            }
            else
            {
                query = "select ROW_NUMBER() Over (Order by std,grno) As [srno],std,grno,fullname as studentname,accountname,admissiontype,freeshiptype From studentmaster " +
                "where academicyear='" + academicyear + "' and accountname='" + accountname + "' " +
                "order by std,grno asc";
            }
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter adap = new SqlDataAdapter(cmd);
            adap.Fill(dataset.Tables[0]);
            con.Close();
        }

        public long GetTotalAmountCollected(string accountname, string fromdate, string todate, string academicyear)
        {
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            long totalamount = 0;
            var query = "select SUM(Convert(int,Amtpaid)) From studentfees " +
                    "where receiptdate Between '" + fromdate + "' and '" + todate + "' and (receiptstatus is null OR receiptstatus='ChequeCleared') and accountname='" + accountname + "';";
            var cmd = new SqlCommand(query, con);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                if (reader[0] != DBNull.Value)
                    totalamount = Convert.ToInt64(reader[0]);
            }
            reader.Close();
            con.Close();
            return totalamount;
        }

        public long GetParticularAmountByParticularName(string feeheadername, string std, string academicyear)
        {
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            long amount = 0;
            var query = "select [" + feeheadername + "] From FeeParticular where [std-div]='" + std + "' and academicyear='" + academicyear + "';";
            var cmd = new SqlCommand(query, con);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                amount = Convert.ToInt32(reader[0]);
            }
            reader.Close();
            con.Close();
            return amount;
        }

        public DataTable GetFresships(string accountname, string std, string rulename)
        {
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            DataTable table = new DataTable();
            var query = "SELECT dbo.FeesAccounts_Std.Accountname, dbo.FeesAccounts_Std.std, dbo.FreeshipRules.rulename, dbo.FreeshipRules.feeheadername, " +
                        "dbo.FeeHeader.feecategory, dbo.FreeshipRules.[percent]" +
                        "FROM dbo.FeesAccounts_Std INNER JOIN dbo.FreeshipRules ON dbo.FeesAccounts_Std.Accountname = dbo.FreeshipRules.accountname " +
                        "INNER JOIN dbo.FeeHeader ON dbo.FreeshipRules.feeheadername = dbo.FeeHeader.Fee_Header "
                        + "where dbo.FeesAccounts_Std.Accountname ='" + accountname + "' and std='" + std + "' and rulename='" + rulename + "'";
            var cmd = new SqlCommand(query, con);
            SqlDataAdapter adap2 = new SqlDataAdapter(cmd);
            adap2.Fill(table);
            con.Close();
            return table;
        }

        public long GetParticularTotalByStandard(string std, string academicyear)
        {
            long totalfees = 0;
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            var query = "select total From FeeParticular where [std-div]='" + std + "' and academicyear='" + academicyear + "';";
            var cmd = new SqlCommand(query, con);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                if (reader["total"] != null && !string.IsNullOrEmpty(reader["total"].ToString()))
                    totalfees = Convert.ToInt64(reader["total"].ToString());
            }
            reader.Close();
            con.Close();
            return totalfees;
        }

        public long GetConcessionByRecipetNo(string receiptno, string grno, string feesconcession)
        {
            long concession = 0;
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            var query = "select AmtPaid From ReceiptReport where receiptno='" + receiptno + "' and grno='" + grno + "' and particular='Concession'; ";
            var cmd = new SqlCommand(query, con);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                concession = (Convert.ToInt32(feesconcession) + Convert.ToInt32(reader[0]));
            }
            reader.Close();
            con.Close();
            return concession;
        }

        public long GetLateFeesByReceiptNo(string receiptno, string grno, string FeeCollectionLateFees)
        {
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            long LateFees = 0;
            var query = "select AmtPaid From ReceiptReport where receiptno='" + receiptno + "' and grno='" + grno + "' and particular='Fine'; ";
            var cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                LateFees = (Convert.ToInt32(FeeCollectionLateFees) + Convert.ToInt32(reader[0]));
            }
            reader.Close();
            con.Close();
            return LateFees;
        }

        public DataTable GetFeeHeaderAndRecipetRecords(string fromdate, string todate, string grno, string std, string receiptno, string subtype)
        {
            DataTable table = new DataTable();
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            string query = string.Empty;
            if (subtype == "FullReport")
            {
                query = "Select vsr.receiptno,vsr.receiptdate,vsr.studentname,vsr.std,vsr.div,vsr.grno,vsr.totalamtpaid,vsr.particular,vsr.amtpaid,fh.feecategory,vsr.period,vsr.cashiername " +
                           "From FeeHeader as fh Inner Join View_Studentfees_Receiptreport as vsr on fh.fee_header=vsr.particular " +
                           "where vsr.receiptdate between '" + fromdate + "' and '" + todate + "' and vsr.std='" + std + "' and vsr.grno='" + grno + "' and vsr.receiptno='" + receiptno + "' and (vsr.receiptstatus IS NULL or vsr.receiptstatus='" + ChequeStatusTypes.ChequeCleared + "') " +
                           "order by Cast(vsr.receiptno as int) asc ;";
            }
            else
            {
                query = "Select vsr.receiptno,vsr.receiptdate,vsr.studentname,vsr.std,vsr.div,vsr.grno,vsr.totalamtpaid,vsr.particular,vsr.amtpaid,fh.feecategory,vsr.period,vsr.cashiername " +
                        "From FeeHeader as fh Inner Join View_Studentfees_Receiptreport as vsr on fh.fee_header=vsr.particular " +
                        "where vsr.receiptdate between '" + fromdate + "' and '" + todate + "' and vsr.std='" + std + "' and vsr.grno='" + grno + "' and vsr.receiptno='" + receiptno + "' and (vsr.receiptstatus IS NULL or vsr.receiptstatus='" + ChequeStatusTypes.ChequeCleared + "');";
            }
            var cmd = new SqlCommand(query, con);

            var adap = new SqlDataAdapter(cmd);
            adap.Fill(table);
            con.Close();
            return table;
        }

        public DataTable GetStudentWithFeesAndRecipetsTables(string std, string div, string accountname, string academicyear)
        {
            DataTable table = new DataTable();
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            string query = "";
            SqlCommand cmd = null;

            if (std.ToLower().Equals("all") && div.ToLower().Equals("all"))
            {
                query = "Select stm.std,stm.div,stm.grno,sf.receiptno " +
                  "From studentmaster as stm Inner Join StudentFees as sf on stm.grno=sf.grno and stm.std=sf.std " +
                  "where stm.accountname='" + accountname + "'  and stm.academicyear='" + academicyear + "' order by Cast(sf.receiptno as int) asc;";
            }
            else if (div.ToLower().Equals("all"))
            {
                query = "Select stm.std,stm.div,stm.grno,sf.receiptno " +
                 "From studentmaster as stm Inner Join StudentFees as sf on stm.grno=sf.grno and stm.std=sf.std " +
                 "where stm.accountname='" + accountname + "' and stm.std='" + std + "'  and stm.academicyear='" + academicyear + "' order by Cast(sf.receiptno as int) asc;";
            }
            else
            {
                query = "Select stm.std,stm.div,stm.grno,sf.receiptno " +
                    "From studentmaster as stm Inner Join StudentFees as sf on stm.grno=sf.grno and stm.std=sf.std " +
                    "where stm.std='" + std + "' and stm.div='" + div + "' and stm.accountname='" + accountname + "'  and stm.academicyear='" + academicyear + "' order by Cast(sf.receiptno as int) asc;";
            }
            cmd = new SqlCommand(query, con);
            SqlDataAdapter adap = new SqlDataAdapter(cmd);
            adap.Fill(table);
            con.Close();
            return table;
        }

        public string GetLastRecipetPeriod(string gr, string std, string account, string academicyear, bool datefilter = false, string fromdate = "", string todate = "")
        {
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            var lastperiod = string.Empty;
            var query = string.Empty;
            if (datefilter)
            {
                query = "select Top 1 receiptno,receiptdate,period " +
                        "from studentfees " +
                        "where grno ='" + gr + "' and std='" + std + "' and accountname='" + account + "' and  (receiptstatus is null or receiptstatus='" + ChequeStatusTypes.ChequeCleared.ToString() + "') and academicyear='" + academicyear + "' and receiptdate Between '" + fromdate + "' and '" + todate + "' " +
                        "order by Convert(int,Receiptno) desc;";
            }
            else
            {
                query = "select Top 1 receiptno,receiptdate,period " +
                                "from studentfees " +
                                "where grno ='" + gr + "' and std='" + std + "' and accountname='" + account + "' and  (receiptstatus is null or receiptstatus='" + ChequeStatusTypes.ChequeCleared.ToString() + "') and academicyear='" + academicyear + "' " +
                                "order by Convert(int,Receiptno) desc;";
            }
            var cmd = new SqlCommand(query, con);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lastperiod = reader[2].ToString();
            }
            reader.Close();
            con.Close();
            return lastperiod;
        }

        public void GetParticularTotalByHeader(string feeheadername, string std, string academicyear, ref long particularamt, ref long totalamt)
        {
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            var query = "select [" + feeheadername + "],total From FeeParticular where [std-div]='" + std + "' and academicyear='" + academicyear + "';";
            var cmd = new SqlCommand(query, con);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                particularamt = Convert.ToInt32(reader[0]);
                totalamt = Convert.ToInt32(reader[1]);
            }
            reader.Close();
            con.Close();
        }

        public DataTable GetHeaderByFreeshipPartial(string accountname)
        {
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            string query = "select rulename,accountname,feeheadername,feecategory,[percent],[month] From View_Freeship_FeeHeader where accountname='" + accountname + "' and partial='1';";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter adap = new SqlDataAdapter(cmd);
            DataTable dbtable = new DataTable();
            adap.Fill(dbtable);
            con.Close();
            return dbtable;
        }

        public StringBuilder GetTermFeeAndTutionFee(string std, string months)
        {
            var headerlist = new StringBuilder();
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            string query = "select [Fee_header] From View_FeeAccStd_View_FeeAccFeeHeader " +
                    "where std='" + std + "' and [month] IN (" + months + ") and feecategory in ('TermFee','TutionFee');";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                if (headerlist.Length == 0)
                    headerlist.Append("[" + reader[0].ToString() + "]");
                else
                    headerlist.Append(",[" + reader[0].ToString() + "]");
            }
            reader.Close();
            con.Close();
            return headerlist;
        }

        public StringBuilder GetCategoriesByAccountForOtehrThanJuneMonth(string accountname, string std, StringBuilder categorybuilder)
        {
            var builder = new StringBuilder();
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            var query = "select Fee_Header From View_FeeAccStd_View_FeeAccFeeHeader where accountname='" + accountname + "' and std='" + std + "' and [month]<>'June' and feecategory in (" + categorybuilder.ToString() + ");";
            var cmd = new SqlCommand(query, con);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                if (builder.Length == 0)
                    builder.Append("[" + reader[0].ToString() + "]");
                else
                    builder.Append(",[" + reader[0].ToString() + "]");
            }
            reader.Close();
            con.Close();
            return builder;
        }

        public StringBuilder GetCategoriesByAccountForJune(string accountname)
        {
            var categorybuilder = new StringBuilder();
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            var query = " select feecategory From FeeCategory where accountname='" + accountname + "' and feecategory not in ('" + FeeCategoryTypes.AdmissionFee.ToString() + "','" + FeeCategoryTypes.TermFee.ToString() + "','" + FeeCategoryTypes.TutionFee.ToString() + "');";
            var cmd = new SqlCommand(query, con);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                if (categorybuilder.Length == 0)
                    categorybuilder.Append("'" + reader[0].ToString() + "'");
                else
                    categorybuilder.Append(",'" + reader[0].ToString() + "'");

            }
            reader.Close();
            con.Close();
            return categorybuilder;
        }

        public long GetFeeParticularTotal(StringBuilder headerlist, string std, string academicyear)
        {
            long total = 0;
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            var query = "select " + headerlist.ToString() + " From FeeParticular where [std-div]='" + std + "' and academicyear='" + academicyear + "';";
            var cmd = new SqlCommand(query, con);
            DataTable dbtable = new DataTable();
            SqlDataAdapter adap = new SqlDataAdapter(cmd);
            adap.Fill(dbtable);

            foreach (DataRow row in dbtable.Rows)
            {
                for (int i = 0; i < dbtable.Columns.Count; i++)
                {
                    total = total + Convert.ToInt32(row[i]);
                }
                break;
            }
            return total;
        }

        public StringBuilder GetFeeHeadsByStandardAndMonth(string std, string months)
        {
            var headerlist = new StringBuilder();
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            string query = "select [Fee_header] From View_FeeAccStd_View_FeeAccFeeHeader " +
                    "where std='" + std + "' and [month] IN (" + months + ")";

            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                if (headerlist.Length == 0)
                    headerlist.Append("[" + reader[0].ToString() + "]");
                else
                    headerlist.Append(",[" + reader[0].ToString() + "]");
            }
            reader.Close();
            con.Close();
            return headerlist;
        }

        public StringBuilder GetFeesHeadersByStandard(string accountname, string std)
        {
            var builder = new StringBuilder();
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            string query = "select Fee_Header From View_FeeAccStd_View_FeeAccFeeHeader where accountname='" + accountname + "' and std='" + std + "' and [month]='June' ";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                if (builder.Length == 0)
                    builder.Append("[" + reader[0].ToString() + "]");
                else
                    builder.Append(",[" + reader[0].ToString() + "]");
            }
            reader.Close();
            con.Close();
            return builder;
        }

        public void ClearFeesCollectionTable()
        {
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            string query = "Delete From FeesCollection;";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void FillFeesCollectionTable(string accountname, string fromdate, string todate, string academicyear)
        {
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            string query = "";
            if (accountname.Equals("ALL"))
            {
                query = "Select [Grno],[Receiptno],[Receiptdate],[std],[div],[Studentname],[amtpaid],[fine],[Concession],[balanceamt] From StudentFees where Receiptdate between @from and @to and (receiptstatus IS NULL or receiptstatus='" + ChequeStatusTypes.ChequeCleared + "') and academicyear='" + academicyear + "' order by Receiptdate,Receiptno ASC;";
            }
            else
            {
                query = "Select [Grno],[Receiptno],[Receiptdate],[std],[div],[Studentname],[amtpaid],[fine],[Concession],[balanceamt] From StudentFees where accountname='" + accountname + "' and Receiptdate between @from and @to and (receiptstatus IS NULL or receiptstatus='" + ChequeStatusTypes.ChequeCleared + "') and academicyear='" + academicyear + "' order by Receiptdate,Receiptno ASC;";
            }
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@from", fromdate);
            cmd.Parameters.AddWithValue("@to", todate);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                string query1 = "insert into FeesCollection([Grno],[Receiptno],[Receiptdate],[std],[div],[Studentname],[Amtpaid],[fine],[concession],[amtbalance]) values(@grno,@receiptno,@receiptdate,@std,@div,@stud,@amtpaid,@fine,@concess,@amtbalance);";
                SqlCommand cmd1 = new SqlCommand(query1, con);
                cmd1.Parameters.AddWithValue("@grno", reader[0].ToString());
                cmd1.Parameters.AddWithValue("@receiptno", reader[1].ToString());
                cmd1.Parameters.AddWithValue("@receiptdate", reader[2].ToString());
                cmd1.Parameters.AddWithValue("@std", reader[3].ToString());
                cmd1.Parameters.AddWithValue("@div", reader[4].ToString());
                cmd1.Parameters.AddWithValue("@stud", reader[5].ToString());
                cmd1.Parameters.AddWithValue("@amtpaid", reader[6].ToString());
                cmd1.Parameters.AddWithValue("@fine", reader[7].ToString());
                cmd1.Parameters.AddWithValue("@concess", reader[8].ToString());
                cmd1.Parameters.AddWithValue("@amtbalance", reader[9].ToString());
                cmd1.ExecuteNonQuery();
            }
            reader.Close();
            con.Close();
        }

        public void GetFeesCollectionTotals(ref string amtpaid, ref string total, ref string fine, ref string concession, ref string balance)
        {
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            string query = "Select Sum(Cast([amtpaid] as int)),Sum(Cast([totalamt] as int)),Sum(Cast([fine] as int)),Sum(Cast([concession] as int)),Sum(cast([amtbalance] as int)) From FeesCollection;";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                amtpaid = reader[0].ToString();
                total = reader[1].ToString();
                fine = reader[2].ToString();
                concession = reader[3].ToString();
                balance = reader[4].ToString();
            }
            reader.ToString();
            con.Close();
        }

        public void GetFeesCollectionData(ref SCANiD.DataSetxsd.DSFeesReport.FeeCollect feecollect)
        {
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            // string query = "Select fs.cashiername as [user], fc.[Grno],fc.[Receiptno], CONVERT(varchar(20), cast(fc.[Receiptdate] as date),103) as [Receiptdate], fc.[std],fc.[div],fc.[Studentname],fc.[Amtpaid],fc.[TotalAmt],sm.[SchoolName],sm.[Address],sm.[logopath] From FeesCollection fc INNER JOIN StudentFees fs on fc.Receiptno = fs.Receiptno, SchoolMaster as sm Order by fc.[Receiptdate],fc.[Receiptno] ASC";
            string query = "Select distinct fs.cashiername as [user], fc.[Grno],fc.[Receiptno], fc.[Receiptdate] as [Receiptdate], fc.[std],fc.[div],fc.[Studentname],fc.[Amtpaid],fc.[TotalAmt],sm.[SchoolName],sm.[Address],sm.[logopath] From FeesCollection fc INNER JOIN StudentFees fs on fc.Receiptno = fs.Receiptno, SchoolMaster as sm Order by fc.[Receiptdate],fc.[Receiptno] ASC";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter adap = new SqlDataAdapter();
            adap.SelectCommand = cmd;
            adap.Fill(feecollect.Tables[0]);
            con.Close();
        }

        public DataTable GetFeesRecordsByPaymentMode(string paymode, string accountname, string fromdate, string todate, string academicyear)
        {
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            string query = string.Empty;
            if (paymode.Equals("ALL"))
            {
                if (accountname.Equals("ALL"))
                {
                    // query = "select ROW_NUMBER() OVER (ORDER BY Receiptdate) AS srno2,paymode,Cast(receiptno as int) as receiptno,accountname,std,div,grno,studentname,''''+Convert(varchar(20),cast([Receiptdate] as date),103) as receiptdate,amtpaid as amountpaid,fine,modeno,bankname,branch From studentfees where [ReceiptDate] between '" + fromdate + "' and '" + todate + "' and (receiptstatus is NULL or receiptstatus='" + ChequeStatusTypes.ChequeCleared + "') and academicyear='" + academicyear + "' order by cast([Receiptdate] as date),cast(receiptno as int) asc;";
                    query = "select ROW_NUMBER() OVER (ORDER BY Receiptdate) AS srno2,paymode,Cast(receiptno as int) as receiptno,accountname,std,div,grno,studentname,''''+ [Receiptdate] as [Receiptdate],amtpaid as amountpaid,fine,modeno,bankname,branch From studentfees where [ReceiptDate] between '" + fromdate + "' and '" + todate + "' and (receiptstatus is NULL or receiptstatus='" + ChequeStatusTypes.ChequeCleared + "') and academicyear='" + academicyear + "' order by [Receiptdate],cast(receiptno as int) asc;";
                }
                else
                {
                    // query = "select ROW_NUMBER() OVER (ORDER BY Receiptdate) AS srno2,paymode,Cast(receiptno as int) as receiptno,accountname,std,div,grno,studentname,''''+Convert(varchar(20),cast([Receiptdate] as date),103) as receiptdate,amtpaid as amountpaid,fine,modeno,bankname,branch From studentfees where accountname='" + accountname + "' and [ReceiptDate] between '" + fromdate + "' and '" + todate + "' and (receiptstatus is NULL or receiptstatus='" + ChequeStatusTypes.ChequeCleared + "') and academicyear='" + academicyear + "' order by cast([Receiptdate] as date),cast(receiptno as int) asc;";
                    query = "select ROW_NUMBER() OVER (ORDER BY Receiptdate) AS srno2,paymode,Cast(receiptno as int) as receiptno,accountname,std,div,grno,studentname,''''+ [Receiptdate] as [Receiptdate],amtpaid as amountpaid,fine,modeno,bankname,branch From studentfees where accountname='" + accountname + "' and [ReceiptDate] between '" + fromdate + "' and '" + todate + "' and (receiptstatus is NULL or receiptstatus='" + ChequeStatusTypes.ChequeCleared + "') and academicyear='" + academicyear + "' order by [Receiptdate],cast(receiptno as int) asc;";
                }
            }
            else
            {
                if (accountname.Equals("ALL"))
                {
                    // query = "select ROW_NUMBER() OVER (ORDER BY Receiptdate) AS srno2,paymode,Cast(receiptno as int) as receiptno,accountname,std,div,grno,studentname,''''+Convert(varchar(20),cast([Receiptdate] as date),103) as receiptdate,amtpaid as amountpaid,fine,modeno,bankname,branch From studentfees where [ReceiptDate] between '" + fromdate + "' and '" + todate + "' and Paymode='" + paymode + "' and (receiptstatus is NULL or receiptstatus='" + ChequeStatusTypes.ChequeCleared + "') and academicyear='" + academicyear + "' order by cast([Receiptdate] as date),cast(receiptno as int) asc;";
                    query = "select ROW_NUMBER() OVER (ORDER BY Receiptdate) AS srno2,paymode,Cast(receiptno as int) as receiptno,accountname,std,div,grno,studentname,''''+ [Receiptdate] as [Receiptdate],amtpaid as amountpaid,fine,modeno,bankname,branch From studentfees where [ReceiptDate] between '" + fromdate + "' and '" + todate + "' and Paymode='" + paymode + "' and (receiptstatus is NULL or receiptstatus='" + ChequeStatusTypes.ChequeCleared + "') and academicyear='" + academicyear + "' order by [Receiptdate],cast(receiptno as int) asc;";
                }
                else
                {
                    // query = "select ROW_NUMBER() OVER (ORDER BY Receiptdate) AS srno2,paymode,Cast(receiptno as int) as receiptno,accountname,std,div,grno,studentname,''''+Convert(varchar(20),cast([Receiptdate] as date),103) as receiptdate,amtpaid as amountpaid,fine,modeno,bankname,branch From studentfees where accountname='" + accountname + "' and [ReceiptDate] between '" + fromdate + "' and '" + todate + "' and Paymode='" + paymode + "' and (receiptstatus is NULL or receiptstatus='" + ChequeStatusTypes.ChequeCleared + "') and academicyear='" + academicyear + "' order by cast([Receiptdate] as date),cast(receiptno as int) asc;";
                    query = "select ROW_NUMBER() OVER (ORDER BY Receiptdate) AS srno2,paymode,Cast(receiptno as int) as receiptno,accountname,std,div,grno,studentname,''''+ [Receiptdate] as [Receiptdate],amtpaid as amountpaid,fine,modeno,bankname,branch From studentfees where accountname='" + accountname + "' and [ReceiptDate] between '" + fromdate + "' and '" + todate + "' and Paymode='" + paymode + "' and (receiptstatus is NULL or receiptstatus='" + ChequeStatusTypes.ChequeCleared + "') and academicyear='" + academicyear + "' order by [Receiptdate],cast(receiptno as int) asc;";
                }
            }
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter adap = new SqlDataAdapter(cmd);
            DataTable dbtable = new DataTable();
            adap.Fill(dbtable);
            con.Close();
            return dbtable;
        }

        public void GetStudentsByAccountAndAcademicYear(ref FeeBalanceds _feesbalancds, string fullnameformat, string account, string academicyear, string std,
            string div)
        {
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            string query = "";
            if (std.ToLower().Equals("all") && div.ToLower().Equals("all"))
            {
                query = "select schoolsection as section,std,div,accountname,grno," + fullnameformat + " as studentname,mobile,freeshiptype,feesinstallment,admissiontype From studentmaster where accountname='" + account + "' and academicyear='" + academicyear + "' and (leftstatus is null or leftstatus='') order by std,div,rollno asc;";
            }
            else if (div.ToLower().Equals("all"))
            {
                query = "select schoolsection as section,std,div,accountname,grno," + fullnameformat + " as studentname,mobile,freeshiptype,feesinstallment,admissiontype From studentmaster where accountname='" + account + "' and std='" + std + "' and academicyear='" + academicyear + "' and (leftstatus is null or leftstatus='') order by std,div,rollno asc;";
            }
            else
            {
                query = "select schoolsection as section,std,div,accountname,grno," + fullnameformat + " as studentname,mobile,freeshiptype,feesinstallment,admissiontype From studentmaster where accountname='" + account + "' and std='" + std + "' and div='" + div + "' and academicyear='" + academicyear + "' and (leftstatus is null or leftstatus='') order by std,div,rollno asc;";
            }
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter adap = new SqlDataAdapter(cmd);
            adap.Fill(_feesbalancds.Tables[0]);
            con.Close();
        }

        public DataTable GetStaffList()
        {
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            string query = "select * from staffmaster";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter adap = new SqlDataAdapter(cmd);
            DataTable dbtable = new DataTable();
            adap.Fill(dbtable);
            con.Close();
            return dbtable;
        }

      
    }
}
