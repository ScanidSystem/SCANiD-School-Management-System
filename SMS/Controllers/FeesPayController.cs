using AutoMapper;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.Office.Word;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Vml;
using DocumentFormat.OpenXml.Vml.Office;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using SMS.DAL;
using SMS.EF;
using SMS.Models.Database.Student;
using SMS.Models.Lookups;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Fees;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;
using SMS.Models.ViewModels.Student;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using System.Reflection.PortableExecutable;
using DocumentFormat.OpenXml.Office2013.Excel;
using DocumentFormat.OpenXml.Drawing;
using SMS.DAL.Interfaces;
using Microsoft.AspNetCore.Mvc.Formatters;
using Newtonsoft.Json;
using System.Text;
using SMS.DataTransfer.Models;
using SMS.DataTransfer.Models.DataSetXsds;
using SMS.Models.Infrastucture;
using SMS.Services.Interfaces;
using SMS.Models.Database.Fees;
using System.Security.AccessControl;

namespace SMS.Controllers
{
    public class FeesPayController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;
        readonly IFeesPaymentDBService service;
        readonly IFeesService _feesService;
        public FeesPayController(IConfiguration configuration, IMapper mapper, IFeesPaymentDBService _service, IFeesService feesService, SMSAppDBContext context)
        {
            this._configuration = configuration;
            this._mapper = mapper;
            this.service = _service;
            this._feesService = feesService;
            this._context = context;
        }

        [Route("feescollection")]
        public IActionResult Index()
        {
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            var model = getSearchMasters(new StudentSearchModel());
            if (string.IsNullOrEmpty(GetFeesAccount()))
                ViewBag.FeesAccountValidation = "You have not selected fees account, please select to continue using this feaure.";
            return View(model);
        }

        public IActionResult Read(string draw, string start, int length)
        {
            // Sort Column Name  
            var sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
            // Sort Column Direction ( asc ,desc)  
            var sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
            // Search Value from (Search box)  
            var searchValue = Request.Form["search[value]"].FirstOrDefault();

            int skip = start != null ? Convert.ToInt32(start) : 0;
            int recordsTotal = 0;

            var searchModel = new StudentSearchModel
            {
                GrNo = (!string.IsNullOrEmpty(Request.Form["GrNo"])) ? Convert.ToString(Request.Form["GrNo"]).Trim() : string.Empty,
                RFID = (!string.IsNullOrEmpty(Request.Form["RFID"])) ? Convert.ToString(Request.Form["RFID"]).Trim() : string.Empty,
                Class = (!string.IsNullOrEmpty(Request.Form["Class"])) ? Convert.ToString(Request.Form["Class"]).Trim() : string.Empty,
                Division = (!string.IsNullOrEmpty(Request.Form["Division"])) ? Convert.ToString(Request.Form["Division"]).Trim() : string.Empty,
                FName = (!string.IsNullOrEmpty(Request.Form["FName"])) ? Convert.ToString(Request.Form["FName"]).Trim() : string.Empty,
                MName = (!string.IsNullOrEmpty(Request.Form["MName"])) ? Convert.ToString(Request.Form["MName"]).Trim() : string.Empty,
                LName = (!string.IsNullOrEmpty(Request.Form["LName"])) ? Convert.ToString(Request.Form["LName"]).Trim() : string.Empty,
            };

            var entities = GetStudents(searchModel);
            if (entities != null && entities.Count > 0)
            {
                entities.ForEach(e => e.photopath = _configuration.GetSection("StudentsPhotoPath").Value + GetSchoolName() + "//" + e.photopath);
            }

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(StudentModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
                    | System.Reflection.BindingFlags.Public);
                if (sortValue != null)
                {
                    if (sortColumnDirection == "asc")
                        entities = entities.OrderBy(c => sortValue.GetValue(c, null)).ToList();
                    else
                        entities = entities.OrderByDescending(c => sortValue.GetValue(c, null)).ToList();
                }
            }



            //total number of rows count 
            recordsTotal = entities.Count();
            //Paging   
            var data = entities.Skip(skip).Take(length).ToList();

