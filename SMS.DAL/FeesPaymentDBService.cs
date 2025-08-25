using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using SMS.DAL.Interfaces;
using SMS.DataTransfer.Models.DataSetXsds;
using SMS.DataTransfer.Models.DataSetXsds.Exams;
using SMS.Models.Database.Fees;
using SMS.Models.Lookups;
using SMS.Models.ViewModels.Fees;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DAL
{
    public class FeesPaymentDBService : BaseDBService, IFeesPaymentDBService
    {
        public string GetRecipetDateByRecieptNo(string recieptno, string academicyear)
        {
            string date = string.Empty;
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            String query = "select * from StudentFees where Receiptno = '" + recieptno + "' and academicyear = '" + academicyear + "'";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                date = reader["Receiptdate"].ToString();
            }
            con.Close();
            return date;
        }

        public List<FeesPaymentParticularScreenModel> GetFeesHeaders(string feesaccount, string stdid, string academicyear)
        {
            List<FeesPaymentParticularScreenModel> headers = new List<FeesPaymentParticularScreenModel>();
            try
            {
                SqlConnection con = new SqlConnection(connectionstring);
                con.Open();
                String query = "Select fh.Fee_Header,fh.[Month],Cast(fah.srno as int) as srno, feecategory as category From FeeHeader as fh  inner join FeesAccounts_Headers as fah on fh.fee_header=fah.feeheader where fah.Accountname='" + feesaccount + "' order by srno asc";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var category = reader[3].ToString();
                    String month = reader[1].ToString();
                    String particular = reader[0].ToString();
                    String query2 = "Select [" + reader[0].ToString() + "] From FeeParticular where [std-div]='" + stdid + "' and academicyear='" + academicyear + "';";
                    SqlCommand cmd2 = new SqlCommand(query2, con);
                    SqlDataReader reader2 = cmd2.ExecuteReader();
                    while (reader2.Read())
                    {
                        //for junior college section if particular amount is zero than dont show it
                        if (reader2[0].ToString().Equals("0"))
                        {
                        }
                        else
                        {
                            var headerentry = headers.Where(h => h.particular.ToLower() == particular.ToLower()).FirstOrDefault();
                            if (headerentry == null)
                            {
                                headers.Add(new FeesPaymentParticularScreenModel
                                {
                                    month = month,
                                    particular = particular,
                                    amount = reader2[0].ToString(),
                                    feeheadmount = reader2[0].ToString(),
                                    tick = Convert.ToBoolean(Convert.ToInt32("0")),
                                    category = category,
                                });
                            }
                        }
                    }
                }
                reader.Close();
                con.Close();
            }
            catch (Exception ex)
            {

            }
            return headers;
        }

        public List<ReceiptReportModel> GetPaidFeesEntriesByGrAndStd(string grno, string std, string academicyear)
        {
            var entries = new List<ReceiptReportModel>();
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            String query = "Select Particular,[Receiptno],Amount,AmtPaid From ReceiptReport where [grno]=@grno and [std]=@std  and (receiptstatus='" + ChequeStatusTypes.ChequeCleared + "' or receiptstatus is NULL) and academicyear='" + academicyear + "';";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@grno", grno);
            cmd.Parameters.AddWithValue("@std", std);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                if (reader[0].ToString() != "0")
                {
                    var recipetmodel = new ReceiptReportModel();
                    if (reader[2].ToString().Equals(reader[3].ToString()))
                    {
                        recipetmodel.particular = reader[0].ToString();
                        recipetmodel.receiptno = (reader[1] != null && !string.IsNullOrEmpty(reader[1].ToString())) ? reader[1].ToString() : string.Empty;
                        recipetmodel.amount = Convert.ToInt64(reader[2].ToString());
                        recipetmodel.amtpaid = Convert.ToInt64(reader[3].ToString());
                        recipetmodel.tick = true;
                    }
                    else
                    {
                        recipetmodel.amount = Convert.ToInt64(reader[2]);
                        recipetmodel.particular = reader[0].ToString();
                        recipetmodel.receiptno = (reader[1] != null && !string.IsNullOrEmpty(reader[1].ToString())) ? reader[1].ToString() : string.Empty;
                        recipetmodel.amtpaid = (reader[3] != null && !string.IsNullOrEmpty(reader[3].ToString())) ? Convert.ToInt64(reader[3].ToString()) : 0;
                        recipetmodel.tick = true;
                    }
                    entries.Add(recipetmodel);
                }
            }
            reader.Close();
            con.Close();
            return entries;
        }

        public Int64 GetNewAdmissionAmount(string studentstd, string accountname, string academicyear)
        {
            String tempstd = "";
            long admamount = 0;
            DataTable admissiontb = new DataTable();
            admissiontb.Columns.Add("columname", typeof(string));
            admissiontb.Columns.Add("month", typeof(string));
            admissiontb.Columns.Add("amt", typeof(string));

            string month = "";
            List<string> stdlist = new List<string>();
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            //get fee particular respective to AdmissionFee
            String query = "select Fee_Header,month,accountname,feecategory From View_FeeAccStd_View_FeeAccFeeHeader where std='" + studentstd + "' and accountname='" + accountname + "' and feecategory='" + FeeCategoryTypes.AdmissionFee + "';";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                admissiontb.Rows.Add(reader[0].ToString(), reader[1].ToString());
            }
            reader.Close();
            //get the admission ammount from the new admission std 
            query = "SELECT dbo.std.std AS Expr1, dbo.FeesAccounts_Std.Accountname FROM   dbo.FeesAccounts_Std INNER JOIN dbo.std ON dbo.FeesAccounts_Std.std = dbo.std.std where accountname='" + accountname + "';";
            cmd = new SqlCommand(query, con);
            reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                stdlist.Add(reader[0].ToString());
            }
            reader.Close();
            //this variable is used if new admission student std is selected , whose admission amount is already entered.
            Boolean alreadyNewAdmission = false;
            foreach (String std in stdlist)
            {
                foreach (DataRow row in admissiontb.Rows)
                {
                    query = "select [" + row[0].ToString() + "],[std-div] From feeparticular where [std-div]='" + std + "' and [" + row[0].ToString() + "] <> '0' and academicyear='" + academicyear + "';";
                    cmd = new SqlCommand(query, con);
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            tempstd = reader[1].ToString();


                            if (tempstd == studentstd)
                            {
                                //already new admission feeheader added donot add again
                                row[2] = 0;
                                alreadyNewAdmission = true;
                            }
                            else
                            {
                                admamount = admamount + Convert.ToInt64(reader[0]);
                                row[2] = reader[0].ToString();
                                alreadyNewAdmission = false;
                            }

                        }
                        //  break;
                    }
                    reader.Close();
                }
            }

            con.Close();
            return admamount;
        }

        public long GenerateReceiptNumber(string accountname, string academicyear)
        {
            Int64 receipt = 0;
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            String query = "Select Convert(bigint,[receiptno]) as [receiptno] From StudentFees where accountname='" + accountname + "' and academicyear='" + academicyear + "' order by [receiptno] desc";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                receipt = Convert.ToInt64(reader[0]);
                break;
            }
            reader.Close();
            receipt = receipt + 1;
            con.Close();
            return receipt;
        }

        public int UpdateBouncedChequeStatus(string receiptnumber, string academicyear, string bouncedrecipetnumber)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            var query = "update studentfees set fine_bounce='1', fine_bounce_rcpt='" + receiptnumber + "' where Receiptno='" + bouncedrecipetnumber + "' and receiptstatus='" + ChequeStatusTypes.ChequeBounce + "' and academicyear='" + academicyear + "';";
            var cmd = new SqlCommand(query, con);
            var result = cmd.ExecuteNonQuery();
            con.Close();
            return result;
        }

        public int UpdateFeesOutstanding(string grno, string standard, string academicyear)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query3 = "update StudentFees set fullfees=1 where [grno]=@grno and [std]=@std and academicyear='" + academicyear + "';";
            SqlCommand cmd3 = new SqlCommand(query3, con);
            cmd3.Parameters.AddWithValue("@grno", grno);
            cmd3.Parameters.AddWithValue("@std", standard);
            cmd3.ExecuteNonQuery();
            var query = "update FeesOutstanding set status='1' where std='" + standard + "' and grno='" + grno + "' and academicyear='" + academicyear + "';";
            var cmd = new SqlCommand(query, con);
            var result = cmd.ExecuteNonQuery();
            con.Close();
            return result;
        }

        public DataTable GetBounceEntries(string grno, string std, string academicyear)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            DataTable bouncetable = new DataTable();
            var query = "select Receiptno,modeno from StudentFees where ReceiptStatus ='" + ChequeStatusTypes.ChequeBounce + "'  and grno = '" + grno + "' and std='" + std + "' and fine_bounce is null and academicyear='" + academicyear + "';";
            SqlCommand cmd3 = new SqlCommand(query, con);
            SqlDataAdapter adap = new SqlDataAdapter(cmd3);
            adap.Fill(bouncetable);

            return bouncetable;
        }

        public Int64 GetFineAmount(string grno, string std, string account, string academicyear)
        {
            Int64 fineAmount = 0;
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            DataTable bouncetable = new DataTable();
            var query = "select fine from StudentFees where Grno ='" + grno + "'  and std = '" + std + "' and accountname='" + account + "' and academicyear='" + academicyear + "';";
            SqlCommand cmd = new SqlCommand(query, con);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                fineAmount = fineAmount + Convert.ToInt64(reader[0].ToString());
            }
            reader.Close();
            con.Close();
            return fineAmount;
        }

        public int AddEntryInReceiptReport(string academicyear, string accountname, string receiptno, DataTable feeheaders, ref long conces)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            var fine = 0;
            String query = "Select [Receiptno],[Studentname],[Std]+'-'+[Div],[Grno],[std] From StudentFees where [Receiptno]=@receipt and accountname='" + accountname + "' and academicyear='" + academicyear + "';";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@receipt", receiptno);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                string grno = reader[3].ToString();
                string std = reader[4].ToString();

                foreach (DataRow rows in feeheaders.Rows)
                {
                    String query4 = "insert into ReceiptReport([Receiptno],[Studentname],[std_div],[Grno],[Particular],[Amount],AmtPaid,std,accountname,academicyear) values(@receipt,@studname,@stddiv,@grno,@parti,@amount,@AmtPaid,@std,@account,@academic);";
                    SqlCommand cmd4 = new SqlCommand(query4, con);
                    cmd4.Parameters.AddWithValue("@receipt", reader[0].ToString());
                    cmd4.Parameters.AddWithValue("@studname", reader[1].ToString());
                    cmd4.Parameters.AddWithValue("@stddiv", reader[2].ToString());
                    cmd4.Parameters.AddWithValue("@grno", reader[3].ToString());
                    cmd4.Parameters.AddWithValue("@parti", rows[0].ToString());
                    cmd4.Parameters.AddWithValue("@amount", rows[1].ToString());
                    cmd4.Parameters.AddWithValue("@AmtPaid", rows[2].ToString());
                    cmd4.Parameters.AddWithValue("@std", std);
                    cmd4.Parameters.AddWithValue("@account", accountname);
                    cmd4.Parameters.AddWithValue("@academic", academicyear);
                    cmd4.ExecuteNonQuery();
                }


                // Enter fine and concession
                String query7 = "Select [Fine],[Concession],[balanceamt] From StudentFees where [Receiptno]=@receipt and accountname='" + accountname + "' and academicyear='" + academicyear + "';";
                SqlCommand cmd7 = new SqlCommand(query7, con);
                cmd7.Parameters.AddWithValue("@receipt", receiptno);
                SqlDataReader reader7 = cmd7.ExecuteReader();
                while (reader7.Read())
                {
                    var balanceamt = Convert.ToInt64(reader7[2]);
                    if (reader7[0].ToString() != "0")
                    {
                        fine = 1;
                        String query8 = "insert into ReceiptReport([Receiptno],[Studentname],[std_div],[Grno],[Particular],[Amount],AmtPaid,std,accountname,academicyear) values(@receipt,@studname,@stddiv,@grno,@parti,@amount,@AmtPaid,@std,@account,@academic);";
                        SqlCommand cmd8 = new SqlCommand(query8, con);
                        cmd8.Parameters.AddWithValue("@receipt", reader[0].ToString());
                        cmd8.Parameters.AddWithValue("@studname", reader[1].ToString());
                        cmd8.Parameters.AddWithValue("@stddiv", reader[2].ToString());
                        cmd8.Parameters.AddWithValue("@grno", reader[3].ToString());
                        cmd8.Parameters.AddWithValue("@parti", "Fine");
                        cmd8.Parameters.AddWithValue("@amount", reader7[0].ToString());
                        cmd8.Parameters.AddWithValue("@AmtPaid", reader7[0].ToString());
                        cmd8.Parameters.AddWithValue("@std", std);
                        cmd8.Parameters.AddWithValue("@account", accountname);
                        cmd8.Parameters.AddWithValue("@academic", academicyear);
                        cmd8.ExecuteNonQuery();
                    }
                    if (reader7[1].ToString() != "0")
                    {
                        conces = 1;
                        String query8 = "insert into ReceiptReport([Receiptno],[Studentname],[std_div],[Grno],[Particular],[Amount],AmtPaid,std,accountname,academicyear) values(@receipt,@studname,@stddiv,@grno,@parti,@amount,@AmtPaid,@std,@account,@academic);";
                        SqlCommand cmd8 = new SqlCommand(query8, con);
                        cmd8.Parameters.AddWithValue("@receipt", reader[0].ToString());
                        cmd8.Parameters.AddWithValue("@studname", reader[1].ToString());
                        cmd8.Parameters.AddWithValue("@stddiv", reader[2].ToString());
                        cmd8.Parameters.AddWithValue("@grno", reader[3].ToString());
                        cmd8.Parameters.AddWithValue("@parti", "Concession");
                        cmd8.Parameters.AddWithValue("@amount", reader7[1].ToString());
                        cmd8.Parameters.AddWithValue("@AmtPaid", reader7[1].ToString());
                        cmd8.Parameters.AddWithValue("@std", std);
                        cmd8.Parameters.AddWithValue("@account", accountname);
                        cmd8.Parameters.AddWithValue("@academic", academicyear);
                        cmd8.ExecuteNonQuery();
                    }
                }
            }
            reader.Close();
            con.Close();
            return fine;
        }

        public List<string> GetFeeCategoriesByAccount(string accountname)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            List<string> feecategory = new List<string>();
            var query = "select Distinct feecategory,srno from View_FeesAccount_FeeHeader where Accountname='" + accountname + "' order by srno;";
            var cmd = new SqlCommand(query, con);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                //var exitingItem = feecategory.Where(f => f.ToLower().Equals(reader[0].ToString().ToLower()));
                //if (exitingItem == null)
                    feecategory.Add(reader[0].ToString());
            }
            reader.Close();
            con.Close();
            return feecategory;
        }

        public DataTable GetCategoryWiseReceipt(string accountname, string receiptno, string grno, string academicyear)
        {
            string receiptname = string.Empty;
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query10 = "select receiptname From FeesAccounts where accountname='" + accountname + "';";
            var cmd10 = new SqlCommand(query10, con);
            var reader10 = cmd10.ExecuteReader();
            while (reader10.Read())
            {
                receiptname = reader10[0].ToString();
            }
            reader10.Close();

            string query6 = "Select distinct sm.logopath as photo,vsr.Receiptno,vsr.Studentname,(vsr.std+' '+vsr.div) as std_div,vsr.grno,vsr.particular,vsr.paymode,vsr.modeno,vsr.bankname,vsr.branch, vsr.receiptdate as receiptdate," +
                              "('Fees Paid Vide ' + Paymode + '  No.' + modeno + '  Bank Name:' + Bankname + '  Branch Name:' + Branch + '  Amount:''  Dated:' + Receiptdate) AS ChqStatement,fh.feecategory,vsr.amtpaid,vsr.period,vsr.cashiername,vsr.academicyear " +
                              "From View_StudentFees_Receiptreport as vsr Inner Join FeeHeader as fh on fh.fee_header=vsr.particular,SchoolMaster as sm " +
                              "where receiptno =@receipt and grno='" + grno + "' and fh.accountname='" + accountname + "' and vsr.amtpaid<>'0' and vsr.academicyear='" + academicyear + "';";

            SqlCommand cmd6 = new SqlCommand(query6, con);
            cmd6.Parameters.AddWithValue("@receipt", receiptno);
            SqlDataAdapter adap = new SqlDataAdapter();
            adap.SelectCommand = cmd6;

            //For Category Wise Receipt
            DataTable dbtable = new DataTable();
            adap.Fill(dbtable);
            con.Close();
            return dbtable;
        }

        public long GetConcessionForReceipt(string grno, string receiptno, string accountname, string academicyear)
        {
            long conss = 0;
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query = "Select [AmtPaid] From ReceiptReport where [Particular]='Concession' and grno ='" + grno + "' and receiptno='" + receiptno + "' and accountname='" + accountname + "' and academicyear='" + academicyear + "'";
            var cmd = new SqlCommand(query, con);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                conss = Convert.ToInt64(reader[0]);
            }
            reader.Close();
            return conss;
        }

        public long GeAmountPaidByConcession(string grno, string receiptno, string accountname, string academicyear)
        {
            long total = 0;
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query = "Select [AmtPaid] From ReceiptReport where [Particular]<>'Concession' and grno ='" + grno + "' and receiptno='" + receiptno + "' and accountname='" + accountname + "' and academicyear='" + academicyear + "'";
            SqlCommand cmd9 = new SqlCommand(query, con);
            SqlDataReader reader = cmd9.ExecuteReader();
            while (reader.Read())
            {
                long val = Convert.ToInt64(reader[0]);
                total = total + val;
            }
            reader.Close();
            con.Close();
            return total;
        }

        public long GetAmountPaid(string grno, string receiptno, string accountname, string academicyear, ref long fineamt)
        {
            long total = 0;
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            string query = "Select [AmtPaid] from ReceiptReport where grno ='" + grno + "' and receiptno='" + receiptno + "' and accountname='" + accountname + "' and academicyear='" + academicyear + "';";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                long val = Convert.ToInt64(reader[0]);
                total = total + val;
                fineamt = val;
            }
            reader.Close();
            con.Close();
            return total;
        }

        public int AddStudentFeesRecord(string amountpaid, string fine, string concession, string receiptnumber, string receiptdate,
                                        string studname, string std, string div, string grno, string cardid, string paymentmode, string
                                        cheque, string bank, string branch, string totalamt, string balance, string feesaccount,
                                        string academicyear, string username)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            long paidamt2 = Convert.ToInt64(amountpaid);
            paidamt2 = paidamt2 - Convert.ToInt32(fine) + Convert.ToInt32(concession);

            String query = "insert into StudentFees([Receiptno],[Receiptdate],[Studentname],[Std],[Div],[Grno],[Cardid],[Paymode],[modeno],[Bankname],[Branch]," +
                "[fine],[Concession],[Totalamt],[Amtpaid],[ActualFees],balanceamt,accountname,academicyear,cashiername,createdon,createdby) values(@receipt,@rreceiptdate,@studname,@std,@div,@grno,@cardid,@paymode,@modeno,@bank,@branch,@fine," +
                "@concession,@totalamt,@amtpaid,@actualfees,@balamt,@accountname,@academicyear,@cashier,@createdon,@createdby)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@receipt", receiptnumber);
            cmd.Parameters.AddWithValue("@rreceiptdate", receiptdate);
            cmd.Parameters.AddWithValue("@studname", studname);
            cmd.Parameters.AddWithValue("@std", std);
            cmd.Parameters.AddWithValue("@div", div);
            cmd.Parameters.AddWithValue("@grno", grno);
            cmd.Parameters.AddWithValue("@cardid", cardid);
            cmd.Parameters.AddWithValue("@paymode", paymentmode);
            cmd.Parameters.AddWithValue("@modeno", (string.IsNullOrEmpty(cheque) ? string.Empty : cheque));
            cmd.Parameters.AddWithValue("@bank", (string.IsNullOrEmpty(bank) ? string.Empty : bank));
            cmd.Parameters.AddWithValue("@branch", (string.IsNullOrEmpty(branch) ? string.Empty : branch));
            cmd.Parameters.AddWithValue("@fine", (string.IsNullOrEmpty(fine) ? "0" : fine));
            cmd.Parameters.AddWithValue("@concession", (string.IsNullOrEmpty(concession) ? "0" : concession));
            cmd.Parameters.AddWithValue("@totalamt", totalamt);
            cmd.Parameters.AddWithValue("@amtpaid", amountpaid);
            cmd.Parameters.AddWithValue("@actualfees", paidamt2.ToString());
            cmd.Parameters.AddWithValue("@balamt", balance);
            cmd.Parameters.AddWithValue("@accountname", feesaccount);
            cmd.Parameters.AddWithValue("@academicyear", academicyear);
            cmd.Parameters.AddWithValue("@cashier", username);
            cmd.Parameters.AddWithValue("@createdon", DateTime.Now);
            cmd.Parameters.AddWithValue("@createdby", username);
            //cmd.Parameters.AddWithValue("@lastupdatedon", DateTime.Now);
            //cmd.Parameters.AddWithValue("@lastupdatedby", username);
            var result = cmd.ExecuteNonQuery();
            con.Close();
            return result;
        }

        public StudentFeesModel BulkPrintReceipts(string ReceiptNo, string GRNO, string AcademicYear, string AccountName)
        {
            StudentFeesModel studentFee = new StudentFeesModel();
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            int AmtPaidTotal = 0;
            string queryAmt = "SELECT * FROM ReceiptReport WHERE ReceiptNo = @ReceiptNo AND GRNO = @GRNO AND AcademicYear = @AcademicYear AND accountname= @AccountName";
            using (SqlCommand cmd = new SqlCommand(queryAmt, con))
            {
                cmd.Parameters.AddWithValue("@ReceiptNo", ReceiptNo);
                cmd.Parameters.AddWithValue("@GRNO", GRNO);
                cmd.Parameters.AddWithValue("@AcademicYear", AcademicYear);
                cmd.Parameters.AddWithValue("@AccountName", AccountName);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        AmtPaidTotal += Convert.ToInt32(reader["amtpaid"]);
                        
                    }
                }
            }

            string query = "SELECT * FROM StudentFees WHERE ReceiptNo = @ReceiptNo AND GRNO = @GRNO AND AcademicYear = @AcademicYear AND accountname= @AccountName";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@ReceiptNo", ReceiptNo);
                cmd.Parameters.AddWithValue("@GRNO", GRNO);
                cmd.Parameters.AddWithValue("@AcademicYear", AcademicYear);
                cmd.Parameters.AddWithValue("@AccountName", AccountName);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        studentFee = new StudentFeesModel
                        {
                            receiptno = reader.GetString(reader.GetOrdinal("receiptno")),
                            grno = reader.GetString(reader.GetOrdinal("grno")),
                            academicyear = reader.GetString(reader.GetOrdinal("academicyear")),
                            amtpaid = AmtPaidTotal.ToString(),
                            accountname = reader.GetString(reader.GetOrdinal("accountname")),
                            paymode = reader.GetString(reader.GetOrdinal("Paymode")),
                            balanceamt = reader.GetString(reader.GetOrdinal("balanceamt")),  
                            fine = reader.GetString(reader.GetOrdinal("fine")),
                            concession = reader.GetString(reader.GetOrdinal("concession")),
                        };
                    }
                }
            }
            con.Close();
            return studentFee;
        }
    }
}
