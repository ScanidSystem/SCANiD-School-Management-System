using AutoMapper;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Data.SqlClient;
using SMS.DAL;
using SMS.DAL.Interfaces;
using SMS.DataTransfer.Models.DataSetXsds;
using SMS.EF;
using SMS.Models.Database.Fees;
using SMS.Models.Database.Student;
using SMS.Models.Infrastucture;
using SMS.Models.Lookups;
using SMS.Models.ViewModels.Helpers;
using SMS.Services.Interfaces;
using System.Data;
using System.Globalization;
using System.Reflection.PortableExecutable;

namespace SMS.Controllers
{
    public class FeeReceiptsController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;
        readonly IStudentFeesDBService service;
        readonly IFeesPaymentDBService feesPayService;
        readonly IFeesService feesService;

        public FeeReceiptsController(IConfiguration configuration, IMapper mapper, IStudentFeesDBService _service, IFeesPaymentDBService _feesPayService, IFeesService _feesService)
        {
            _configuration = configuration;
            _mapper = mapper;
            service = _service;
            feesPayService = _feesPayService;
            feesService = _feesService;
        }

        public IActionResult Index()
        {
            var _context = GetContext();
            ViewBag.Standards = _context.FeesStandards.Where(a => a.isactive == true && a.accountname == GetFeesAccount()).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).OrderBy(a => a.Name).ToList();
            ViewBag.Divisions = _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).OrderBy(a => a.Name).Distinct().ToList();

            var students = _context.Students.Where(a => a.isactive == true && a.academicyear == GetAcademicYear() && a.accountname == GetFeesAccount());
            ViewBag.Students = students.Select(s => new ValuePairModel
            {
                Name = s.fullname,
                Value = s.fullname,
            }).OrderBy(a => a.Name).Distinct().ToList();
            ViewBag.Grs = students.Select(s => new ValuePairModel
            {
                Name = s.grno,
                Value = s.grno,
            }).OrderBy(a => a.Name).Distinct().ToList();
            ViewBag.Cards = students.Select(s => new ValuePairModel
            {
                Name = s.cardid,
                Value = s.cardid,
            }).OrderBy(a => a.Name).Distinct().ToList();
            if (string.IsNullOrEmpty(GetFeesAccount()))
                ViewBag.FeesAccountValidation = "You have not selected fees account, please select to continue using this feaure.";
            return View();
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

            var FromDate = (!string.IsNullOrEmpty(Request.Form["FromDate"])) ? Convert.ToString(Request.Form["FromDate"]).Trim() : string.Empty;
            var ToDate = (!string.IsNullOrEmpty(Request.Form["ToDate"])) ? Convert.ToString(Request.Form["ToDate"]).Trim() : string.Empty;
            var AllDate = (!string.IsNullOrEmpty(Request.Form["AllDate"])) ? Convert.ToBoolean(Request.Form["AllDate"]) : false;
            var ReceiptNo = (!string.IsNullOrEmpty(Request.Form["ReceiptNo"])) ? Convert.ToString(Request.Form["ReceiptNo"]).Trim() : string.Empty;
            var Standard = (!string.IsNullOrEmpty(Request.Form["Standard"])) ? Convert.ToString(Request.Form["Standard"]).Trim() : string.Empty;
            var Division = (!string.IsNullOrEmpty(Request.Form["Division"])) ? Convert.ToString(Request.Form["Division"]).Trim() : string.Empty;
            var Name = (!string.IsNullOrEmpty(Request.Form["Name"])) ? Convert.ToString(Request.Form["Name"]).Trim() : string.Empty;
            var GrNo = (!string.IsNullOrEmpty(Request.Form["GrNo"])) ? Convert.ToString(Request.Form["GrNo"]).Trim() : string.Empty;
            var CardNo = (!string.IsNullOrEmpty(Request.Form["CardNo"])) ? Convert.ToString(Request.Form["CardNo"]).Trim() : string.Empty;
            var CashReceipet = (!string.IsNullOrEmpty(Request.Form["CashReceipet"])) ? Convert.ToBoolean(Request.Form["CashReceipet"]) : false;
            var ChequeReceipt = (!string.IsNullOrEmpty(Request.Form["ChequeReceipt"])) ? Convert.ToBoolean(Request.Form["ChequeReceipt"]) : false;
            var NetBanking = (!string.IsNullOrEmpty(Request.Form["NetBanking"])) ? Convert.ToBoolean(Request.Form["NetBanking"]) : false;
            var UPI = (!string.IsNullOrEmpty(Request.Form["UPI"])) ? Convert.ToBoolean(Request.Form["UPI"]) : false;
            // var AllDate = (!string.IsNullOrEmpty(Request.Form["AllDate"])) ? Convert.ToBoolean(Request.Form["AllDate"]) : false;

            var entities = GetReceipts(FromDate, ToDate, AllDate, ReceiptNo, Standard, Division, Name, GrNo, CardNo, CashReceipet, ChequeReceipt, NetBanking, UPI);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(StudentFeesModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        public JsonResult BulkPrint(List<BulkPrint> prints)
        {
            List<StudentFeesModel> studentFeesList = new List<StudentFeesModel>();
            foreach (var item in prints)
            {
                StudentFeesModel studentFee = feesPayService.BulkPrintReceipts(item.ReceiptNo, item.GRNO, item.AcademicYear, item.AccountName);
                studentFeesList.Add(studentFee);
            }
            var filenames = GenerateReceipt(studentFeesList);
            List<string> allFiles = new List<string>();
            if (filenames.Count > 0)
            {
                foreach (var item in filenames)
                {
                    var reportFile = _configuration.GetSection("ReportsApi").Value + item.Replace(@"\", "/");
                    allFiles.Add(reportFile);
                }
            }
            return Json(new JsonResultModel { status = "success", allFiles = allFiles });
        }

        private List<string> GenerateReceipt(List<StudentFeesModel> model)
        {
            List<string> fileNamesofReport = new List<string>();
            string fileName = string.Empty;
            var _context = GetContext();
            foreach (var item in model)
            {
                long total = 0;
                long fine = long.Parse(item.fine);
                long fineamt = 0;
                long concestion = long.Parse(item.concession);
                var receiptname = string.Empty;
                long recipetconces = 0;
                var accountDetails = _context.FeesAccounts.Where(a => a.isactive == true && a.accountname == item.accountname).FirstOrDefault();
                if (accountDetails != null) receiptname = accountDetails.receiptname;

                if (fine == 1)
                {
                    total = feesPayService.GetAmountPaid(item.grno, item.receiptno, item.accountname, GetAcademicYear(), ref fineamt);
                }

                if (concestion == 1)
                {

                    total = feesPayService.GeAmountPaidByConcession(item.grno, item.receiptno, item.accountname, GetAcademicYear());

                    recipetconces = feesPayService.GetConcessionForReceipt(item.grno, item.receiptno, item.accountname, GetAcademicYear());

                    total = total - recipetconces;
                }

                if (fine == 0 && concestion == 0)
                {
                    total = (string.IsNullOrEmpty(item.amtpaid)) ? 0 : Convert.ToInt64(item.amtpaid);
                }


                var dbtable = feesPayService.GetCategoryWiseReceipt(item.accountname, item.receiptno, item.grno, GetAcademicYear());
                var feecategory = feesPayService.GetFeeCategoriesByAccount(item.accountname);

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

                if (item.paymode == "Cash")
                {
                  fileName =  feesService.GetCashRecipet(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Receipt_Cash, receipt.Tables["DataTable1"], total.ToString(), item.balanceamt, receiptname, logopath);
                }
                else
                {
                    fileName =  feesService.GetChequeReceipt(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Receipt_Chqeue, receipt.Tables["DataTable1"], total.ToString(), receiptname, logopath);
                }
                fileNamesofReport.Add(fileName);
            }
            return fileNamesofReport;
        }


        private List<StudentFeesModel> GetReceipts(string FromDate, string ToDate, bool AllDate, string ReceiptNo, string Standard, string Division, string Name, string GrNo, string CardNo,
             bool CashReceipet, bool ChequeReceipt, bool NetBanking, bool UPI)
        {
            var _context = GetContext();
            var paymentmode = string.Empty;

            if (CashReceipet)
            {
                paymentmode = PaymentTypes.Cash;
            }
            else if (ChequeReceipt)
            {
                paymentmode = PaymentTypes.Cheque;
            }
            else if (NetBanking)
            {
                paymentmode = PaymentTypes.NetBanking;
            }
            else if (UPI)
            {
                paymentmode = PaymentTypes.UPI;
            }

            CultureInfo provider = CultureInfo.InvariantCulture;

            if (!string.IsNullOrEmpty(FromDate) || !string.IsNullOrEmpty(ToDate))
            {
                var results = _context.StudentFees.Where(x => x.academicyear == GetAcademicYear()
                                                   && (!string.IsNullOrWhiteSpace(ReceiptNo) ? x.receiptno == ReceiptNo : x.receiptno == x.receiptno)
                                                   && (!string.IsNullOrWhiteSpace(Standard) ? x.std == Standard : x.std == x.std)
                                                   && (!string.IsNullOrWhiteSpace(Division) ? x.div == Division : x.div == x.div)
                                                   && (!string.IsNullOrWhiteSpace(GrNo) ? x.grno == GrNo : x.grno == x.grno)
                                                   && (!string.IsNullOrWhiteSpace(Name) ? x.studentname.Contains(Name) : x.studentname == x.studentname)
                                                   && (!string.IsNullOrWhiteSpace(CardNo) ? x.cardid == CardNo : x.cardid == x.cardid)
                                                   && (!string.IsNullOrWhiteSpace(paymentmode) ? x.paymode == paymentmode : x.paymode == x.paymode)
                                                   // && (!string.IsNullOrWhiteSpace(FromDate) && x.receiptdate != null && x.receiptdate != DateTime.MinValue ? x.receiptdate >= DateTime.Parse(FromDate) : x.receiptdate == x.receiptdate)
                                                   // && (!string.IsNullOrWhiteSpace(ToDate) && x.receiptdate != null && x.receiptdate != DateTime.MinValue ? x.receiptdate <= DateTime.ParseExact(ToDate, "yyyy/MM/dd", provider) : x.receiptdate == x.receiptdate)
                                                   ).OrderBy(s => s.receiptdate).ToList();
                var feesrecords = new List<StudentFeesModel>();
                foreach (var result in results)
                {
                    if (!string.IsNullOrEmpty(FromDate) && !string.IsNullOrEmpty(ToDate))
                    {
                        //var fromdate = FromDate.Split("/");
                        //FromDate = fromdate[2] + "/" + fromdate[1] + "/" + fromdate[0];
                        //var todate = ToDate.Split("/");
                        //ToDate = todate[2] + "/" + todate[1] + "/" + todate[0];
                        string[] dateFormats = { "dd-MM-yyyy", "MM/dd/yyyy", "yyyy-MM-dd" }; // Add your formats here
                        DateTime receiptDate;
                        DateTime fromDate;
                        DateTime toDate;
                        bool TryParseDate(string dateString, out DateTime dateValue)
                        {
                            return DateTime.TryParseExact(dateString, dateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out dateValue);
                        }

                        // Try to parse all dates once to avoid parsing them multiple times.
                        if (TryParseDate(result.receiptdate, out receiptDate) &&
                            TryParseDate(FromDate, out fromDate) &&
                            TryParseDate(ToDate, out toDate))
                        {
                            if (receiptDate >= fromDate && receiptDate <= toDate)
                            {
                                feesrecords.Add(result);
                            }
                        }
                        //if (DateTime.ParseExact(result.receiptdate, _configuration.GetSection("DateFormt").Value, CultureInfo.InvariantCulture) >= DateTime.ParseExact(FromDate, _configuration.GetSection("DateFormt").Value, CultureInfo.InvariantCulture) 
                        //    && DateTime.ParseExact(result.receiptdate, _configuration.GetSection("DateFormt").Value, CultureInfo.InvariantCulture) <= DateTime.ParseExact(ToDate, _configuration.GetSection("DateFormt").Value, CultureInfo.InvariantCulture))
                        //{
                        //    feesrecords.Add(result);
                        //}
                    }
                    else if (!string.IsNullOrEmpty(FromDate))
                    {
                        //var fromdate = FromDate.Split("/");
                        //FromDate = fromdate[2] + "/" + fromdate[1] + "/" + fromdate[0];
                        if (DateTime.ParseExact(result.receiptdate, _configuration.GetSection("DateFormt").Value, CultureInfo.InvariantCulture) >= DateTime.ParseExact(FromDate, _configuration.GetSection("DateFormt").Value, CultureInfo.InvariantCulture))
                        {
                            feesrecords.Add(result);
                        }
                    }
                    else if (!string.IsNullOrEmpty(ToDate))
                    {
                        //var todate = ToDate.Split("/");
                        //ToDate = todate[2] + "/" + todate[1] + "/" + todate[0];
                        if (DateTime.ParseExact(result.receiptdate, _configuration.GetSection("DateFormt").Value, CultureInfo.InvariantCulture) <= DateTime.ParseExact(ToDate, _configuration.GetSection("DateFormt").Value, CultureInfo.InvariantCulture))
                        {
                            feesrecords.Add(result);
                        }
                    }
                    else
                    {

                    }
                }
                return feesrecords;
            }
            else if (!string.IsNullOrEmpty(ReceiptNo) || !string.IsNullOrEmpty(Standard)
                || !string.IsNullOrEmpty(Division) || !string.IsNullOrEmpty(Name) || !string.IsNullOrEmpty(GrNo) || !string.IsNullOrEmpty(CardNo) || !string.IsNullOrEmpty(paymentmode))
            {
                return _context.StudentFees.Where(x => x.academicyear == GetAcademicYear()
                                                    && (!string.IsNullOrWhiteSpace(ReceiptNo) ? x.receiptno == ReceiptNo : x.receiptno == x.receiptno)
                                                    && (!string.IsNullOrWhiteSpace(Standard) ? x.std == Standard : x.std == x.std)
                                                    && (!string.IsNullOrWhiteSpace(Division) ? x.div == Division : x.div == x.div)
                                                    && (!string.IsNullOrWhiteSpace(GrNo) ? x.grno == GrNo : x.grno == x.grno)
                                                    && (!string.IsNullOrWhiteSpace(Name) ? x.studentname.Contains(Name) : x.studentname == x.studentname)
                                                    && (!string.IsNullOrWhiteSpace(CardNo) ? x.cardid == CardNo : x.cardid == x.cardid)
                                                    && (!string.IsNullOrWhiteSpace(paymentmode) ? x.paymode == paymentmode : x.paymode == x.paymode)
                                                    // && (!string.IsNullOrWhiteSpace(FromDate) && x.receiptdate != null && x.receiptdate != DateTime.MinValue ? x.receiptdate >= DateTime.Parse(FromDate) : x.receiptdate == x.receiptdate)
                                                    // && (!string.IsNullOrWhiteSpace(ToDate) && x.receiptdate != null && x.receiptdate != DateTime.MinValue ? x.receiptdate <= DateTime.ParseExact(ToDate, "yyyy/MM/dd", provider) : x.receiptdate == x.receiptdate)
                                                    ).OrderBy(s => s.receiptdate).ToList();
            }
            else if(AllDate)
            {
                return _context.StudentFees.Where(x => x.academicyear == GetAcademicYear()
                                                    && (!string.IsNullOrWhiteSpace(ReceiptNo) ? x.receiptno == ReceiptNo : x.receiptno == x.receiptno)
                                                    && (!string.IsNullOrWhiteSpace(Standard) ? x.std == Standard : x.std == x.std)
                                                    && (!string.IsNullOrWhiteSpace(Division) ? x.div == Division : x.div == x.div)
                                                    && (!string.IsNullOrWhiteSpace(GrNo) ? x.grno == GrNo : x.grno == x.grno)
                                                    && (!string.IsNullOrWhiteSpace(Name) ? x.studentname.Contains(Name) : x.studentname == x.studentname)
                                                    && (!string.IsNullOrWhiteSpace(CardNo) ? x.cardid == CardNo : x.cardid == x.cardid)
                                                    && (!string.IsNullOrWhiteSpace(paymentmode) ? x.paymode == paymentmode : x.paymode == x.paymode)
                                                    ).OrderBy(s => s.receiptdate).ToList();
            }
            else
            {
                return new List<StudentFeesModel>();
            }
        }

        public JsonResult CancelReceipt(string status, string paymode, string receiptno, string receiptdate, string account, string reason)
        {
            var result = service.CancelReceipt(status, reason, account, receiptdate.Replace("-", "/"), receiptno, GetAcademicYear(), GetUsername());
            if (result > 0)
                return Json("Receipt Cancelled Successfully.");
            else
                return Json("Some error occurred while processing your request, please contact administrator.");
        }

        public JsonResult CanCancelReceipt(string paymode, string receiptno, string receiptdate, string account, string gr, string std, string div)
        {
            string receiptstatus = string.Empty;
            receiptstatus = service.GetRecipetStatus(receiptno, account, receiptdate.Replace("-", "/"));
            if (receiptstatus != "")
            {
                return Json("This receipt is already marked as - " + receiptstatus);
            }
            else
            {
                var _context = GetContext();
                var maxRecords = _context.StudentFees.Where(s => s.grno == gr && s.std == std && s.div == div && s.academicyear == GetAcademicYear() && s.accountname == account).Max(r => Convert.ToInt64(r.receiptno));
                if (maxRecords != Convert.ToInt64(receiptno))
                {
                    return Json("Receipt no - " + receiptno + " can not be cancelled, you can only cancel last created recipet for any students.");
                }
                else
                {
                    return Json("CanCancelReceipt");
                }
            }
        }

        public JsonResult SetChequeStatus(string paymode, string receiptno, string receiptdate, string account)
        {
            var receiptstatus = "";
            if (paymode == "Cash" || paymode == "NetBanking")
            {
                return Json("Payment is done by Cash/NetBanking/UPI, Receipt cannot be cheque cleared.");

            }
            else
            {
                try
                {
                    receiptstatus = service.GetRecipetStatus(receiptno, account, receiptdate.Replace("-", "/"));
                    if (receiptstatus != "")
                    {
                        return Json("This receipt is already marked " + receiptstatus);
                    }
                    else
                    {
                        var result = service.SetReceiptStatus(receiptno, account, GetUsername());
                        if (result > 0)
                        {
                            return Json("Cheque Cleared Successfully.");
                        }
                        else
                        {
                            return Json("Some error occurred while processing your request, please contact administrator.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    return Json("Some error occurred while processing your request, please contact administrator.");
                }
            }
        }
    }
}
