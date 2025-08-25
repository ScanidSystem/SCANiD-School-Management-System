using AutoMapper;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Vml;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SCANiD.DataSetxsd.DSFeesReport;
using SMS.DAL.Interfaces;
using SMS.DataTransfer.Models.DataSetXsds;
using SMS.EF;
using SMS.Models.Database.Fees;
using SMS.Models.Infrastucture;
using SMS.Models.Lookups;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Fees;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;
using SMS.Services;
using SMS.Services.Interfaces;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;
using System.Text;

namespace SMS.Controllers
{
    public class FeesReportsController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;
        readonly IStudentFeesDBService dBService;
        readonly IFeesReportDBService _reportService;
        readonly IFeesReportService _feesReportService;
        readonly IFeesPaymentDBService _feesPaymentService;

        public FeesReportsController(IConfiguration configuration, IMapper mapper, IStudentFeesDBService _dBService,
            IFeesReportDBService reportService, IFeesReportService feesReportService, IFeesPaymentDBService feesPaymentService)
        {
            _configuration = configuration;
            _mapper = mapper;
            dBService = _dBService;
            _reportService = reportService;
            _feesReportService = feesReportService;
            _feesPaymentService = feesPaymentService;
        }

        public IActionResult Index()
        {
            if (string.IsNullOrEmpty(GetFeesAccount()))
                ViewBag.FeesAccountValidation = "You have not selected fees account, please select to continue using this feaure.";
            return View();
        }

