using AutoMapper;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SMS.DAL;
using SMS.DAL.Interfaces;
using SMS.EF;
using SMS.Models.Database.Student;
using SMS.Models.ViewModels.Fees;
using SMS.Models.ViewModels.Helpers;
using System.Collections.Generic;
using System.Data;
using Microsoft.Extensions.Configuration;

namespace SMS.Controllers
{
    public class FeesDueController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;
        readonly IFeesDueDBService service;
        readonly IFeesPaymentDBService _feesPaymentDBService;
        public FeesDueController(IConfiguration configuration, IMapper mapper, IFeesDueDBService _service, IFeesPaymentDBService feesPaymentDBService, SMSAppDBContext context)
        {
            _configuration = configuration;
            _mapper = mapper;
            service = _service;
            _feesPaymentDBService = feesPaymentDBService;
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.Standards = _context.FeesStandard.Where(a => a.isactive == true && a.accountname == GetFeesAccount()).Select(s => new ValuePairModel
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
                Name = s.fullname??string.Empty,
                Value = s.fullname ?? string.Empty,
            }).OrderBy(a => a.Name).Distinct().ToList();
            ViewBag.Grs = students.Select(s => new ValuePairModel
            {
                Name = s.grno ?? string.Empty,
                Value = s.grno ?? string.Empty,
            }).OrderBy(a => a.Name).Distinct().ToList();
            ViewBag.Cards = students.Select(s => new ValuePairModel
            {
                Name = s.cardid ?? string.Empty,
                Value = s.cardid ?? string.Empty,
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

            var Standard = (!string.IsNullOrEmpty(Request.Form["Standard"])) ? Convert.ToString(Request.Form["Standard"]).Trim() : string.Empty;
            var Division = (!string.IsNullOrEmpty(Request.Form["Division"])) ? Convert.ToString(Request.Form["Division"]).Trim() : string.Empty;
            var GrNo = (!string.IsNullOrEmpty(Request.Form["GrNo"])) ? Convert.ToString(Request.Form["GrNo"]).Trim() : string.Empty;
            var CardNo = (!string.IsNullOrEmpty(Request.Form["CardNo"])) ? Convert.ToString(Request.Form["CardNo"]).Trim() : string.Empty;
            var Name = (!string.IsNullOrEmpty(Request.Form["Name"])) ? Convert.ToString(Request.Form["Name"]).Trim() : string.Empty;

            var entities = GetStudents(Standard, Division, GrNo, CardNo, Name);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(FeesDueScreenViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<FeesDueScreenViewModel> GetStudents(string Standard, string Division, string GrNo, string CardNo, string Name)
        {
            
            var studentWithDues = new List<FeesDueScreenViewModel>();
            if (!string.IsNullOrEmpty(GrNo) || !string.IsNullOrEmpty(Standard) || !string.IsNullOrEmpty(Division))
            {
                var students = _context.Students.Where(x => x.academicyear == GetAcademicYear()
                                                    && (!string.IsNullOrWhiteSpace(GrNo) ? x.grno == GrNo : x.grno == x.grno)
                                                    && (!string.IsNullOrWhiteSpace(Standard) ? x.std == Standard : x.std == x.std)
                                                    && (!string.IsNullOrWhiteSpace(CardNo) ? x.cardid == CardNo : x.cardid == x.cardid)
                                                    && (!string.IsNullOrWhiteSpace(Standard) ? x.std == Standard : x.std == x.std)
                                                    && (!string.IsNullOrWhiteSpace(Name) ? x.fullname.Contains(Name) : x.fullname == x.fullname)).ToList();

                // due and dute date calculation
                if (students.Any())
                {
                    foreach (var student in students)
                    {
                        var outstandingamount = GetOutstandingAmount(student.grno, student.std);
                        if (outstandingamount > 0)
                        {
                            studentWithDues.Add(new FeesDueScreenViewModel
                            {
                                contact = student.mobile ?? string.Empty,
                                div = student.div ?? string.Empty,
                                studentname = student.fullname ?? string.Empty,
                                std = student.std,
                                grno = student.grno,
                                outstandingamount = outstandingamount,
                                pendingfrom = service.GetDueFrom(student.grno, student.std, GetAcademicYear()),
                                id = student.Id
                            });
                        }
                    }
                }

                return studentWithDues;
            }
            else
            {
                return new List<FeesDueScreenViewModel>();
            }
        }

        private long GetOutstandingAmount(String grno, String std)
        {
            
            long balance = 0;
            string freeshiptype = "";
            string accountname = "";
            long paidtotal = 0;
            long concessionamt = 0;
            long freeshiptotal = 0;
            long stdtotal = 0;

            paidtotal = service.GetPaidTotal(std, grno, GetAcademicYear());
            concessionamt = service.GetConcessionTotal(std, grno, GetAcademicYear());

            var student = _context.Students.Where(s => s.isactive == true && s.std == std && s.grno == grno && s.academicyear == GetAcademicYear()).FirstOrDefault();
            if (student != null && !string.IsNullOrEmpty(student.freeshiptype))
            {
                freeshiptype = student.freeshiptype;
                accountname = student.accountname ?? string.Empty;

                var rule = _context.FreeshipRules.Where(r => r.rulename == freeshiptype && accountname == accountname).FirstOrDefault();
                var feeheaders = _feesPaymentDBService.GetFeesHeaders(accountname, std, GetAcademicYear());
                if (feeheaders.Any())
                {
                    foreach (var header in feeheaders)
                    {
                        var freeship = _context.FreeshipRules.Where(a => a.isactive == true && a.feeheadername == header.particular &&
                                    a.accountname == GetFeesAccount() && a.rulename == student.freeshiptype).FirstOrDefault();
                        if (freeship != null)
                        {
                            var percentage = Convert.ToInt32(freeship.percent);
                            var percentamt = (Convert.ToInt32(header.amount) * percentage) / 100;
                            if (percentamt > 0)
                            {
                                freeshiptotal = freeshiptotal + percentamt;
                            }
                        }
                    }
                }
            }

            List<FreeshipRuleViewModel> Freeships = service.CalcualteFeeWaveamt(accountname, std, GetAcademicYear(), freeshiptype);

            var datalist = Freeships.Where(x => x.rulename.Equals(freeshiptype));
            foreach (var fd in datalist)
            {
                freeshiptotal = freeshiptotal + fd.freeshipamt;
            }

            //calculate balance
            stdtotal = service.GetStandanrdTotal(std, GetAcademicYear());
            balance = stdtotal - paidtotal - concessionamt - freeshiptotal;
            return balance;
        }

        [Route("/FeeDue/_DueDetails/{grno}/{studname}/{std}/{div}")]
        public PartialViewResult _DueDetails(string grno, string studname, string std, string div)
        {
            
            var model = new FeesDueDetailsScreenModel();
            model.gr = grno;
            model.studentname = studname;
            model.std = std;
            model.div = div;
            model.Details = service.GetDueDetails(grno, studname, std, div, GetAcademicYear());
            var student = _context.Students.Where(s => s.isactive == true && s.std == std && s.grno == grno && s.academicyear == GetAcademicYear()).FirstOrDefault();
            if (student != null && !string.IsNullOrEmpty(student.freeshiptype))
            {
                var freeshiptype = student.freeshiptype;
                var accountname = student.accountname;
                long freeshiptotal = 0;
                var rule = _context.FreeshipRules.Where(r => r.rulename == freeshiptype && accountname == accountname).FirstOrDefault();
                var feeheaders = _feesPaymentDBService.GetFeesHeaders(accountname, std, GetAcademicYear());
                if (feeheaders.Any())
                {
                    foreach (var header in feeheaders)
                    {
                        var freeship = _context.FreeshipRules.Where(a => a.isactive == true && a.feeheadername == header.particular &&
                                    a.accountname == GetFeesAccount() && a.rulename == student.freeshiptype).FirstOrDefault();
                        if (freeship != null)
                        {
                            var percentage = Convert.ToInt32(freeship.percent);
                            var percentamt = (Convert.ToInt32(header.amount) * percentage) / 100;
                            if (percentamt > 0)
                            {
                                freeshiptotal = freeshiptotal + percentamt;
                            }
                        }
                    }
                }
                model.Details.Where(f => f.recipetdate == "Freeship Amount").FirstOrDefault().amountpaid = freeshiptotal.ToString();
                model.Details.Where(f => f.recipetdate == "Amount Balance").FirstOrDefault().amountpaid = (Convert.ToInt64(model.Details.Where(f => f.recipetdate == "Amount Balance").FirstOrDefault().amountpaid) - freeshiptotal).ToString();

            }

            return PartialView(model);
        }

        public IActionResult ExportToExcel(string Standard, string Division, string GrNo, string CardNo, string Name)
        {
            var data = GetStudents(Standard, Division, GrNo, CardNo, Name);
            var table = ToDataTable(data);
            table.Columns.Remove("id");
            var fileBytes = ExportToCSVFileOpenXML(table);
            string fileName = "FeesDue_Data_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";
            string path = Path.Combine(_configuration.GetSection("ExportAttachments").Value, fileName);
            System.IO.File.WriteAllBytes(path, fileBytes);
            return Json(new ExportFileRespoonse { status = "success", file = fileName });
        }

        public IActionResult DownloadExcel(string FileName)
        {
            return File(System.IO.File.ReadAllBytes(Path.Combine(_configuration.GetSection("ExportAttachments").Value, FileName)), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", FileName);
        }

    }
}