            //Returning Json Data  
            return Json(new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = data });
        }

        [HttpGet]
        [Route("feespay/makepayment/{id}")]
        public IActionResult MakePayment(int id)
        {
            var model = new FeesPaymentModel();
            model.FeesAccounts = _context.FeesAccounts.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.accountname,
                Value = s.accountname,
            }).OrderBy(a => a.Name).ToList();
            model.PaymentModes = new List<ValuePairModel>
            {
                new ValuePairModel { Name = "Cash", Value = "Cash" },
                new ValuePairModel { Name = "Cheque", Value = "Cheque" },
                new ValuePairModel { Name = "NetBanking", Value = "NetBanking" },
                new ValuePairModel { Name = "UPI", Value = "UPI" },
            }.OrderBy(a => a.Name).ToList();
            model.Student = _mapper.Map<StudentViewModel>(_context.Students.Where(s => s.Id == id).FirstOrDefault());
            if (model != null && model.Student != null && !string.IsNullOrEmpty(model.Student.photopath))
                model.Student.photopath = _configuration.GetSection("StudentsPhotoPath").Value + GetSchoolName() + "//" + model.Student.photopath;
            return View(model);
        }

        public IActionResult ReadFeesHeaders(string draw, string start, int length)
        {
            // Sort Column Name  
            var sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
            // Sort Column Direction ( asc ,desc)  
            var sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
            // Search Value from (Search box)  
            var searchValue = Request.Form["search[value]"].FirstOrDefault();

            int skip = start != null ? Convert.ToInt32(start) : 0;
            int recordsTotal = 0;

            var GrNo = (!string.IsNullOrEmpty(Request.Form["GrNo"])) ? Request.Form["GrNo"].ToString() : string.Empty;
            var StudentId = (!string.IsNullOrEmpty(Request.Form["StudentId"])) ? Convert.ToInt16(Request.Form["StudentId"].ToString()) : 0;
            string Standard = (!string.IsNullOrEmpty(Request.Form["Standard"])) ? Request.Form["Standard"].ToString() : string.Empty;
            string FeesAccount = (!string.IsNullOrEmpty(Request.Form["FeesAccount"])) ? Request.Form["FeesAccount"].ToString() : string.Empty;
            var NewAdmission = (!string.IsNullOrEmpty(Request.Form["NewAdmission"])) ? Convert.ToBoolean(Request.Form["NewAdmission"].ToString()) : false;
            var FeesAmount = (!string.IsNullOrEmpty(Request.Form["FeesAmount"])) ? Request.Form["FeesAmount"].ToString() : string.Empty;
            var Concession = (!string.IsNullOrEmpty(Request.Form["Concession"])) ? Request.Form["Concession"].ToString() : string.Empty;
            var Fine = (!string.IsNullOrEmpty(Request.Form["Fine"])) ? Request.Form["Fine"].ToString() : string.Empty;
            var entities = GetFeeHeaders(GrNo, StudentId, Standard, FeesAccount, NewAdmission, FeesAmount, Concession, Fine);

            //total number of rows count 
            recordsTotal = entities.Count();

            //Returning Json Data  
            return Json(new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = entities });
        }

        private List<FeesPaymentParticularScreenModel> GetFeeHeaders(string GrNo, int StudentId, string Std, string FeesAccount, bool NewAdmission, string FeesAmount = "0", string Concession = "0", string Fine = "0")
        {
            
            var student = _context.Students.Where(s => s.Id == StudentId).FirstOrDefault();
            var feeheaders = service.GetFeesHeaders(FeesAccount, Std, GetAcademicYear()).Distinct().ToList();
            var feesentries = service.GetPaidFeesEntriesByGrAndStd(GrNo, Std, GetAcademicYear());

            // fourth child
            if (student.isfourthchild == null || student.isfourthchild == false)
            {
                var fourthchildentries = _context.FourthChildMasters.Where(s => s.std == student.std && s.isactive == true && s.academicyear == GetAcademicYear());
                foreach (var fourthchildentry in fourthchildentries)
                {
                    if (feeheaders != null && feeheaders.Count > 0)
                    {
                        var entry = feeheaders.Where(f => f.particular == fourthchildentry.feeparticular).FirstOrDefault();
                        if (entry != null)
                        {
                            feeheaders.Remove(entry);
                        }
                    }
                }
            }

            Int64 annualtotal = 0;
            Int64 total = 0;
            Int64 amountpaid = 0;
            Int64 freeshipamount = 0;
            Int64 balance = 0;
            if (feeheaders.Any())
            {
                if (!NewAdmission)
                {
                    if (feeheaders.Where(f => f.category == FeeCategoryTypes.AdmissionFee.ToString()).FirstOrDefault() != null)
                    {
                        // feeheaders.Where(f => f.category == FeeCategoryTypes.AdmissionFee.ToString()).FirstOrDefault().amount = "0";
                        feeheaders.Remove(feeheaders.Where(f => f.category == FeeCategoryTypes.AdmissionFee.ToString()).FirstOrDefault());
                    }
                }
                else
                {
                    if (feeheaders.Where(f => f.category == FeeCategoryTypes.AdmissionFee.ToString()).FirstOrDefault() != null)
                        feeheaders.Where(f => f.category == FeeCategoryTypes.AdmissionFee.ToString()).FirstOrDefault().amount = newadmissionset(Std, FeesAccount).ToString();
                }
            }

            Int64 paidamount = 0;
            Int64 paid = 0;
            if (!string.IsNullOrEmpty(FeesAmount))
                paidamount = Convert.ToInt64(FeesAmount);

            FreeshipRuleModel freeship = null;

            if (feesentries.Any())
            {
                foreach (var header in feeheaders)
                {
                    annualtotal = annualtotal + Convert.ToInt64(header.feeheadmount);
                    // freeship
                    if (student != null && !string.IsNullOrEmpty(student.freeshiptype))
                    {
                        freeship = _context.FreeshipRules.Where(a => a.isactive == true && a.feeheadername == header.particular &&
                                    a.accountname == GetFeesAccount() && a.rulename == student.freeshiptype).FirstOrDefault();
                        if (freeship != null)
                        {
                            var percentage = Convert.ToInt32(freeship.percent);
                            var percentamt = (Convert.ToInt32(header.amount) * percentage) / 100;
                            if (percentamt > 0)
                            {
                                freeshipamount = freeshipamount + percentamt;
                                header.amount = (Convert.ToInt32(header.amount) - percentamt).ToString();
                            }
                        }
                    }

                    total = total + Convert.ToInt64(header.amount);
                    var entries = feesentries.Where(f => f.particular == header.particular);
                    if (entries.Any())
                    {
                        Int64 entrytotal = 0;
                        var recipetno = "";
                        var recipetdate = string.Empty;
                        foreach (var item in entries)
                        {
                            entrytotal = entrytotal + Convert.ToInt64(item.amtpaid);
                            if (string.IsNullOrEmpty(recipetno))
                                recipetno = item.receiptno;
                            else
                                recipetno = recipetno + "-" + item.receiptno;
                            recipetdate = service.GetRecipetDateByRecieptNo(item.receiptno, GetAcademicYear());
                        }
                        amountpaid = amountpaid + entrytotal;
                        if (Convert.ToInt64(header.amount) == entrytotal)
                        {
                            // if (string.IsNullOrEmpty(FeesAmount))
                            header.tick = true;
                            header.receiptno = recipetno;
                            header.alreadypaid = "yes";
                        }
                        else
                        {
                            header.receiptno = recipetno;
                            header.alreadypaid = "no";
                            header.amount = (Convert.ToInt64(header.amount) - Convert.ToInt64(entrytotal.ToString())).ToString();
                            if (paidamount > 0)
                            {
                                var feeamount = Convert.ToInt64(header.amount);
                                if (feeamount < paidamount)
                                {
                                    header.tick = true;
                                    paidamount = paidamount - feeamount;

                                }
                                else if (feeamount >= paidamount)
                                {
                                    header.tick = true;
                                    paidamount = 0;
                                }

                                if (string.IsNullOrEmpty(header.receiptno) || header.receiptno == "0")
                                {
                                    if (header.tick)
                                    {
                                        long val = Convert.ToInt64(header.amount);
                                        paid = paid + val;
                                    }
                                }
                                else
                                {
                                }
                            }
                        }
                        header.receiptdate = recipetdate;
                    }
                    else
                    {
                        if (paidamount > 0)
                        {
                            var feeamount = Convert.ToInt64(header.amount);
                            header.alreadypaid = "no";
                            if (feeamount < paidamount)
                            {
                                header.tick = true;
                                paidamount = paidamount - feeamount;

                            }
                            else if (feeamount >= paidamount)
                            {
                                header.tick = true;
                                paidamount = 0;
                            }

                            if (string.IsNullOrEmpty(header.receiptno) || header.receiptno == "0")
                            {
                                if (header.tick)
                                {
                                    long val = Convert.ToInt64(header.amount);
                                    paid = paid + val;
                                }
                            }
                            else
                            {
                            }
                        }
                    }
                }
            }
            else
            {
                foreach (var header in feeheaders)
                {
                    annualtotal = annualtotal + Convert.ToInt64(header.feeheadmount);
                    // freeship
                    if (student != null && !string.IsNullOrEmpty(student.freeshiptype))
                    {
                        freeship = _context.FreeshipRules.Where(a => a.isactive == true && a.feeheadername == header.particular &&
                                    a.accountname == GetFeesAccount() && a.rulename == student.freeshiptype).FirstOrDefault();
                        if (freeship != null)
                        {
                            var percentage = Convert.ToInt32(freeship.percent);
                            var percentamt = (Convert.ToInt32(header.amount) * percentage) / 100;
                            if (percentamt > 0)
                            {
                                freeshipamount = freeshipamount + percentamt;
                                header.amount = (Convert.ToInt32(header.amount) - percentamt).ToString();
                            }
                        }
                    }

                    total = total + Convert.ToInt64(header.amount);
                    if (paidamount > 0)
                    {

                        var feeamount = Convert.ToInt64(header.amount);
                        if (feeamount < paidamount)
                        {
                            header.tick = true;
                            paidamount = paidamount - feeamount;

                        }
                        else if (feeamount >= paidamount)
                        {
                            header.tick = true;
                            paidamount = 0;
                        }
                    }
                }
            }

            if (feeheaders.Any())
            {
                feeheaders.ForEach(f => f.balance = getbalanceamount(FeesAmount, Concession, total, amountpaid));
                foreach (var header in feeheaders)
                {
                    header.total = total;
                }
            }

            // fees status
            string feesstatus = string.Empty;
            long fineamount = service.GetFineAmount(GrNo, Std, FeesAccount, GetAcademicYear());
            if (getbalanceamount(FeesAmount, Concession, total, amountpaid) == 0)
            {
                if (string.IsNullOrEmpty(FeesAmount))
                    feesstatus = "Full Fees Paid";
            }
            else
            {
                feesstatus = "Fees Balance Amount: " + getbalanceamount("0", Concession, total, amountpaid).ToString() + ", Total Fees Paid Amount : " + amountpaid.ToString() + ", Freeship Amount : " + freeshipamount + ", Fine Amount : " + fineamount;
            }

            // check bounced entries

            var bounceTable = service.GetBounceEntries(GrNo, Std, GetAcademicYear());
            if (bounceTable != null && bounceTable.Rows.Count > 0)
            {
                foreach (DataRow ro in bounceTable.Rows)
                {
                    if (!string.IsNullOrEmpty(feesstatus))
                        feesstatus = feesstatus + ", \r\n Bounce Cheque No. " + ro[1].ToString() + " For receipt no. " + ro[0].ToString();
                    else
                        feesstatus = feesstatus + "\r\n Bounce Cheque No. " + ro[1].ToString() + " For receipt no. " + ro[0].ToString();

                    foreach (var feeheader in feeheaders)
                    {
                        if (feeheader.receiptno == ro[0].ToString())
                        {
                            feeheader.tick = false;
                            feeheader.feesstatus = feesstatus;
                        }
                    }

                }
            }

            feeheaders.ForEach(f => f.feesstatus = feesstatus);
            feeheaders.ForEach(f => f.grandtotal = annualtotal);
            feeheaders.ForEach(f => f.freeshipamount = freeshipamount);
            feeheaders.ForEach(f => f.amountpaid = amountpaid + ((string.IsNullOrEmpty(FeesAmount)) ? 0 : Convert.ToInt32(FeesAmount)));
            feeheaders.ForEach(f => f.amountpaid = amountpaid + ((string.IsNullOrEmpty(FeesAmount)) ? 0 : Convert.ToInt32(FeesAmount)));
            return feeheaders;
        }

        private Int64 getbalanceamount(string FeesAmount, string Concession, Int64 Total, Int64 AmountPaid)
        {
            if (string.IsNullOrEmpty(FeesAmount))
                return Total - AmountPaid - ((string.IsNullOrEmpty(Concession)) ? 0 : Convert.ToInt32(Concession));
            else
                return Total - AmountPaid - ((string.IsNullOrEmpty(FeesAmount)) ? 0 : Convert.ToInt32(FeesAmount)) - ((string.IsNullOrEmpty(Concession)) ? 0 : Convert.ToInt32(Concession));
        }

        private Int64 newadmissionset(string studentstd, string accountname)
        {
            var admissionamount = service.GetNewAdmissionAmount(studentstd, accountname, GetAcademicYear());
            return Convert.ToInt64(admissionamount);
        }

        public JsonResult SaveFeesDetails(FeesPayScreenViewModel model)
        {
            model.receiptdate = DateTime.Now.ToString(_configuration.GetSection("DateFormt").Value);
            
            try
            {
                long rcptno = GenerateReceiptNumber(model.feesaccount, GetAcademicYear());
                if (rcptno > 0)
                {
                    var student = _context.Students.Where(s => s.Id == model.studentid).FirstOrDefault();
                    long amtp = Convert.ToInt64(model.amountpaid);
                    long balamt = Convert.ToInt64(model.balance);
                    var feesaccountaddresult = service.AddStudentFeesRecord(model.amountpaid, model.fine, model.concession, rcptno.ToString(), model.receiptdate, student.fullname
                                               , student.std, student.div, student.grno, student.cardid, model.paymentmode, model.cheque, model.bankname,
                                               model.branch, model.total, model.balance, model.feesaccount, GetAcademicYear(), GetUsername());
                    bool fullFees = CheckFullFees(model.gridrowdata);
                    if (fullFees)
                    {
                        if (balamt == 0)
                        {
                            service.UpdateFeesOutstanding(student.grno, student.std, GetAcademicYear());
                        }
                    }
                    //update the fine taken for bounce cheque receipt
                    var bouncetable = service.GetBounceEntries(student.grno, student.std, GetAcademicYear());
                    List<string> bouncechequercpts = new List<string>();
                    if (bouncetable != null && bouncetable.Rows.Count > 0)
                    {
                        foreach (DataRow bounce in bouncetable.Rows)
                        {
                            bouncechequercpts.Add(bounce[0].ToString());
                        }
                    }
                    if (bouncechequercpts.Any())
                    {
                        foreach (String bouncedrecipetnumber in bouncechequercpts)
                        {
                            service.UpdateBouncedChequeStatus(rcptno.ToString(), GetAcademicYear(), bouncedrecipetnumber);
                        }
                    }
                    var filename = GenerateReceipt(model.feesamount, model.feesaccount, rcptno.ToString(), model.paymentmode, student.grno, GetFeesHeaderTableWithValues(model.gridrowdata, Convert.ToInt64(model.feesamount)), model.balance);
                    if (!string.IsNullOrEmpty(filename))
                        filename = _configuration.GetSection("ReportsApi").Value + filename.Replace(@"\", "/");
                    return Json(new JsonResultModel { status = "success", filename = filename });
                }
                return Json(new JsonResultModel { status = "receipt", filename = string.Empty });
            }
            catch (Exception ex)
            {
                return Json(new JsonResultModel { status = "error", filename = string.Empty });
            }
        }

        private DataTable GetFeesHeaderTableWithValues(string griddata, Int64 paidamount)
        {
            DataTable feeheaders = new DataTable("feeheader");
            feeheaders.Columns.Add("feeheader");
            feeheaders.Columns.Add("orignalfeeamt");
            feeheaders.Columns.Add("adjustedfeeamt");

            if (string.IsNullOrEmpty(griddata)) return feeheaders;

            var rows = griddata.Split(',');
            foreach (var row in rows)
            {
                if (!string.IsNullOrEmpty(row))
                {
                    var rowdata = row.Split("|");
                    var rowselection = Convert.ToBoolean(rowdata[0].ToString());
                    var feesheaderamount = Convert.ToInt64(rowdata[1].ToString());
                    var feesheaderpaidamount = Convert.ToInt64(rowdata[2].ToString());
                    var feesparticular = rowdata[3].ToString();
                    var alreadypaid = rowdata[4].ToString();
                    if (rowselection == true)
                    {
                        if (!string.IsNullOrEmpty(alreadypaid) && alreadypaid != "yes")
                        {
                            if (paidamount == 0)
                            {
                                break;
                            }
                            else if (feesheaderamount < paidamount)
                            {
                                //if feeamount is less than paidamount than keep the feeamt same for feeheader 
                                feeheaders.Rows.Add(feesparticular, feesheaderpaidamount, feesheaderamount);
                                //subtract the feeamount from paid amount to check the pending ammount
                                paidamount = paidamount - feesheaderamount;
                            }
                            else if (feesheaderamount >= paidamount)
                            {
                                //if feeamount is greater than paidamount than keep the paidamount  for feeheader and this will always be executed for last feeheader
                                feeheaders.Rows.Add(feesparticular, feesheaderpaidamount, paidamount);
                                //reset paidamoutn to 0 since the paid amount is fully divided into feeheaders ammount
                                paidamount = 0;
                            }
                        }
                    }
                }
            }
            return feeheaders;
        }

        private string GenerateReceipt(string paidamt, string accountname, string receiptno, string paymode, string grno, DataTable feeheaders, string balance)
        {
            
            long total = 0;
            long fine = 0;
            long fineamt = 0;
            long concestion = 0;
            var receiptname = string.Empty;
            long recipetconces = 0;

            var accountDetails = _context.FeesAccounts.Where(a => a.isactive == true && a.accountname == accountname).FirstOrDefault();
            if (accountDetails != null) receiptname = accountDetails.receiptname;

            fine = service.AddEntryInReceiptReport(GetAcademicYear(), accountname, receiptno, feeheaders, ref concestion);

            if (fine == 1)
            {
                total = service.GetAmountPaid(grno, receiptno, accountname, GetAcademicYear(), ref fineamt);
            }

            if (concestion == 1)
            {

                total = service.GeAmountPaidByConcession(grno, receiptno, accountname, GetAcademicYear());

                recipetconces = service.GetConcessionForReceipt(grno, receiptno, accountname, GetAcademicYear());

                total = total - recipetconces;
            }

            if (fine == 0 && concestion == 0)
            {
                total = (string.IsNullOrEmpty(paidamt)) ? 0 : Convert.ToInt64(paidamt);
            }


            var dbtable = service.GetCategoryWiseReceipt(accountname, receiptno, grno, GetAcademicYear());
            var feecategory = service.GetFeeCategoriesByAccount(accountname);

            ReceiptDS receipt = new ReceiptDS();
            List<string> tempcate = new List<string>();
            var recipet_Table = new DataTable();
            foreach (string category in feecategory)
            {
                int sumcategory = 0;

                var drow = dbtable.AsEnumerable().Where(x => x.Field<string>("feecategory").Equals(category));
                foreach (DataRow row in drow)
                {
                    sumcategory = sumcategory + Convert.ToInt32(row[13]);
                }
                foreach (DataRow row in dbtable.Rows)
                {
                    receipt.Tables["DataTable1"].Rows.Add("", "", row[0].ToString(), row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString(), category, "", row[6].ToString(), row[7].ToString(), row[8].ToString(), row[9].ToString(), row[10].ToString(), row[11].ToString(), sumcategory, row[14].ToString(), row[15].ToString(), row["academicyear"].ToString());
                    break;
                }
            }
            if (fine == 1)
            {
                //Add fine amount in the receipt report
                foreach (DataRow row in dbtable.Rows)
                {
                    receipt.Tables["DataTable1"].Rows.Add("", "", row[0].ToString(), row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString(), "Fine", "", row[6].ToString(), row[7].ToString(), row[8].ToString(), row[9].ToString(), row[10].ToString(), row[11].ToString(), fineamt, row[14].ToString(), row[15].ToString(), row["academicyear"].ToString());
                    break;
                }
            }
            if (concestion == 1)
            {
                //Subtract concession amount in the receipt report
                foreach (DataRow row in dbtable.Rows)
                {
                    receipt.Tables["DataTable1"].Rows.Add("", "", row[0].ToString(), row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString(), "Concession", "", row[6].ToString(), row[7].ToString(), row[8].ToString(), row[9].ToString(), row[10].ToString(), row[11].ToString(), recipetconces, row[14].ToString(), row[15].ToString(), row["academicyear"].ToString());
                    break;
                }
            }
            var schoolDetails = _context.Schools.FirstOrDefault();
            var logopath = string.Empty;
            if (schoolDetails != null && !string.IsNullOrEmpty(schoolDetails.logopath))
            {
                logopath = _configuration.GetSection("SchoolDocsWebPath").Value + GetSchoolName() + "//" + schoolDetails.logopath;
            }
            // Create a filtered DataTable that includes only rows with AmtPaid > 0
            DataTable filteredTable = receipt.Tables["DataTable1"].Clone(); // Clone schema only

            foreach (DataRow row in receipt.Tables["DataTable1"].Rows)
            {
                if (Convert.ToInt64(row["AmtPaid"]) > 0)
                {
                    filteredTable.ImportRow(row);
                }
            }

            // Pass only filtered rows to the report service
            if (paymode == "Cash")
            {
                return _feesService.GetCashRecipet(
                    _configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Receipt_Cash,
                    filteredTable, total.ToString(), balance, receiptname, logopath
                );
            }
            else
            {
                return _feesService.GetChequeReceipt(
                    _configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Receipt_Chqeue,
                    filteredTable, total.ToString(), receiptname, logopath
                );
            }

            //if (paymode == "Cash")
            //{
            //    return _feesService.GetCashRecipet(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Receipt_Cash, receipt.Tables["DataTable1"], total.ToString(), balance, receiptname, logopath);
            //}
            //else
            //{
            //    return _feesService.GetChequeReceipt(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Receipt_Chqeue, receipt.Tables["DataTable1"], total.ToString(), receiptname, logopath);
            //}
        }

        public bool CheckFullFees(string gridadaa)
        {
            if (string.IsNullOrEmpty(gridadaa)) return false;
            bool val = false;
            var FeeRows = gridadaa.Split(",");
            int rowcount = FeeRows.Length;
            int j = 0;
            foreach (string row in FeeRows)
            {
                if (!string.IsNullOrEmpty(row))
                {
                    j++;
                    var checkbox = row.Split("|")[0];
                    if (Convert.ToBoolean(checkbox) == true)
                    {
                        val = true;
                    }
                    else
                    {
                        val = false;
                        break;
                    }
                }
                else
                {
                    if (j != rowcount)
                    {
                        val = false;
                        break;
                    }
                }
            }
            return val;
        }

        private long GenerateReceiptNumber(string accountname, string academicyear)
        {
            return service.GenerateReceiptNumber(accountname, academicyear);
        }

        private List<StudentModel> GetStudents(StudentSearchModel searchModel)
        {
            
            if (!string.IsNullOrEmpty(searchModel.GrNo) || !string.IsNullOrEmpty(searchModel.RFID) || !string.IsNullOrEmpty(searchModel.Class) || !string.IsNullOrEmpty(searchModel.Division)
                || !string.IsNullOrEmpty(searchModel.LName) || !string.IsNullOrEmpty(searchModel.MName) || !string.IsNullOrEmpty(searchModel.FName))
            {
                return _context.Students.Where(x => x.academicyear == GetAcademicYear() && x.accountname == GetFeesAccount() && (!string.IsNullOrWhiteSpace(searchModel.GrNo) ? x.grno == searchModel.GrNo : x.grno == x.grno)
                                                    && (!string.IsNullOrWhiteSpace(searchModel.Class) ? x.std == searchModel.Class : x.std == x.std)
                                                    && (!string.IsNullOrWhiteSpace(searchModel.RFID) ? x.cardid == searchModel.RFID : x.cardid == x.cardid)
                                                    && (!string.IsNullOrWhiteSpace(searchModel.Division) ? x.div == searchModel.Division : x.div == x.div)
                                                    && (!string.IsNullOrWhiteSpace(searchModel.FName) ? x.fname == searchModel.FName : x.fname == x.fname)
                                                    && (!string.IsNullOrWhiteSpace(searchModel.MName) ? x.mname == searchModel.MName : x.mname == x.mname)
                                                    && (!string.IsNullOrWhiteSpace(searchModel.LName) ? x.lname == searchModel.LName : x.lname == x.lname)
                                                    ).OrderBy(s => s.std).ThenBy(s => s.div).ThenBy(s => s.rollno).ToList();
            }
            else
            {
                return _context.Students.Where(x => x.academicyear == GetAcademicYear() && x.accountname == GetFeesAccount()).OrderBy(s => s.std).ToList();
            }
        }

        private StudentSearchModel getSearchMasters(StudentSearchModel model)
        {
            
            var students = _context.Students.Where(x => x.academicyear == GetAcademicYear() && x.accountname == GetFeesAccount()).ToList();
            model.RFIDs = students.Where(s => !string.IsNullOrEmpty(s.cardid)).Select(s =>
            new ValuePairModel
            {
                Name = s.cardid??string.Empty,
                Value = s.cardid ?? string.Empty,
            }).OrderBy(a => a.Name).Distinct().ToList();

            model.GrNos = students.Where(s => !string.IsNullOrEmpty(s.grno)).Select(s =>
            new ValuePairModel
            {
                Name = s.grno ?? string.Empty,
                Value = s.grno ?? string.Empty,
            }).OrderBy(a => a.Name).Distinct().ToList();

            model.FNames = students.Where(s => !string.IsNullOrEmpty(s.fname)).Select(s =>
           new ValuePairModel
           {
               Name = s.fname ?? string.Empty,
               Value = s.fname ?? string.Empty,
           }).OrderBy(a => a.Name).Distinct().ToList();


            model.MNames = students.Where(s => !string.IsNullOrEmpty(s.mname)).Select(s =>
           new ValuePairModel
           {
               Name = s.mname ?? string.Empty,
               Value = s.mname ?? string.Empty,
           }).OrderBy(a => a.Name).Distinct().ToList();

            model.LNames = students.Where(s => !string.IsNullOrEmpty(s.lname)).Select(s =>
           new ValuePairModel
           {
               Name = s.lname ?? string.Empty,
               Value = s.lname ?? string.Empty,
           }).OrderBy(a => a.Name).Distinct().ToList();
            var feesaccount = GetFeesAccount();
            model.Classes = _context.FeesStandard.Where(a => a.isactive == true && a.accountname == feesaccount).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).OrderBy(a => a.Name).ToList();

            model.Divisions = _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).OrderBy(a => a.Name).ToList();

            return model;
        }

    }
}