        public JsonResult GetReport(ReportSearchModel model)
        {
            if (!string.IsNullOrEmpty(model.ReportType))
            {
                if (model.ReportType == Lookup_Fees_Reports._FeesDailyRegister)
                {
                    var report = GetFeesDailyRegisterFullReport(model);
                    if (!string.IsNullOrEmpty(report))
                    {
                        if (report == Report_Messages.NoData)
                        {
                            return Json(new JsonResultModel { status = ResponseMessages.nodata, filename = report });
                        }
                        report = _configuration.GetSection("ReportsApi").Value + report.Replace(@"\", "/");
                        return Json(new JsonResultModel { status = ResponseMessages.success, filename = report });
                    }
                }
                else if (model.ReportType == Lookup_Fees_Reports._FeesCollection)
                {
                    var report = string.Empty;
                    if (!string.IsNullOrEmpty(model.SubType) && model.SubType == "DailyCollection")
                    {
                        report = GetFeesCollectionReport(model);
                    }
                    else
                    {
                        report = GetFeesCollectionReportByPayMode(model);
                    }
                    if (!string.IsNullOrEmpty(report))
                    {
                        if (report == Report_Messages.NoData)
                        {
                            return Json(new JsonResultModel { status = ResponseMessages.nodata, filename = report });
                        }
                        report = _configuration.GetSection("ReportsApi").Value + report.Replace(@"\", "/");
                        return Json(new JsonResultModel { status = ResponseMessages.success, filename = report });
                    }
                }
                else if (model.ReportType == Lookup_Fees_Reports._FeesOutstanding)
                {
                    var report = string.Empty;
                    if (!string.IsNullOrEmpty(model.SubType) && model.SubType == "FilterByMonth")
                    {
                        report = GetFeesOutstandingReportByMonth(model, false);
                    }
                    else
                    {
                        report = GetFeesOutstandingReportByMonth(model, true);
                    }
                    if (!string.IsNullOrEmpty(report))
                    {
                        if (report == Report_Messages.NoData)
                        {
                            return Json(new JsonResultModel { status = ResponseMessages.nodata, filename = report });
                        }
                        report = _configuration.GetSection("ReportsApi").Value + report.Replace(@"\", "/");
                        return Json(new JsonResultModel { status = ResponseMessages.success, filename = report });
                    }
                }
                else if (model.ReportType == Lookup_Fees_Reports._RecieptCancellation)
                {
                    var report = GetReceiptCancellationReport(model);
                    if (!string.IsNullOrEmpty(report))
                    {
                        if (report == Report_Messages.NoData)
                        {
                            return Json(new JsonResultModel { status = ResponseMessages.nodata, filename = report });
                        }
                        report = _configuration.GetSection("ReportsApi").Value + report.Replace(@"\", "/");
                        return Json(new JsonResultModel { status = ResponseMessages.success, filename = report });
                    }
                }
                else if (model.ReportType == Lookup_Fees_Reports._FeesSummary)
                {
                    var report = GetFeesSummaryReport(model);

                    if (!string.IsNullOrEmpty(report))
                    {
                        if (report == Report_Messages.NoData)
                        {
                            return Json(new JsonResultModel { status = ResponseMessages.nodata, filename = report });
                        }
                        report = _configuration.GetSection("ReportsApi").Value + report.Replace(@"\", "/");
                        return Json(new JsonResultModel { status = ResponseMessages.success, filename = report });
                    }
                }
                else if (model.ReportType == Lookup_Fees_Reports._StudentFreeship)
                {
                    var report = GetStudentFreeshipReport(model);
                    if (!string.IsNullOrEmpty(report))
                    {
                        if (report == Report_Messages.NoData)
                        {
                            return Json(new JsonResultModel { status = ResponseMessages.nodata, filename = report });
                        }
                        report = _configuration.GetSection("ReportsApi").Value + report.Replace(@"\", "/");
                        return Json(new JsonResultModel { status = ResponseMessages.success, filename = report });
                    }
                }
                else if (model.ReportType == Lookup_Fees_Reports._FeesConcession)
                {
                    var report = GetFeesConcessionReport(model);
                    if (!string.IsNullOrEmpty(report))
                    {
                        if (report == Report_Messages.NoData)
                        {
                            return Json(new JsonResultModel { status = ResponseMessages.nodata, filename = report });
                        }
                        report = _configuration.GetSection("ReportsApi").Value + report.Replace(@"\", "/");
                        return Json(new JsonResultModel { status = ResponseMessages.success, filename = report });
                    }
                }
                return Json(new JsonResultModel { status = ResponseMessages.error });
            }
            else
            {
                return Json(new JsonResultModel { status = ResponseMessages.validation });
            }
        }

        private string GetFeesConcessionReport(ReportSearchModel model)
        {
            ConcessionStudentds concessiondataset = new ConcessionStudentds();
            _reportService.GetStudentConcessions(model.Standard, model.Division, GetAcademicYear(), ref concessiondataset);
            if (concessiondataset.Tables[0] != null && concessiondataset.Tables[0].Rows.Count > 0)
            {
                var _context = GetContext();
                var schoolDetails = _context.Schools.FirstOrDefault();
                var logopath = string.Empty;
                if (schoolDetails != null && !string.IsNullOrEmpty(schoolDetails.logopath))
                {
                    logopath = _configuration.GetSection("SchoolDocsWebPath").Value + GetSchoolName() + "//" + schoolDetails.logopath;
                }
                return _feesReportService.GetConcessionReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Fees_StudentConcessionReport,
                                          concessiondataset.Tables[0], logopath);
            }
            else
            {
                return Report_Messages.NoData;
            }
        }

        private string GetStudentFreeshipReport(ReportSearchModel model)
        {
            var _context = GetContext();
            var account = string.Empty;
            var freeshipDetails = _context.FreeshipRules.Where(s => s.rulename == model.Freeship).FirstOrDefault();
            if (freeshipDetails != null) account = freeshipDetails.accountname;
            FreeshipStudds freeshipdataset = new FreeshipStudds();
            _reportService.GetStudentsWithFreeship(model.Freeship, model.Standard, model.Division, GetAcademicYear(), ref freeshipdataset);

            string tempstd = "";
            List<FreeshipRuleViewModel> _listfreeship = null;
            foreach (DataRow row in freeshipdataset.Tables[0].Rows)
            {
                var std = row[0].ToString();
                if (std != tempstd)
                {
                    _listfreeship = CalcualteFeeWaveamt(account, std, GetAcademicYear());
                }
                long totalamount = 0;
                var datalist = _listfreeship.Where(x => x.rulename.Equals(row[4].ToString()));
                foreach (var fd in datalist)
                {
                    totalamount = totalamount + fd.freeshipamt;
                }
                row[5] = totalamount;
                tempstd = std;
            }
            if (freeshipdataset.Tables[0] != null && freeshipdataset.Tables[0].Rows.Count > 0)
            {
                var schoolDetails = _context.Schools.FirstOrDefault();
                var logopath = string.Empty;
                if (schoolDetails != null && !string.IsNullOrEmpty(schoolDetails.logopath))
                {
                    logopath = _configuration.GetSection("SchoolDocsWebPath").Value + GetSchoolName() + "//" + schoolDetails.logopath;
                }
                return _feesReportService.GetFreeshipReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Fees_StudentFreeshipReport,
                                          freeshipdataset.Tables[0], logopath);
            }
            else
            {
                return Report_Messages.NoData;
            }
        }

        private string GetFeesSummaryReport(ReportSearchModel model)
        {
            var _context = GetContext();
            if (model.Detailed)
            {
                FeeSummaryDs2 _feesummary = new FeeSummaryDs2();
                _reportService.GetStudentWithSrNo(model.AccountName, GetAcademicYear(), ref _feesummary);
                getIndividualTotalBookedFees(model.AccountName, model.FromDate, model.ToDate, GetAcademicYear(), ref _feesummary);
                getIndividualTotalAmountCollected(model.AccountName, model.FromDate, model.ToDate, GetAcademicYear(), ref _feesummary);
                getIndividualOutstanding(_feesummary);
                if (_feesummary.Tables[0] != null && _feesummary.Tables[0].Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(model.FromDate))
                    {
                        if (model.FromDate.Contains("/"))
                        {
                            var fromdate = model.FromDate.Split('/');
                            model.FromDate = fromdate[2] + "/" + fromdate[1] + "/" + fromdate[0];
                        }
                        else if (model.FromDate.Contains("-"))
                        {
                            var fromdate = model.FromDate.Split('-');
                            model.FromDate = fromdate[2] + "-" + fromdate[1] + "-" + fromdate[0];
                        }
                    }
                    if (!string.IsNullOrEmpty(model.ToDate))
                    {
                        if (model.FromDate.Contains("/"))
                        {
                            var todate = model.ToDate.Split('/');
                            model.ToDate = todate[2] + "/" + todate[1] + "/" + todate[0];
                        }
                        else if (model.FromDate.Contains("-"))
                        {
                            var todate = model.ToDate.Split('-');
                            model.ToDate = todate[2] + "-" + todate[1] + "-" + todate[0];
                        }
                    }
                    var schoolDetails = _context.Schools.FirstOrDefault();
                    var logopath = string.Empty;
                    if (schoolDetails != null && !string.IsNullOrEmpty(schoolDetails.logopath))
                    {
                        logopath = _configuration.GetSection("SchoolDocsWebPath").Value + GetSchoolName() + "//" + schoolDetails.logopath;
                    }
                    return _feesReportService.GetDetailedSummaryReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Fees_DetailedSummaryReport,
                                              _feesummary.Tables[0], model.FromDate, model.ToDate, logopath);
                }
                else
                {
                    return Report_Messages.NoData;
                }
            }
            else
            {
                FeesSummaryDs _feessummaryds = new FeesSummaryDs();
                var accounts = _context.FeesAccounts.Where(a => a.isactive == true);
                long bookedtotal = 0, amountcollected = 0, outstandingtotal = 0;
                foreach (var account in accounts)
                {
                    bookedtotal = GetTotalBookedTotalFees(account.accountname, model.FromDate, model.ToDate, GetAcademicYear());
                    amountcollected = _reportService.GetTotalAmountCollected(account.accountname, model.FromDate, model.ToDate, GetAcademicYear());
                    outstandingtotal = bookedtotal - amountcollected;
                    _feessummaryds.Tables[0].Rows.Add(account.accountname, bookedtotal, amountcollected, outstandingtotal);
                }
                if (_feessummaryds.Tables[0] != null && _feessummaryds.Tables[0].Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(model.FromDate))
                    {
                        if (model.FromDate.Contains("/"))
                        {
                            var fromdate = model.FromDate.Split('/');
                            model.FromDate = fromdate[2] + "/" + fromdate[1] + "/" + fromdate[0];
                        }
                        else if (model.FromDate.Contains("-"))
                        {
                            var fromdate = model.FromDate.Split('-');
                            model.FromDate = fromdate[2] + "-" + fromdate[1] + "-" + fromdate[0];
                        }
                    }
                    if (!string.IsNullOrEmpty(model.ToDate))
                    {
                        if (model.FromDate.Contains("/"))
                        {
                            var todate = model.ToDate.Split('/');
                            model.ToDate = todate[2] + "/" + todate[1] + "/" + todate[0];
                        }
                        else if (model.FromDate.Contains("-"))
                        {
                            var todate = model.ToDate.Split('-');
                            model.ToDate = todate[2] + "-" + todate[1] + "-" + todate[0];
                        }
                    }
                    var schoolDetails = _context.Schools.FirstOrDefault();
                    var logopath = string.Empty;
                    if (schoolDetails != null && !string.IsNullOrEmpty(schoolDetails.logopath))
                    {
                        logopath = _configuration.GetSection("SchoolDocsWebPath").Value + GetSchoolName() + "//" + schoolDetails.logopath;
                    }
                    return _feesReportService.GetSummaryReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Fees_SummaryReport,
                                              _feessummaryds.Tables[0], model.FromDate, model.ToDate, logopath);
                }
                else
                {
                    return Report_Messages.NoData;
                }
            }
        }

        public void getIndividualOutstanding(FeeSummaryDs2 _feesummaryds)
        {
            int outstanding = 0;
            foreach (DataRow row in _feesummaryds.Tables[0].Rows)
            {
                outstanding = 0;
                outstanding = Convert.ToInt32(row["totalbookedfees"]) - Convert.ToInt32(row["totalamtcollect"]);
                row["totaloutstanding"] = outstanding;
            }
        }

        private void getIndividualTotalAmountCollected(string accountname, string fromdate, string todate, string academicyear, ref FeeSummaryDs2 _feesummaryds)
        {
            string query = "";
            SqlCommand cmd = null;
            SqlDataReader reader = null;
            foreach (DataRow row in _feesummaryds.Tables[0].Rows)
            {
                row["totalamtcollect"] = _reportService.GetRecipetTotalsByStudent(fromdate, todate, row["std"].ToString(), row["grno"].ToString(), accountname, GetAcademicYear());
            }
        }

        private void getIndividualTotalBookedFees(string accountname, string fromdate, string todate, string academicyear, ref FeeSummaryDs2 _feesummaryds)
        {
            var _context = GetContext();
            List<StandardViewModel> standards = new List<StandardViewModel>();
            List<FreeshipAmountViewModel> listfreeshipamt = new List<FreeshipAmountViewModel>();
            Dictionary<string, long> newadmissionfees = new Dictionary<string, long>();

            var fees_accounts = _context.FeesStandards.Where(a => a.accountname == accountname);
            if (fees_accounts.Any())
            {
                foreach (var fees_account in fees_accounts)
                {
                    standards.Add(new StandardViewModel
                    {
                        std = fees_account.std,
                        totalfees = 0,
                    });
                }
            }

            foreach (var standard in standards)
            {
                standard.totalfees = _reportService.GetParticularTotalByStandard(standard.std, GetAcademicYear());
            }

            foreach (DataRow row in _feesummaryds.Tables[0].Rows)
            {
                string rulename = row["freeshiptype"].ToString();
                long totalamt = 0;
                long freeshiptotal = 0;
                long admissionamt = 0;

                var res1 = standards.Where(x => x.std.Equals(row["std"].ToString())).FirstOrDefault();

                if (res1 != null)
                {
                    totalamt = res1.totalfees;
                }

                if (row["admissiontype"].ToString() == "newadmission")
                {
                    if (!newadmissionfees.ContainsKey(row["std"].ToString()))
                    {
                        admissionamt = _feesPaymentService.GetNewAdmissionAmount(row["std"].ToString(), academicyear, GetAcademicYear());
                        newadmissionfees.Add(row["std"].ToString(), admissionamt);
                    }
                    else
                    {
                        admissionamt = newadmissionfees[row["std"].ToString()];
                    }
                }

                //without freeship
                if (rulename.Length == 0)
                {
                    row["totalbookedfees"] = Convert.ToInt64(totalamt) + admissionamt;
                }
                else
                {
                    int c = 0;
                    c = listfreeshipamt.Where(x => x.std.Equals(row["std"].ToString()) && x.rulename.Equals(rulename)).Count();

                    if (c == 0)
                    {
                        DataTable freshiptable = _reportService.GetFresships(accountname, row["std"].ToString(), rulename);

                        long particularamount = 0, percentamount = 0, percent = 0;
                        foreach (DataRow freeshiprow in freshiptable.Rows)
                        {
                            particularamount = 0;
                            percentamount = 0;
                            percent = 0;
                            percent = Convert.ToInt32(freeshiprow["percent"]);
                            particularamount = _reportService.GetParticularAmountByParticularName(freeshiprow["feeheadername"].ToString(), freeshiprow["std"].ToString(), GetAcademicYear());
                            percentamount = (particularamount * percent) / 100;
                            freeshiptotal = (Convert.ToInt32(freeshiptotal) + percentamount);

                        }

                        new FreeshipAmountViewModel() { std = row["std"].ToString(), freeshiptotalamt = freeshiptotal, rulename = rulename };
                    }
                    else
                    {
                        var res2 = listfreeshipamt.Where(x => x.std.Equals(row["std"].ToString()) && x.rulename.Equals(rulename)).FirstOrDefault();

                        if (res2 != null)
                        {
                            freeshiptotal = res2.freeshiptotalamt;
                        }
                    }
                    row["totalbookedfees"] = Convert.ToInt64(totalamt) + admissionamt - Convert.ToInt64(freeshiptotal);
                }
            }
        }

        private long GetTotalBookedTotalFees(string accountname, string fromdate, string todate, string academicyear)
        {
            var _context = GetContext();
            long bookedtotal = 0;
            var standards = new List<StandardViewModel>();
            List<FreeshipAmountViewModel> listfreeshipamt = new List<FreeshipAmountViewModel>();
            Dictionary<string, long> newadmissionfees = new Dictionary<string, long>();

            var fees_accounts = _context.FeesStandards.Where(a => a.accountname == accountname);
            if (fees_accounts.Any())
            {
                foreach (var fees_account in fees_accounts)
                {
                    standards.Add(new StandardViewModel
                    {
                        std = fees_account.std,
                        totalfees = 0,
                    });
                }
            }

            foreach (var standard in standards)
            {
                standard.totalfees = _reportService.GetParticularTotalByStandard(standard.std, GetAcademicYear());
            }

            var students = _context.Students.Where(s => s.accountname == accountname && s.academicyear == GetAcademicYear()).OrderBy(s => s.std).ThenBy(s => s.div);

            if (students.Any())
            {
                foreach (var student in students)
                {
                    string rulename = student.freeshiptype;
                    long totalamt = 0;
                    long freeshiptotal = 0;
                    long admissionamt = 0;

                    var res1 = standards.Where(x => x.std.Equals(student.std)).FirstOrDefault();

                    if (res1 != null)
                    {
                        totalamt = res1.totalfees;
                    }

                    if (student.admissiontype == AdmissionTypes.newadmission)
                    {
                        if (!newadmissionfees.ContainsKey(student.std))
                        {
                            admissionamt = _feesPaymentService.GetNewAdmissionAmount(student.std, student.academicyear, GetAcademicYear());
                            newadmissionfees.Add(student.std, admissionamt);
                        }
                        else
                        {
                            admissionamt = newadmissionfees[student.std];
                        }
                    }

                    //without freeship
                    if (string.IsNullOrEmpty(rulename) || rulename.Length == 0)
                    {
                        bookedtotal = bookedtotal + Convert.ToInt64(totalamt) + admissionamt;
                    }
                    else
                    {
                        int c = 0;
                        c = listfreeshipamt.Where(x => x.std.Equals(student.std) && x.rulename.Equals(rulename)).Count();
                        if (c == 0)
                        {
                            DataTable freshiptable = _reportService.GetFresships(accountname, student.std, rulename);

                            long particularamount = 0;
                            long percentamount = 0;
                            int percent = 0;
                            foreach (DataRow freeshiprow in freshiptable.Rows)
                            {
                                particularamount = 0;
                                percentamount = 0;
                                percent = 0;
                                percent = Convert.ToInt32(freeshiprow["percent"]);
                                particularamount = _reportService.GetParticularAmountByParticularName(freeshiprow["feeheadername"].ToString(), freeshiprow["std"].ToString(), GetAcademicYear());
                                percentamount = (particularamount * percent) / 100;
                                freeshiptotal = (Convert.ToInt32(freeshiptotal) + percentamount);
                            }
                            listfreeshipamt.Add(new FreeshipAmountViewModel() { std = student.std, freeshiptotalamt = freeshiptotal, rulename = rulename });
                        }
                        else
                        {
                            var res2 = listfreeshipamt.Where(x => x.std.Equals(student.std) && x.rulename.Equals(rulename)).FirstOrDefault();
                            if (res2 != null)
                            {
                                freeshiptotal = res2.freeshiptotalamt;
                            }
                        }
                        bookedtotal = bookedtotal + Convert.ToInt64(totalamt) + admissionamt - Convert.ToInt64(freeshiptotal);
                    }
                }
            }
            return bookedtotal;
        }
        private string GetFeesDailyRegisterFullReport(ReportSearchModel model)
        {
            PrimaryDataset _primarydataset = new PrimaryDataset();
            DataTable studenttable = _reportService.GetStudentWithFeesAndRecipetsTables(model.Standard, model.Division, model.AccountName, GetAcademicYear());
            string grno = "", receiptno = "", std1 = "";
            foreach (DataRow row in studenttable.Rows)
            {
                var matchfound = false;
                FeesReportDailyRegisterViewModel _feecollection = new FeesReportDailyRegisterViewModel();

                grno = row[2].ToString();
                receiptno = row[3].ToString();
                std1 = row[0].ToString();

                DataTable dbtable = _reportService.GetFeeHeaderAndRecipetRecords(model.FromDate, model.ToDate, grno, std1, receiptno, model.SubType);

                //for tution fee
                var dtFees = dbtable.AsEnumerable().Where(r => r.Field<string>("feecategory").Equals(FeeCategory_Lookup.TutionFee));
                foreach (var rowTutionFee in dtFees)
                {
                    _feecollection.TutnFees = (Convert.ToInt32(_feecollection.TutnFees) + Convert.ToInt32(rowTutionFee["amtpaid"])).ToString();
                    _feecollection.RcptNo = rowTutionFee["receiptno"].ToString();
                    _feecollection.RcptDate = rowTutionFee["receiptdate"].ToString() + "-" + rowTutionFee["cashiername"].ToString(); ;
                    _feecollection.STD = rowTutionFee["std"].ToString() + " " + rowTutionFee["div"].ToString();
                    _feecollection.GRNO = rowTutionFee["grno"].ToString();
                    _feecollection.Period = rowTutionFee["period"].ToString();
                    matchfound = true;
                }


                //for term fee 1
                dtFees = dbtable.AsEnumerable().Where(r => r.Field<string>("particular").Equals("TermFee1_June"));
                foreach (var feesRow in dtFees)
                {
                    _feecollection.TermFeeI = feesRow["amtpaid"].ToString();
                    matchfound = true;
                }

                //for term fee 2
                dtFees = dbtable.AsEnumerable().Where(r => r.Field<string>("particular").Equals("TermFee2_December"));
                foreach (var feesRow in dtFees)
                {
                    _feecollection.TermFeeII = feesRow["amtpaid"].ToString();
                    matchfound = true;
                }

                if (model.SubType == "FullReport")
                {
                    //for term Latefee
                    _feecollection.LateFees = "0";

                    //for miscellneous
                    dtFees = dbtable.AsEnumerable().Where(r => r.Field<string>("feecategory").Equals(FeeCategory_Lookup.Miscellaneous));
                    foreach (var feesRow in dtFees)
                    {
                        _feecollection.MisclsFees = (Convert.ToInt32(_feecollection.MisclsFees) + Convert.ToInt32(feesRow["amtpaid"])).ToString(); ;
                        matchfound = true;
                    }

                    //for Examworksheet
                    dtFees = dbtable.AsEnumerable().Where(r => r.Field<string>("feecategory").Equals(FeeCategory_Lookup.ExamFees));
                    foreach (var feesRow in dtFees)
                    {
                        _feecollection.ExmWrkSheets = (Convert.ToInt32(_feecollection.ExmWrkSheets) + Convert.ToInt32(feesRow["amtpaid"])).ToString(); ;
                        matchfound = true;
                    }

                    //for Hitech
                    dtFees = dbtable.AsEnumerable().Where(r => r.Field<string>("feecategory").Equals(FeeCategory_Lookup.Hitech));
                    foreach (var feesRow in dtFees)
                    {
                        _feecollection.hitech = (Convert.ToInt32(_feecollection.hitech) + Convert.ToInt32(feesRow["amtpaid"])).ToString(); ;
                        matchfound = true;
                    }

                    //for Computer
                    dtFees = dbtable.AsEnumerable().Where(r => r.Field<string>("feecategory").Equals(FeeCategory_Lookup.Computer));
                    foreach (var feesRow in dtFees)
                    {
                        _feecollection.computer = (Convert.ToInt32(_feecollection.computer) + Convert.ToInt32(feesRow["amtpaid"])).ToString();
                        matchfound = true;
                    }

                    //for registration
                    dtFees = dbtable.AsEnumerable().Where(r => r.Field<string>("particular").Equals("Registration_June"));
                    foreach (var feesRow in dtFees)
                    {
                        _feecollection.Rgistratn = feesRow["amtpaid"].ToString();
                        matchfound = true;
                    }

                    //for LateFees
                    _feecollection.LateFees = _reportService.GetLateFeesByReceiptNo(receiptno, grno, _feecollection.LateFees).ToString();

                    //for Concession

                    _feecollection.concession = _reportService.GetConcessionByRecipetNo(receiptno, grno, _feecollection.concession).ToString();
                }

                //for admission
                dtFees = dbtable.AsEnumerable().Where(r => r.Field<string>("particular").Equals("Admission_June"));
                foreach (var feesRow in dtFees)
                {
                    _feecollection.Admsn = feesRow["amtpaid"].ToString();
                    matchfound = true;
                }

                if (matchfound == false && dbtable.Rows.Count > 0 && string.IsNullOrEmpty(_feecollection.RcptNo))
                {
                    _feecollection.OtherFees = dbtable.Rows[0]["amtpaid"].ToString();
                    _feecollection.RcptNo = dbtable.Rows[0]["receiptno"].ToString();
                    _feecollection.RcptDate = dbtable.Rows[0]["receiptdate"].ToString() + "-" + dbtable.Rows[0]["cashiername"].ToString(); ;
                    _feecollection.STD = dbtable.Rows[0]["std"].ToString() + " " + dbtable.Rows[0]["div"].ToString();
                    _feecollection.GRNO = dbtable.Rows[0]["grno"].ToString();
                    _feecollection.Period = dbtable.Rows[0]["period"].ToString();
                }

                //calculate total amt
                _feecollection.TotalAmt = (Convert.ToInt32(_feecollection.TutnFees) + Convert.ToInt32(_feecollection.TermFeeI) + Convert.ToInt32(_feecollection.TermFeeII) + Convert.ToInt32(_feecollection.LateFees) + Convert.ToInt32(_feecollection.MisclsFees) + Convert.ToInt32(_feecollection.ExmWrkSheets) + Convert.ToInt32(_feecollection.hitech) + Convert.ToInt32(_feecollection.computer) + Convert.ToInt32(_feecollection.Admsn) + Convert.ToInt32(_feecollection.Rgistratn) - Convert.ToInt32(_feecollection.concession)).ToString();

                //fill in the dataset column
                if (_feecollection.RcptDate.Length != 0)
                    _primarydataset.Tables[0].Rows.Add(_feecollection.RcptDate, _feecollection.RcptNo, _feecollection.GRNO, _feecollection.STD, _feecollection.Period, _feecollection.TutnFees, _feecollection.TermFeeI, _feecollection.TermFeeII, _feecollection.LateFees, _feecollection.MisclsFees, _feecollection.computer, _feecollection.ExmWrkSheets, _feecollection.hitech, _feecollection.TotalAmt, _feecollection.Admsn, _feecollection.Rgistratn, _feecollection.concession, 0, _feecollection.OtherFees);

                dbtable.Dispose();
            }

            if (_primarydataset.Tables[0] != null && _primarydataset.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(model.FromDate))
                {
                    if (model.FromDate.Contains("/"))
                    {
                        var fromdate = model.FromDate.Split('/');
                        model.FromDate = fromdate[2] + "/" + fromdate[1] + "/" + fromdate[0];
                    }
                    else if (model.FromDate.Contains("-"))
                    {
                        var fromdate = model.FromDate.Split('-');
                        model.FromDate = fromdate[2] + "-" + fromdate[1] + "-" + fromdate[0];
                    }
                }
                if (!string.IsNullOrEmpty(model.ToDate))
                {
                    if (model.FromDate.Contains("/"))
                    {
                        var todate = model.ToDate.Split('/');
                        model.ToDate = todate[2] + "/" + todate[1] + "/" + todate[0];
                    }
                    else if (model.FromDate.Contains("-"))
                    {
                        var todate = model.ToDate.Split('-');
                        model.ToDate = todate[2] + "-" + todate[1] + "-" + todate[0];
                    }
                }
                var _context = GetContext();
                var schoolDetails = _context.Schools.FirstOrDefault();
                var logopath = string.Empty;
                if (schoolDetails != null && !string.IsNullOrEmpty(schoolDetails.logopath))
                {
                    logopath = _configuration.GetSection("SchoolDocsWebPath").Value + GetSchoolName() + "//" + schoolDetails.logopath;
                }

                if (model.SubType == "FullReport")
                    return _feesReportService.GetFeesDailyRegisterFullReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Fees_DailyRegister_FullReport,
                                              _primarydataset.Tables[0], model.FromDate, model.ToDate, model.AccountName, logopath);
                else
                    return _feesReportService.GetFeesDailyRegisterAuditReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Fees_DailyRegister_AuditReport,
                                              _primarydataset.Tables[0], model.FromDate, model.ToDate, model.AccountName, logopath);
            }
            else
            {
                return Report_Messages.NoData;
            }
        }
        private string GetReceiptCancellationReport(ReportSearchModel model)
        {
            var _context = GetContext();
            var schoolname = string.Empty;
            CancellationReceiptds cancelledReceipts = new CancellationReceiptds();
            _reportService.GetCancelledReceipts(model.FromDate, model.ToDate, model.AccountName, ref cancelledReceipts);
            var schoolDetails = _context.Schools.FirstOrDefault();
            if (schoolDetails != null)
            {
                schoolname = schoolDetails.schoolname;
            }
            var logopath = string.Empty;
            if (schoolDetails != null && !string.IsNullOrEmpty(schoolDetails.logopath))
            {
                logopath = _configuration.GetSection("SchoolDocsWebPath").Value + GetSchoolName() + "//" + schoolDetails.logopath;
            }
            if (cancelledReceipts.Tables[0] != null && cancelledReceipts.Tables[0].Rows.Count > 0)
            {
                return _feesReportService.GetFeesReceiptsCancelledReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Fees_CancelledReceiptsReport,
                        cancelledReceipts.Tables[0], schoolname, logopath);
            }
            else
            {
                return Report_Messages.NoData;
            }
        }

        private string GetFeesCollectionReportByPayMode(ReportSearchModel model)
        {
            var _context = GetContext();
            var feescollection = new Feecollection2ds();
            string receiptheader = string.Empty;
            var datatable = _reportService.GetFeesRecordsByPaymentMode(model.PaymentMode, model.AccountName, model.FromDate, model.ToDate, GetAcademicYear());
            foreach (DataRow row in datatable.Rows)
            {
                feescollection.Tables[0].Rows.Add(row[0], row[1], row[2], row[3], row[4], row[5], row[6], row[7], row[8], (Convert.ToInt32(row[9]) + Convert.ToInt32(row[10])), row[11], row[12], row[13]);
            }

            var schoolDetails = _context.Schools.FirstOrDefault();
            if (schoolDetails != null)
            {
                receiptheader = schoolDetails.schoolname;
            }
            var logopath = string.Empty;
            if (schoolDetails != null && !string.IsNullOrEmpty(schoolDetails.logopath))
            {
                logopath = _configuration.GetSection("SchoolDocsWebPath").Value + GetSchoolName() + "//" + schoolDetails.logopath;
            }
            if (feescollection.Tables[0] != null && feescollection.Tables[0].Rows.Count > 0)
            {
                return _feesReportService.GetFeesCollectionDailyByPayemntModeReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Fees_DailyCollectionByPaymentMode, feescollection.Tables[0], receiptheader, logopath);
            }
            else
            {
                return Report_Messages.NoData;
            }
        }

        private string GetFeesCollectionReport(ReportSearchModel model)
        {
            string amtpaid = string.Empty;
            string total = string.Empty;
            string fine = string.Empty;
            string concession = string.Empty;
            string balance = string.Empty;
            var report = string.Empty;
            _reportService.ClearFeesCollectionTable();
            _reportService.FillFeesCollectionTable(model.AccountName, model.FromDate, model.ToDate, GetAcademicYear());
            _reportService.GetFeesCollectionTotals(ref amtpaid, ref total, ref fine, ref concession, ref balance);
            SCANiD.DataSetxsd.DSFeesReport.FeeCollect feescollection = new SCANiD.DataSetxsd.DSFeesReport.FeeCollect();
            _reportService.GetFeesCollectionData(ref feescollection);
            if (feescollection.Tables[0] != null && feescollection.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(model.FromDate))
                {
                    if (model.FromDate.Contains("/"))
                    {
                        var fromdate = model.FromDate.Split('/');
                        model.FromDate = fromdate[2] + "/" + fromdate[1] + "/" + fromdate[0];
                    }
                    else if (model.FromDate.Contains("-"))
                    {
                        var fromdate = model.FromDate.Split('-');
                        model.FromDate = fromdate[2] + "-" + fromdate[1] + "-" + fromdate[0];
                    }
                }
                if (!string.IsNullOrEmpty(model.ToDate))
                {
                    if (model.FromDate.Contains("/"))
                    {
                        var todate = model.ToDate.Split('/');
                        model.ToDate = todate[2] + "/" + todate[1] + "/" + todate[0];
                    }
                    else if (model.FromDate.Contains("-"))
                    {
                        var todate = model.ToDate.Split('-');
                        model.ToDate = todate[2] + "-" + todate[1] + "-" + todate[0];
                    }
                }
                var _context = GetContext();
                var schoolDetails = _context.Schools.FirstOrDefault();
                var logopath = string.Empty;
                if (schoolDetails != null && !string.IsNullOrEmpty(schoolDetails.logopath))
                {
                    logopath = _configuration.GetSection("SchoolDocsWebPath").Value + GetSchoolName() + "//" + schoolDetails.logopath;
                }
                return _feesReportService.GetFeesCollectionDailyReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Fees_DailyCollection, feescollection.Tables[0], model.FromDate, model.ToDate, amtpaid, total, fine, concession, logopath);
            }
            else
            {
                return Report_Messages.NoData;
            }
        }

        private string GetFeesOutstandingReportByMonth(ReportSearchModel model, bool DateFilter)
        {
            var _context = GetContext();
            FeeBalanceds _feesbalancds = new FeeBalanceds();
            AcademicMonthClass academic = AcademicMonthClass.Instance();
            long bookedfeesamtmonthly = 0;
            long bookedfeesamtyearly = 0;
            long admissionfees = 0;
            var fullnameformat = "(fname+' '+mname+' '+lname)";
            _reportService.GetStudentsByAccountAndAcademicYear(ref _feesbalancds, fullnameformat, model.AccountName, GetAcademicYear(), model.Standard, model.Division);

            Dictionary<string, long> bookedfeesamountmonthly = new Dictionary<string, long>();
            Dictionary<string, long> bookedfeesamountyearly = new Dictionary<string, long>();
            Dictionary<string, List<FreeshipRuleViewModel>> _dictfreeship = new Dictionary<string, List<FreeshipRuleViewModel>>();
            Dictionary<string, long> newadmissionfees = new Dictionary<string, long>();

            long paidamt = 0, freeshipamt = 0, balanceamt = 0, concession = 0;
            string freeshiprule = "", lastperiod = "", nextmonth = "";
            //calculate freeship amount for the particular account
            List<FreeshipRuleViewModel> _listfreeship = null;

            foreach (DataRow rows in _feesbalancds.Tables[0].Rows)
            {
                bookedfeesamtmonthly = 0;
                bookedfeesamtyearly = 0;
                _listfreeship = null;

                paidamt = 0; freeshipamt = 0; balanceamt = 0; concession = 0;
                freeshiprule = ""; lastperiod = ""; nextmonth = "";

                model.Standard = rows["std"].ToString();

                if (!bookedfeesamountmonthly.ContainsKey(model.Standard))
                {
                    bookedfeesamtmonthly = GetMonthlyTotal(model.Standard, model.Month);
                    bookedfeesamountmonthly.Add(model.Standard, bookedfeesamtmonthly);
                }
                else
                {
                    bookedfeesamtmonthly = bookedfeesamountmonthly[model.Standard];
                }

                if (!bookedfeesamountyearly.ContainsKey(model.Standard))
                {
                    bookedfeesamtyearly = GetYearlyTotal(model.Standard, model.Month, model.AccountName, GetAcademicYear());
                    bookedfeesamountyearly.Add(model.Standard, bookedfeesamtyearly);
                }
                else
                {
                    bookedfeesamtyearly = bookedfeesamountyearly[model.Standard];
                }

                if (!_dictfreeship.ContainsKey(model.Standard))
                {
                    _listfreeship = CalcualteFeeWaveamt(model.AccountName, model.Standard, GetAcademicYear());
                    _dictfreeship.Add(model.Standard, _listfreeship);
                }
                else
                {
                    _listfreeship = _dictfreeship[model.Standard];
                }
                freeshiprule = rows[10].ToString();
                if (!newadmissionfees.ContainsKey(model.Standard))
                {
                    admissionfees = _feesPaymentService.GetNewAdmissionAmount(model.Standard, model.AccountName, GetAcademicYear());
                    newadmissionfees.Add(model.Standard, admissionfees);
                }
                else
                {
                    admissionfees = newadmissionfees[model.Standard];
                }

                var feesRecords = _context.StudentFees.Where(s => s.std == rows[1].ToString() && s.grno == rows[4].ToString() && s.academicyear == GetAcademicYear()
                                       && (string.IsNullOrEmpty(s.receiptstatus) || s.receiptstatus == ChequeStatusTypes.ChequeCleared.ToString()));

                if (feesRecords.Any())
                {
                    long totalamount = 0;
                    long totalconcession = 0;
                    foreach (var feesRecord in feesRecords)
                    {
                        if (DateFilter == true)
                        {
                            if (DateTime.ParseExact(feesRecord.receiptdate, _configuration.GetSection("DateFormt").Value, CultureInfo.InvariantCulture) >= DateTime.Parse(model.FromDate) 
                                && DateTime.ParseExact(feesRecord.receiptdate, _configuration.GetSection("DateFormt").Value, CultureInfo.InvariantCulture) <= DateTime.Parse(model.ToDate))
                            {
                                totalamount = totalamount + Convert.ToInt64(feesRecord.amtpaid);
                                totalconcession = totalconcession + Convert.ToInt64(feesRecord.concession);
                            }
                        }
                        else
                        {
                            totalamount = totalamount + Convert.ToInt64(feesRecord.amtpaid);
                            totalconcession = totalconcession + Convert.ToInt64(feesRecord.concession);
                        }
                    }
                    paidamt = totalamount;
                    concession = totalconcession;
                }


                if (rows[11].ToString().ToLower().Equals("monthly") || rows[11].ToString().Equals(""))
                {
                    //get the respective months consectuive
                    List<string> monthlist = academic.getSeriesofMonthList(model.Month, "", GetAcademicYear());

                    foreach (string str in monthlist)
                    {
                        var listvals2 = _listfreeship.Where(r => r.rulename.Equals(freeshiprule) && r.month == str).Select(r => r.freeshipamt);
                        foreach (int ival in listvals2)
                        {
                            freeshipamt = freeshipamt + ival;
                        }
                    }
                    if (rows["admissiontype"].ToString() == "newadmission")
                    {
                        balanceamt = bookedfeesamtmonthly + admissionfees - (paidamt + freeshipamt) - concession;
                    }
                    else
                    {
                        balanceamt = bookedfeesamtmonthly - (paidamt + freeshipamt) - concession;
                    }
                }

                if (balanceamt > 0)
                {
                    if (DateFilter)
                        lastperiod = _reportService.GetLastRecipetPeriod(rows[4].ToString(), model.Standard, model.AccountName, GetAcademicYear(), DateFilter, model.FromDate, model.ToDate);
                    else
                        lastperiod = _reportService.GetLastRecipetPeriod(rows[4].ToString(), model.Standard, model.AccountName, GetAcademicYear());

                    if (lastperiod.Contains('-') && lastperiod.Length > 0)
                    {
                        nextmonth = academic.getNextAcademicMonth(lastperiod.Split('-')[1], GetAcademicYear());
                    }
                    else if (lastperiod.Length > 0)
                    {
                        nextmonth = academic.getNextAcademicMonth(lastperiod, GetAcademicYear());
                    }
                    else
                    {
                        nextmonth = academic.getNextAcademicMonth("", GetAcademicYear());
                    }
                    rows["pendingsince"] = nextmonth;
                    rows["pendingamt"] = Convert.ToInt64(balanceamt);
                }
                else
                {
                    rows["pendingsince"] = "-";
                    rows["pendingamt"] = "0";
                }
            }

            //Remove Rows with zero amount value
            for (int i = _feesbalancds.Tables[0].Rows.Count - 1; i >= 0; i--)
            {
                DataRow dr = _feesbalancds.Tables[0].Rows[i];
                if ((dr["pendingamt"].ToString().Equals("0")))
                    dr.Delete();
                else if ((dr["pendingsince"].ToString().Equals("")))
                    dr.Delete();
            }
            _feesbalancds.Tables[0].AcceptChanges();

            if (_feesbalancds.Tables[0] != null && _feesbalancds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(model.FromDate))
                {
                    if (model.FromDate.Contains("/"))
                    {
                        var fromdate = model.FromDate.Split('/');
                        model.FromDate = fromdate[2] + "/" + fromdate[1] + "/" + fromdate[0];
                    }
                    else if (model.FromDate.Contains("-"))
                    {
                        var fromdate = model.FromDate.Split('-');
                        model.FromDate = fromdate[2] + "-" + fromdate[1] + "-" + fromdate[0];
                    }
                }
                if (!string.IsNullOrEmpty(model.ToDate))
                {
                    if (model.FromDate.Contains("/"))
                    {
                        var todate = model.ToDate.Split('/');
                        model.ToDate = todate[2] + "/" + todate[1] + "/" + todate[0];
                    }
                    else if (model.FromDate.Contains("-"))
                    {
                        var todate = model.ToDate.Split('-');
                        model.ToDate = todate[2] + "-" + todate[1] + "-" + todate[0];
                    }
                }

                var schoolDetails = _context.Schools.FirstOrDefault();
                var logopath = string.Empty;
                if (schoolDetails != null && !string.IsNullOrEmpty(schoolDetails.logopath))
                {
                    logopath = _configuration.GetSection("SchoolDocsWebPath").Value + GetSchoolName() + "//" + schoolDetails.logopath;
                }

                if (DateFilter)
                    return _feesReportService.GetOutstandingReportWithDateFilter(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Fees_FeesOutstandingReportByDateFilter, _feesbalancds.Tables[0], model.Month, model.FromDate, model.ToDate, logopath);
                else
                    return _feesReportService.GetOutstandingReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Fees_FeesOutstandingReport, _feesbalancds.Tables[0], model.Month, logopath);
            }
            else
            {
                return Report_Messages.NoData;
            }
        }

        public PartialViewResult _FeesConcession()
        {
            // ViewBag.FeesAccounts = GetAccounts();
            ViewBag.FeesAccounts = GetAcademicYear();
            ViewBag.Standards = GetStandards();
            ViewBag.Divisions = GetDivisions();
            ViewBag.Months = GetMonths();
            ViewBag.PaymentModes = GetPaymentModess();
            return PartialView();
        }

        public PartialViewResult _FeesSummary()
        {
            // ViewBag.FeesAccounts = GetAccounts();
            ViewBag.FeesAccounts = GetFeesAccount();
            ViewBag.Standards = GetStandards();
            ViewBag.Divisions = GetDivisions();
            ViewBag.Months = GetMonths();
            ViewBag.PaymentModes = GetPaymentModess();
            return PartialView();
        }

        public PartialViewResult _StudentFreeship()
        {
            // ViewBag.FeesAccounts = GetAccounts();
            ViewBag.FeesAccounts = GetFeesAccount();
            ViewBag.Standards = GetStandards();
            ViewBag.Divisions = GetDivisions();
            ViewBag.Months = GetMonths();
            ViewBag.PaymentModes = GetPaymentModess();
            ViewBag.Freeships = GetFreeships();
            return PartialView();
        }

        public PartialViewResult _RecieptCancellation()
        {
            // ViewBag.FeesAccounts = GetAccounts();
            ViewBag.FeesAccounts = GetFeesAccount();
            ViewBag.Standards = GetStandards();
            ViewBag.Divisions = GetDivisions();
            ViewBag.Months = GetMonths();
            ViewBag.PaymentModes = GetPaymentModess();
            return PartialView();
        }

        public PartialViewResult _FeesDailyRegister()
        {
            // ViewBag.FeesAccounts = GetAccounts();
            ViewBag.FeesAccounts = GetFeesAccount();
            ViewBag.Standards = GetStandards();
            ViewBag.Divisions = GetDivisions();
            ViewBag.Months = GetMonths();
            ViewBag.PaymentModes = GetPaymentModess();
            return PartialView();
        }

        public PartialViewResult _FeesCollection()
        {
            // ViewBag.FeesAccounts = GetAccounts();
            ViewBag.FeesAccounts = GetFeesAccount();
            ViewBag.Standards = GetStandards();
            ViewBag.Divisions = GetDivisions();
            ViewBag.Months = GetMonths();
            ViewBag.PaymentModes = GetPaymentModess();
            return PartialView();
        }

        public PartialViewResult _FeesOutstanding()
        {
            // ViewBag.FeesAccounts = GetAccounts();
            ViewBag.FeesAccounts = GetFeesAccount();
            ViewBag.Standards = GetStandards();
            ViewBag.Divisions = GetDivisions();
            ViewBag.Months = GetMonths();
            ViewBag.PaymentModes = GetPaymentModess();
            return PartialView();
        }

        private List<ValuePairModel> GetMonths()
        {
            var months = new List<ValuePairModel>();
            AcademicMonthClass _academic = AcademicMonthClass.Instance();
            DataTable dbtable = _academic.setAcademicMonth(GetAcademicYear());
            foreach (DataRow row in dbtable.Rows)
            {
                months.Add(new ValuePairModel { Name = row[0].ToString(), Value = row[0].ToString() });
            }
            return months;
        }

        //private List<ValuePairModel> GetAccounts()
        //{
        //    var _context = GetContext();
        //    return _context.FeesAccounts.Where(a => a.isactive == true && a.accountname == GetFeesAccount()).Select(s => new ValuePairModel
        //    {
        //        Name = s.accountname,
        //        Value = s.accountname,
        //    }).Distinct().OrderBy(a => a.Name).ToList();
        //}

        private List<ValuePairModel> GetStandards()
        {
            var _context = GetContext();
            return _context.FeesStandards.Where(a => a.isactive == true && a.accountname == GetFeesAccount()).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).Distinct().OrderBy(a => a.Name).ToList();
        }

        private List<ValuePairModel> GetPaymentModess()
        {
            return new List<ValuePairModel>
            {
                new ValuePairModel { Name = "Cash", Value = "Cash" },
                new ValuePairModel { Name = "Cheque", Value = "Cheque" },
                new ValuePairModel { Name = "NetBanking", Value = "NetBanking" },
                new ValuePairModel { Name = "UPI", Value = "UPI" },
            }.OrderBy(a => a.Name).ToList();
        }

        private List<ValuePairModel> GetDivisions()
        {
            var _context = GetContext();
            return _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).Distinct().OrderBy(a => a.Name).ToList();
        }

        private List<ValuePairModel> GetFreeships()
        {
            var _context = GetContext();
            return _context.FreeshipRules.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.rulename,
                Value = s.rulename,
            }).Distinct().OrderBy(a => a.Name).ToList();
        }

        private long GetMonthlyTotal(string std, string month)
        {
            long total = 0;
            String months = "";
            AcademicMonthClass academic = AcademicMonthClass.Instance();

            if (month == "all")
            {
                months = academic.getSeriesofMonthAll(GetAcademicYear());
            }
            else
            {
                months = academic.getSeriesofMonth(month, GetAcademicYear());
            }

            var headerlist = _reportService.GetFeeHeadsByStandardAndMonth(std, months);

            total = _reportService.GetFeeParticularTotal(headerlist, std, GetAcademicYear());

            return total;
        }

        private long GetYearlyTotal(string std, string month, string accountname, string academicyear)
        {
            long bookedfeesamt = 0;
            var builder = _reportService.GetFeesHeadersByStandard(accountname, std);
            bookedfeesamt = _reportService.GetFeeParticularTotal(builder, std, GetAcademicYear());
            StringBuilder categorybuilder = _reportService.GetCategoriesByAccountForJune(accountname);
            StringBuilder builder2 = _reportService.GetCategoriesByAccountForOtehrThanJuneMonth(accountname, std, categorybuilder);
            long feeparticulattotal = _reportService.GetFeeParticularTotal(builder2, std, GetAcademicYear()); ;
            bookedfeesamt = bookedfeesamt + feeparticulattotal;
            if (month.Split(' ')[0].Equals("June"))
            {
            }
            else
            {
                long total = 0;
                total = GetImpureMonthlyTotal(std, month, academicyear);
                bookedfeesamt = bookedfeesamt + total;
            }
            return bookedfeesamt;
        }

        private long GetImpureMonthlyTotal(string std, string month, string academicyear)
        {
            long total = 0;
            string months = "";
            AcademicMonthClass academic = AcademicMonthClass.Instance();
            if (month == "all")
            {
                months = academic.getSeriesofMonthAll("June", academicyear);
            }
            else
            {
                months = academic.getSeriesofMonth(month, "June", academicyear);
            }
            var headerlist = _reportService.GetTermFeeAndTutionFee(std, months);
            if (headerlist.ToString().Length > 0)
            {
                total = _reportService.GetFeeParticularTotal(headerlist, std, GetAcademicYear());
            }
            return total;
        }

        private List<FreeshipRuleViewModel> CalcualteFeeWaveamt(string accountname, string std, string academicyear)
        {
            DataTable dbtable = _reportService.GetHeaderByFreeshipPartial(accountname);
            List<FreeshipRuleViewModel> _listfreeship = new List<FreeshipRuleViewModel>();
            foreach (DataRow row in dbtable.Rows)
            {
                long particularamt = 0;
                long totalamt = 0;
                long percentamt = 0;
                var freeship = new FreeshipRuleViewModel();
                freeship.rulename = row[0].ToString();
                freeship.accountname = row[1].ToString();
                freeship.feeheadername = row[2].ToString();
                freeship.feecategory = row[3].ToString();
                freeship.percent = row[4].ToString();
                freeship.freeshipamt = 0;
                freeship.month = row[5].ToString();
                _reportService.GetParticularTotalByHeader(freeship.feeheadername, std, GetAcademicYear(), ref particularamt, ref totalamt);
                freeship.particularamt = particularamt;
                percentamt = (particularamt * Convert.ToInt16(freeship.percent)) / 100;
                freeship.freeshipamt = percentamt;
                _listfreeship.Add(freeship);
            }
            return _listfreeship;
        }

        public IActionResult DownloadExcel(string FileName, string FileType)
        {
            if (FileType == "Excel")
                return File(System.IO.File.ReadAllBytes(System.IO.Path.Combine(_configuration.GetSection("ExportAttachments").Value, FileName)),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", FileName);
            else
                return Json("");
        }

        public IActionResult ExportToExcel(ReportSearchModel model)
        {
            if (!string.IsNullOrEmpty(model.ReportType))
            {
                var _context = GetContext();
                if (model.ReportType == Lookup_Fees_Reports._FeesCollection)
                {
                    var table = _reportService.GetFeesCollectionExcelData();
                    if (table.Columns.Contains("logopath")) table.Columns.Remove("logopath");
                    var fileBytes = ExportToCSVFileOpenXML(table);
                    string fileName = "FeesCollection_Report_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";
                    string path = System.IO.Path.Combine(_configuration.GetSection("ExportAttachments").Value, fileName);
                    System.IO.File.WriteAllBytes(path, fileBytes);
                    return Json(new ExportFileRespoonse { status = ResponseMessages.success, file = fileName });
                }
                else if (model.ReportType == Lookup_Fees_Reports._FeesSummary)
                {
                    FeeSummaryDs2 _feesummary = new FeeSummaryDs2();
                    _reportService.GetStudentWithSrNo(model.AccountName, GetAcademicYear(), ref _feesummary);
                    getIndividualTotalBookedFees(model.AccountName, model.FromDate, model.ToDate, GetAcademicYear(), ref _feesummary);
                    getIndividualTotalAmountCollected(model.AccountName, model.FromDate, model.ToDate, GetAcademicYear(), ref _feesummary);
                    getIndividualOutstanding(_feesummary);
                    var fileBytes = ExportToCSVFileOpenXML(_feesummary.Tables[0]);
                    string fileName = "FeesSummary_Report_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";
                    string path = System.IO.Path.Combine(_configuration.GetSection("ExportAttachments").Value, fileName);
                    System.IO.File.WriteAllBytes(path, fileBytes);
                    return Json(new ExportFileRespoonse { status = ResponseMessages.success, file = fileName });
                }
                else if (model.ReportType == Lookup_Fees_Reports._FeesOutstanding)
                {
                    var DateFilter = true;
                    if (!string.IsNullOrEmpty(model.SubType) && model.SubType == "FilterByMonth")
                    {
                        DateFilter = false;
                    }
                    FeeBalanceds _feesbalancds = new FeeBalanceds();
                    AcademicMonthClass academic = AcademicMonthClass.Instance();
                    long bookedfeesamtmonthly = 0;
                    long bookedfeesamtyearly = 0;
                    long admissionfees = 0;
                    var fullnameformat = "(fname+' '+mname+' '+lname)";
                    _reportService.GetStudentsByAccountAndAcademicYear(ref _feesbalancds, fullnameformat, model.AccountName, GetAcademicYear(), model.Standard, model.Division);

                    Dictionary<string, long> bookedfeesamountmonthly = new Dictionary<string, long>();
                    Dictionary<string, long> bookedfeesamountyearly = new Dictionary<string, long>();
                    Dictionary<string, List<FreeshipRuleViewModel>> _dictfreeship = new Dictionary<string, List<FreeshipRuleViewModel>>();
                    Dictionary<string, long> newadmissionfees = new Dictionary<string, long>();

                    long paidamt = 0, freeshipamt = 0, balanceamt = 0, concession = 0;
                    string freeshiprule = "", lastperiod = "", nextmonth = "";
                    //calculate freeship amount for the particular account
                    List<FreeshipRuleViewModel> _listfreeship = null;

                    foreach (DataRow rows in _feesbalancds.Tables[0].Rows)
                    {
                        bookedfeesamtmonthly = 0;
                        bookedfeesamtyearly = 0;
                        _listfreeship = null;

                        paidamt = 0; freeshipamt = 0; balanceamt = 0; concession = 0;
                        freeshiprule = ""; lastperiod = ""; nextmonth = "";

                        model.Standard = rows["std"].ToString();

                        if (!bookedfeesamountmonthly.ContainsKey(model.Standard))
                        {
                            bookedfeesamtmonthly = GetMonthlyTotal(model.Standard, model.Month);
                            bookedfeesamountmonthly.Add(model.Standard, bookedfeesamtmonthly);
                        }
                        else
                        {
                            bookedfeesamtmonthly = bookedfeesamountmonthly[model.Standard];
                        }

                        if (!bookedfeesamountyearly.ContainsKey(model.Standard))
                        {
                            bookedfeesamtyearly = GetYearlyTotal(model.Standard, model.Month, model.AccountName, GetAcademicYear());
                            bookedfeesamountyearly.Add(model.Standard, bookedfeesamtyearly);
                        }
                        else
                        {
                            bookedfeesamtyearly = bookedfeesamountyearly[model.Standard];
                        }

                        if (!_dictfreeship.ContainsKey(model.Standard))
                        {
                            _listfreeship = CalcualteFeeWaveamt(model.AccountName, model.Standard, GetAcademicYear());
                            _dictfreeship.Add(model.Standard, _listfreeship);
                        }
                        else
                        {
                            _listfreeship = _dictfreeship[model.Standard];
                        }
                        freeshiprule = rows[10].ToString();
                        if (!newadmissionfees.ContainsKey(model.Standard))
                        {
                            admissionfees = _feesPaymentService.GetNewAdmissionAmount(model.Standard, model.AccountName, GetAcademicYear());
                            newadmissionfees.Add(model.Standard, admissionfees);
                        }
                        else
                        {
                            admissionfees = newadmissionfees[model.Standard];
                        }

                        var feesRecords = _context.StudentFees.Where(s => s.std == rows[1].ToString() && s.grno == rows[4].ToString() && s.academicyear == GetAcademicYear()
                                               && (string.IsNullOrEmpty(s.receiptstatus) || s.receiptstatus == ChequeStatusTypes.ChequeCleared.ToString()));

                        if (feesRecords.Any())
                        {
                            long totalamount = 0;
                            long totalconcession = 0;
                            foreach (var feesRecord in feesRecords)
                            {
                                if (DateFilter == true)
                                {
                                    if (DateTime.ParseExact(feesRecord.receiptdate, _configuration.GetSection("DateFormt").Value, CultureInfo.InvariantCulture) >= DateTime.Parse(model.FromDate) 
                                        && DateTime.ParseExact(feesRecord.receiptdate, _configuration.GetSection("DateFormt").Value, CultureInfo.InvariantCulture) <= DateTime.Parse(model.ToDate))
                                    {
                                        totalamount = totalamount + Convert.ToInt64(feesRecord.amtpaid);
                                        totalconcession = totalconcession + Convert.ToInt64(feesRecord.concession);
                                    }
                                }
                                else
                                {
                                    totalamount = totalamount + Convert.ToInt64(feesRecord.amtpaid);
                                    totalconcession = totalconcession + Convert.ToInt64(feesRecord.concession);
                                }
                            }
                            paidamt = totalamount;
                            concession = totalconcession;
                        }


                        if (rows[11].ToString().ToLower().Equals("monthly") || rows[11].ToString().Equals(""))
                        {
                            //get the respective months consectuive
                            List<string> monthlist = academic.getSeriesofMonthList(model.Month, "", GetAcademicYear());

                            foreach (string str in monthlist)
                            {
                                var listvals2 = _listfreeship.Where(r => r.rulename.Equals(freeshiprule) && r.month == str).Select(r => r.freeshipamt);
                                foreach (int ival in listvals2)
                                {
                                    freeshipamt = freeshipamt + ival;
                                }
                            }
                            if (rows["admissiontype"].ToString() == "newadmission")
                            {
                                balanceamt = bookedfeesamtmonthly + admissionfees - (paidamt + freeshipamt) - concession;
                            }
                            else
                            {
                                balanceamt = bookedfeesamtmonthly - (paidamt + freeshipamt) - concession;
                            }
                        }

                        if (balanceamt > 0)
                        {
                            if (DateFilter)
                                lastperiod = _reportService.GetLastRecipetPeriod(rows[4].ToString(), model.Standard, model.AccountName, GetAcademicYear(), DateFilter, model.FromDate, model.ToDate);
                            else
                                lastperiod = _reportService.GetLastRecipetPeriod(rows[4].ToString(), model.Standard, model.AccountName, GetAcademicYear());

                            if (lastperiod.Contains('-') && lastperiod.Length > 0)
                            {
                                nextmonth = academic.getNextAcademicMonth(lastperiod.Split('-')[1], GetAcademicYear());
                            }
                            else if (lastperiod.Length > 0)
                            {
                                nextmonth = academic.getNextAcademicMonth(lastperiod, GetAcademicYear());
                            }
                            else
                            {
                                nextmonth = academic.getNextAcademicMonth("", GetAcademicYear());
                            }
                            rows["pendingsince"] = nextmonth;
                            rows["pendingamt"] = Convert.ToInt64(balanceamt);
                        }
                        else
                        {
                            rows["pendingsince"] = "-";
                            rows["pendingamt"] = "0";
                        }
                    }

                    //Remove Rows with zero amount value
                    for (int i = _feesbalancds.Tables[0].Rows.Count - 1; i >= 0; i--)
                    {
                        DataRow dr = _feesbalancds.Tables[0].Rows[i];
                        if ((dr["pendingamt"].ToString().Equals("0")))
                            dr.Delete();
                        else if ((dr["pendingsince"].ToString().Equals("")))
                            dr.Delete();
                    }
                    _feesbalancds.Tables[0].AcceptChanges();
                    var fileBytes = ExportToCSVFileOpenXML(_feesbalancds.Tables[0]);
                    string fileName = "FeesOustanding_Report_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";
                    string path = System.IO.Path.Combine(_configuration.GetSection("ExportAttachments").Value, fileName);
                    System.IO.File.WriteAllBytes(path, fileBytes);
                    return Json(new ExportFileRespoonse { status = ResponseMessages.success, file = fileName });
                }
            }
            else
            {
                return Json(new ExportFileRespoonse { status = ResponseMessages.error, file = string.Empty });
            }
            return Json(new ExportFileRespoonse { status = ResponseMessages.error, file = string.Empty });
        }
    }
}
