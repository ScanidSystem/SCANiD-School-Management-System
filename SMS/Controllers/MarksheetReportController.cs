using AutoMapper;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SCANiD.MarksheetModule.Datasetxsd;
using SMS.DAL.Interfaces;
using SMS.DataTransfer.Models;
using SMS.DataTransfer.Models.DataSetXsds.Exams;
using SMS.DataTransfer.Models.DataSetXsds.Marksheet_Reports;
using SMS.Helpers;
using SMS.Models.Database.Exams;
using SMS.Models.Database.Masters;
using SMS.Models.Infrastucture;
using SMS.Models.Lookups;
using SMS.Models.ViewModels.Exams;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Student;
using SMS.Services.Interfaces;
using System.Data;
using System.Linq.Expressions;

namespace SMS.Controllers
{
    public class MarksheetReportController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;
        readonly IMarksheetReportService _marksheetReportService;
        readonly IMarksheetDBReportService _reportDbService;
        public MarksheetReportController(IConfiguration configuration, IMapper mapper,
            IMarksheetReportService marksheetReportService, IMarksheetDBReportService reportDbService)
        {
            _configuration = configuration;
            _mapper = mapper;
            _marksheetReportService = marksheetReportService;
            _reportDbService = reportDbService;
        }

        public IActionResult All()
        {
            return View();
        }

        private List<ValuePairModel> GetDivisions()
        {
            var _context = GetContext();
            return _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.id.ToString(),
            }).Distinct().OrderBy(a => a.Name).ToList();
        }

        private List<ValuePairModel> GetStandards()
        {
            var _context = GetContext();
            return _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.id.ToString(),
            }).Distinct().OrderBy(a => a.Name).ToList();
        }

        private List<ValuePairModel> GetSubjects()
        {
            var _context = GetContext();
            return _context.Subjects.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.subject,
                Value = s.id.ToString(),
            }).Distinct().OrderBy(a => a.Name).ToList();
        }

        private List<ValuePairModel> GetExams(int Standard)
        {
            var _context = GetContext();
            return _context.Exams.Where(a => a.isactive == true && a.std == Standard && a.academicyear == GetAcademicYear()
            ).OrderBy(e => e.examorder).Select(s => new ValuePairModel
            {
                Name = s.examname,
                Value = s.id.ToString(),
            }).ToList();
        }

        public PartialViewResult _TeacherReports()
        {
            ViewBag.Divisions = GetDivisions();
            ViewBag.Standards = GetStandards();
            ViewBag.Subjects = GetSubjects();
            ViewBag.Exams = new List<ValuePairModel>();
            return PartialView();
        }

        public PartialViewResult _EGradeReports()
        {
            ViewBag.Divisions = GetDivisions();
            ViewBag.Standards = GetStandards();
            ViewBag.Subjects = GetSubjects();
            ViewBag.Exams = new List<ValuePairModel>();
            return PartialView();
        }

        public PartialViewResult _SubjectReports()
        {
            ViewBag.Divisions = GetDivisions();
            ViewBag.Standards = GetStandards();
            ViewBag.Subjects = GetSubjects();
            ViewBag.Exams = new List<ValuePairModel>();
            return PartialView();
        }

        public PartialViewResult _SummaryReports()
        {
            ViewBag.Divisions = GetDivisions();
            ViewBag.Standards = GetStandards();
            ViewBag.Subjects = GetSubjects();
            ViewBag.Exams = new List<ValuePairModel>();
            ViewBag.DyanmicReports = new List<ValuePairModel>();
            return PartialView();
        }

        public PartialViewResult _AverageReports()
        {
            ViewBag.Divisions = GetDivisions();
            ViewBag.Standards = GetStandards();
            ViewBag.Subjects = GetSubjects();
            ViewBag.Exams = new List<ValuePairModel>();
            return PartialView();
        }

        public PartialViewResult _ConsolidatedReports()
        {
            ViewBag.Divisions = GetDivisions();
            ViewBag.Standards = GetStandards();
            ViewBag.Subjects = GetSubjects();
            ViewBag.Exams = new List<ValuePairModel>();
            return PartialView();
        }

        public PartialViewResult _MarksReport()
        {
            ViewBag.Divisions = GetDivisions();
            ViewBag.Standards = GetStandards();
            ViewBag.Subjects = GetSubjects();
            ViewBag.Exams = new List<ValuePairModel>();
            return PartialView();
        }

        public JsonResult GetReExamReport(ResultReportViewModel model)
        {
            var _context = GetContext();
            if (!string.IsNullOrEmpty(model.ReportType))
            {
                if (model.ReportType == Lookup_Marksheet_Reports.TeacherReports)
                {
                    var Standard = _context.Standards.Where(s => s.id == model.Standard).FirstOrDefault();
                    var Division = _context.Divisions.Where(s => s.id == model.Division).FirstOrDefault();
                    var report = string.Empty;
                    if (Standard != null && model.Standard == Standard.id && Standard.std == "V")
                    {
                        report = StdVReexamTeacherReport(model, Standard.std, Division.div);
                    }
                    if (Standard != null && model.Standard == Standard.id && Standard.std == "VIII")
                    {
                        report = StdVIIIReexamTeacherReport(model, Standard.std, Division.div);
                    }
                    else
                    {
                        return Json(new JsonResultModel { status = ResponseMessages.notavailable, filename = "This report is only available for standards - V and VIII." });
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
                else if (model.ReportType == Lookup_Marksheet_Reports.EGradeReports)
                {
                    var Standard = _context.Standards.Where(s => s.id == model.Standard).FirstOrDefault();
                    var Division = _context.Divisions.Where(s => s.id == model.Division).FirstOrDefault();
                    var report = string.Empty;
                    if (Standard != null && model.Standard == Standard.id &&
                        (Standard.std == "I" || Standard.std == "II" || Standard.std == "III"
                        || Standard.std == "IV" || Standard.std == "V" || Standard.std == "VI"
                        || Standard.std == "VII"))
                    {
                        var examname = string.Empty;
                        var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
                        if (exam != null)
                        {
                            examname = exam.examname;
                        }
                        report = GetEGradeReportStd1_7(model, Standard.std, Division.div, examname);
                    }
                    else if (Standard != null && model.Standard == Standard.id && Standard.std == "VIII")
                    {
                        var examname = string.Empty;
                        var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
                        if (exam != null)
                        {
                            examname = exam.examname;
                        }
                        report = GetEGradeReportStd8(model, Standard.std, Division.div, examname);
                    }
                    else
                    {
                        return Json(new JsonResultModel { status = ResponseMessages.notavailable, filename = "This report is only available for standard I to VIII" });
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
                else if (model.ReportType == Lookup_Marksheet_Reports.SubjectReports)
                {
                    var Standard = _context.Standards.Where(s => s.id == model.Standard).FirstOrDefault();
                    var Division = _context.Divisions.Where(s => s.id == model.Division).FirstOrDefault();
                    var report = string.Empty;
                    if (Standard != null && model.Standard == Standard.id &&
                        (Standard.std == "I" || Standard.std == "II" || Standard.std == "III"
                        || Standard.std == "IV" || Standard.std == "V" || Standard.std == "VI"
                        || Standard.std == "VII"))
                    {
                        var examname = string.Empty;
                        var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
                        if (exam != null)
                        {
                            examname = exam.examname;
                        }
                        report = GetSubjectReportStd1_7(model, Standard.std, Division.div, examname);
                    }
                    else if (Standard != null && model.Standard == Standard.id && Standard.std == "VIII")
                    {
                        var examname = string.Empty;
                        var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
                        if (exam != null)
                        {
                            examname = exam.examname;
                        }
                        report = GetSubjectReportStd8(model, Standard.std, Division.div, examname);
                    }
                    else if (Standard != null && model.Standard == Standard.id && Standard.std == "IX")
                    {
                        var examname = string.Empty;
                        var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
                        if (exam != null)
                        {
                            examname = exam.examname;
                        }
                        report = GetSubjectReportStd9(model, Standard.std, Division.div, examname);
                    }
                    else if (Standard != null && model.Standard == Standard.id && Standard.std == "XI-Commerce")
                    {
                        var examname = string.Empty;
                        var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
                        if (exam != null)
                        {
                            examname = exam.examname;
                        }
                        report = GetSubjectReportStdXI(model, Standard.std, Division.div, examname);
                    }
                    else if (Standard != null && model.Standard == Standard.id && Standard.std == "XI-Science")
                    {
                        var examname = string.Empty;
                        var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
                        if (exam != null)
                        {
                            examname = exam.examname;
                        }
                        report = GetSubjectReportStdXI(model, Standard.std, Division.div, examname);
                    }
                    else
                    {
                        return Json(new JsonResultModel { status = ResponseMessages.notavailable, filename = "This report is only available for standards - I, II, III, IV, V, VI, VII, VIII, IX, XI-Commerce and XI-Science." });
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
                else if (model.ReportType == Lookup_Marksheet_Reports.AverageReports)
                {
                    var Standard = _context.Standards.Where(s => s.id == model.Standard).FirstOrDefault();
                    var Division = _context.Divisions.Where(s => s.id == model.Division).FirstOrDefault();
                    var report = string.Empty;
                    if (Standard != null && model.Standard == Standard.id &&
                        Standard.std == "IX")
                    {
                        var examname = string.Empty;
                        var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
                        if (exam != null)
                        {
                            examname = exam.examname;
                        }
                        report = GetAvergageReportForStd9(model, Standard.std, Division.div, examname);
                    }
                    else if (Standard != null && model.Standard == Standard.id && Standard.std == "XI-Commerce")
                    {
                        var examname = string.Empty;
                        var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
                        if (exam != null)
                        {
                            examname = exam.examname;
                        }
                        report = GetAvergageReportForXICommerce(model, Standard.std, Division.div, examname, 600);
                    }
                    else if (Standard != null && model.Standard == Standard.id && Standard.std == "XI-Science")
                    {
                        var examname = string.Empty;
                        var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
                        if (exam != null)
                        {
                            examname = exam.examname;
                        }
                        report = GetAvergageReportForXIScience(model, Standard.std, Division.div, examname, 600);
                    }
                    else
                    {
                        return Json(new JsonResultModel { status = ResponseMessages.notavailable, filename = "This report is only available for standards - IX, XI-Commerce and XI-Science." });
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
                else if (model.ReportType == Lookup_Marksheet_Reports.ConsolidatedReports)
                {
                    var Standard = _context.Standards.Where(s => s.id == model.Standard).FirstOrDefault();
                    var Division = _context.Divisions.Where(s => s.id == model.Division).FirstOrDefault();
                    var report = string.Empty;
                    if (Standard != null && model.Standard == Standard.id &&
                        Standard.std == "IX")
                    {
                        var examname = string.Empty;
                        var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
                        if (exam != null)
                        {
                            examname = exam.examname;
                        }
                        report = GetConsolidatedReportForStd9(model, Standard.std, Division.div, examname);
                    }
                    else
                    {
                        return Json(new JsonResultModel { status = ResponseMessages.notavailable, filename = "This report is only available for only IX standard." });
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
                else if (model.ReportType == Lookup_Marksheet_Reports.MarksReport)
                {
                    var Standard = _context.Standards.Where(s => s.id == model.Standard).FirstOrDefault();
                    var Division = _context.Divisions.Where(s => s.id == model.Division).FirstOrDefault();
                    var report = string.Empty;
                    if (Standard != null && model.Standard == Standard.id &&
                        Standard.std == "XI-Commerce")
                    {
                        var examname = string.Empty;
                        var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
                        if (exam != null)
                        {
                            examname = exam.examname;
                        }
                        report = GetMarkListReportXICommerce(model, Standard.std, Division.div, examname);
                    }
                    else if (Standard != null && model.Standard == Standard.id &&
                        Standard.std == "XI-Science")
                    {
                        var examname = string.Empty;
                        var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
                        if (exam != null)
                        {
                            examname = exam.examname;
                        }
                        report = GetMarkListReportXIScience(model, Standard.std, Division.div, examname);
                    }
                    else
                    {
                        return Json(new JsonResultModel { status = ResponseMessages.notavailable, filename = "This report is only available for only XI-Commerce and XI-Science." });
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
                else if (model.ReportType == Lookup_Marksheet_Reports.SummaryReports)
                {
                    var Standard = _context.Standards.Where(s => s.id == model.Standard).FirstOrDefault();
                    var Division = _context.Divisions.Where(s => s.id == model.Division).FirstOrDefault();
                    var report = string.Empty;
                    if (Standard != null && model.Standard == Standard.id &&
                        (Standard.std == "I" || Standard.std == "II" || Standard.std == "III"
                        || Standard.std == "IV" || Standard.std == "V" || Standard.std == "VI"
                        || Standard.std == "VII"))
                    {
                        if (model.DynamicReportType == MarkSheetDynamicReports_Std1To7.Overall_Summery)
                        {
                            if (Standard.std == "I" || Standard.std == "II")
                                report = GetOVerallSummaryReportForStdItoII(model, Standard.std, Division.div);
                            else if (Standard.std == "III" || Standard.std == "IV" || Standard.std == "V")
                                report = GetOVerallSummaryReportForStdIIItoV(model, Standard.std, Division.div);
                            else if (Standard.std == "VI" || Standard.std == "VII")
                                report = GetOVerallSummaryReportForStdVItoVII(model, Standard.std, Division.div);
                        }
                        else if (model.DynamicReportType == MarkSheetDynamicReports_Std1To7.Learning_Outcomes_Annual)
                        {
                            if (Standard.std == "V")
                                report = GetLearingOutcomeAnnualReportForStdV(model, Standard.std, Division.div);
                            else
                                report = GetLearingOutcomeAnnualReportForStd1to7(model, Standard.std, Division.div);
                        }
                        else if (model.DynamicReportType == MarkSheetDynamicReports_Std1To7.Class_Teacher)
                        {
                            report = GetClaasTeacherReportForStd1to7(model, Standard.std, Division.div);
                        }
                        else if (model.DynamicReportType == MarkSheetDynamicReports_Std1To7.Caste_Percentage)
                        {
                            report = GetCastePercentageReportForStd1to7(model, Standard.std, Division.div);
                        }
                        else if (model.DynamicReportType == MarkSheetDynamicReports_Std1To7.Std_Grade_Total)
                        {
                            report = GetStandardGradeReportForStd1to7(model, Standard.std, Division.div);
                        }
                    }
                    else if (Standard != null && model.Standard == Standard.id && Standard.std == "VIII")
                    {
                        if (model.DynamicReportType == MarkSheetDynamicReports_Std8.Overall_Summery)
                        {
                            report = GetOVerallSummaryReportForStd8(model, Standard.std, Division.div);
                        }
                        else if (model.DynamicReportType == MarkSheetDynamicReports_Std8.Learning_Outcomes_Annual)
                        {
                            report = GetLearingOutcomeAnnualReportForStd8(model, Standard.std, Division.div);
                        }
                        else if (model.DynamicReportType == MarkSheetDynamicReports_Std8.Class_Teacher)
                        {
                            report = GetClaasTeacherReportForStd8(model, Standard.std, Division.div);
                        }
                        else if (model.DynamicReportType == MarkSheetDynamicReports_Std8.Caste_Percentage)
                        {
                            report = GetCastePercentageReportForStd8(model, Standard.std, Division.div);
                        }
                    }
                    else if (Standard != null && model.Standard == Standard.id && Standard.std == "IX")
                    {
                        if (model.DynamicReportType == MarkSheetDynamicReports_Std9.Performance_In_Key_Subjects)
                        {
                            report = GetPerformanceInKeySubjectsReportForStd9(model, Standard.std, Division.div);
                        }
                        else if (model.DynamicReportType == MarkSheetDynamicReports_Std9.Learning_Outcomes_Annual)
                        {
                            report = GetLearingOutcomeAnnualReportForStd9(model, Standard.std, Division.div);
                        }
                        else if (model.DynamicReportType == MarkSheetDynamicReports_Std9.Caste_Percentage)
                        {
                            report = GetCastePercentageReportForStd9(model, Standard.std, Division.div);
                        }
                    }
                    else if (Standard != null && model.Standard == Standard.id && Standard.std == "XI-Commerce")
                    {
                        if (model.DynamicReportType == MarkSheetDynamicReports_StdXI.Learning_Outcomes_Annual)
                        {
                            report = GetLearingOutcomeAnnualReportForStdXI(model, Standard.std, Division.div);
                        }
                        else if (model.DynamicReportType == MarkSheetDynamicReports_StdXI.Caste_Percentage)
                        {
                            report = GetCastePercentageReportForStdXI(model, Standard.std, Division.div);
                        }
                    }
                    else if (Standard != null && model.Standard == Standard.id && Standard.std == "XI-Science")
                    {
                        if (model.DynamicReportType == MarkSheetDynamicReports_StdXI.Learning_Outcomes_Annual)
                        {
                            report = GetLearingOutcomeAnnualReportForStdXI(model, Standard.std, Division.div);
                        }
                        else if (model.DynamicReportType == MarkSheetDynamicReports_StdXI.Caste_Percentage)
                        {
                            report = GetCastePercentageReportForStdXI(model, Standard.std, Division.div);
                        }
                    }
                    else
                    {
                        return Json(new JsonResultModel { status = ResponseMessages.notavailable, filename = "This report is only available for standard I to VIII" });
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
                return Json(new JsonResultModel { status = ResponseMessages.error });
            }
            else
            {
                return Json(new JsonResultModel { status = ResponseMessages.validation });
            }
        }

        public JsonResult GetReport(ResultReportViewModel model)
        {
            var _context = GetContext();
            if (!string.IsNullOrEmpty(model.ReportType))
            {
                if (model.ReportType == Lookup_Marksheet_Reports.TeacherReports)
                {
                    var Standard = _context.Standards.Where(s => s.id == model.Standard).FirstOrDefault();
                    var Division = _context.Divisions.Where(s => s.id == model.Division).FirstOrDefault();
                    var report = string.Empty;
                    if (Standard != null && model.Standard == Standard.id && Standard.std == "VIII")
                    {
                        report = TeacherReportStd8(model, Standard.std, Division.div);
                    }
                    else if (Standard != null && model.Standard == Standard.id
                        && (Standard.std == "VII" || Standard.std == "VI"))
                    {
                        var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
                        if (exam != null)
                        {
                            if (exam.examname == ResultExamLookup.First_Term)
                            {
                                report = TeacherReportStd6_7(model, Standard.std, Division.div, exam.examname);
                            }
                            else if (exam.examname == ResultExamLookup.Second_Term)
                            {
                                report = TeacherReportStd6_7Final(model, Standard.std, Division.div);
                            }
                            else
                            {

                            }
                        }
                    }
                    else if (Standard != null && model.Standard == Standard.id
                        && Standard.std == "V")
                    {
                        var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
                        if (exam != null)
                        {
                            if (exam.examname == ResultExamLookup.First_Term)
                            {
                                report = TeacherReportStd5(model, Standard.std, Division.div, exam.examname);
                            }
                            else if (exam.examname == ResultExamLookup.Second_Term)
                            {
                                report = TeacherReportStd5Final(model, Standard.std, Division.div);
                            }
                            else
                            {

                            }
                        }
                    }
                    else if (Standard != null && model.Standard == Standard.id
                        && (Standard.std == "III" || Standard.std == "IV"))
                    {
                        var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
                        if (exam != null)
                        {
                            if (exam.examname == ResultExamLookup.First_Term)
                            {
                                report = TeacherReportStd3_4(model, Standard.std, Division.div, exam.examname);
                            }
                            else if (exam.examname == ResultExamLookup.Second_Term)
                            {
                                report = TeacherReportStd3_4Final(model, Standard.std, Division.div);
                            }
                            else
                            {

                            }
                        }
                    }
                    else if (Standard != null && model.Standard == Standard.id
                        && (Standard.std == "I" || Standard.std == "II"))
                    {
                        var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
                        if (exam != null)
                        {
                            if (exam.examname == ResultExamLookup.First_Term)
                            {
                                report = TeacherReportStd1_2(model, Standard.std, Division.div, exam.examname);
                            }
                            else if (exam.examname == ResultExamLookup.Second_Term)
                            {
                                report = TeacherReportStd1_2Final(model, Standard.std, Division.div);
                            }
                            else
                            {

                            }
                        }
                    }
                    else if (Standard != null && model.Standard == Standard.id && Standard.std.Equals("XI-Commerce"))
                    {
                        report = TeacherReportStdXIComm(model, Standard.std, Division.div, string.Empty, 600);
                    }
                    else if (Standard != null && model.Standard == Standard.id && Standard.std.Equals("XI-Science"))
                    {
                        report = TeacherReportStdXISci(model, Standard.std, Division.div, string.Empty, 600);
                    }
                    else
                    {
                        return Json(new JsonResultModel { status = ResponseMessages.notavailable, filename = "This report is only available for standards - XI-Commerce, XI-Science, VIII, VII,VI, V, IV, III, II and I." });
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
                else if (model.ReportType == Lookup_Marksheet_Reports.EGradeReports)
                {
                    var Standard = _context.Standards.Where(s => s.id == model.Standard).FirstOrDefault();
                    var Division = _context.Divisions.Where(s => s.id == model.Division).FirstOrDefault();
                    var report = string.Empty;
                    if (Standard != null && model.Standard == Standard.id &&
                        (Standard.std == "I" || Standard.std == "II" || Standard.std == "III"
                        || Standard.std == "IV" || Standard.std == "V" || Standard.std == "VI"
                        || Standard.std == "VII"))
                    {
                        var examname = string.Empty;
                        var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
                        if (exam != null)
                        {
                            examname = exam.examname;
                        }
                        report = GetEGradeReportStd1_7(model, Standard.std, Division.div, examname);
                    }
                    else if (Standard != null && model.Standard == Standard.id && Standard.std == "VIII")
                    {
                        var examname = string.Empty;
                        var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
                        if (exam != null)
                        {
                            examname = exam.examname;
                        }
                        report = GetEGradeReportStd8(model, Standard.std, Division.div, examname);
                    }
                    else
                    {
                        return Json(new JsonResultModel { status = ResponseMessages.notavailable, filename = "This report is only available for standard I to VIII" });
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
                else if (model.ReportType == Lookup_Marksheet_Reports.SubjectReports)
                {
                    var Standard = _context.Standards.Where(s => s.id == model.Standard).FirstOrDefault();
                    var Division = _context.Divisions.Where(s => s.id == model.Division).FirstOrDefault();
                    var report = string.Empty;
                    if (Standard != null && model.Standard == Standard.id &&
                        (Standard.std == "I" || Standard.std == "II" || Standard.std == "III"
                        || Standard.std == "IV" || Standard.std == "V" || Standard.std == "VI"
                        || Standard.std == "VII"))
                    {
                        var examname = string.Empty;
                        var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
                        if (exam != null)
                        {
                            examname = exam.examname;
                        }
                        report = GetSubjectReportStd1_7(model, Standard.std, Division.div, examname);
                    }
                    else if (Standard != null && model.Standard == Standard.id && Standard.std == "VIII")
                    {
                        var examname = string.Empty;
                        var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
                        if (exam != null)
                        {
                            examname = exam.examname;
                        }
                        report = GetSubjectReportStd8(model, Standard.std, Division.div, examname);
                    }
                    else if (Standard != null && model.Standard == Standard.id && Standard.std == "IX")
                    {
                        var examname = string.Empty;
                        var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
                        if (exam != null)
                        {
                            examname = exam.examname;
                        }
                        report = GetSubjectReportStd9(model, Standard.std, Division.div, examname);
                    }
                    else if (Standard != null && model.Standard == Standard.id && Standard.std == "XI-Commerce")
                    {
                        var examname = string.Empty;
                        var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
                        if (exam != null)
                        {
                            examname = exam.examname;
                        }
                        report = GetSubjectReportStdXI(model, Standard.std, Division.div, examname);
                    }
                    else if (Standard != null && model.Standard == Standard.id && Standard.std == "XI-Science")
                    {
                        var examname = string.Empty;
                        var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
                        if (exam != null)
                        {
                            examname = exam.examname;
                        }
                        report = GetSubjectReportStdXI(model, Standard.std, Division.div, examname);
                    }
                    else
                    {
                        return Json(new JsonResultModel { status = ResponseMessages.notavailable, filename = "This report is only available for standards - I, II, III, IV, V, VI, VII, VIII, IX, XI-Commerce and XI-Science." });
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
                else if (model.ReportType == Lookup_Marksheet_Reports.AverageReports)
                {
                    var Standard = _context.Standards.Where(s => s.id == model.Standard).FirstOrDefault();
                    var Division = _context.Divisions.Where(s => s.id == model.Division).FirstOrDefault();
                    var report = string.Empty;
                    if (Standard != null && model.Standard == Standard.id &&
                        Standard.std == "IX")
                    {
                        var examname = string.Empty;
                        var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
                        if (exam != null)
                        {
                            examname = exam.examname;
                        }
                        report = GetAvergageReportForStd9(model, Standard.std, Division.div, examname);
                    }
                    else if (Standard != null && model.Standard == Standard.id && Standard.std == "XI-Commerce")
                    {
                        var examname = string.Empty;
                        var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
                        if (exam != null)
                        {
                            examname = exam.examname;
                        }
                        report = GetAvergageReportForXICommerce(model, Standard.std, Division.div, examname, 600);
                    }
                    else if (Standard != null && model.Standard == Standard.id && Standard.std == "XI-Science")
                    {
                        var examname = string.Empty;
                        var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
                        if (exam != null)
                        {
                            examname = exam.examname;
                        }
                        report = GetAvergageReportForXIScience(model, Standard.std, Division.div, examname, 600);
                    }
                    else
                    {
                        return Json(new JsonResultModel { status = ResponseMessages.notavailable, filename = "This report is only available for standards - IX, XI-Commerce and XI-Science." });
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
                else if (model.ReportType == Lookup_Marksheet_Reports.ConsolidatedReports)
                {
                    var Standard = _context.Standards.Where(s => s.id == model.Standard).FirstOrDefault();
                    var Division = _context.Divisions.Where(s => s.id == model.Division).FirstOrDefault();
                    var report = string.Empty;
                    if (Standard != null && model.Standard == Standard.id &&
                        Standard.std == "IX")
                    {
                        var examname = string.Empty;
                        var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
                        if (exam != null)
                        {
                            examname = exam.examname;
                        }
                        report = GetConsolidatedReportForStd9(model, Standard.std, Division.div, examname);
                    }
                    else
                    {
                        return Json(new JsonResultModel { status = ResponseMessages.notavailable, filename = "This report is only available for only IX standard." });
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
                else if (model.ReportType == Lookup_Marksheet_Reports.MarksReport)
                {
                    var Standard = _context.Standards.Where(s => s.id == model.Standard).FirstOrDefault();
                    var Division = _context.Divisions.Where(s => s.id == model.Division).FirstOrDefault();
                    var report = string.Empty;
                    if (Standard != null && model.Standard == Standard.id &&
                        Standard.std == "XI-Commerce")
                    {
                        var examname = string.Empty;
                        var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
                        if (exam != null)
                        {
                            examname = exam.examname;
                        }
                        report = GetMarkListReportXICommerce(model, Standard.std, Division.div, examname);
                    }
                    else if (Standard != null && model.Standard == Standard.id &&
                        Standard.std == "XI-Science")
                    {
                        var examname = string.Empty;
                        var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
                        if (exam != null)
                        {
                            examname = exam.examname;
                        }
                        report = GetMarkListReportXIScience(model, Standard.std, Division.div, examname);
                    }
                    else
                    {
                        return Json(new JsonResultModel { status = ResponseMessages.notavailable, filename = "This report is only available for only XI-Commerce and XI-Science." });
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
                else if (model.ReportType == Lookup_Marksheet_Reports.SummaryReports)
                {
                    var Standard = _context.Standards.Where(s => s.id == model.Standard).FirstOrDefault();
                    var Division = _context.Divisions.Where(s => s.id == model.Division).FirstOrDefault();
                    var report = string.Empty;
                    if (Standard != null && model.Standard == Standard.id &&
                        (Standard.std == "I" || Standard.std == "II" || Standard.std == "III"
                        || Standard.std == "IV" || Standard.std == "V" || Standard.std == "VI"
                        || Standard.std == "VII"))
                    {
                        if (model.DynamicReportType == MarkSheetDynamicReports_Std1To7.Overall_Summery)
                        {
                            if (Standard.std == "I" || Standard.std == "II")
                                report = GetOVerallSummaryReportForStdItoII(model, Standard.std, Division.div);
                            else if (Standard.std == "III" || Standard.std == "IV" || Standard.std == "V")
                                report = GetOVerallSummaryReportForStdIIItoV(model, Standard.std, Division.div);
                            else if (Standard.std == "VI" || Standard.std == "VII")
                                report = GetOVerallSummaryReportForStdVItoVII(model, Standard.std, Division.div);
                        }
                        else if (model.DynamicReportType == MarkSheetDynamicReports_Std1To7.Learning_Outcomes_Annual)
                        {
                            if (Standard.std == "V")
                                report = GetLearingOutcomeAnnualReportForStdV(model, Standard.std, Division.div);
                            else
                                report = GetLearingOutcomeAnnualReportForStd1to7(model, Standard.std, Division.div);
                        }
                        else if (model.DynamicReportType == MarkSheetDynamicReports_Std1To7.Class_Teacher)
                        {
                            report = GetClaasTeacherReportForStd1to7(model, Standard.std, Division.div);
                        }
                        else if (model.DynamicReportType == MarkSheetDynamicReports_Std1To7.Caste_Percentage)
                        {
                            report = GetCastePercentageReportForStd1to7(model, Standard.std, Division.div);
                        }
                        else if (model.DynamicReportType == MarkSheetDynamicReports_Std1To7.Std_Grade_Total)
                        {
                            report = GetStandardGradeReportForStd1to7(model, Standard.std, Division.div);
                        }
                    }
                    else if (Standard != null && model.Standard == Standard.id && Standard.std == "VIII")
                    {
                        if (model.DynamicReportType == MarkSheetDynamicReports_Std8.Overall_Summery)
                        {
                            report = GetOVerallSummaryReportForStd8(model, Standard.std, Division.div);
                        }
                        else if (model.DynamicReportType == MarkSheetDynamicReports_Std8.Learning_Outcomes_Annual)
                        {
                            report = GetLearingOutcomeAnnualReportForStd8(model, Standard.std, Division.div);
                        }
                        else if (model.DynamicReportType == MarkSheetDynamicReports_Std8.Class_Teacher)
                        {
                            report = GetClaasTeacherReportForStd8(model, Standard.std, Division.div);
                        }
                        else if (model.DynamicReportType == MarkSheetDynamicReports_Std8.Caste_Percentage)
                        {
                            report = GetCastePercentageReportForStd8(model, Standard.std, Division.div);
                        }
                    }
                    else if (Standard != null && model.Standard == Standard.id && Standard.std == "IX")
                    {
                        if (model.DynamicReportType == MarkSheetDynamicReports_Std9.Performance_In_Key_Subjects)
                        {
                            report = GetPerformanceInKeySubjectsReportForStd9(model, Standard.std, Division.div);
                        }
                        else if (model.DynamicReportType == MarkSheetDynamicReports_Std9.Learning_Outcomes_Annual)
                        {
                            report = GetLearingOutcomeAnnualReportForStd9(model, Standard.std, Division.div);
                        }
                        else if (model.DynamicReportType == MarkSheetDynamicReports_Std9.Caste_Percentage)
                        {
                            report = GetCastePercentageReportForStd9(model, Standard.std, Division.div);
                        }
                    }
                    else if (Standard != null && model.Standard == Standard.id && Standard.std == "XI-Commerce")
                    {
                        if (model.DynamicReportType == MarkSheetDynamicReports_StdXI.Learning_Outcomes_Annual)
                        {
                            report = GetLearingOutcomeAnnualReportForStdXI(model, Standard.std, Division.div);
                        }
                        else if (model.DynamicReportType == MarkSheetDynamicReports_StdXI.Caste_Percentage)
                        {
                            report = GetCastePercentageReportForStdXI(model, Standard.std, Division.div);
                        }
                    }
                    else if (Standard != null && model.Standard == Standard.id && Standard.std == "XI-Science")
                    {
                        if (model.DynamicReportType == MarkSheetDynamicReports_StdXI.Learning_Outcomes_Annual)
                        {
                            report = GetLearingOutcomeAnnualReportForStdXI(model, Standard.std, Division.div);
                        }
                        else if (model.DynamicReportType == MarkSheetDynamicReports_StdXI.Caste_Percentage)
                        {
                            report = GetCastePercentageReportForStdXI(model, Standard.std, Division.div);
                        }
                    }
                    else
                    {
                        return Json(new JsonResultModel { status = ResponseMessages.notavailable, filename = "This report is only available for standard I to VIII" });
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
                return Json(new JsonResultModel { status = ResponseMessages.error });
            }
            else
            {
                return Json(new JsonResultModel { status = ResponseMessages.validation });
            }
        }

        private List<StudentViewModel> GetStudents(int Standard, int Division)
        {
            var _context = GetContext();
            if (Standard > 0 && Division > 0)
            {
                var std = GetStandards().Where(s => s.Value == Standard.ToString()).FirstOrDefault();
                var div = GetDivisions().Where(s => s.Value == Division.ToString()).FirstOrDefault();
                var records = _mapper.Map<List<StudentViewModel>>(_context.Students.Where(x => x.isactive == true
                                                                && x.std == std.Name && x.div == div.Name
                                                                && x.academicyear == GetAcademicYear())
                                                                .Select(s => new StudentViewModel
                                                                {
                                                                    rollno = s.rollno,
                                                                    grno = s.grno,
                                                                    fullname = s.fullname,
                                                                    Id = s.Id,
                                                                    std = s.std,
                                                                    div = s.div,
                                                                    number = Convert.ToInt16(s.rollno)
                                                                }).ToList());
                return records.OrderBy(s => s.number).ToList();
            }
            else
            {
                return new List<StudentViewModel>();
            }
        }

        public string TeacherReportStdXIComm(ResultReportViewModel model, string standard,
            string div, string examname, int outoftotal)
        {
            var _context = GetContext();
            StdXICommds _stdxicommds = new StdXICommds();
            var subjects = new List<SubjectModel>();
            var examSubjects = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                               && s.std == model.Standard && s.examname == model.Exam);
            if (examSubjects.Any())
            {
                foreach (var examSubject in examSubjects)
                {
                    var subject = _context.Subjects.Where(s => s.isactive == true && s.acamdeicyear == GetAcademicYear()
                                   && s.id == examSubject.subject).FirstOrDefault();
                    if (subject != null && !subjects.Contains(subject))
                    {
                        subjects.Add(subject);
                    }
                }
            }

            var students = GetStudents(model.Standard, model.Division);
            var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
            foreach (var student in students)
            {
                var trpt = new TeacherReportModel();
                trpt.rollno = student.rollno;
                trpt.grno = student.grno;
                trpt.studentname = student.fullname;
                trpt.std = student.std;
                trpt.div = student.div;
                trpt.examname = examname;
                trpt.total = "0";

                foreach (var subject in subjects)
                {
                    var examMarkEntry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.student == student.Id && s.exam == model.Exam && s.examsubject == subject.id).FirstOrDefault();

                    if (examMarkEntry != null)
                    {
                        if (subject.subject.Equals(ResultCollageSubjectLookup.english))
                        {
                            trpt.engTotal = examMarkEntry.average;
                        }
                        else if (subject.subject.Equals(ResultCollageSubjectLookup.marathi))
                        {
                            trpt.marTotal = examMarkEntry.average;
                        }
                        else if (subject.subject.Equals(ResultCollageSubjectLookup.hindi))
                        {
                            trpt.hinTotal = examMarkEntry.average;
                        }
                        else if (subject.subject.Equals(ResultCollageSubjectLookup.it))
                        {
                            trpt.itTotal = examMarkEntry.average;
                        }
                        else if (subject.subject.Equals(ResultCollageSubjectLookup.eco))
                        {
                            trpt.ecoTotal = examMarkEntry.average;
                        }
                        else if (subject.subject.Equals(ResultCollageSubjectLookup.bk))
                        {
                            trpt.bkTotal = examMarkEntry.average;
                        }
                        else if (subject.subject.Equals(ResultCollageSubjectLookup.oc))
                        {
                            trpt.ocTotal = examMarkEntry.average;
                        }
                        else if (subject.subject.Equals(ResultCollageSubjectLookup.sp))
                        {
                            trpt.spTotal = examMarkEntry.average;
                        }
                        else if (subject.subject.Equals(ResultCollageSubjectLookup.math))
                        {
                            trpt.matTotal = examMarkEntry.average;
                        }
                        else if (subject.subject.Equals(ResultCollageSubjectLookup.evs))
                        {
                            trpt.evsgr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultCollageSubjectLookup.pt))
                        {
                            trpt.ptgrade = examMarkEntry.grade;
                        }
                    }
                }

                //calculate total
                trpt.total = "0";
                if (!string.IsNullOrEmpty(trpt.engTotal) && trpt.engTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.engTotal)).ToString();
                }
                if (!string.IsNullOrEmpty(trpt.marTotal) && trpt.marTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.marTotal)).ToString();
                }
                if (!string.IsNullOrEmpty(trpt.hinTotal) && trpt.hinTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.hinTotal)).ToString();
                }
                if (!string.IsNullOrEmpty(trpt.itTotal) && trpt.itTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.itTotal)).ToString();
                }
                if (!string.IsNullOrEmpty(trpt.ecoTotal) && trpt.ecoTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.ecoTotal)).ToString();
                }
                if (!string.IsNullOrEmpty(trpt.bkTotal) && trpt.bkTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.bkTotal)).ToString();
                }
                if (!string.IsNullOrEmpty(trpt.ocTotal) && trpt.ocTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.bkTotal)).ToString();
                }
                if (!string.IsNullOrEmpty(trpt.spTotal) && trpt.spTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.spTotal)).ToString();
                }
                if (!string.IsNullOrEmpty(trpt.matTotal) && trpt.matTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.matTotal)).ToString();
                }

                trpt.percentage = ((Convert.ToDouble(trpt.total) * 100) / outoftotal).ToString("0.00");
                _stdxicommds.Tables[0].Rows.Add(trpt.rollno, trpt.grno, trpt.studentname,
                trpt.std, trpt.div, "", trpt.engTotal, trpt.hinTotal, trpt.marTotal, trpt.itTotal,
                trpt.ecoTotal, trpt.bkTotal, trpt.ocTotal, trpt.spTotal, trpt.matTotal,
                trpt.evsgr, trpt.ptgrade, trpt.total, trpt.percentage, trpt.grade,
                trpt.remark, "");
            }

            string schoolname = "", year = "", teachername = string.Empty;
            year = GetAcademicYear();
            var schooldetails = _context.SchoolUdis.Where(s => s.isactive == true &&
                                s.academicyear == GetAcademicYear() && s.std == model.Standard)
                                .FirstOrDefault();
            if (schooldetails != null)
            {
                schoolname = schooldetails.schoolname;
            }
            var teacherdetails = _context.TeacherDetails.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                 && t.std == standard && t.div == div).FirstOrDefault();
            if (teacherdetails != null)
            {
                teachername = teacherdetails.teachername;
            }
            if (_stdxicommds != null && _stdxicommds.Tables.Count > 0 && _stdxicommds.Tables[0].Rows.Count > 0)
                return _marksheetReportService.GetTeacerReport_Collage(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Marksheet_Teacher_XI_Commerce, _stdxicommds.Tables[0], schoolname, year, teachername, outoftotal);
            return Report_Messages.NoData;
        }

        public string TeacherReportStdXISci(ResultReportViewModel model, string standard, string div, string examname, int outoftotal)
        {
            var _context = GetContext();
            StdXIScids _stdxiscids = new StdXIScids();
            var subjects = new List<SubjectModel>();
            var examSubjects = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                               && s.std == model.Standard && s.examname == model.Exam);
            if (examSubjects.Any())
            {
                foreach (var examSubject in examSubjects)
                {
                    var subject = _context.Subjects.Where(s => s.isactive == true && s.acamdeicyear == GetAcademicYear()
                                   && s.id == examSubject.subject).FirstOrDefault();
                    if (subject != null && !subjects.Contains(subject))
                    {
                        subjects.Add(subject);
                    }
                }
            }

            var students = GetStudents(model.Standard, model.Division);
            var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
            foreach (var student in students)
            {
                var trpt = new TeacherReportModel();
                trpt.rollno = student.rollno;
                trpt.grno = student.grno;
                trpt.studentname = student.fullname;
                trpt.std = student.std;
                trpt.div = student.div;
                trpt.examname = examname;
                trpt.total = "0";

                foreach (var subject in subjects)
                {
                    var examMarkEntry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.student == student.Id && s.exam == model.Exam && s.examsubject == subject.id).FirstOrDefault();

                    if (examMarkEntry != null)
                    {
                        if (subject.subject.Equals(ResultCollageSubjectLookup.english))
                        {
                            trpt.engTotal = examMarkEntry.average;
                        }
                        else if (subject.subject.Equals(ResultCollageSubjectLookup.marathi))
                        {
                            trpt.marTotal = examMarkEntry.average;
                        }
                        else if (subject.subject.Equals(ResultCollageSubjectLookup.hindi))
                        {
                            trpt.hinTotal = examMarkEntry.average;
                        }
                        else if (subject.subject.Equals(ResultCollageSubjectLookup.it))
                        {
                            trpt.itTotal = examMarkEntry.average;
                        }
                        else if (subject.subject.Equals(ResultCollageSubjectLookup.math))
                        {
                            trpt.matTotal = examMarkEntry.average;
                        }
                        else if (subject.subject.Equals(ResultCollageSubjectLookup.geog))
                        {
                            trpt.geogTotal = examMarkEntry.average;
                        }
                        else if (subject.subject.Equals(ResultCollageSubjectLookup.physics))
                        {
                            trpt.physicsTotal = examMarkEntry.average;
                        }
                        else if (subject.subject.Equals(ResultCollageSubjectLookup.biology))
                        {
                            trpt.biologyTotal = examMarkEntry.average;
                        }
                        else if (subject.subject.Equals(ResultCollageSubjectLookup.chemistry))
                        {
                            trpt.chemistryTotal = examMarkEntry.average;
                        }
                        else if (subject.subject.Equals(ResultCollageSubjectLookup.evs))
                        {
                            trpt.evsgr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultCollageSubjectLookup.pt))
                        {
                            trpt.ptgrade = examMarkEntry.grade;
                        }
                    }
                }

                //calculate total
                trpt.total = "0";
                if (!string.IsNullOrEmpty(trpt.engTotal) && trpt.engTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.engTotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.marTotal) && trpt.marTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.marTotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.hinTotal) && trpt.hinTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.hinTotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.itTotal) && trpt.itTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.itTotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.matTotal) && trpt.matTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.matTotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.geogTotal) && trpt.geogTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.geogTotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.physicsTotal) && trpt.physicsTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.physicsTotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.chemistryTotal) && trpt.chemistryTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.physicsTotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.biologyTotal) && trpt.biologyTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.biologyTotal)).ToString();
                }

                trpt.percentage = ((Convert.ToDouble(trpt.total) * 100) / outoftotal).ToString("0.00");

                _stdxiscids.Tables[0].Rows.Add(trpt.rollno, trpt.grno, trpt.studentname,
                trpt.std, trpt.div, "", trpt.engTotal, trpt.hinTotal, trpt.marTotal,
                trpt.itTotal, trpt.matTotal, trpt.geogTotal, trpt.physicsTotal,
                trpt.chemistryTotal, trpt.biologyTotal, trpt.evsgr, trpt.ptgrade,
                trpt.total, trpt.percentage, trpt.grade, trpt.remark, "");

            }

            string schoolname = "", year = "", teachername = string.Empty;
            year = GetAcademicYear();
            var schooldetails = _context.SchoolUdis.Where(s => s.isactive == true &&
                                s.academicyear == GetAcademicYear() && s.std == model.Standard)
                                .FirstOrDefault();
            if (schooldetails != null)
            {
                schoolname = schooldetails.schoolname;
            }
            var teacherdetails = _context.TeacherDetails.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                 && t.std == standard && t.div == div).FirstOrDefault();
            if (teacherdetails != null)
            {
                teachername = teacherdetails.teachername;
            }
            if (_stdxiscids != null && _stdxiscids.Tables.Count > 0 && _stdxiscids.Tables[0].Rows.Count > 0)
                return _marksheetReportService.GetTeacerReport_Collage(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Marksheet_Teacher_XI_SCIENCE, _stdxiscids.Tables[0], schoolname, year, teachername, outoftotal);
            return Report_Messages.NoData;
        }

        public string TeacherReportStd1_2(ResultReportViewModel model, string standard, string div, string examname)
        {
            var _context = GetContext();
            Std1_2Teacherds _Std1_2Teacherds = new Std1_2Teacherds();
            var subjects = new List<SubjectModel>();
            var attendances = _context.MarksheetAttendances.Where(a => a.academicyear == GetAcademicYear()
                              && a.std == model.Standard && a.div == model.Division);
            var examSubjects = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                               && s.std == model.Standard && s.examname == model.Exam);
            if (examSubjects.Any())
            {
                foreach (var examSubject in examSubjects)
                {
                    var subject = _context.Subjects.Where(s => s.isactive == true && s.acamdeicyear == GetAcademicYear()
                                   && s.id == examSubject.subject).FirstOrDefault();
                    if (subject != null && !subjects.Contains(subject))
                    {
                        subjects.Add(subject);
                    }
                }
            }

            var students = GetStudents(model.Standard, model.Division);
            var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
            foreach (var student in students)
            {
                var trpt = new TeacherReportModel();
                trpt.rollno = student.rollno;
                trpt.grno = student.grno;
                trpt.studentname = student.fullname;
                trpt.std = student.std;
                trpt.div = student.div;
                trpt.examname = examname;
                trpt.total = "0";

                foreach (var subject in subjects)
                {
                    var examMarkEntry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.student == student.Id && s.exam == model.Exam && s.examsubject == subject.id).FirstOrDefault();

                    if (examMarkEntry != null)
                    {
                        if (subject.subject.Equals(ResultSubjectLookup.eng))
                        {
                            trpt.engTotal = examMarkEntry.grandtotal;
                            trpt.engGr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.mar))
                        {
                            trpt.marTotal = examMarkEntry.grandtotal;
                            trpt.marGr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.maths))
                        {
                            trpt.matTotal = examMarkEntry.grandtotal;
                            trpt.matGr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.evs))
                        {
                            trpt.evstotal = examMarkEntry.grandtotal;
                            trpt.evsgr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.art))
                        {
                            trpt.arttotal = examMarkEntry.grandtotal;
                            trpt.artgrade = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.we))
                        {
                            trpt.wegrade = examMarkEntry.grade;
                            trpt.wetotal = examMarkEntry.grandtotal;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.pt))
                        {
                            trpt.ptgrade = examMarkEntry.grade;
                            trpt.pttotal = examMarkEntry.grandtotal;
                        }
                    }
                }

                //calculate total
                trpt.total = "0";
                if (!string.IsNullOrEmpty(trpt.engTotal) && trpt.engTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.engTotal)).ToString();
                }
                else
                {
                    trpt.engTotal = "0";
                }

                if (!string.IsNullOrEmpty(trpt.marTotal) && trpt.marTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.marTotal)).ToString();
                }
                else
                {
                    trpt.marTotal = "0";
                }

                if (!string.IsNullOrEmpty(trpt.matTotal) && trpt.matTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.matTotal)).ToString();
                }
                else
                {
                    trpt.matTotal = "0";
                }

                if (!string.IsNullOrEmpty(trpt.arttotal) && trpt.arttotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.arttotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.wetotal) && trpt.wetotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.wetotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.pttotal) && trpt.pttotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.pttotal)).ToString();
                }



                trpt.percentage = ((Convert.ToDouble(trpt.total) * 100) / 600).ToString("0.00");
                var standardGrade = _context.StandardGrades.Where(s => s.standard == model.Standard
                                      && s.isactive == true && s.academicyear == GetAcademicYear()
                                      && s.minmarks >= Math.Round(Convert.ToDouble(trpt.percentage)) && s.maxmarks <= Math.Round(Convert.ToDouble(trpt.percentage)))
                                      .FirstOrDefault();
                if (standardGrade != null)
                {
                    var grade = _context.Grades.Where(s => s.isactive == true &&
                                s.academicyear == GetAcademicYear() && s.id == standardGrade.grade).FirstOrDefault();
                    if (grade != null)
                        trpt.grade = grade.grade;
                }
                _Std1_2Teacherds.Tables[0].Rows.Add(trpt.rollno, trpt.grno, trpt.studentname,
                trpt.std, trpt.div, trpt.examname, trpt.engTotal, trpt.engGr, trpt.marTotal,
                trpt.marGr, trpt.matTotal, trpt.matGr, trpt.evsgr, trpt.arttotal,
                trpt.artgrade, trpt.wetotal, trpt.wegrade, trpt.pttotal, trpt.ptgrade,
                trpt.total, trpt.percentage, trpt.grade, trpt.remark);
            }

            string schoolname = "", year = "", teachername = string.Empty;
            year = GetAcademicYear();
            var schooldetails = _context.SchoolUdis.Where(s => s.isactive == true &&
                                s.academicyear == GetAcademicYear() && s.std == model.Standard)
                                .FirstOrDefault();
            if (schooldetails != null)
            {
                schoolname = schooldetails.schoolname;
            }
            var teacherdetails = _context.TeacherDetails.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                 && t.std == standard && t.div == div).FirstOrDefault();
            if (teacherdetails != null)
            {
                teachername = teacherdetails.teachername;
            }
            if (_Std1_2Teacherds != null && _Std1_2Teacherds.Tables.Count > 0 && _Std1_2Teacherds.Tables[0].Rows.Count > 0)
                return _marksheetReportService.GetTeacerReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Marksheet_Teacher_Std1_2, _Std1_2Teacherds.Tables[0], schoolname, year, teachername);
            return Report_Messages.NoData;
        }

        public string TeacherReportStd1_2Final(ResultReportViewModel model, string standard, string div)
        {
            var _context = GetContext();
            Std1_2TeacherFinalds _Std8Teacherds = new Std1_2TeacherFinalds();
            var subjects = new List<SubjectModel>();
            var attendances = _context.MarksheetAttendances.Where(a => a.academicyear == GetAcademicYear()
                              && a.std == model.Standard && a.div == model.Division);
            var examSubjects = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                               && s.std == model.Standard && s.examname == model.Exam);
            if (examSubjects.Any())
            {
                foreach (var examSubject in examSubjects)
                {
                    var subject = _context.Subjects.Where(s => s.isactive == true && s.acamdeicyear == GetAcademicYear()
                                   && s.id == examSubject.subject).FirstOrDefault();
                    if (subject != null && !subjects.Contains(subject))
                    {
                        subjects.Add(subject);
                    }
                }
            }

            var students = GetStudents(model.Standard, model.Division);
            var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
            foreach (var student in students)
            {
                var trpt = new TeacherReportModel();
                trpt.rollno = student.rollno;
                trpt.grno = student.grno;
                trpt.studentname = student.fullname;
                trpt.std = student.std;
                trpt.div = student.div;

                foreach (var subject in subjects)
                {
                    var examMarkEntry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.student == student.Id && s.exam == model.Exam && s.examsubject == subject.id).FirstOrDefault();

                    if (examMarkEntry != null)
                    {
                        if (subject.subject.Equals(ResultSubjectLookup.eng))
                        {
                            trpt.engTotal = examMarkEntry.grandtotal;
                            trpt.engGr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.mar))
                        {
                            trpt.marTotal = examMarkEntry.grandtotal;
                            trpt.marGr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.maths))
                        {
                            trpt.matTotal = examMarkEntry.grandtotal;
                            trpt.matGr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.evs))
                        {
                            trpt.evstotal = examMarkEntry.grandtotal;
                            trpt.evsgr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.art))
                        {
                            trpt.arttotal = examMarkEntry.grandtotal;
                            trpt.artgrade = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.we))
                        {
                            trpt.wegrade = examMarkEntry.grade;
                            trpt.wetotal = examMarkEntry.grandtotal;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.pt))
                        {
                            trpt.ptgrade = examMarkEntry.grade;
                            trpt.pttotal = examMarkEntry.grandtotal;
                        }
                    }

                    var TermIExam = _context.Exams.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.std == model.Standard && s.examname == ResultExamLookup.First_Term).FirstOrDefault();
                    if (TermIExam != null)
                    {

                        var TermIExamEntry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                        && s.student == student.Id && s.exam == TermIExam.id && s.examsubject == subject.id).FirstOrDefault();

                        if (TermIExamEntry != null)
                        {
                            if (subject.subject.Equals(ResultSubjectLookup.eng))
                            {
                                trpt.engtotal1 = TermIExamEntry.grandtotal;
                                trpt.enggrade1 = TermIExamEntry.grade;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.mar))
                            {
                                trpt.martotal1 = TermIExamEntry.grandtotal;
                                trpt.margrade1 = TermIExamEntry.grade;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.maths))
                            {
                                trpt.mathstotal1 = TermIExamEntry.grandtotal;
                                trpt.mathsgrade1 = TermIExamEntry.grade;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.sci))
                            {
                                trpt.evstotal1 = TermIExamEntry.grandtotal;
                                trpt.evsgr1 = TermIExamEntry.grade;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.art))
                            {
                                trpt.arttotal1 = TermIExamEntry.grandtotal;
                                trpt.artgrade1 = TermIExamEntry.grade;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.we))
                            {
                                trpt.wegrade1 = TermIExamEntry.grade;
                                trpt.wetotal1 = TermIExamEntry.grandtotal;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.pt))
                            {
                                trpt.ptgrade1 = TermIExamEntry.grade;
                                trpt.pttotal1 = TermIExamEntry.grandtotal;
                            }
                        }
                    }
                }

                // calculate total Term2
                trpt.total = "0";
                if (!string.IsNullOrEmpty(trpt.engTotal) && trpt.engTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.engTotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.marTotal) && trpt.marTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.marTotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.matTotal) && trpt.matTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.matTotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.evstotal) && trpt.evstotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.evstotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.arttotal) && trpt.arttotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.arttotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.wetotal) && trpt.wetotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.wetotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.pttotal) && trpt.pttotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.pttotal)).ToString();
                }

                // calculate total Term1
                if (!string.IsNullOrEmpty(trpt.engtotal1) && trpt.engtotal1.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.engtotal1)).ToString();
                }
                if (!string.IsNullOrEmpty(trpt.martotal1) && trpt.martotal1.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.martotal1)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.mathstotal1) && trpt.mathstotal1.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.mathstotal1)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.evstotal1) && trpt.evstotal1.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.evstotal1)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.arttotal1) && trpt.arttotal1.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.arttotal1)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.wetotal1) && trpt.wetotal1.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.wetotal1)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.pttotal1) && trpt.pttotal1.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.pttotal1)).ToString();
                }

                trpt.percentage = ((Convert.ToDouble(trpt.total) * 100) / 1200).ToString("0.00");
                var standardGrade = _context.StandardGrades.Where(s => s.standard == model.Standard
                                      && s.isactive == true && s.academicyear == GetAcademicYear()
                                      && s.minmarks >= Math.Round(Convert.ToDouble(trpt.percentage)) && s.maxmarks <= Math.Round(Convert.ToDouble(trpt.percentage)))
                                      .FirstOrDefault();
                if (standardGrade != null)
                {
                    var grade = _context.Grades.Where(s => s.isactive == true &&
                                s.academicyear == GetAcademicYear() && s.id == standardGrade.grade).FirstOrDefault();
                    if (grade != null)
                        trpt.grade = grade.grade;
                }
                string attendance = "0";
                // get attendace
                var attendanceEntry = _context.MarksheetAttendances.Where(ma => ma.isactive == true &&
                                      ma.academicyear == GetAcademicYear() && ma.student == student.Id).FirstOrDefault();
                if (attendanceEntry != null)
                    attendance = attendanceEntry.grandtotal;

                _Std8Teacherds.Tables[0].Rows.Add(trpt.rollno, trpt.grno, trpt.studentname,
                trpt.std, trpt.div, trpt.examname, trpt.engTotal, trpt.engGr,
                trpt.engtotal1, trpt.enggrade1, trpt.marTotal, trpt.marGr, trpt.martotal1,
                trpt.margrade1, trpt.matTotal, trpt.matGr, trpt.mathstotal1,
                trpt.mathsgrade1, trpt.evsgr, trpt.evsgr1, trpt.arttotal, trpt.artgrade,
                trpt.arttotal1, trpt.artgrade1, trpt.wetotal, trpt.wegrade1, trpt.wetotal1,
                trpt.wegrade1, trpt.pttotal, trpt.ptgrade, trpt.pttotal1, trpt.ptgrade1,
                trpt.total, trpt.percentage, trpt.grade, trpt.remark, attendance);
            }

            string schoolname = "", year = "", teachername = string.Empty;
            year = GetAcademicYear();
            var schooldetails = _context.SchoolUdis.Where(s => s.isactive == true &&
                                s.academicyear == GetAcademicYear() && s.std == model.Standard)
                                .FirstOrDefault();
            if (schooldetails != null)
            {
                schoolname = schooldetails.schoolname;
            }
            var teacherdetails = _context.TeacherDetails.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                 && t.std == standard && t.div == div).FirstOrDefault();
            if (teacherdetails != null)
            {
                teachername = teacherdetails.teachername;
            }
            if (_Std8Teacherds != null && _Std8Teacherds.Tables.Count > 0 && _Std8Teacherds.Tables[0].Rows.Count > 0)
                return _marksheetReportService.GetTeacerReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Marksheet_Teacher_Std1_2Final, _Std8Teacherds.Tables[0], schoolname, year, teachername);
            return Report_Messages.NoData;
        }

        public string TeacherReportStd3_4(ResultReportViewModel model, string standard, string div, string examname)
        {
            var _context = GetContext();
            Std3_4Teacherds _Std3_4Teacherds = new Std3_4Teacherds();
            var subjects = new List<SubjectModel>();
            var attendances = _context.MarksheetAttendances.Where(a => a.academicyear == GetAcademicYear()
                              && a.std == model.Standard && a.div == model.Division);
            var examSubjects = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                               && s.std == model.Standard && s.examname == model.Exam);
            if (examSubjects.Any())
            {
                foreach (var examSubject in examSubjects)
                {
                    var subject = _context.Subjects.Where(s => s.isactive == true && s.acamdeicyear == GetAcademicYear()
                                   && s.id == examSubject.subject).FirstOrDefault();
                    if (subject != null && !subjects.Contains(subject))
                    {
                        subjects.Add(subject);
                    }
                }
            }

            var students = GetStudents(model.Standard, model.Division);
            var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
            foreach (var student in students)
            {
                var trpt = new TeacherReportModel();
                trpt.rollno = student.rollno;
                trpt.grno = student.grno;
                trpt.studentname = student.fullname;
                trpt.std = student.std;
                trpt.div = student.div;
                trpt.examname = examname;
                trpt.total = "0";

                foreach (var subject in subjects)
                {
                    var examMarkEntry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.student == student.Id && s.exam == model.Exam && s.examsubject == subject.id).FirstOrDefault();

                    if (examMarkEntry != null)
                    {
                        if (subject.subject.Equals(ResultSubjectLookup.eng))
                        {
                            trpt.engTotal = examMarkEntry.grandtotal;
                            trpt.engGr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.mar))
                        {
                            trpt.marTotal = examMarkEntry.grandtotal;
                            trpt.marGr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.hindi))
                        {
                            trpt.hinTotal = examMarkEntry.grandtotal;
                            trpt.hinGr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.maths))
                        {
                            trpt.matTotal = examMarkEntry.grandtotal;
                            trpt.matGr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.evs))
                        {
                            trpt.evstotal = examMarkEntry.grandtotal;
                            trpt.evsgr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.art))
                        {
                            trpt.arttotal = examMarkEntry.grandtotal;
                            trpt.artgrade = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.we))
                        {
                            trpt.wegrade = examMarkEntry.grade;
                            trpt.wetotal = examMarkEntry.grandtotal;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.pt))
                        {
                            trpt.ptgrade = examMarkEntry.grade;
                            trpt.pttotal = examMarkEntry.grandtotal;
                        }
                    }
                }

                //calculate total
                trpt.total = "0";
                if (!string.IsNullOrEmpty(trpt.engTotal) && trpt.engTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.engTotal)).ToString();
                }
                else
                {
                    trpt.engTotal = "0";
                }

                if (!string.IsNullOrEmpty(trpt.marTotal) && trpt.marTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.marTotal)).ToString();
                }
                else
                {
                    trpt.marTotal = "0";
                }

                if (!string.IsNullOrEmpty(trpt.hinTotal) && trpt.hinTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.hinTotal)).ToString();
                }
                else
                {
                    trpt.hinTotal = "0";
                }

                if (!string.IsNullOrEmpty(trpt.matTotal) && trpt.matTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.matTotal)).ToString();
                }
                else
                {
                    trpt.matTotal = "0";
                }

                if (!string.IsNullOrEmpty(trpt.evstotal) && trpt.evstotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.evstotal)).ToString();
                }
                else
                {
                    trpt.sciTotal = "0";
                }

                if (!string.IsNullOrEmpty(trpt.arttotal) && trpt.arttotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.arttotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.wetotal) && trpt.wetotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.wetotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.pttotal) && trpt.pttotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.pttotal)).ToString();
                }



                trpt.percentage = ((Convert.ToDouble(trpt.total) * 100) / 700).ToString("0.00");
                var standardGrade = _context.StandardGrades.Where(s => s.standard == model.Standard
                                      && s.isactive == true && s.academicyear == GetAcademicYear()
                                      && s.minmarks >= Math.Round(Convert.ToDouble(trpt.percentage)) && s.maxmarks <= Math.Round(Convert.ToDouble(trpt.percentage)))
                                      .FirstOrDefault();
                if (standardGrade != null)
                {
                    var grade = _context.Grades.Where(s => s.isactive == true &&
                                s.academicyear == GetAcademicYear() && s.id == standardGrade.grade).FirstOrDefault();
                    if (grade != null)
                        trpt.grade = grade.grade;
                }
                _Std3_4Teacherds.Tables[0].Rows.Add(trpt.rollno, trpt.grno, trpt.studentname,
                    trpt.std, trpt.div, trpt.examname, trpt.engTotal, trpt.engGr,
                    trpt.marTotal, trpt.marGr, trpt.hinGr, trpt.matTotal,
                    trpt.matGr, trpt.evstotal, trpt.evsgr, trpt.arttotal,
                    trpt.artgrade, trpt.wetotal, trpt.wegrade, trpt.pttotal, trpt.ptgrade,
                    trpt.total, trpt.percentage, trpt.grade, trpt.remark);
            }

            string schoolname = "", year = "", teachername = string.Empty;
            year = GetAcademicYear();
            var schooldetails = _context.SchoolUdis.Where(s => s.isactive == true &&
                                s.academicyear == GetAcademicYear() && s.std == model.Standard)
                                .FirstOrDefault();
            if (schooldetails != null)
            {
                schoolname = schooldetails.schoolname;
            }
            var teacherdetails = _context.TeacherDetails.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                 && t.std == standard && t.div == div).FirstOrDefault();
            if (teacherdetails != null)
            {
                teachername = teacherdetails.teachername;
            }
            if (_Std3_4Teacherds != null && _Std3_4Teacherds.Tables.Count > 0 && _Std3_4Teacherds.Tables[0].Rows.Count > 0)
                return _marksheetReportService.GetTeacerReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Marksheet_Teacher_Std3_4, _Std3_4Teacherds.Tables[0], schoolname, year, teachername);
            return Report_Messages.NoData;
        }

        public string TeacherReportStd3_4Final(ResultReportViewModel model, string standard, string div)
        {
            var _context = GetContext();
            Std3_4TeacherFinal _Std3_4Teacherds = new Std3_4TeacherFinal();
            var subjects = new List<SubjectModel>();
            var attendances = _context.MarksheetAttendances.Where(a => a.academicyear == GetAcademicYear()
                              && a.std == model.Standard && a.div == model.Division);
            var examSubjects = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                               && s.std == model.Standard && s.examname == model.Exam);
            if (examSubjects.Any())
            {
                foreach (var examSubject in examSubjects)
                {
                    var subject = _context.Subjects.Where(s => s.isactive == true && s.acamdeicyear == GetAcademicYear()
                                   && s.id == examSubject.subject).FirstOrDefault();
                    if (subject != null && !subjects.Contains(subject))
                    {
                        subjects.Add(subject);
                    }
                }
            }

            var students = GetStudents(model.Standard, model.Division);
            var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
            foreach (var student in students)
            {
                var trpt = new TeacherReportModel();
                trpt.rollno = student.rollno;
                trpt.grno = student.grno;
                trpt.studentname = student.fullname;
                trpt.std = student.std;
                trpt.div = student.div;

                foreach (var subject in subjects)
                {
                    var examMarkEntry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.student == student.Id && s.exam == model.Exam && s.examsubject == subject.id).FirstOrDefault();

                    if (examMarkEntry != null)
                    {
                        if (subject.subject.Equals(ResultSubjectLookup.eng))
                        {
                            trpt.engTotal = examMarkEntry.grandtotal;
                            trpt.engGr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.mar))
                        {
                            trpt.marTotal = examMarkEntry.grandtotal;
                            trpt.marGr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.hindi))
                        {
                            trpt.hinTotal = examMarkEntry.grandtotal;
                            trpt.hinGr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.maths))
                        {
                            trpt.matTotal = examMarkEntry.grandtotal;
                            trpt.matGr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.evs))
                        {
                            trpt.evstotal = examMarkEntry.grandtotal;
                            trpt.evsgr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.art))
                        {
                            trpt.arttotal = examMarkEntry.grandtotal;
                            trpt.artgrade = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.we))
                        {
                            trpt.wegrade = examMarkEntry.grade;
                            trpt.wetotal = examMarkEntry.grandtotal;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.pt))
                        {
                            trpt.ptgrade = examMarkEntry.grade;
                            trpt.pttotal = examMarkEntry.grandtotal;
                        }
                    }

                    var TermIExam = _context.Exams.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.std == model.Standard && s.examname == ResultExamLookup.First_Term).FirstOrDefault();
                    if (TermIExam != null)
                    {

                        var TermIExamEntry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                        && s.student == student.Id && s.exam == TermIExam.id && s.examsubject == subject.id).FirstOrDefault();

                        if (TermIExamEntry != null)
                        {
                            if (subject.subject.Equals(ResultSubjectLookup.eng))
                            {
                                trpt.engtotal1 = TermIExamEntry.grandtotal;
                                trpt.enggrade1 = TermIExamEntry.grade;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.mar))
                            {
                                trpt.martotal1 = TermIExamEntry.grandtotal;
                                trpt.margrade1 = TermIExamEntry.grade;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.hindi))
                            {
                                trpt.hinditotal1 = TermIExamEntry.grandtotal;
                                trpt.hindigrade1 = TermIExamEntry.grade;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.maths))
                            {
                                trpt.mathstotal1 = TermIExamEntry.grandtotal;
                                trpt.mathsgrade1 = TermIExamEntry.grade;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.evs))
                            {
                                trpt.evstotal1 = TermIExamEntry.grandtotal;
                                trpt.evsgr1 = TermIExamEntry.grade;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.art))
                            {
                                trpt.arttotal1 = TermIExamEntry.grandtotal;
                                trpt.artgrade1 = TermIExamEntry.grade;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.we))
                            {
                                trpt.wegrade1 = TermIExamEntry.grade;
                                trpt.wetotal1 = TermIExamEntry.grandtotal;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.pt))
                            {
                                trpt.ptgrade1 = TermIExamEntry.grade;
                                trpt.pttotal1 = TermIExamEntry.grandtotal;
                            }
                        }
                    }
                }

                // calculate total Term2
                trpt.total = "0";
                if (!string.IsNullOrEmpty(trpt.engTotal) && trpt.engTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.engTotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.marTotal) && trpt.marTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.marTotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.hinTotal) && trpt.hinTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.hinTotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.matTotal) && trpt.matTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.matTotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.evstotal) && trpt.evstotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.evstotal)).ToString();
                }


                if (!string.IsNullOrEmpty(trpt.arttotal) && trpt.arttotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.arttotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.wetotal) && trpt.wetotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.wetotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.pttotal) && trpt.pttotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.pttotal)).ToString();
                }

                // calculate total Term1
                if (!string.IsNullOrEmpty(trpt.engtotal1) && trpt.engtotal1.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.engtotal1)).ToString();
                }
                if (!string.IsNullOrEmpty(trpt.martotal1) && trpt.martotal1.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.martotal1)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.hinditotal1) && trpt.hinditotal1.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.hinditotal1)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.mathstotal1) && trpt.mathstotal1.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.mathstotal1)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.evstotal1) && trpt.evstotal1.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.evstotal1)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.arttotal1) && trpt.arttotal1.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.arttotal1)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.wetotal1) && trpt.wetotal1.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.wetotal1)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.pttotal1) && trpt.pttotal1.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.pttotal1)).ToString();
                }

                trpt.percentage = ((Convert.ToDouble(trpt.total) * 100) / 1400).ToString("0.00");
                var standardGrade = _context.StandardGrades.Where(s => s.standard == model.Standard
                                      && s.isactive == true && s.academicyear == GetAcademicYear()
                                      && s.minmarks >= Math.Round(Convert.ToDouble(trpt.percentage)) && s.maxmarks <= Math.Round(Convert.ToDouble(trpt.percentage)))
                                      .FirstOrDefault();
                if (standardGrade != null)
                {
                    var grade = _context.Grades.Where(s => s.isactive == true &&
                                s.academicyear == GetAcademicYear() && s.id == standardGrade.grade).FirstOrDefault();
                    if (grade != null)
                        trpt.grade = grade.grade;
                }
                string attendance = "0";
                // get attendace
                var attendanceEntry = _context.MarksheetAttendances.Where(ma => ma.isactive == true &&
                                      ma.academicyear == GetAcademicYear() && ma.student == student.Id).FirstOrDefault();
                if (attendanceEntry != null)
                    attendance = attendanceEntry.grandtotal;
                _Std3_4Teacherds.Tables[0].Rows.Add(trpt.rollno, trpt.grno, trpt.studentname,
                 trpt.std, trpt.div, trpt.examname, trpt.engtotal1, trpt.enggrade1,
                 trpt.engTotal, trpt.engGr, trpt.martotal1, trpt.margrade1, trpt.marTotal,
                 trpt.marGr, trpt.hindigrade1, trpt.hinGr, trpt.mathstotal1,
                 trpt.mathsgrade1, trpt.matTotal, trpt.matGr, trpt.evstotal1,
                 trpt.evsgr1, trpt.evstotal, trpt.evsgr, trpt.arttotal1, trpt.artgrade1,
                 trpt.arttotal, trpt.artgrade, trpt.wetotal1, trpt.wegrade1, trpt.wetotal,
                 trpt.wegrade, trpt.pttotal1, trpt.ptgrade1, trpt.pttotal,
                 trpt.ptgrade, trpt.total, trpt.percentage, trpt.grade, trpt.remark, attendance);
            }

            string schoolname = "", year = "", teachername = string.Empty;
            year = GetAcademicYear();
            var schooldetails = _context.SchoolUdis.Where(s => s.isactive == true &&
                                s.academicyear == GetAcademicYear() && s.std == model.Standard)
                                .FirstOrDefault();
            if (schooldetails != null)
            {
                schoolname = schooldetails.schoolname;
            }
            var teacherdetails = _context.TeacherDetails.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                 && t.std == standard && t.div == div).FirstOrDefault();
            if (teacherdetails != null)
            {
                teachername = teacherdetails.teachername;
            }
            if (_Std3_4Teacherds != null && _Std3_4Teacherds.Tables.Count > 0 && _Std3_4Teacherds.Tables[0].Rows.Count > 0)
                return _marksheetReportService.GetTeacerReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Marksheet_Teacher_Std3_4Final, _Std3_4Teacherds.Tables[0], schoolname, year, teachername);
            return Report_Messages.NoData;
        }

        public string TeacherReportStd5(ResultReportViewModel model, string standard, string div, string examname)
        {
            var _context = GetContext();
            Std5Teacherds _Std5Teacherds = new Std5Teacherds();
            var subjects = new List<SubjectModel>();
            var attendances = _context.MarksheetAttendances.Where(a => a.academicyear == GetAcademicYear()
                              && a.std == model.Standard && a.div == model.Division);
            var examSubjects = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                               && s.std == model.Standard && s.examname == model.Exam);
            if (examSubjects.Any())
            {
                foreach (var examSubject in examSubjects)
                {
                    var subject = _context.Subjects.Where(s => s.isactive == true && s.acamdeicyear == GetAcademicYear()
                                   && s.id == examSubject.subject).FirstOrDefault();
                    if (subject != null && !subjects.Contains(subject))
                    {
                        subjects.Add(subject);
                    }
                }
            }

            var students = GetStudents(model.Standard, model.Division);
            var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
            foreach (var student in students)
            {
                var trpt = new TeacherReportModel();
                trpt.rollno = student.rollno;
                trpt.grno = student.grno;
                trpt.studentname = student.fullname;
                trpt.std = student.std;
                trpt.div = student.div;
                trpt.examname = examname;
                trpt.total = "0";

                foreach (var subject in subjects)
                {
                    var examMarkEntry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.student == student.Id && s.exam == model.Exam && s.examsubject == subject.id).FirstOrDefault();

                    if (examMarkEntry != null)
                    {
                        if (subject.subject.Equals(ResultSubjectLookup.eng))
                        {
                            trpt.engTotal = examMarkEntry.grandtotal;
                            trpt.engGr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.mar))
                        {
                            trpt.marTotal = examMarkEntry.grandtotal;
                            trpt.marGr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.hindi))
                        {
                            trpt.hinTotal = examMarkEntry.grandtotal;
                            trpt.hinGr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.maths))
                        {
                            trpt.matTotal = examMarkEntry.grandtotal;
                            trpt.matGr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.evs))
                        {
                            trpt.evstotal = examMarkEntry.grandtotal;
                            trpt.evsgr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.art))
                        {
                            trpt.arttotal = examMarkEntry.grandtotal;
                            trpt.artgrade = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.we))
                        {
                            trpt.wegrade = examMarkEntry.grade;
                            trpt.wetotal = examMarkEntry.grandtotal;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.pt))
                        {
                            trpt.ptgrade = examMarkEntry.grade;
                            trpt.pttotal = examMarkEntry.grandtotal;
                        }
                    }
                }

                //calculate total
                trpt.total = "0";
                if (!string.IsNullOrEmpty(trpt.engTotal) && trpt.engTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.engTotal)).ToString();
                }
                else
                {
                    trpt.engTotal = "0";
                }

                if (!string.IsNullOrEmpty(trpt.marTotal) && trpt.marTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.marTotal)).ToString();
                }
                else
                {
                    trpt.marTotal = "0";
                }

                if (!string.IsNullOrEmpty(trpt.hinTotal) && trpt.hinTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.hinTotal)).ToString();
                }
                else
                {
                    trpt.hinTotal = "0";
                }

                if (!string.IsNullOrEmpty(trpt.matTotal) && trpt.matTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.matTotal)).ToString();
                }
                else
                {
                    trpt.matTotal = "0";
                }

                if (!string.IsNullOrEmpty(trpt.evstotal) && trpt.evstotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.evstotal)).ToString();
                }
                else
                {
                    trpt.socsciTotal = "0";
                }

                if (!string.IsNullOrEmpty(trpt.arttotal) && trpt.arttotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.arttotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.wetotal) && trpt.wetotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.wetotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.pttotal) && trpt.pttotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.pttotal)).ToString();
                }



                trpt.percentage = ((Convert.ToDouble(trpt.total) * 100) / 900).ToString("0.00");
                var standardGrade = _context.StandardGrades.Where(s => s.standard == model.Standard
                                      && s.isactive == true && s.academicyear == GetAcademicYear()
                                      && s.minmarks >= Math.Round(Convert.ToDouble(trpt.percentage)) && s.maxmarks <= Math.Round(Convert.ToDouble(trpt.percentage)))
                                      .FirstOrDefault();
                if (standardGrade != null)
                {
                    var grade = _context.Grades.Where(s => s.isactive == true &&
                                s.academicyear == GetAcademicYear() && s.id == standardGrade.grade).FirstOrDefault();
                    if (grade != null)
                        trpt.grade = grade.grade;
                }
                _Std5Teacherds.Tables[0].Rows.Add(trpt.rollno, trpt.grno, trpt.studentname,
                    trpt.std, trpt.div, trpt.examname, trpt.engTotal, trpt.engGr,
                    trpt.marTotal, trpt.marGr, trpt.hinTotal, trpt.hinGr,
                    trpt.matTotal, trpt.matGr, trpt.evstotal, trpt.evsgr,
                    trpt.arttotal, trpt.artgrade, trpt.wetotal, trpt.wegrade, trpt.pttotal,
                    trpt.ptgrade, trpt.total, trpt.percentage, trpt.grade, trpt.remark);
            }

            string schoolname = "", year = "", teachername = string.Empty;
            year = GetAcademicYear();
            var schooldetails = _context.SchoolUdis.Where(s => s.isactive == true &&
                                s.academicyear == GetAcademicYear() && s.std == model.Standard)
                                .FirstOrDefault();
            if (schooldetails != null)
            {
                schoolname = schooldetails.schoolname;
            }
            var teacherdetails = _context.TeacherDetails.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                 && t.std == standard && t.div == div).FirstOrDefault();
            if (teacherdetails != null)
            {
                teachername = teacherdetails.teachername;
            }
            if (_Std5Teacherds != null && _Std5Teacherds.Tables.Count > 0 && _Std5Teacherds.Tables[0].Rows.Count > 0)
                return _marksheetReportService.GetTeacerReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Marksheet_Teacher_Std5, _Std5Teacherds.Tables[0], schoolname, year, teachername);
            return Report_Messages.NoData;
        }

        public string StdVReexamTeacherReport(ResultReportViewModel model, string standard, string div)
        {
            var _context = GetContext();
            Std5TeacherFinal _Std5Teacherds = new Std5TeacherFinal();
            var subjects = new List<SubjectModel>();
            var attendances = _context.MarksheetAttendances.Where(a => a.academicyear == GetAcademicYear()
                              && a.std == model.Standard && a.div == model.Division);
            var examSubjects = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                               && s.std == model.Standard && s.examname == model.Exam);
            if (examSubjects.Any())
            {
                foreach (var examSubject in examSubjects)
                {
                    var subject = _context.Subjects.Where(s => s.isactive == true && s.acamdeicyear == GetAcademicYear()
                                   && s.id == examSubject.subject).FirstOrDefault();
                    if (subject != null && !subjects.Contains(subject))
                    {
                        subjects.Add(subject);
                    }
                }
            }

            var students = GetStudents(model.Standard, model.Division);
            var secondTermExam = _context.Exams.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                                      && s.examname == ResultExamLookup.Second_Term).FirstOrDefault();
            foreach (var student in students)
            {
                var trpt = new TeacherReportModel();
                trpt.rollno = student.rollno;
                trpt.grno = student.grno;
                trpt.studentname = student.fullname;
                trpt.std = student.std;
                trpt.div = student.div;

                foreach (var subject in subjects)
                {
                    if (secondTermExam != null)
                    {
                        var examMarkEntry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                        && s.student == student.Id && s.exam == secondTermExam.id && s.examsubject == subject.id).FirstOrDefault();

                        var reExamMarkEntry = _context.StudentReexamMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                        && s.student == student.Id && s.exam == secondTermExam.id && s.examsubject == subject.id).FirstOrDefault();

                        if (reExamMarkEntry != null)
                        {
                            if (subject.subject.Equals(ResultSubjectLookup.eng))
                            {
                                trpt.engW = reExamMarkEntry.summativewriteen;
                                trpt.engO = reExamMarkEntry.summativeoral;
                                trpt.engTotal = reExamMarkEntry.grandtotal;
                                var gracemarkEntry = _context.GraceMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                                     && s.student == student.Id && s.subjectname == examMarkEntry.examsubject).FirstOrDefault();
                                if (gracemarkEntry != null)
                                    trpt.engGr = gracemarkEntry.gracemrk;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.mar))
                            {
                                trpt.marW = reExamMarkEntry.summativewriteen;
                                trpt.marO = reExamMarkEntry.summativeoral;
                                trpt.marTotal = reExamMarkEntry.grandtotal;
                                var gracemarkEntry = _context.GraceMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                                     && s.student == student.Id && s.subjectname == examMarkEntry.examsubject).FirstOrDefault();
                                if (gracemarkEntry != null)
                                    trpt.marGr = gracemarkEntry.gracemrk;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.hindi))
                            {
                                trpt.hinW = reExamMarkEntry.summativewriteen;
                                trpt.hinO = reExamMarkEntry.summativeoral;
                                trpt.hinTotal = reExamMarkEntry.grandtotal;
                                var gracemarkEntry = _context.GraceMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                                     && s.student == student.Id && s.subjectname == examMarkEntry.examsubject).FirstOrDefault();
                                if (gracemarkEntry != null)
                                    trpt.hinGr = gracemarkEntry.gracemrk;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.maths))
                            {
                                trpt.matW = reExamMarkEntry.summativewriteen;
                                trpt.matO = reExamMarkEntry.summativeoral;
                                trpt.matTotal = reExamMarkEntry.grandtotal;
                                var gracemarkEntry = _context.GraceMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                                     && s.student == student.Id && s.subjectname == examMarkEntry.examsubject).FirstOrDefault();
                                if (gracemarkEntry != null)
                                    trpt.matGr = gracemarkEntry.gracemrk;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.evs))
                            {
                                trpt.evsW = reExamMarkEntry.summativewriteen;
                                trpt.evsO = reExamMarkEntry.summativeoral;
                                trpt.evstotal = reExamMarkEntry.grandtotal;
                                var gracemarkEntry = _context.GraceMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                                     && s.student == student.Id && s.subjectname == examMarkEntry.examsubject).FirstOrDefault();
                                if (gracemarkEntry != null)
                                    trpt.evsgr = gracemarkEntry.gracemrk;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.art))
                            {
                                trpt.artgrade = reExamMarkEntry.grade;
                                trpt.arttotal = reExamMarkEntry.grandtotal;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.we))
                            {
                                trpt.wegrade = reExamMarkEntry.grade;
                                trpt.wetotal = reExamMarkEntry.grandtotal;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.pt))
                            {
                                trpt.ptgrade = reExamMarkEntry.grade;
                                trpt.pttotal = reExamMarkEntry.grandtotal;
                            }
                        }
                        else
                        {
                            if (subject.subject.Equals(ResultSubjectLookup.eng))
                            {
                                trpt.engW = examMarkEntry.summativewriteen;
                                trpt.engO = examMarkEntry.summativeoral;
                                trpt.engTotal = examMarkEntry.grandtotal;
                                var gracemarkEntry = _context.GraceMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                                     && s.student == student.Id && s.subjectname == examMarkEntry.examsubject).FirstOrDefault();
                                if (gracemarkEntry != null)
                                    trpt.engGr = gracemarkEntry.gracemrk;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.mar))
                            {
                                trpt.marW = examMarkEntry.summativewriteen;
                                trpt.marO = examMarkEntry.summativeoral;
                                trpt.marTotal = examMarkEntry.grandtotal;
                                var gracemarkEntry = _context.GraceMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                                     && s.student == student.Id && s.subjectname == examMarkEntry.examsubject).FirstOrDefault();
                                if (gracemarkEntry != null)
                                    trpt.marGr = gracemarkEntry.gracemrk;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.hindi))
                            {
                                trpt.hinW = examMarkEntry.summativewriteen;
                                trpt.hinO = examMarkEntry.summativeoral;
                                trpt.hinTotal = examMarkEntry.grandtotal;
                                var gracemarkEntry = _context.GraceMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                                     && s.student == student.Id && s.subjectname == examMarkEntry.examsubject).FirstOrDefault();
                                if (gracemarkEntry != null)
                                    trpt.hinGr = gracemarkEntry.gracemrk;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.maths))
                            {
                                trpt.matW = examMarkEntry.summativewriteen;
                                trpt.matO = examMarkEntry.summativeoral;
                                trpt.matTotal = examMarkEntry.grandtotal;
                                var gracemarkEntry = _context.GraceMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                                     && s.student == student.Id && s.subjectname == examMarkEntry.examsubject).FirstOrDefault();
                                if (gracemarkEntry != null)
                                    trpt.matGr = gracemarkEntry.gracemrk;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.evs))
                            {
                                trpt.evsW = examMarkEntry.summativewriteen;
                                trpt.evsO = examMarkEntry.summativeoral;
                                trpt.evstotal = examMarkEntry.grandtotal;
                                var gracemarkEntry = _context.GraceMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                                     && s.student == student.Id && s.subjectname == examMarkEntry.examsubject).FirstOrDefault();
                                if (gracemarkEntry != null)
                                    trpt.evsgr = gracemarkEntry.gracemrk;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.art))
                            {
                                trpt.artgrade = examMarkEntry.grade;
                                trpt.arttotal = examMarkEntry.grandtotal;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.we))
                            {
                                trpt.wegrade = examMarkEntry.grade;
                                trpt.wetotal = examMarkEntry.grandtotal;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.pt))
                            {
                                trpt.ptgrade = examMarkEntry.grade;
                                trpt.pttotal = examMarkEntry.grandtotal;
                            }
                        }
                    }
                }

                // calculate total Term2
                trpt.total = "0";
                if (!string.IsNullOrEmpty(trpt.engTotal) && trpt.engTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.engTotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.marTotal) && trpt.marTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.marTotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.hinTotal) && trpt.hinTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.hinTotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.matTotal) && trpt.matTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.matTotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.evstotal) && trpt.evstotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.evstotal)).ToString();
                }

                //add grace total also
                if (!string.IsNullOrEmpty(trpt.engGr) && trpt.engGr.All(char.IsDigit))
                {
                    trpt.grace_total = (Convert.ToInt32(trpt.grace_total) + Convert.ToInt32(trpt.engGr)).ToString();
                }
                if (!string.IsNullOrEmpty(trpt.marGr) && trpt.marGr.All(char.IsDigit))
                {
                    trpt.grace_total = (Convert.ToInt32(trpt.grace_total) + Convert.ToInt32(trpt.marGr)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.hinGr) && trpt.hinGr.All(char.IsDigit))
                {
                    trpt.grace_total = (Convert.ToInt32(trpt.grace_total) + Convert.ToInt32(trpt.hinGr)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.matGr) && trpt.matGr.All(char.IsDigit))
                {
                    trpt.grace_total = (Convert.ToInt32(trpt.grace_total) + Convert.ToInt32(trpt.matGr)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.evsgr) && trpt.evsgr.All(char.IsDigit))
                {
                    trpt.grace_total = (Convert.ToInt32(trpt.grace_total) + Convert.ToInt32(trpt.evsgr)).ToString();
                }

                trpt.percentage = (((Convert.ToDouble(trpt.total) + Convert.ToDouble(trpt.grace_total)) * 100) / 250).ToString("0.00");

                var standardGrade = _context.StandardGrades.Where(s => s.standard == model.Standard
                                      && s.isactive == true && s.academicyear == GetAcademicYear()
                                      && s.minmarks >= Math.Round(Convert.ToDouble(trpt.percentage)) && s.maxmarks <= Math.Round(Convert.ToDouble(trpt.percentage)))
                                      .FirstOrDefault();
                if (standardGrade != null)
                {
                    var grade = _context.Grades.Where(s => s.isactive == true &&
                                s.academicyear == GetAcademicYear() && s.id == standardGrade.grade).FirstOrDefault();
                    if (grade != null)
                        trpt.grade = grade.grade;
                }
                string attendance = "0";
                // get attendace
                var attendanceEntry = _context.MarksheetAttendances.Where(ma => ma.isactive == true &&
                                      ma.academicyear == GetAcademicYear() && ma.student == student.Id).FirstOrDefault();
                if (attendanceEntry != null)
                    attendance = attendanceEntry.grandtotal;

                // null fields
                trpt.engGr = trpt.engGr == "0" ? " " : trpt.engGr;
                trpt.marGr = trpt.marGr == "0" ? " " : trpt.marGr;
                trpt.hinGr = trpt.hinGr == "0" ? " " : trpt.hinGr;
                trpt.matGr = trpt.matGr == "0" ? " " : trpt.matGr;
                trpt.evsgr = trpt.evsgr == "0" ? " " : trpt.evsgr;
                trpt.grace_total = trpt.grace_total == "0" ? " " : trpt.grace_total;
                _Std5Teacherds.Tables["teachertable5_new"].Rows.Add(trpt.rollno, trpt.grno,
                trpt.studentname, trpt.std, trpt.div, trpt.engW, trpt.engO, trpt.engGr,
                trpt.engTotal, trpt.marW, trpt.marO, trpt.marGr, trpt.marTotal, trpt.hinW,
                trpt.hinO, trpt.hinGr, trpt.hinTotal, trpt.matW, trpt.matO, trpt.matGr,
                trpt.matTotal, trpt.evsW, trpt.evsO, trpt.evsgr, trpt.evstotal, trpt.arttotal,
                trpt.artgrade, trpt.wetotal, trpt.wegrade, trpt.pttotal, trpt.ptgrade,
                trpt.total, trpt.percentage, trpt.grade, trpt.remark, trpt.att, trpt.grace_total);
            }

            string schoolname = "", year = "", teachername = string.Empty;
            year = GetAcademicYear();
            var schooldetails = _context.SchoolUdis.Where(s => s.isactive == true &&
                                s.academicyear == GetAcademicYear() && s.std == model.Standard)
                                .FirstOrDefault();
            if (schooldetails != null)
            {
                schoolname = schooldetails.schoolname;
            }
            var teacherdetails = _context.TeacherDetails.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                 && t.std == standard && t.div == div).FirstOrDefault();
            if (teacherdetails != null)
            {
                teachername = teacherdetails.teachername;
            }
            if (_Std5Teacherds != null && _Std5Teacherds.Tables.Count > 1 && _Std5Teacherds.Tables[1].Rows.Count > 0)
                return _marksheetReportService.GetReexamVTeacerReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Marksheet_ReExamVTeacherReport, _Std5Teacherds.Tables[1], schoolname, year, teachername);
            return Report_Messages.NoData;
        }

        public string TeacherReportStd5Final(ResultReportViewModel model, string standard, string div)
        {
            var _context = GetContext();
            Std5TeacherFinal _Std5Teacherds = new Std5TeacherFinal();
            var subjects = new List<SubjectModel>();
            var attendances = _context.MarksheetAttendances.Where(a => a.academicyear == GetAcademicYear()
                              && a.std == model.Standard && a.div == model.Division);
            var examSubjects = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                               && s.std == model.Standard && s.examname == model.Exam);
            if (examSubjects.Any())
            {
                foreach (var examSubject in examSubjects)
                {
                    var subject = _context.Subjects.Where(s => s.isactive == true && s.acamdeicyear == GetAcademicYear()
                                   && s.id == examSubject.subject).FirstOrDefault();
                    if (subject != null && !subjects.Contains(subject))
                    {
                        subjects.Add(subject);
                    }
                }
            }

            var students = GetStudents(model.Standard, model.Division);
            var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
            foreach (var student in students)
            {
                var trpt = new TeacherReportModel();
                trpt.rollno = student.rollno;
                trpt.grno = student.grno;
                trpt.studentname = student.fullname;
                trpt.std = student.std;
                trpt.div = student.div;

                foreach (var subject in subjects)
                {
                    var examMarkEntry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.student == student.Id && s.exam == model.Exam && s.examsubject == subject.id).FirstOrDefault();

                    if (examMarkEntry != null)
                    {
                        if (subject.subject.Equals(ResultSubjectLookup.eng))
                        {
                            trpt.engW = examMarkEntry.summativewriteen;
                            trpt.engO = examMarkEntry.summativeoral;
                            trpt.engTotal = examMarkEntry.grandtotal;
                            var gracemarkEntry = _context.GraceMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                                 && s.student == student.Id && s.subjectname == examMarkEntry.examsubject).FirstOrDefault();
                            if (gracemarkEntry != null)
                                trpt.engGr = gracemarkEntry.gracemrk;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.mar))
                        {
                            trpt.marW = examMarkEntry.summativewriteen;
                            trpt.marO = examMarkEntry.summativeoral;
                            trpt.marTotal = examMarkEntry.grandtotal;
                            var gracemarkEntry = _context.GraceMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                                 && s.student == student.Id && s.subjectname == examMarkEntry.examsubject).FirstOrDefault();
                            if (gracemarkEntry != null)
                                trpt.marGr = gracemarkEntry.gracemrk;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.hindi))
                        {
                            trpt.hinW = examMarkEntry.summativewriteen;
                            trpt.hinO = examMarkEntry.summativeoral;
                            trpt.hinTotal = examMarkEntry.grandtotal;
                            var gracemarkEntry = _context.GraceMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                                 && s.student == student.Id && s.subjectname == examMarkEntry.examsubject).FirstOrDefault();
                            if (gracemarkEntry != null)
                                trpt.hinGr = gracemarkEntry.gracemrk;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.maths))
                        {
                            trpt.matW = examMarkEntry.summativewriteen;
                            trpt.matO = examMarkEntry.summativeoral;
                            trpt.matTotal = examMarkEntry.grandtotal;
                            var gracemarkEntry = _context.GraceMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                                 && s.student == student.Id && s.subjectname == examMarkEntry.examsubject).FirstOrDefault();
                            if (gracemarkEntry != null)
                                trpt.matGr = gracemarkEntry.gracemrk;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.evs))
                        {
                            trpt.evsW = examMarkEntry.summativewriteen;
                            trpt.evsO = examMarkEntry.summativeoral;
                            trpt.evstotal = examMarkEntry.grandtotal;
                            var gracemarkEntry = _context.GraceMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                                 && s.student == student.Id && s.subjectname == examMarkEntry.examsubject).FirstOrDefault();
                            if (gracemarkEntry != null)
                                trpt.evsgr = gracemarkEntry.gracemrk;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.art))
                        {
                            trpt.artgrade = examMarkEntry.grade;
                            trpt.arttotal = examMarkEntry.grandtotal;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.we))
                        {
                            trpt.wegrade = examMarkEntry.grade;
                            trpt.wetotal = examMarkEntry.grandtotal;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.pt))
                        {
                            trpt.ptgrade = examMarkEntry.grade;
                            trpt.pttotal = examMarkEntry.grandtotal;
                        }
                    }
                }

                // calculate total Term2
                trpt.total = "0";
                if (!string.IsNullOrEmpty(trpt.engTotal) && trpt.engTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.engTotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.marTotal) && trpt.marTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.marTotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.hinTotal) && trpt.hinTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.hinTotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.matTotal) && trpt.matTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.matTotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.evstotal) && trpt.evstotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.evstotal)).ToString();
                }

                //add grace total also
                if (!string.IsNullOrEmpty(trpt.engGr) && trpt.engGr.All(char.IsDigit))
                {
                    trpt.grace_total = (Convert.ToInt32(trpt.grace_total) + Convert.ToInt32(trpt.engGr)).ToString();
                }
                if (!string.IsNullOrEmpty(trpt.marGr) && trpt.marGr.All(char.IsDigit))
                {
                    trpt.grace_total = (Convert.ToInt32(trpt.grace_total) + Convert.ToInt32(trpt.marGr)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.hinGr) && trpt.hinGr.All(char.IsDigit))
                {
                    trpt.grace_total = (Convert.ToInt32(trpt.grace_total) + Convert.ToInt32(trpt.hinGr)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.matGr) && trpt.matGr.All(char.IsDigit))
                {
                    trpt.grace_total = (Convert.ToInt32(trpt.grace_total) + Convert.ToInt32(trpt.matGr)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.evsgr) && trpt.evsgr.All(char.IsDigit))
                {
                    trpt.grace_total = (Convert.ToInt32(trpt.grace_total) + Convert.ToInt32(trpt.evsgr)).ToString();
                }

                trpt.percentage = (((Convert.ToDouble(trpt.total) + Convert.ToDouble(trpt.grace_total)) * 100) / 250).ToString("0.00");

                var standardGrade = _context.StandardGrades.Where(s => s.standard == model.Standard
                                      && s.isactive == true && s.academicyear == GetAcademicYear()
                                      && s.minmarks >= Math.Round(Convert.ToDouble(trpt.percentage)) && s.maxmarks <= Math.Round(Convert.ToDouble(trpt.percentage)))
                                      .FirstOrDefault();
                if (standardGrade != null)
                {
                    var grade = _context.Grades.Where(s => s.isactive == true &&
                                s.academicyear == GetAcademicYear() && s.id == standardGrade.grade).FirstOrDefault();
                    if (grade != null)
                        trpt.grade = grade.grade;
                }
                string attendance = "0";
                // get attendace
                var attendanceEntry = _context.MarksheetAttendances.Where(ma => ma.isactive == true &&
                                      ma.academicyear == GetAcademicYear() && ma.student == student.Id).FirstOrDefault();
                if (attendanceEntry != null)
                    attendance = attendanceEntry.grandtotal;

                // null fields
                trpt.engGr = trpt.engGr == "0" ? " " : trpt.engGr;
                trpt.marGr = trpt.marGr == "0" ? " " : trpt.marGr;
                trpt.hinGr = trpt.hinGr == "0" ? " " : trpt.hinGr;
                trpt.matGr = trpt.matGr == "0" ? " " : trpt.matGr;
                trpt.evsgr = trpt.evsgr == "0" ? " " : trpt.evsgr;
                trpt.grace_total = trpt.grace_total == "0" ? " " : trpt.grace_total;
                _Std5Teacherds.Tables["teachertable5_new"].Rows.Add(trpt.rollno, trpt.grno,
                trpt.studentname, trpt.std, trpt.div, trpt.engW, trpt.engO, trpt.engGr,
                trpt.engTotal, trpt.marW, trpt.marO, trpt.marGr, trpt.marTotal, trpt.hinW,
                trpt.hinO, trpt.hinGr, trpt.hinTotal, trpt.matW, trpt.matO, trpt.matGr,
                trpt.matTotal, trpt.evsW, trpt.evsO, trpt.evsgr, trpt.evstotal, trpt.arttotal,
                trpt.artgrade, trpt.wetotal, trpt.wegrade, trpt.pttotal, trpt.ptgrade,
                trpt.total, trpt.percentage, trpt.grade, trpt.remark, trpt.att, trpt.grace_total);
            }

            string schoolname = "", year = "", teachername = string.Empty;
            year = GetAcademicYear();
            var schooldetails = _context.SchoolUdis.Where(s => s.isactive == true &&
                                s.academicyear == GetAcademicYear() && s.std == model.Standard)
                                .FirstOrDefault();
            if (schooldetails != null)
            {
                schoolname = schooldetails.schoolname;
            }
            var teacherdetails = _context.TeacherDetails.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                 && t.std == standard && t.div == div).FirstOrDefault();
            if (teacherdetails != null)
            {
                teachername = teacherdetails.teachername;
            }
            if (_Std5Teacherds != null && _Std5Teacherds.Tables.Count > 1 && _Std5Teacherds.Tables[1].Rows.Count > 0)
                return _marksheetReportService.GetTeacerReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Marksheet_Teacher_Std6_7_Final, _Std5Teacherds.Tables[1], schoolname, year, teachername);
            return Report_Messages.NoData;
        }

        public string TeacherReportStd6_7(ResultReportViewModel model, string standard, string div, string examname)
        {
            var _context = GetContext();
            Std8Teacherds _Std8Teacherds = new Std8Teacherds();
            var subjects = new List<SubjectModel>();
            var attendances = _context.MarksheetAttendances.Where(a => a.academicyear == GetAcademicYear()
                              && a.std == model.Standard && a.div == model.Division);
            var examSubjects = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                               && s.std == model.Standard && s.examname == model.Exam);
            if (examSubjects.Any())
            {
                foreach (var examSubject in examSubjects)
                {
                    var subject = _context.Subjects.Where(s => s.isactive == true && s.acamdeicyear == GetAcademicYear()
                                   && s.id == examSubject.subject).FirstOrDefault();
                    if (subject != null && !subjects.Contains(subject))
                    {
                        subjects.Add(subject);
                    }
                }
            }

            var students = GetStudents(model.Standard, model.Division);
            var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
            foreach (var student in students)
            {
                var trpt = new TeacherReportModel();
                trpt.rollno = student.rollno;
                trpt.grno = student.grno;
                trpt.studentname = student.fullname;
                trpt.std = student.std;
                trpt.div = student.div;
                trpt.examname = examname;
                trpt.total = "0";

                foreach (var subject in subjects)
                {
                    var examMarkEntry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.student == student.Id && s.exam == model.Exam && s.examsubject == subject.id).FirstOrDefault();

                    if (examMarkEntry != null)
                    {
                        if (subject.subject.Equals(ResultSubjectLookup.eng))
                        {
                            trpt.engTotal = examMarkEntry.grandtotal;
                            trpt.engGr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.mar))
                        {
                            trpt.marTotal = examMarkEntry.grandtotal;
                            trpt.marGr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.hindi))
                        {
                            trpt.hinTotal = examMarkEntry.grandtotal;
                            trpt.hinGr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.maths))
                        {
                            trpt.matTotal = examMarkEntry.grandtotal;
                            trpt.matGr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.sci))
                        {
                            trpt.sciTotal = examMarkEntry.grandtotal;
                            trpt.sciGr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.socstudy))
                        {
                            trpt.socsciTotal = examMarkEntry.grandtotal;
                            trpt.socsciGr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.art))
                        {
                            trpt.arttotal = examMarkEntry.grandtotal;
                            trpt.artgrade = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.we))
                        {
                            trpt.wegrade = examMarkEntry.grade;
                            trpt.wetotal = examMarkEntry.grandtotal;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.pt))
                        {
                            trpt.ptgrade = examMarkEntry.grade;
                            trpt.pttotal = examMarkEntry.grandtotal;
                        }
                    }
                }

                //calculate total
                trpt.total = "0";
                if (!string.IsNullOrEmpty(trpt.engTotal) && trpt.engTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.engTotal)).ToString();
                }
                else
                {
                    trpt.engTotal = "0";
                }

                if (!string.IsNullOrEmpty(trpt.marTotal) && trpt.marTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.marTotal)).ToString();
                }
                else
                {
                    trpt.marTotal = "0";
                }

                if (!string.IsNullOrEmpty(trpt.hinTotal) && trpt.hinTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.hinTotal)).ToString();
                }
                else
                {
                    trpt.hinTotal = "0";
                }

                if (!string.IsNullOrEmpty(trpt.matTotal) && trpt.matTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.matTotal)).ToString();
                }
                else
                {
                    trpt.matTotal = "0";
                }

                if (!string.IsNullOrEmpty(trpt.sciTotal) && trpt.sciTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.sciTotal)).ToString();
                }
                else
                {
                    trpt.sciTotal = "0";
                }

                if (!string.IsNullOrEmpty(trpt.socsciTotal) && trpt.socsciTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.socsciTotal)).ToString();
                }
                else
                {
                    trpt.socsciTotal = "0";
                }
                if (!string.IsNullOrEmpty(trpt.arttotal) && trpt.arttotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.arttotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.wetotal) && trpt.wetotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.wetotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.pttotal) && trpt.pttotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.pttotal)).ToString();
                }



                trpt.percentage = ((Convert.ToDouble(trpt.total) * 100) / 900).ToString("0.00");
                var standardGrade = _context.StandardGrades.Where(s => s.standard == model.Standard
                                      && s.isactive == true && s.academicyear == GetAcademicYear()
                                      && s.minmarks >= Math.Round(Convert.ToDouble(trpt.percentage)) && s.maxmarks <= Math.Round(Convert.ToDouble(trpt.percentage)))
                                      .FirstOrDefault();
                if (standardGrade != null)
                {
                    var grade = _context.Grades.Where(s => s.isactive == true &&
                                s.academicyear == GetAcademicYear() && s.id == standardGrade.grade).FirstOrDefault();
                    if (grade != null)
                        trpt.grade = grade.grade;
                }
                _Std8Teacherds.Tables[0].Rows.Add(trpt.rollno, trpt.grno, trpt.studentname,
                 trpt.std, trpt.div, trpt.examname, trpt.engTotal, trpt.engGr, trpt.marTotal,
                 trpt.marGr, trpt.hinTotal, trpt.hinGr, trpt.hinsansTotal,
                 trpt.hinsansGr, trpt.matTotal, trpt.matGr, trpt.sciTotal,
                 trpt.sciGr, trpt.socsciTotal, trpt.socsciGr, trpt.arttotal,
                 trpt.artgrade, trpt.wetotal, trpt.wegrade, trpt.pttotal, trpt.ptgrade,
                 trpt.total, trpt.percentage, trpt.grade, trpt.remark);
            }

            string schoolname = "", year = "", teachername = string.Empty;
            year = GetAcademicYear();
            var schooldetails = _context.SchoolUdis.Where(s => s.isactive == true &&
                                s.academicyear == GetAcademicYear() && s.std == model.Standard)
                                .FirstOrDefault();
            if (schooldetails != null)
            {
                schoolname = schooldetails.schoolname;
            }
            var teacherdetails = _context.TeacherDetails.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                 && t.std == standard && t.div == div).FirstOrDefault();
            if (teacherdetails != null)
            {
                teachername = teacherdetails.teachername;
            }
            if (_Std8Teacherds != null && _Std8Teacherds.Tables.Count > 0 && _Std8Teacherds.Tables[0].Rows.Count > 0)
                return _marksheetReportService.GetTeacerReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Marksheet_Teacher_Std6_7, _Std8Teacherds.Tables[0], schoolname, year, teachername);
            return Report_Messages.NoData;
        }

        public string TeacherReportStd6_7Final(ResultReportViewModel model, string standard, string div)
        {
            var _context = GetContext();
            Std6_7TeacherFinal _Std8Teacherds = new Std6_7TeacherFinal();
            var subjects = new List<SubjectModel>();
            var attendances = _context.MarksheetAttendances.Where(a => a.academicyear == GetAcademicYear()
                              && a.std == model.Standard && a.div == model.Division);
            var examSubjects = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                               && s.std == model.Standard && s.examname == model.Exam);
            if (examSubjects.Any())
            {
                foreach (var examSubject in examSubjects)
                {
                    var subject = _context.Subjects.Where(s => s.isactive == true && s.acamdeicyear == GetAcademicYear()
                                   && s.id == examSubject.subject).FirstOrDefault();
                    if (subject != null && !subjects.Contains(subject))
                    {
                        subjects.Add(subject);
                    }
                }
            }

            var students = GetStudents(model.Standard, model.Division);
            var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
            foreach (var student in students)
            {
                var trpt = new TeacherReportModel();
                trpt.rollno = student.rollno;
                trpt.grno = student.grno;
                trpt.studentname = student.fullname;
                trpt.std = student.std;
                trpt.div = student.div;

                foreach (var subject in subjects)
                {
                    var examMarkEntry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.student == student.Id && s.exam == model.Exam && s.examsubject == subject.id).FirstOrDefault();

                    if (examMarkEntry != null)
                    {
                        if (subject.subject.Equals(ResultSubjectLookup.eng))
                        {
                            trpt.engTotal = examMarkEntry.grandtotal;
                            trpt.engGr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.mar))
                        {
                            trpt.marTotal = examMarkEntry.grandtotal;
                            trpt.marGr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.hindi))
                        {
                            trpt.hinTotal = examMarkEntry.grandtotal;
                            trpt.hinGr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.maths))
                        {
                            trpt.matTotal = examMarkEntry.grandtotal;
                            trpt.matGr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.sci))
                        {
                            trpt.sciTotal = examMarkEntry.grandtotal;
                            trpt.sciGr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.socstudy))
                        {
                            trpt.socsciTotal = examMarkEntry.grandtotal;
                            trpt.socsciGr = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.art))
                        {
                            trpt.arttotal = examMarkEntry.grandtotal;
                            trpt.artgrade = examMarkEntry.grade;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.we))
                        {
                            trpt.wegrade = examMarkEntry.grade;
                            trpt.wetotal = examMarkEntry.grandtotal;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.pt))
                        {
                            trpt.ptgrade = examMarkEntry.grade;
                            trpt.pttotal = examMarkEntry.grandtotal;
                        }
                    }

                    var TermIExam = _context.Exams.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.std == model.Standard && s.examname == ResultExamLookup.First_Term).FirstOrDefault();
                    if (TermIExam != null)
                    {

                        var TermIExamEntry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                        && s.student == student.Id && s.exam == TermIExam.id && s.examsubject == subject.id).FirstOrDefault();

                        if (TermIExamEntry != null)
                        {
                            if (subject.subject.Equals(ResultSubjectLookup.eng))
                            {
                                trpt.engtotal1 = TermIExamEntry.grandtotal;
                                trpt.enggrade1 = TermIExamEntry.grade;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.mar))
                            {
                                trpt.martotal1 = TermIExamEntry.grandtotal;
                                trpt.margrade1 = TermIExamEntry.grade;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.hindi))
                            {
                                trpt.hinditotal1 = TermIExamEntry.grandtotal;
                                trpt.hindigrade1 = TermIExamEntry.grade;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.maths))
                            {
                                trpt.mathstotal1 = TermIExamEntry.grandtotal;
                                trpt.mathsgrade1 = TermIExamEntry.grade;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.sci))
                            {
                                trpt.sciencetotal1 = TermIExamEntry.grandtotal;
                                trpt.sciencegrade1 = TermIExamEntry.grade;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.socstudy))
                            {
                                trpt.socstudtotal1 = TermIExamEntry.grandtotal;
                                trpt.socstudgrade1 = TermIExamEntry.grade;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.art))
                            {
                                trpt.arttotal1 = TermIExamEntry.grandtotal;
                                trpt.artgrade1 = TermIExamEntry.grade;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.we))
                            {
                                trpt.wegrade1 = TermIExamEntry.grade;
                                trpt.wetotal1 = TermIExamEntry.grandtotal;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.pt))
                            {
                                trpt.ptgrade1 = TermIExamEntry.grade;
                                trpt.pttotal1 = TermIExamEntry.grandtotal;
                            }
                        }
                    }
                }

                // calculate total Term2
                trpt.total = "0";
                if (!string.IsNullOrEmpty(trpt.engTotal) && trpt.engTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.engTotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.marTotal) && trpt.marTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.marTotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.hinTotal) && trpt.hinTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.hinTotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.matTotal) && trpt.matTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.matTotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.sciTotal) && trpt.sciTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.sciTotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.socsciTotal) && trpt.socsciTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.socsciTotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.arttotal) && trpt.arttotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.arttotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.wetotal) && trpt.wetotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.wetotal)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.pttotal) && trpt.pttotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.pttotal)).ToString();
                }

                // calculate total Term1
                if (!string.IsNullOrEmpty(trpt.engtotal1) && trpt.engtotal1.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.engtotal1)).ToString();
                }
                if (!string.IsNullOrEmpty(trpt.martotal1) && trpt.martotal1.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.martotal1)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.hinditotal1) && trpt.hinditotal1.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.hinditotal1)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.mathstotal1) && trpt.mathstotal1.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.mathstotal1)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.sciencetotal1) && trpt.sciencetotal1.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.sciencetotal1)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.socstudtotal1) && trpt.socstudtotal1.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.socstudtotal1)).ToString();
                }
                if (!string.IsNullOrEmpty(trpt.arttotal1) && trpt.arttotal1.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.arttotal1)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.wetotal1) && trpt.wetotal1.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.wetotal1)).ToString();
                }

                if (!string.IsNullOrEmpty(trpt.pttotal1) && trpt.pttotal1.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.pttotal1)).ToString();
                }

                trpt.percentage = ((Convert.ToDouble(trpt.total) * 100) / 1800).ToString("0.00");
                var standardGrade = _context.StandardGrades.Where(s => s.standard == model.Standard
                                      && s.isactive == true && s.academicyear == GetAcademicYear()
                                      && s.minmarks >= Math.Round(Convert.ToDouble(trpt.percentage)) && s.maxmarks <= Math.Round(Convert.ToDouble(trpt.percentage)))
                                      .FirstOrDefault();
                if (standardGrade != null)
                {
                    var grade = _context.Grades.Where(s => s.isactive == true &&
                                s.academicyear == GetAcademicYear() && s.id == standardGrade.grade).FirstOrDefault();
                    if (grade != null)
                        trpt.grade = grade.grade;
                }
                string attendance = "0";
                // get attendace
                var attendanceEntry = _context.MarksheetAttendances.Where(ma => ma.isactive == true &&
                                      ma.academicyear == GetAcademicYear() && ma.student == student.Id).FirstOrDefault();
                if (attendanceEntry != null)
                    attendance = attendanceEntry.grandtotal;
                _Std8Teacherds.Tables[0].Rows.Add(trpt.rollno, trpt.grno, trpt.studentname, trpt.std,
                trpt.div, trpt.engtotal1, trpt.enggrade1, trpt.engTotal, trpt.engGr, trpt.martotal1,
                trpt.margrade1, trpt.marTotal, trpt.marGr, trpt.hinditotal1, trpt.hindigrade1,
                trpt.hinTotal, trpt.hinGr, trpt.mathstotal1, trpt.mathsgrade1, trpt.matTotal,
                trpt.matGr, trpt.sciencetotal1, trpt.sciencegrade1, trpt.sciTotal, trpt.sciGr,
                trpt.socstudtotal1, trpt.socstudgrade1, trpt.socsciTotal, trpt.socsciGr, trpt.arttotal1,
                trpt.artgrade1, trpt.arttotal, trpt.artgrade, trpt.wetotal1, trpt.wegrade1,
                trpt.wetotal, trpt.wegrade, trpt.pttotal1, trpt.ptgrade1, trpt.pttotal, trpt.ptgrade,
                trpt.total, trpt.percentage, trpt.grade, trpt.remark, attendance);
            }

            string schoolname = "", year = "", teachername = string.Empty;
            year = GetAcademicYear();
            var schooldetails = _context.SchoolUdis.Where(s => s.isactive == true &&
                                s.academicyear == GetAcademicYear() && s.std == model.Standard)
                                .FirstOrDefault();
            if (schooldetails != null)
            {
                schoolname = schooldetails.schoolname;
            }
            var teacherdetails = _context.TeacherDetails.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                 && t.std == standard && t.div == div).FirstOrDefault();
            if (teacherdetails != null)
            {
                teachername = teacherdetails.teachername;
            }
            if (_Std8Teacherds != null && _Std8Teacherds.Tables.Count > 0 && _Std8Teacherds.Tables[0].Rows.Count > 0)
                return _marksheetReportService.GetTeacerReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Marksheet_Teacher_Std6_7_Final, _Std8Teacherds.Tables[0], schoolname, year, teachername);
            return Report_Messages.NoData;
        }

        public string StdVIIIReexamTeacherReport(ResultReportViewModel model, string standard, string div)
        {
            var _context = GetContext();
            Std8TeacherFinal _Std8Teacherds = new Std8TeacherFinal();
            var subjects = new List<SubjectModel>();
            var attendances = _context.MarksheetAttendances.Where(a => a.academicyear == GetAcademicYear()
                              && a.std == model.Standard && a.div == model.Division);
            var examSubjects = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                               && s.std == model.Standard && s.examname == model.Exam);
            if (examSubjects.Any())
            {
                foreach (var examSubject in examSubjects)
                {
                    var subject = _context.Subjects.Where(s => s.isactive == true && s.acamdeicyear == GetAcademicYear()
                                   && s.id == examSubject.subject).FirstOrDefault();
                    if (subject != null && !subjects.Contains(subject))
                    {
                        subjects.Add(subject);
                    }
                }
            }

            var students = GetStudents(model.Standard, model.Division);
            var exam = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                                               && e.examname == ResultExamLookup.Regular).FirstOrDefault();

            foreach (var student in students)
            {
                var trpt = new TeacherReportModel();
                trpt.rollno = student.rollno;
                trpt.grno = student.grno;
                trpt.studentname = student.fullname;
                trpt.std = student.std;
                trpt.div = student.div;

                
                foreach (var subject in subjects)
                {
                    if (exam != null)
                    {
                        var examMarkEntry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                        && s.student == student.Id && s.exam == exam.id  && s.examsubject == subject.id).FirstOrDefault();

                        var reExamMarkEntry = _context.StudentReexamMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                        && s.student == student.Id && s.exam == exam.id && s.examsubject == subject.id).FirstOrDefault();

                        if (reExamMarkEntry != null)
                        {
                            if (subject.subject.Equals(ResultSubjectLookup.eng))
                            {
                                trpt.engW = reExamMarkEntry.summativewriteen;
                                trpt.engO = reExamMarkEntry.summativeoral;
                                trpt.engTotal = reExamMarkEntry.grandtotal;
                                // gracemark 
                                var gramcemarkentry = _context.GraceMarks.Where(g => g.isactive == true && g.academicyear == GetAcademicYear()
                                                      && g.student == student.Id && g.subjectname == subject.id && g.examname == model.Exam)
                                                      .FirstOrDefault();
                                if (gramcemarkentry != null)
                                    trpt.engGr = gramcemarkentry.gracemrk;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.mar))
                            {
                                trpt.marW = reExamMarkEntry.summativewriteen;
                                trpt.marO = reExamMarkEntry.summativeoral;
                                trpt.marTotal = reExamMarkEntry.grandtotal;
                                // gracemark 
                                var gramcemarkentry = _context.GraceMarks.Where(g => g.isactive == true && g.academicyear == GetAcademicYear()
                                                      && g.student == student.Id && g.subjectname == subject.id && g.examname == model.Exam)
                                                      .FirstOrDefault();
                                if (gramcemarkentry != null)
                                    trpt.marGr = gramcemarkentry.gracemrk;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.hindi))
                            {
                                trpt.hinW = reExamMarkEntry.summativewriteen;
                                trpt.hinO = reExamMarkEntry.summativeoral;
                                trpt.hinTotal = reExamMarkEntry.grandtotal;
                                // gracemark 
                                var gramcemarkentry = _context.GraceMarks.Where(g => g.isactive == true && g.academicyear == GetAcademicYear()
                                                      && g.student == student.Id && g.subjectname == subject.id && g.examname == model.Exam)
                                                      .FirstOrDefault();
                                if (gramcemarkentry != null)
                                    trpt.hinGr = gramcemarkentry.gracemrk;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.sanskrit))
                            {
                                trpt.hinsansW = reExamMarkEntry.summativewriteen;
                                trpt.hinsansO = reExamMarkEntry.summativeoral;
                                trpt.hinsansTotal = reExamMarkEntry.grandtotal;
                                // gracemark 
                                var gramcemarkentry = _context.GraceMarks.Where(g => g.isactive == true && g.academicyear == GetAcademicYear()
                                                      && g.student == student.Id && g.subjectname == subject.id && g.examname == model.Exam)
                                                      .FirstOrDefault();
                                if (gramcemarkentry != null)
                                    trpt.hinsansGr = gramcemarkentry.gracemrk;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.maths))
                            {
                                trpt.matW = reExamMarkEntry.summativewriteen;
                                trpt.matO = reExamMarkEntry.summativeoral;
                                trpt.matTotal = reExamMarkEntry.grandtotal;
                                // gracemark 
                                var gramcemarkentry = _context.GraceMarks.Where(g => g.isactive == true && g.academicyear == GetAcademicYear()
                                                      && g.student == student.Id && g.subjectname == subject.id && g.examname == model.Exam)
                                                      .FirstOrDefault();
                                if (gramcemarkentry != null)
                                    trpt.matGr = gramcemarkentry.gracemrk;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.sci))
                            {
                                trpt.sciW = reExamMarkEntry.summativewriteen;
                                trpt.sciO = reExamMarkEntry.summativeoral;
                                trpt.sciTotal = reExamMarkEntry.grandtotal;
                                // gracemark 
                                var gramcemarkentry = _context.GraceMarks.Where(g => g.isactive == true && g.academicyear == GetAcademicYear()
                                                      && g.student == student.Id && g.subjectname == subject.id && g.examname == model.Exam)
                                                      .FirstOrDefault();
                                if (gramcemarkentry != null)
                                    trpt.sciGr = gramcemarkentry.gracemrk;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.socstudy))
                            {
                                trpt.socsciW = reExamMarkEntry.summativewriteen;
                                trpt.socsciO = reExamMarkEntry.summativeoral;
                                trpt.socsciTotal = reExamMarkEntry.grandtotal;
                                // gracemark 
                                var gramcemarkentry = _context.GraceMarks.Where(g => g.isactive == true && g.academicyear == GetAcademicYear()
                                                      && g.student == student.Id && g.subjectname == subject.id && g.examname == model.Exam)
                                                      .FirstOrDefault();
                                if (gramcemarkentry != null)
                                    trpt.socsciGr = gramcemarkentry.gracemrk;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.art))
                            {
                                trpt.artgrade = reExamMarkEntry.grade;
                                trpt.arttotal = reExamMarkEntry.grandtotal;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.we))
                            {
                                trpt.wegrade = reExamMarkEntry.grade;
                                trpt.wetotal = reExamMarkEntry.grandtotal;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.pt))
                            {
                                trpt.ptgrade = reExamMarkEntry.grade;
                                trpt.pttotal = reExamMarkEntry.grandtotal;
                            }
                        }
                        else
                        {
                            if (subject.subject.Equals(ResultSubjectLookup.eng))
                            {
                                trpt.engW = examMarkEntry.summativewriteen;
                                trpt.engO = examMarkEntry.summativeoral;
                                trpt.engTotal = examMarkEntry.grandtotal;
                                // gracemark 
                                var gramcemarkentry = _context.GraceMarks.Where(g => g.isactive == true && g.academicyear == GetAcademicYear()
                                                      && g.student == student.Id && g.subjectname == subject.id && g.examname == model.Exam)
                                                      .FirstOrDefault();
                                if (gramcemarkentry != null)
                                    trpt.engGr = gramcemarkentry.gracemrk;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.mar))
                            {
                                trpt.marW = examMarkEntry.summativewriteen;
                                trpt.marO = examMarkEntry.summativeoral;
                                trpt.marTotal = examMarkEntry.grandtotal;
                                // gracemark 
                                var gramcemarkentry = _context.GraceMarks.Where(g => g.isactive == true && g.academicyear == GetAcademicYear()
                                                      && g.student == student.Id && g.subjectname == subject.id && g.examname == model.Exam)
                                                      .FirstOrDefault();
                                if (gramcemarkentry != null)
                                    trpt.marGr = gramcemarkentry.gracemrk;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.hindi))
                            {
                                trpt.hinW = examMarkEntry.summativewriteen;
                                trpt.hinO = examMarkEntry.summativeoral;
                                trpt.hinTotal = examMarkEntry.grandtotal;
                                // gracemark 
                                var gramcemarkentry = _context.GraceMarks.Where(g => g.isactive == true && g.academicyear == GetAcademicYear()
                                                      && g.student == student.Id && g.subjectname == subject.id && g.examname == model.Exam)
                                                      .FirstOrDefault();
                                if (gramcemarkentry != null)
                                    trpt.hinGr = gramcemarkentry.gracemrk;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.sanskrit))
                            {
                                trpt.hinsansW = examMarkEntry.summativewriteen;
                                trpt.hinsansO = examMarkEntry.summativeoral;
                                trpt.hinsansTotal = examMarkEntry.grandtotal;
                                // gracemark 
                                var gramcemarkentry = _context.GraceMarks.Where(g => g.isactive == true && g.academicyear == GetAcademicYear()
                                                      && g.student == student.Id && g.subjectname == subject.id && g.examname == model.Exam)
                                                      .FirstOrDefault();
                                if (gramcemarkentry != null)
                                    trpt.hinsansGr = gramcemarkentry.gracemrk;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.maths))
                            {
                                trpt.matW = examMarkEntry.summativewriteen;
                                trpt.matO = examMarkEntry.summativeoral;
                                trpt.matTotal = examMarkEntry.grandtotal;
                                // gracemark 
                                var gramcemarkentry = _context.GraceMarks.Where(g => g.isactive == true && g.academicyear == GetAcademicYear()
                                                      && g.student == student.Id && g.subjectname == subject.id && g.examname == model.Exam)
                                                      .FirstOrDefault();
                                if (gramcemarkentry != null)
                                    trpt.matGr = gramcemarkentry.gracemrk;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.sci))
                            {
                                trpt.sciW = examMarkEntry.summativewriteen;
                                trpt.sciO = examMarkEntry.summativeoral;
                                trpt.sciTotal = examMarkEntry.grandtotal;
                                // gracemark 
                                var gramcemarkentry = _context.GraceMarks.Where(g => g.isactive == true && g.academicyear == GetAcademicYear()
                                                      && g.student == student.Id && g.subjectname == subject.id && g.examname == model.Exam)
                                                      .FirstOrDefault();
                                if (gramcemarkentry != null)
                                    trpt.sciGr = gramcemarkentry.gracemrk;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.socstudy))
                            {
                                trpt.socsciW = examMarkEntry.summativewriteen;
                                trpt.socsciO = examMarkEntry.summativeoral;
                                trpt.socsciTotal = examMarkEntry.grandtotal;
                                // gracemark 
                                var gramcemarkentry = _context.GraceMarks.Where(g => g.isactive == true && g.academicyear == GetAcademicYear()
                                                      && g.student == student.Id && g.subjectname == subject.id && g.examname == model.Exam)
                                                      .FirstOrDefault();
                                if (gramcemarkentry != null)
                                    trpt.socsciGr = gramcemarkentry.gracemrk;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.art))
                            {
                                trpt.artgrade = examMarkEntry.grade;
                                trpt.arttotal = examMarkEntry.grandtotal;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.we))
                            {
                                trpt.wegrade = examMarkEntry.grade;
                                trpt.wetotal = examMarkEntry.grandtotal;
                            }
                            else if (subject.subject.Equals(ResultSubjectLookup.pt))
                            {
                                trpt.ptgrade = examMarkEntry.grade;
                                trpt.pttotal = examMarkEntry.grandtotal;
                            }
                        }
                    }
                }

                //calculate total
                trpt.total = "0";
                if (!string.IsNullOrEmpty(trpt.engTotal) && trpt.engTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.engTotal)).ToString();
                }
                else
                {
                    trpt.engTotal = "0";
                }

                if (!string.IsNullOrEmpty(trpt.marTotal) && trpt.marTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.marTotal)).ToString();
                }
                else
                {
                    trpt.marTotal = "0";
                }

                if (!string.IsNullOrEmpty(trpt.hinTotal) && trpt.hinTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.hinTotal)).ToString();
                }
                else
                {
                    trpt.hinTotal = "0";
                }

                if (!string.IsNullOrEmpty(trpt.hinsansTotal))
                {
                    if (trpt.hinsansTotal.All(char.IsDigit))
                    {
                        trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.hinsansTotal)).ToString();
                    }
                    else
                    {
                        trpt.hinsansTotal = "0";
                    }
                }
                else
                {
                    trpt.hinsansTotal = "0";
                }

                if (!string.IsNullOrEmpty(trpt.matTotal) && trpt.matTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.matTotal)).ToString();
                }
                else
                {
                    trpt.matTotal = "0";
                }

                if (!string.IsNullOrEmpty(trpt.sciTotal) && trpt.sciTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.sciTotal)).ToString();
                }
                else
                {
                    trpt.sciTotal = "0";
                }

                if (!string.IsNullOrEmpty(trpt.socsciTotal) && trpt.socsciTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.socsciTotal)).ToString();
                }
                else
                {
                    trpt.socsciTotal = "0";
                }

                //grace total
                if (!string.IsNullOrEmpty(trpt.engGr) && trpt.engGr.All(char.IsDigit))
                {
                    trpt.grace_total = (Convert.ToInt32(trpt.grace_total) + Convert.ToInt32(trpt.engGr)).ToString();
                }
                if (!string.IsNullOrEmpty(trpt.marGr) && trpt.marGr.All(char.IsDigit))
                {
                    trpt.grace_total = (Convert.ToInt32(trpt.grace_total) + Convert.ToInt32(trpt.marGr)).ToString();
                }
                if (!string.IsNullOrEmpty(trpt.hinGr) && trpt.hinGr.All(char.IsDigit))
                {
                    trpt.grace_total = (Convert.ToInt32(trpt.grace_total) + Convert.ToInt32(trpt.hinGr)).ToString();
                }
                if (!string.IsNullOrEmpty(trpt.hinsansGr) && trpt.hinsansGr.All(char.IsDigit))
                {
                    trpt.grace_total = (Convert.ToInt32(trpt.grace_total) + Convert.ToInt32(trpt.hinsansGr)).ToString();
                }
                if (!string.IsNullOrEmpty(trpt.matGr) && trpt.matGr.All(char.IsDigit))
                {
                    trpt.grace_total = (Convert.ToInt32(trpt.grace_total) + Convert.ToInt32(trpt.matGr)).ToString();
                }
                if (!string.IsNullOrEmpty(trpt.sciGr) && trpt.sciGr.All(char.IsDigit))
                {
                    trpt.grace_total = (Convert.ToInt32(trpt.grace_total) + Convert.ToInt32(trpt.sciGr)).ToString();
                }
                if (!string.IsNullOrEmpty(trpt.socsciGr) && trpt.socsciGr.All(char.IsDigit))
                {
                    trpt.grace_total = (Convert.ToInt32(trpt.grace_total) + Convert.ToInt32(trpt.socsciGr)).ToString();
                }

                trpt.percentage = (((Convert.ToDouble(trpt.total) + Convert.ToDouble(trpt.grace_total)) * 100) / 360).ToString("0.00");
                var grow = attendances.Where(a => a.student == student.Id).FirstOrDefault();
                if (grow != null && !string.IsNullOrEmpty(grow.grandtotal))
                    trpt.att = grow.grandtotal;

                trpt.engGr = trpt.engGr == "0" ? " " : trpt.engGr;
                trpt.marGr = trpt.marGr == "0" ? " " : trpt.marGr;
                trpt.hinGr = trpt.hinGr == "0" ? " " : trpt.hinGr;
                trpt.hinsansGr = trpt.hinsansGr == "0" ? " " : trpt.hinsansGr;
                trpt.matGr = trpt.matGr == "0" ? " " : trpt.matGr;
                trpt.sciGr = trpt.sciGr == "0" ? " " : trpt.sciGr;
                trpt.socsciGr = trpt.socsciGr == "0" ? " " : trpt.socsciGr;
                trpt.grace_total = trpt.grace_total == "0" ? " " : trpt.grace_total;
                _Std8Teacherds.Tables["teachertable8_new"].Rows.Add(trpt.rollno, trpt.grno, trpt.studentname,
                trpt.std, trpt.div, trpt.engW, trpt.engO, trpt.engGr, trpt.engTotal, trpt.marW, trpt.marO,
                trpt.marGr, trpt.marTotal, trpt.hinW, trpt.hinO, trpt.hinGr, trpt.hinTotal, trpt.hinsansW,
                trpt.hinsansO, trpt.hinsansGr, trpt.hinsansTotal, trpt.matW, trpt.matO, trpt.matGr,
                trpt.matTotal, trpt.sciW, trpt.sciO, trpt.sciGr, trpt.sciTotal, trpt.socsciW, trpt.socsciO,
                trpt.socsciGr, trpt.socsciTotal, trpt.arttotal, trpt.artgrade, trpt.wetotal, trpt.wegrade,
                trpt.pttotal, trpt.ptgrade, trpt.total, trpt.percentage, trpt.grade, trpt.remark, trpt.att,
                trpt.grace_total);
            }

            string schoolname = "", year = "", teachername = string.Empty;
            year = GetAcademicYear();
            var schooldetails = _context.Schools.FirstOrDefault();
            if (schooldetails != null)
            {
                schoolname = schooldetails.schoolname;
            }
            var teacherdetails = _context.TeacherDetails.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                 && t.std == standard && t.div == div).FirstOrDefault();
            if (teacherdetails != null)
            {
                teachername = teacherdetails.teachername;
            }
            if (_Std8Teacherds != null && _Std8Teacherds.Tables.Count > 1 && _Std8Teacherds.Tables[1].Rows.Count > 0)
                return _marksheetReportService.GetReexamVTeacerReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Marksheet_ReExamVIIITeacherReport, _Std8Teacherds.Tables[1], schoolname, year, teachername);
            return Report_Messages.NoData;
        }

        public string TeacherReportStd8(ResultReportViewModel model, string standard, string div)
        {
            var _context = GetContext();
            Std8TeacherFinal _Std8Teacherds = new Std8TeacherFinal();
            var subjects = new List<SubjectModel>();
            var attendances = _context.MarksheetAttendances.Where(a => a.academicyear == GetAcademicYear()
                              && a.std == model.Standard && a.div == model.Division);
            var examSubjects = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                               && s.std == model.Standard && s.examname == model.Exam);
            if (examSubjects.Any())
            {
                foreach (var examSubject in examSubjects)
                {
                    var subject = _context.Subjects.Where(s => s.isactive == true && s.acamdeicyear == GetAcademicYear()
                                   && s.id == examSubject.subject).FirstOrDefault();
                    if (subject != null && !subjects.Contains(subject))
                    {
                        subjects.Add(subject);
                    }
                }
            }

            var students = GetStudents(model.Standard, model.Division);
            var exam = _context.Exams.Where(s => s.id == model.Exam).FirstOrDefault();
            foreach (var student in students)
            {
                var trpt = new TeacherReportModel();
                trpt.rollno = student.rollno;
                trpt.grno = student.grno;
                trpt.studentname = student.fullname;
                trpt.std = student.std;
                trpt.div = student.div;

                foreach (var subject in subjects)
                {
                    var examMarkEntry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.student == student.Id && s.exam == model.Exam && s.examsubject == subject.id).FirstOrDefault();

                    if (examMarkEntry != null)
                    {
                        if (subject.subject.Equals(ResultSubjectLookup.eng))
                        {
                            trpt.engW = examMarkEntry.summativewriteen;
                            trpt.engO = examMarkEntry.summativeoral;
                            trpt.engTotal = examMarkEntry.grandtotal;
                            // gracemark 
                            var gramcemarkentry = _context.GraceMarks.Where(g => g.isactive == true && g.academicyear == GetAcademicYear()
                                                  && g.student == student.Id && g.subjectname == subject.id && g.examname == model.Exam)
                                                  .FirstOrDefault();
                            if (gramcemarkentry != null)
                                trpt.engGr = gramcemarkentry.gracemrk;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.mar))
                        {
                            trpt.marW = examMarkEntry.summativewriteen;
                            trpt.marO = examMarkEntry.summativeoral;
                            trpt.marTotal = examMarkEntry.grandtotal;
                            // gracemark 
                            var gramcemarkentry = _context.GraceMarks.Where(g => g.isactive == true && g.academicyear == GetAcademicYear()
                                                  && g.student == student.Id && g.subjectname == subject.id && g.examname == model.Exam)
                                                  .FirstOrDefault();
                            if (gramcemarkentry != null)
                                trpt.marGr = gramcemarkentry.gracemrk;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.hindi))
                        {
                            trpt.hinW = examMarkEntry.summativewriteen;
                            trpt.hinO = examMarkEntry.summativeoral;
                            trpt.hinTotal = examMarkEntry.grandtotal;
                            // gracemark 
                            var gramcemarkentry = _context.GraceMarks.Where(g => g.isactive == true && g.academicyear == GetAcademicYear()
                                                  && g.student == student.Id && g.subjectname == subject.id && g.examname == model.Exam)
                                                  .FirstOrDefault();
                            if (gramcemarkentry != null)
                                trpt.hinGr = gramcemarkentry.gracemrk;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.sanskrit))
                        {
                            trpt.hinsansW = examMarkEntry.summativewriteen;
                            trpt.hinsansO = examMarkEntry.summativeoral;
                            trpt.hinsansTotal = examMarkEntry.grandtotal;
                            // gracemark 
                            var gramcemarkentry = _context.GraceMarks.Where(g => g.isactive == true && g.academicyear == GetAcademicYear()
                                                  && g.student == student.Id && g.subjectname == subject.id && g.examname == model.Exam)
                                                  .FirstOrDefault();
                            if (gramcemarkentry != null)
                                trpt.hinsansGr = gramcemarkentry.gracemrk;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.maths))
                        {
                            trpt.matW = examMarkEntry.summativewriteen;
                            trpt.matO = examMarkEntry.summativeoral;
                            trpt.matTotal = examMarkEntry.grandtotal;
                            // gracemark 
                            var gramcemarkentry = _context.GraceMarks.Where(g => g.isactive == true && g.academicyear == GetAcademicYear()
                                                  && g.student == student.Id && g.subjectname == subject.id && g.examname == model.Exam)
                                                  .FirstOrDefault();
                            if (gramcemarkentry != null)
                                trpt.matGr = gramcemarkentry.gracemrk;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.sci))
                        {
                            trpt.sciW = examMarkEntry.summativewriteen;
                            trpt.sciO = examMarkEntry.summativeoral;
                            trpt.sciTotal = examMarkEntry.grandtotal;
                            // gracemark 
                            var gramcemarkentry = _context.GraceMarks.Where(g => g.isactive == true && g.academicyear == GetAcademicYear()
                                                  && g.student == student.Id && g.subjectname == subject.id && g.examname == model.Exam)
                                                  .FirstOrDefault();
                            if (gramcemarkentry != null)
                                trpt.sciGr = gramcemarkentry.gracemrk;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.socstudy))
                        {
                            trpt.socsciW = examMarkEntry.summativewriteen;
                            trpt.socsciO = examMarkEntry.summativeoral;
                            trpt.socsciTotal = examMarkEntry.grandtotal;
                            // gracemark 
                            var gramcemarkentry = _context.GraceMarks.Where(g => g.isactive == true && g.academicyear == GetAcademicYear()
                                                  && g.student == student.Id && g.subjectname == subject.id && g.examname == model.Exam)
                                                  .FirstOrDefault();
                            if (gramcemarkentry != null)
                                trpt.socsciGr = gramcemarkentry.gracemrk;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.art))
                        {
                            trpt.artgrade = examMarkEntry.grade;
                            trpt.arttotal = examMarkEntry.grandtotal;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.we))
                        {
                            trpt.wegrade = examMarkEntry.grade;
                            trpt.wetotal = examMarkEntry.grandtotal;
                        }
                        else if (subject.subject.Equals(ResultSubjectLookup.pt))
                        {
                            trpt.ptgrade = examMarkEntry.grade;
                            trpt.pttotal = examMarkEntry.grandtotal;
                        }
                    }
                }

                //calculate total
                trpt.total = "0";
                if (!string.IsNullOrEmpty(trpt.engTotal) && trpt.engTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.engTotal)).ToString();
                }
                else
                {
                    trpt.engTotal = "0";
                }

                if (!string.IsNullOrEmpty(trpt.marTotal) && trpt.marTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.marTotal)).ToString();
                }
                else
                {
                    trpt.marTotal = "0";
                }

                if (!string.IsNullOrEmpty(trpt.hinTotal) && trpt.hinTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.hinTotal)).ToString();
                }
                else
                {
                    trpt.hinTotal = "0";
                }

                if (!string.IsNullOrEmpty(trpt.hinsansTotal))
                {
                    if (trpt.hinsansTotal.All(char.IsDigit))
                    {
                        trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.hinsansTotal)).ToString();
                    }
                    else
                    {
                        trpt.hinsansTotal = "0";
                    }
                }
                else
                {
                    trpt.hinsansTotal = "0";
                }

                if (!string.IsNullOrEmpty(trpt.matTotal) && trpt.matTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.matTotal)).ToString();
                }
                else
                {
                    trpt.matTotal = "0";
                }

                if (!string.IsNullOrEmpty(trpt.sciTotal) && trpt.sciTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.sciTotal)).ToString();
                }
                else
                {
                    trpt.sciTotal = "0";
                }

                if (!string.IsNullOrEmpty(trpt.socsciTotal) && trpt.socsciTotal.All(char.IsDigit))
                {
                    trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.socsciTotal)).ToString();
                }
                else
                {
                    trpt.socsciTotal = "0";
                }

                //grace total
                if (!string.IsNullOrEmpty(trpt.engGr) && trpt.engGr.All(char.IsDigit))
                {
                    trpt.grace_total = (Convert.ToInt32(trpt.grace_total) + Convert.ToInt32(trpt.engGr)).ToString();
                }
                if (!string.IsNullOrEmpty(trpt.marGr) && trpt.marGr.All(char.IsDigit))
                {
                    trpt.grace_total = (Convert.ToInt32(trpt.grace_total) + Convert.ToInt32(trpt.marGr)).ToString();
                }
                if (!string.IsNullOrEmpty(trpt.hinGr) && trpt.hinGr.All(char.IsDigit))
                {
                    trpt.grace_total = (Convert.ToInt32(trpt.grace_total) + Convert.ToInt32(trpt.hinGr)).ToString();
                }
                if (!string.IsNullOrEmpty(trpt.hinsansGr) && trpt.hinsansGr.All(char.IsDigit))
                {
                    trpt.grace_total = (Convert.ToInt32(trpt.grace_total) + Convert.ToInt32(trpt.hinsansGr)).ToString();
                }
                if (!string.IsNullOrEmpty(trpt.matGr) && trpt.matGr.All(char.IsDigit))
                {
                    trpt.grace_total = (Convert.ToInt32(trpt.grace_total) + Convert.ToInt32(trpt.matGr)).ToString();
                }
                if (!string.IsNullOrEmpty(trpt.sciGr) && trpt.sciGr.All(char.IsDigit))
                {
                    trpt.grace_total = (Convert.ToInt32(trpt.grace_total) + Convert.ToInt32(trpt.sciGr)).ToString();
                }
                if (!string.IsNullOrEmpty(trpt.socsciGr) && trpt.socsciGr.All(char.IsDigit))
                {
                    trpt.grace_total = (Convert.ToInt32(trpt.grace_total) + Convert.ToInt32(trpt.socsciGr)).ToString();
                }

                trpt.percentage = (((Convert.ToDouble(trpt.total) + Convert.ToDouble(trpt.grace_total)) * 100) / 360).ToString("0.00");
                var grow = attendances.Where(a => a.student == student.Id).FirstOrDefault();
                if (grow != null && !string.IsNullOrEmpty(grow.grandtotal))
                    trpt.att = grow.grandtotal;

                trpt.engGr = trpt.engGr == "0" ? " " : trpt.engGr;
                trpt.marGr = trpt.marGr == "0" ? " " : trpt.marGr;
                trpt.hinGr = trpt.hinGr == "0" ? " " : trpt.hinGr;
                trpt.hinsansGr = trpt.hinsansGr == "0" ? " " : trpt.hinsansGr;
                trpt.matGr = trpt.matGr == "0" ? " " : trpt.matGr;
                trpt.sciGr = trpt.sciGr == "0" ? " " : trpt.sciGr;
                trpt.socsciGr = trpt.socsciGr == "0" ? " " : trpt.socsciGr;
                trpt.grace_total = trpt.grace_total == "0" ? " " : trpt.grace_total;
                _Std8Teacherds.Tables["teachertable8_new"].Rows.Add(trpt.rollno, trpt.grno, trpt.studentname,
                trpt.std, trpt.div, trpt.engW, trpt.engO, trpt.engGr, trpt.engTotal, trpt.marW, trpt.marO,
                trpt.marGr, trpt.marTotal, trpt.hinW, trpt.hinO, trpt.hinGr, trpt.hinTotal, trpt.hinsansW,
                trpt.hinsansO, trpt.hinsansGr, trpt.hinsansTotal, trpt.matW, trpt.matO, trpt.matGr,
                trpt.matTotal, trpt.sciW, trpt.sciO, trpt.sciGr, trpt.sciTotal, trpt.socsciW, trpt.socsciO,
                trpt.socsciGr, trpt.socsciTotal, trpt.arttotal, trpt.artgrade, trpt.wetotal, trpt.wegrade,
                trpt.pttotal, trpt.ptgrade, trpt.total, trpt.percentage, trpt.grade, trpt.remark, trpt.att,
                trpt.grace_total);
            }

            string schoolname = "", year = "", teachername = string.Empty;
            year = GetAcademicYear();
            var schooldetails = _context.Schools.FirstOrDefault();
            if (schooldetails != null)
            {
                schoolname = schooldetails.schoolname;
            }
            var teacherdetails = _context.TeacherDetails.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                 && t.std == standard && t.div == div).FirstOrDefault();
            if (teacherdetails != null)
            {
                teachername = teacherdetails.teachername;
            }
            if (_Std8Teacherds != null && _Std8Teacherds.Tables.Count > 1 && _Std8Teacherds.Tables[1].Rows.Count > 0)
                return _marksheetReportService.GetTeacerReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Marksheet_Teacher_Std8, _Std8Teacherds.Tables[1], schoolname, year, teachername);
            return Report_Messages.NoData;
        }

        public string GetEGradeReportStd8(ResultReportViewModel model, string standard, string div, string examname)
        {
            var _context = GetContext();

            EGradeds _Egradeds = new EGradeds();
            var gradedsubj = 0;

            var gradebasedSubject = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.std == model.Standard && s.examname == model.Exam).FirstOrDefault();

            if (gradedsubj != null)
                gradedsubj = gradebasedSubject.id;

            var marks = new List<StudentMarksheetModel>();

            if (gradedsubj > 0)
            {
                marks = _context.StudentMarksheets.Where(sm => sm.isactive == true && sm.academicyear == GetAcademicYear()
                && sm.exam == model.Exam && sm.examsubject != gradedsubj && sm.grandtotal != "Ab" &&
                Convert.ToInt16(sm.grandtotal) < 41).ToList();
            }
            else
            {
                marks = _context.StudentMarksheets.Where(sm => sm.isactive == true && sm.academicyear == GetAcademicYear()
                && sm.exam == model.Exam && sm.grandtotal != "Ab" &&
                Convert.ToInt16(sm.grandtotal) < 41).ToList();
            }

            if (marks != null && marks.Count > 0)
            {
                foreach (var mark in marks)
                {
                    var studentDetails = _context.Students.Where(s => s.Id == mark.student).FirstOrDefault();
                    var _egrade = new EGradeModel();
                    if (studentDetails != null)
                    {
                        _egrade.rollno = studentDetails.rollno;
                        _egrade.grno = studentDetails.grno;
                        _egrade.studentname = studentDetails.fullname;
                        _egrade.std = studentDetails.std;
                        _egrade.div = studentDetails.div;
                    }
                    var subject = _context.Subjects.Where(s => s.id == mark.examsubject).FirstOrDefault();
                    if (subject != null)
                        _egrade.subject = subject.subject;
                    _egrade.examname = examname;
                    _egrade.formative = mark.formativetotal;
                    _egrade.summative = mark.summativetotal;
                    _egrade.Totalmarks = mark.grandtotal;
                    if (_egrade.subject.Equals(ResultSubjectLookup.sanskrit))
                    {
                        var sankrittotal = Convert.ToInt32(mark.grandtotal);
                        if (sankrittotal > 0)
                        {
                            var rows = _Egradeds.Tables[0].AsEnumerable().Where(r => r.Field<string>("Subject") == ResultSubjectLookup.hindi.ToString() && r.Field<string>("grno") == _egrade.grno);
                            foreach (var row in rows.ToList())
                            {
                                row.Delete();
                            }
                            _Egradeds.Tables[0].Rows.Add(_egrade.rollno, _egrade.grno,
                            _egrade.studentname, _egrade.std, _egrade.div, _egrade.examname,
                            _egrade.subject, _egrade.formative, _egrade.summative,
                            _egrade.Totalmarks);
                        }
                        else if (sankrittotal == 0)
                        {
                        }
                    }
                    else if (_egrade.subject.Equals(ResultSubjectLookup.hindi))
                    {
                        var hinditotal = Convert.ToInt32(mark.grandtotal);
                        if (hinditotal > 0)
                        {
                            var rows = _Egradeds.Tables[0].AsEnumerable().Where(r => r.Field<string>("Subject") == ResultSubjectLookup.sanskrit.ToString() && r.Field<string>("grno") == _egrade.grno);
                            foreach (var row in rows.ToList())
                            {
                                row.Delete();
                            }
                            _Egradeds.Tables[0].Rows.Add(_egrade.rollno, _egrade.grno,
                            _egrade.studentname, _egrade.std, _egrade.div, _egrade.examname,
                            _egrade.subject, _egrade.formative, _egrade.summative,
                            _egrade.Totalmarks);
                        }
                        else if (hinditotal == 0)
                        {
                        }
                    }
                    else
                    {
                        _Egradeds.Tables[0].Rows.Add(_egrade.rollno, _egrade.grno,
                        _egrade.studentname, _egrade.std, _egrade.div, _egrade.examname,
                        _egrade.subject, _egrade.formative, _egrade.summative,
                        _egrade.Totalmarks);
                    }
                }
            }

            string schoolname = "", year = "", teachername = string.Empty;
            year = GetAcademicYear();
            var schooldetails = _context.Schools.FirstOrDefault();
            if (schooldetails != null)
            {
                schoolname = schooldetails.schoolname;
            }
            if (_Egradeds != null && _Egradeds.Tables.Count > 0 && _Egradeds.Tables[0].Rows.Count > 0)
                return _marksheetReportService.GetEGradeReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Marksheet_EGrade_STD8, _Egradeds.Tables[0], schoolname, year);
            return Report_Messages.NoData;
        }

        public string GetEGradeReportStd1_7(ResultReportViewModel model, string standard, string div, string examname)
        {
            var _context = GetContext();

            EGradeds _Egradeds = new EGradeds();
            var gradedsubj = 0;

            var gradebasedSubject = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.std == model.Standard && s.examname == model.Exam).FirstOrDefault();

            if (gradedsubj != null)
                gradedsubj = gradebasedSubject.id;

            var marks = new List<StudentMarksheetModel>();

            if (gradedsubj > 0)
            {
                marks = _context.StudentMarksheets.Where(sm => sm.isactive == true && sm.academicyear == GetAcademicYear()
                && sm.exam == model.Exam && sm.examsubject != gradedsubj && sm.grandtotal != "Ab" &&
                Convert.ToInt16(sm.grandtotal) < 41).ToList();
            }
            else
            {
                marks = _context.StudentMarksheets.Where(sm => sm.isactive == true && sm.academicyear == GetAcademicYear()
                && sm.exam == model.Exam && sm.grandtotal != "Ab" &&
                Convert.ToInt16(sm.grandtotal) < 41).ToList();
            }

            if (marks != null && marks.Count > 0)
            {
                foreach (var mark in marks)
                {
                    var studentDetails = _context.Students.Where(s => s.Id == mark.student).FirstOrDefault();
                    var _egrade = new EGradeModel();
                    if (studentDetails != null)
                    {
                        _egrade.rollno = studentDetails.rollno;
                        _egrade.grno = studentDetails.grno;
                        _egrade.studentname = studentDetails.fullname;
                        _egrade.std = studentDetails.std;
                        _egrade.div = studentDetails.div;
                    }
                    var subject = _context.Subjects.Where(s => s.id == mark.examsubject).FirstOrDefault();
                    if (subject != null)
                        _egrade.subject = subject.subject;
                    _egrade.examname = examname;
                    _egrade.formative = mark.formativetotal;
                    _egrade.summative = mark.summativetotal;
                    _egrade.Totalmarks = mark.grandtotal;
                    _Egradeds.Tables[0].Rows.Add(_egrade.rollno, _egrade.grno, _egrade.studentname,
                    _egrade.std, _egrade.div, _egrade.examname, _egrade.subject, _egrade.formative,
                    _egrade.summative, _egrade.Totalmarks);
                }
            }

            string schoolname = "", year = "", teachername = string.Empty;
            year = GetAcademicYear();
            var schooldetails = _context.Schools.FirstOrDefault();
            if (schooldetails != null)
            {
                schoolname = schooldetails.schoolname;
            }
            if (_Egradeds != null && _Egradeds.Tables.Count > 0 && _Egradeds.Tables[0].Rows.Count > 0)
                return _marksheetReportService.GetEGradeReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Marksheet_EGrade_STD_1To7, _Egradeds.Tables[0], schoolname, year);
            return Report_Messages.NoData;
        }

        public string GetSubjectReportStd1_7(ResultReportViewModel model, string standard, string div, string examname)
        {
            var _context = GetContext();
            Subject_Sheet _subjectDs = new Subject_Sheet();
            var students = GetStudents(model.Standard, model.Division);
            var subject = _context.Subjects.Where(s => s.id == model.Subject).FirstOrDefault();
            var subjectname = string.Empty;
            if (subject != null) subjectname = subject.subject;
            foreach (var student in students)
            {
                var trpt = new SubjectReportModel();
                trpt.Rollno = student.rollno;
                trpt.Grno = student.grno;
                trpt.studentname = student.fullname;
                trpt.mothername = student.mothername;

                var markEntries = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                && s.student == student.Id && s.exam == model.Exam && s.examsubject == model.Subject);

                if (markEntries.Any())
                {
                    foreach (var markEntry in markEntries)
                    {
                        if (!string.IsNullOrEmpty(markEntry.oral) && markEntry.oral.All(char.IsDigit))
                        {
                            trpt.orlwrk = Convert.ToInt32(markEntry.oral).ToString();

                            if (trpt.orlwrk == "0")
                                trpt.orlwrk = "-";
                        }
                        if (!string.IsNullOrEmpty(markEntry.practical) && markEntry.practical.All(char.IsDigit))
                        {
                            trpt.prect = Convert.ToInt32(markEntry.practical).ToString();
                            if (trpt.prect == "0")
                                trpt.prect = "-";
                        }
                        if (!string.IsNullOrEmpty(markEntry.activity) && markEntry.activity.All(char.IsDigit))
                        {
                            trpt.activity = Convert.ToInt32(markEntry.activity).ToString();

                            if (trpt.activity == "0")
                                trpt.activity = "-";
                        }
                        if (!string.IsNullOrEmpty(markEntry.project) && markEntry.project.All(char.IsDigit))
                        {
                            trpt.project = Convert.ToInt32(markEntry.project).ToString();
                            if (trpt.project == "0")
                                trpt.project = "-";
                        }
                        if (!string.IsNullOrEmpty(markEntry.unittest) && markEntry.unittest.All(char.IsDigit))
                        {
                            trpt.testob = Convert.ToInt32(markEntry.unittest).ToString();
                            if (trpt.testob == "0")
                                trpt.testob = "-";
                        }
                        if (!string.IsNullOrEmpty(markEntry.formativetotal) && markEntry.formativetotal.All(char.IsDigit))
                        {
                            trpt.TotalA = Convert.ToInt32(markEntry.formativetotal).ToString();
                            if (trpt.TotalA == "0")
                                trpt.TotalA = "-";
                        }
                        if (!string.IsNullOrEmpty(markEntry.summativewriteen) && markEntry.summativewriteen.All(char.IsDigit))
                        {
                            trpt.theory = Convert.ToInt32(markEntry.summativewriteen).ToString();

                            if (trpt.theory == "0")
                                trpt.theory = "-";
                        }
                        if (!string.IsNullOrEmpty(markEntry.summativeoral) && markEntry.summativeoral.All(char.IsDigit))
                        {
                            trpt.oral = Convert.ToInt32(markEntry.summativeoral).ToString();

                            if (trpt.oral == "0")
                                trpt.oral = "-";
                        }
                        if (!string.IsNullOrEmpty(markEntry.summativetotal) && markEntry.summativetotal.All(char.IsDigit))
                        {
                            trpt.TotalB = Convert.ToInt32(markEntry.summativetotal).ToString();

                            if (trpt.TotalB == "0")
                                trpt.TotalB = "-";
                        }
                        if (!string.IsNullOrEmpty(markEntry.grandtotal) && markEntry.grandtotal.All(char.IsDigit))
                        {
                            trpt.grandtotal = Convert.ToInt32(markEntry.grandtotal).ToString();

                            if (trpt.grandtotal == "0")
                                trpt.grandtotal = "-";
                        }
                        trpt.grade = markEntry.grade;
                    }
                    _subjectDs.Tables[0].Rows.Add(trpt.Rollno, trpt.Grno, trpt.studentname,
                    trpt.orlwrk, trpt.prect, trpt.activity, trpt.project, trpt.testob,
                    trpt.TotalA, trpt.theory, trpt.oral, trpt.TotalB, trpt.grandtotal,
                    trpt.grade);
                }
            }
            string schoolname = "", year = "", teachername = string.Empty;
            year = GetAcademicYear();
            var schooldetails = _context.Schools.FirstOrDefault();
            if (schooldetails != null)
            {
                schoolname = schooldetails.schoolname;
            }
            var teacherdetails = _context.TeacherDetails.Where(t => t.std == standard &&
                                t.div == div && t.academicyear == GetAcademicYear()).FirstOrDefault();
            if (teacherdetails != null)
                teachername = teacherdetails.teachername;

            if (_subjectDs != null && _subjectDs.Tables.Count > 0 && _subjectDs.Tables[0].Rows.Count > 0)
                return _marksheetReportService.GetSubjectReport(_configuration.GetSection("ReportsApi").Value
                + ApiLookup.Report_Marksheet_SubjectReport_STD_1To7, _subjectDs.Tables[0], schoolname,
                year, teachername, subjectname, standard, div, examname);
            return Report_Messages.NoData;
        }

        public string GetSubjectReportStd8(ResultReportViewModel model, string standard, string div, string examname)
        {
            var _context = GetContext();
            Subject_Sheet _subjectDs = new Subject_Sheet();
            var students = GetStudents(model.Standard, model.Division);
            var subject = _context.Subjects.Where(s => s.id == model.Subject).FirstOrDefault();
            var subjectname = string.Empty;
            if (subject != null) subjectname = subject.subject;
            foreach (var student in students)
            {
                var trpt = new SubjectReportModel();
                trpt.Rollno = student.rollno;
                trpt.Grno = student.grno;
                trpt.studentname = student.fullname;
                trpt.mothername = student.mothername;

                var markEntries = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                && s.student == student.Id && s.exam == model.Exam && s.examsubject == model.Subject);

                if (markEntries.Any())
                {
                    foreach (var markEntry in markEntries)
                    {
                        if (!string.IsNullOrEmpty(markEntry.oral) && markEntry.oral.All(char.IsDigit))
                        {
                            trpt.orlwrk = Convert.ToInt32(markEntry.oral).ToString();

                            if (trpt.orlwrk == "0")
                                trpt.orlwrk = "-";
                        }
                        if (!string.IsNullOrEmpty(markEntry.practical) && markEntry.practical.All(char.IsDigit))
                        {
                            trpt.prect = Convert.ToInt32(markEntry.practical).ToString();
                            if (trpt.prect == "0")
                                trpt.prect = "-";
                        }
                        if (!string.IsNullOrEmpty(markEntry.activity) && markEntry.activity.All(char.IsDigit))
                        {
                            trpt.activity = Convert.ToInt32(markEntry.activity).ToString();

                            if (trpt.activity == "0")
                                trpt.activity = "-";
                        }
                        if (!string.IsNullOrEmpty(markEntry.project) && markEntry.project.All(char.IsDigit))
                        {
                            trpt.project = Convert.ToInt32(markEntry.project).ToString();
                            if (trpt.project == "0")
                                trpt.project = "-";
                        }
                        if (!string.IsNullOrEmpty(markEntry.unittest) && markEntry.unittest.All(char.IsDigit))
                        {
                            trpt.testob = Convert.ToInt32(markEntry.unittest).ToString();
                            if (trpt.testob == "0")
                                trpt.testob = "-";
                        }
                        if (!string.IsNullOrEmpty(markEntry.formativetotal) && markEntry.formativetotal.All(char.IsDigit))
                        {
                            trpt.TotalA = Convert.ToInt32(markEntry.formativetotal).ToString();
                            if (trpt.TotalA == "0")
                                trpt.TotalA = "-";
                        }
                        if (!string.IsNullOrEmpty(markEntry.summativewriteen) && markEntry.summativewriteen.All(char.IsDigit))
                        {
                            trpt.theory = Convert.ToInt32(markEntry.summativewriteen).ToString();

                            if (trpt.theory == "0")
                                trpt.theory = "-";
                        }
                        if (!string.IsNullOrEmpty(markEntry.summativeoral) && markEntry.summativeoral.All(char.IsDigit))
                        {
                            trpt.oral = Convert.ToInt32(markEntry.summativeoral).ToString();

                            if (trpt.oral == "0")
                                trpt.oral = "-";
                        }
                        if (!string.IsNullOrEmpty(markEntry.summativetotal) && markEntry.summativetotal.All(char.IsDigit))
                        {
                            trpt.TotalB = Convert.ToInt32(markEntry.summativetotal).ToString();

                            if (trpt.TotalB == "0")
                                trpt.TotalB = "-";
                        }
                        if (!string.IsNullOrEmpty(markEntry.grandtotal) && markEntry.grandtotal.All(char.IsDigit))
                        {
                            trpt.grandtotal = Convert.ToInt32(markEntry.grandtotal).ToString();

                            if (trpt.grandtotal == "0")
                                trpt.grandtotal = "-";
                        }
                        trpt.grade = markEntry.grade;
                    }
                    _subjectDs.Tables[0].Rows.Add(trpt.Rollno, trpt.Grno, trpt.studentname,
                    trpt.orlwrk, trpt.prect, trpt.activity, trpt.project, trpt.testob,
                    trpt.TotalA, trpt.theory, trpt.oral, trpt.TotalB, trpt.grandtotal,
                    trpt.grade);
                }
            }
            string schoolname = "", year = "", teachername = string.Empty;
            year = GetAcademicYear();
            var schooldetails = _context.Schools.FirstOrDefault();
            if (schooldetails != null)
            {
                schoolname = schooldetails.schoolname;
            }
            var teacherdetails = _context.TeacherDetails.Where(t => t.std == standard &&
                                t.div == div && t.academicyear == GetAcademicYear()).FirstOrDefault();
            if (teacherdetails != null)
                teachername = teacherdetails.teachername;

            if (_subjectDs != null && _subjectDs.Tables.Count > 0 && _subjectDs.Tables[0].Rows.Count > 0)
                return _marksheetReportService.GetSubjectReport(_configuration.GetSection("ReportsApi").Value
                + ApiLookup.Report_Marksheet_SubjectReport_STD_1To7, _subjectDs.Tables[0], schoolname,
                year, teachername, subjectname, standard, div, examname);
            return Report_Messages.NoData;
        }

        public string GetSubjectReportStd9(ResultReportViewModel model, string standard, string div, string examname)
        {
            var _context = GetContext();
            Subject_Sheet _subjectDs = new Subject_Sheet();
            var students = GetStudents(model.Standard, model.Division);
            var subject = _context.Subjects.Where(s => s.id == model.Subject).FirstOrDefault();
            var subjectname = string.Empty;
            if (subject != null) subjectname = subject.subject;
            foreach (var student in students)
            {
                var trpt = new SubjectReportStd9Model();
                trpt.Rollno = student.rollno;
                trpt.Grno = student.grno;
                trpt.studentname = student.fullname;
                trpt.mothername = student.mothername;

                var semIExam = _context.Exams.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                               && s.std == model.Standard && s.examname == ResultExamLookup.SemesterI).FirstOrDefault();
                if (semIExam != null)
                {
                    var markEntries = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.student == student.Id && s.exam == semIExam.id && s.examsubject == model.Subject);
                    if (markEntries.Any())
                    {
                        foreach (var markEntry in markEntries)
                        {
                            trpt.sem1writ = markEntry.formativetotal;
                            trpt.sem1oral = markEntry.summativetotal;
                            trpt.sem1total = markEntry.grandtotal;
                        }
                    }
                }

                var semIIExam = _context.Exams.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                               && s.std == model.Standard && s.examname == ResultExamLookup.SemesterII).FirstOrDefault();
                if (semIIExam != null)
                {
                    var markEntries = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.student == student.Id && s.exam == semIIExam.id && s.examsubject == model.Subject);
                    if (markEntries.Any())
                    {
                        foreach (var markEntry in markEntries)
                        {
                            trpt.sem2writ = markEntry.formativetotal;
                            trpt.sem2oral = markEntry.summativetotal;
                            trpt.sem2total = markEntry.grandtotal;
                        }
                    }
                }

                if (!string.IsNullOrEmpty(trpt.sem1total) && trpt.sem1total.All(char.IsDigit))
                {
                    trpt.grandtotal = (Convert.ToInt32(trpt.grandtotal) + Convert.ToInt32(trpt.sem1total)).ToString();
                }
                if (!string.IsNullOrEmpty(trpt.sem2total) && trpt.sem2total.All(char.IsDigit))
                {
                    trpt.grandtotal = (Convert.ToInt32(trpt.grandtotal) + Convert.ToInt32(trpt.sem2total)).ToString();
                }
                trpt.average = (Convert.ToDouble(trpt.grandtotal) / 2).ToString("##");
                if (trpt.sem1writ == "0") { trpt.sem1writ = "-"; }
                if (trpt.sem1oral == "0") { trpt.sem1oral = "-"; }
                if (trpt.sem1total == "0") { trpt.sem1total = "-"; }
                if (trpt.sem2writ == "0") { trpt.sem2writ = "-"; }
                if (trpt.sem2oral == "0") { trpt.sem2oral = "-"; }
                if (trpt.sem2total == "0") { trpt.sem2total = "-"; }
                if (trpt.grandtotal == "0") { trpt.grandtotal = "-"; }
                if (string.IsNullOrEmpty(trpt.average)) { trpt.average = "-"; }
                _subjectDs.Tables[0].Rows.Add(trpt.Rollno, trpt.Grno, trpt.studentname,
                trpt.mothername, trpt.sem1writ, trpt.sem1oral, trpt.sem1total, trpt.sem2writ,
                trpt.sem2oral, trpt.sem2total, trpt.grandtotal, trpt.average);
            }
            string schoolname = "", year = "", teachername = string.Empty;
            year = GetAcademicYear();
            var schooldetails = _context.Schools.FirstOrDefault();
            if (schooldetails != null)
            {
                schoolname = schooldetails.schoolname;
            }
            var teacherdetails = _context.TeacherDetails.Where(t => t.std == standard &&
                                t.div == div && t.academicyear == GetAcademicYear()).FirstOrDefault();
            if (teacherdetails != null)
                teachername = teacherdetails.teachername;

            if (_subjectDs != null && _subjectDs.Tables.Count > 0 && _subjectDs.Tables[0].Rows.Count > 0)
                return _marksheetReportService.GetSubjectReport(_configuration.GetSection("ReportsApi").Value
                + ApiLookup.Report_Marksheet_SubjectReport_STD_9, _subjectDs.Tables[0], schoolname,
                year, teachername, subjectname, standard, div, examname);
            return Report_Messages.NoData;
        }

        public string GetSubjectReportStdXI(ResultReportViewModel model, string standard, string div, string examname)
        {
            var _context = GetContext();
            CollegeSubjDs _subjectDs = new CollegeSubjDs();
            var students = GetStudents(model.Standard, model.Division);
            var subject = _context.Subjects.Where(s => s.id == model.Subject).FirstOrDefault();
            var subjectname = string.Empty;
            if (subject != null) subjectname = subject.subject;
            foreach (var student in students)
            {
                var clgrp = new SubjectReportCollageModel();
                clgrp.std = student.std;
                clgrp.div = student.div;
                clgrp.rollno = student.rollno;
                clgrp.studentname = student.fullname;
                clgrp.grno = student.grno;
                clgrp.subjectname = subjectname;
                clgrp.total = "-";
                clgrp.average = "-";

                // UNIT I
                var UnitIExam = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear() &&
                            e.examname == ResultCollageExamLookup.u1 && e.std == model.Standard).FirstOrDefault();
                if (UnitIExam != null)
                {
                    var markEntry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.student == student.Id && s.exam == UnitIExam.id && s.examsubject == model.Subject).FirstOrDefault();
                    if (markEntry != null)
                    {
                        clgrp.u1 = markEntry.grandtotal;
                        clgrp.total = markEntry.grandtotal;
                        clgrp.average = markEntry.average;
                    }
                    else
                    {
                        clgrp.u1 = "-";
                    }
                }
                else
                {
                    clgrp.u1 = "-";
                }

                // UNIT II
                var UnitIIExam = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear() &&
                            e.examname == ResultCollageExamLookup.u2 && e.std == model.Standard).FirstOrDefault();
                if (UnitIIExam != null)
                {
                    var markEntry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.student == student.Id && s.exam == UnitIIExam.id && s.examsubject == model.Subject).FirstOrDefault();
                    if (markEntry != null)
                    {
                        clgrp.u2 = markEntry.grandtotal;
                    }
                    else
                    {
                        clgrp.u2 = "-";
                    }
                }
                else
                {
                    clgrp.u2 = "-";
                }

                // Semister I
                var SemIExam = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear() &&
                            e.examname == ResultCollageExamLookup.sem1 && e.std == model.Standard).FirstOrDefault();
                if (SemIExam != null)
                {
                    var markEntry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.student == student.Id && s.exam == SemIExam.id && s.examsubject == model.Subject).FirstOrDefault();
                    if (markEntry != null)
                    {
                        clgrp.s1 = markEntry.grandtotal;
                    }
                    else
                    {
                        clgrp.s1 = "-";
                    }
                }
                else
                {
                    clgrp.s1 = "-";
                }

                // Semister II
                var SemIIExam = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear() &&
                            e.examname == ResultCollageExamLookup.sem2 && e.std == model.Standard).FirstOrDefault();
                if (SemIIExam != null)
                {
                    var markEntry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.student == student.Id && s.exam == SemIIExam.id && s.examsubject == model.Subject).FirstOrDefault();
                    if (markEntry != null)
                    {
                        clgrp.s2_80 = markEntry.formativetotal;
                        clgrp.s2_20 = markEntry.summativetotal;
                    }
                    else
                    {
                        clgrp.s2_80 = "-";
                        clgrp.s2_20 = "-";
                    }
                }
                else
                {
                    clgrp.s2_80 = "-";
                    clgrp.s2_20 = "-";
                }

                _subjectDs.Tables["clgsubj1"].Rows.Add(clgrp.rollno, clgrp.studentname, clgrp.u1,
                clgrp.u2, clgrp.s1, clgrp.s2_80, clgrp.s2_20, clgrp.total, clgrp.average,
                clgrp.subjectname, clgrp.examname, clgrp.std, clgrp.div);
            }
            string schoolname = "", year = "", teachername = string.Empty, subjteacher = string.Empty;
            year = GetAcademicYear();
            var schooldetails = _context.Schools.FirstOrDefault();
            if (schooldetails != null)
            {
                schoolname = schooldetails.schoolname;
            }
            var teacherdetails = _context.TeacherDetails.Where(t => t.std == standard &&
                                t.div == div && t.academicyear == GetAcademicYear()).FirstOrDefault();
            if (teacherdetails != null)
                teachername = teacherdetails.teachername;
            var subjectteacherdetails = _context.SubjectTeachers.Where(t => t.std == standard &&
                                t.div == div && t.subjectname == subjectname && t.academicyear == GetAcademicYear()).FirstOrDefault();
            if (subjectteacherdetails != null)
                subjteacher = subjectteacherdetails.teachername;

            if (_subjectDs != null && _subjectDs.Tables.Count > 0 && _subjectDs.Tables["clgsubj1"].Rows.Count > 0)
                return _marksheetReportService.GetSubjectReport(_configuration.GetSection("ReportsApi").Value
                + ApiLookup.Report_Marksheet_SubjectReport_Collage, _subjectDs.Tables["clgsubj1"], schoolname,
                year, teachername, subjectname, standard, div, examname, subjteacher);
            return Report_Messages.NoData;
        }

        private string GetAvergageReportForStd9(ResultReportViewModel model, string standard, string div, string examname)
        {
            var _context = GetContext();
            Std9AvgDsnew _std9avgds = new Std9AvgDsnew();
            var students = GetStudents(model.Standard, model.Division);
            var Exams = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                       && e.std == model.Standard);
            if (Exams != null && Exams.Count() > 0)
            {
                var examSubjects = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                   && s.examname == Exams.FirstOrDefault().id && s.std == model.Standard);

                foreach (var student in students)
                {
                    string alpha1 = "", alpha2 = "", sub1 = "", sub2 = "", markw = "", markia = "";
                    AverageReportStd9Model trpt = new AverageReportStd9Model();
                    trpt.rollno = student.rollno;
                    trpt.grno = student.grno;
                    trpt.studentname = student.fullname;
                    trpt.std = student.std;
                    trpt.div = student.div;
                    alpha1 = ""; alpha2 = ""; examname = ""; markw = ""; markia = ""; sub1 = ""; sub2 = "";
                    foreach (var exam in Exams)
                    {
                        foreach (var subj in examSubjects)
                        {
                            var markEntry = _context.StudentMarksheets.Where(ma => ma.isactive == true && ma.academicyear == GetAcademicYear() &&
                                              ma.student == student.Id && ma.examsubject == subj.subject
                                              && ma.exam == exam.id)
                                              .FirstOrDefault();
                            if (markEntry != null)
                            {
                                examname = exam.examname;
                                var subjectname = _context.Subjects.Where(s => s.id == subj.subject).FirstOrDefault().subject;
                                if (subjectname.Equals(ResultSubjectLookup.eng))
                                {
                                    if (!string.IsNullOrEmpty(markEntry.formativetotal))
                                        markw = markEntry.formativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.formativetotal))
                                        markia = markEntry.formativetotal;
                                    if (examname == ResultExamLookup.SemesterI)
                                    {
                                        if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                            sub1 = Convert.ToString(markEntry.grandtotal);
                                    }
                                    if (examname == ResultExamLookup.SemesterII)
                                    {
                                        if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                            sub2 = Convert.ToString(markEntry.grandtotal);
                                    }
                                    if (!string.IsNullOrEmpty(trpt.engw) && trpt.engw.All(char.IsDigit) &&
                                        !string.IsNullOrEmpty(markw) && markw.All(char.IsDigit))
                                    {
                                        trpt.engw = (Convert.ToInt32(trpt.engw) + Convert.ToInt32(markw)).ToString();
                                    }
                                    else if (!string.IsNullOrEmpty(markw) && markw.All(char.IsDigit) && !trpt.engw.All(char.IsDigit))
                                    {
                                        trpt.engw = markw;
                                    }
                                    else if (!string.IsNullOrEmpty(markw) && !markw.All(char.IsDigit)
                                        && trpt.engw.All(char.IsDigit) && trpt.engw != "0")
                                    {
                                        trpt.engw = trpt.engw;
                                    }
                                    else if (!string.IsNullOrEmpty(markw) &&
                                        !markw.All(char.IsDigit) && (!trpt.engw.All(char.IsDigit) || trpt.engw == "0"))
                                    {
                                        trpt.engw = markw;
                                    }
                                    if (!string.IsNullOrEmpty(trpt.engia) && trpt.engia.All(char.IsDigit) &&
                                        !string.IsNullOrEmpty(markia) && markia.All(char.IsDigit))
                                    {
                                        trpt.engia = (Convert.ToInt32(trpt.engia) + Convert.ToInt32(markia)).ToString();
                                    }
                                    else if (!string.IsNullOrEmpty(markia) && !markia.All(char.IsDigit)
                                        && trpt.engia.All(char.IsDigit) && trpt.engia != "0")
                                    {
                                        trpt.engia = trpt.engia;
                                    }
                                    else if (!string.IsNullOrEmpty(markia) && markia.All(char.IsDigit)
                                        && !trpt.engia.All(char.IsDigit))
                                    {
                                        trpt.engia = markia;
                                    }
                                    else if (!string.IsNullOrEmpty(markia) &&
                                        !markia.All(char.IsDigit) && (!trpt.engia.All(char.IsDigit) || trpt.engia == "0"))
                                    {
                                        trpt.engia = markia;
                                    }

                                    if (!string.IsNullOrEmpty(sub1) && sub1.All(char.IsDigit))
                                    {
                                        trpt.engtotal = (Convert.ToInt32(trpt.engtotal) + Convert.ToInt32(sub1)).ToString();
                                        sub1 = "0"; markw = "0"; markia = "0";
                                    }
                                    if (!string.IsNullOrEmpty(sub2) && sub2.All(char.IsDigit))
                                    {

                                        trpt.engtotal = (Convert.ToInt32(trpt.engtotal) + Convert.ToInt32(sub2)).ToString();
                                        sub2 = "0"; markw = "0"; markia = "0";
                                    }
                                    if (!string.IsNullOrEmpty(sub1) && sub1.ToLower().Equals("ab")
                                      && !string.IsNullOrEmpty(sub2) && sub2.ToLower().Equals("ab"))
                                        trpt.engtotal = "Ab";
                                    else if (!string.IsNullOrEmpty(sub1) && sub1.Equals("-")
                                       && !string.IsNullOrEmpty(sub2) && sub2.Equals("-"))
                                        trpt.engtotal = "-";

                                }
                                else if (subjectname.Equals(ResultSubjectLookup.mar))
                                {
                                    if (!string.IsNullOrEmpty(markEntry.formativetotal))
                                        markw = markEntry.formativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.summativetotal))
                                        markia = markEntry.summativetotal;
                                    if (examname == ResultExamLookup.SemesterI)
                                    {
                                        if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                            sub1 = Convert.ToString(markEntry.grandtotal);
                                    }
                                    if (examname == ResultExamLookup.SemesterII)
                                    {
                                        if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                            sub2 = Convert.ToString(markEntry.grandtotal);
                                    }
                                    if (!string.IsNullOrEmpty(trpt.marw) && trpt.marw.All(char.IsDigit)
                                        && !string.IsNullOrEmpty(markw) && markw.All(char.IsDigit))
                                    {
                                        trpt.marw = (Convert.ToInt32(trpt.marw) + Convert.ToInt32(markw)).ToString();
                                    }
                                    else if (!string.IsNullOrEmpty(markw) && markw.All(char.IsDigit) &&
                                        !string.IsNullOrEmpty(trpt.marw) && !trpt.marw.All(char.IsDigit))
                                    {
                                        trpt.marw = markw;
                                    }
                                    else if (!string.IsNullOrEmpty(markw) && !markw.All(char.IsDigit)
                                            && !string.IsNullOrEmpty(trpt.marw) && trpt.marw.All(char.IsDigit) && trpt.marw != "0")
                                    {
                                        trpt.marw = trpt.marw;
                                    }
                                    else if (!string.IsNullOrEmpty(markw) && !markw.All(char.IsDigit)
                                       && !string.IsNullOrEmpty(trpt.marw) && (!trpt.marw.All(char.IsDigit) || trpt.marw == "0"))
                                    {
                                        trpt.marw = markw;
                                    }
                                    if (!string.IsNullOrEmpty(trpt.maria) && trpt.maria.All(char.IsDigit)
                                        && !string.IsNullOrEmpty(markia) && markia.All(char.IsDigit))
                                    {
                                        trpt.maria = (Convert.ToInt32(trpt.maria) + Convert.ToInt32(markia)).ToString();
                                    }
                                    else if (!string.IsNullOrEmpty(markia) && markia.All(char.IsDigit)
                                        && !string.IsNullOrEmpty(trpt.maria) && !trpt.maria.All(char.IsDigit))
                                    {
                                        trpt.maria = markia;
                                    }
                                    else if (!string.IsNullOrEmpty(markia) && !markia.All(char.IsDigit)
                                        && !string.IsNullOrEmpty(trpt.maria) && trpt.maria.All(char.IsDigit) && trpt.maria != "0")
                                    {
                                        trpt.maria = trpt.maria;
                                    }
                                    else if (!string.IsNullOrEmpty(markia) && !markia.All(char.IsDigit) &&
                                        !string.IsNullOrEmpty(trpt.maria) && (!trpt.maria.All(char.IsDigit) || trpt.maria == "0"))
                                    {
                                        trpt.maria = markia;
                                    }
                                    if (!string.IsNullOrEmpty(sub1) && sub1.All(char.IsDigit))
                                    {
                                        trpt.martotal = (Convert.ToInt32(trpt.martotal) + Convert.ToInt32(sub1)).ToString();
                                        sub1 = "0"; markw = "0"; markia = "0";
                                    }
                                    if (!string.IsNullOrEmpty(sub2) && sub2.All(char.IsDigit))
                                    {
                                        trpt.martotal = (Convert.ToInt32(trpt.martotal) + Convert.ToInt32(sub2)).ToString();
                                        sub2 = "0"; markw = "0"; markia = "0";
                                    }
                                    if (!string.IsNullOrEmpty(sub1) && sub1.ToLower().Equals("ab")
                                    && !string.IsNullOrEmpty(sub2) && sub2.ToLower().Equals("ab"))
                                        trpt.martotal = "Ab";
                                    else if (!string.IsNullOrEmpty(sub1) && sub1.Equals("-")
                                       && !string.IsNullOrEmpty(sub2) && sub2.Equals("-"))
                                        trpt.martotal = "-";
                                }
                                else if (subjectname.Equals(ResultSubjectLookup.hindi))
                                {
                                    if (!string.IsNullOrEmpty(markEntry.formativetotal))
                                        markw = markEntry.formativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                        markia = markEntry.grandtotal;
                                    if (examname == ResultExamLookup.SemesterI)
                                    {
                                        if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                            sub1 = Convert.ToString(markEntry.grandtotal);
                                    }
                                    if (examname == ResultExamLookup.SemesterII)
                                    {
                                        if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                            sub2 = Convert.ToString(markEntry.grandtotal);
                                    }

                                    if (!string.IsNullOrEmpty(trpt.hindiw) && trpt.hindiw.All(char.IsDigit)
                                        && !string.IsNullOrEmpty(markw) && markw.All(char.IsDigit))
                                    {
                                        trpt.hindiw = (Convert.ToInt32(trpt.hindiw) + Convert.ToInt32(markw)).ToString();
                                    }
                                    else if (markw.All(char.IsDigit) && !trpt.hindiw.All(char.IsDigit))
                                    {
                                        trpt.hindiw = markw;
                                    }
                                    else if (!markw.All(char.IsDigit) && trpt.hindiw.All(char.IsDigit) && trpt.hindiw != "0")
                                    {
                                        trpt.hindiw = trpt.hindiw;
                                    }
                                    else if (!markw.All(char.IsDigit) && (!trpt.hindiw.All(char.IsDigit) || trpt.hindiw == "0"))
                                    {
                                        trpt.hindiw = markw;
                                    }

                                    if (!string.IsNullOrEmpty(trpt.hindiia) && trpt.hindiia.All(char.IsDigit) &&
                                        !string.IsNullOrEmpty(markia) && markia.All(char.IsDigit))
                                    {
                                        trpt.hindiia = (Convert.ToInt32(trpt.hindiia) + Convert.ToInt32(markia)).ToString();
                                    }
                                    else if (markia.All(char.IsDigit) && !trpt.hindiia.All(char.IsDigit))
                                    {
                                        trpt.hindiia = markia;
                                    }
                                    else if (!markia.All(char.IsDigit) && trpt.hindiia.All(char.IsDigit) && trpt.hindiia != "0")
                                    {
                                        trpt.hindiia = trpt.hindiia;
                                    }
                                    else if (!markia.All(char.IsDigit) && (!trpt.hindiia.All(char.IsDigit) || trpt.hindiia == "0"))
                                    {
                                        trpt.hindiia = markia;
                                    }
                                    if (!string.IsNullOrEmpty(sub1) && sub1.All(char.IsDigit))
                                    {
                                        trpt.hinditotal = (Convert.ToInt32(trpt.hinditotal) + Convert.ToInt32(sub1)).ToString();
                                        sub1 = "0"; markw = "0"; markia = "0";
                                    }
                                    if (!string.IsNullOrEmpty(sub2) && sub2.All(char.IsDigit))
                                    {
                                        trpt.hinditotal = (Convert.ToInt32(trpt.hinditotal) + Convert.ToInt32(sub2)).ToString();
                                        sub2 = "0"; markw = "0"; markia = "0";
                                    }

                                    if (sub1.ToLower().Equals("ab") && sub2.ToLower().Equals("ab"))
                                        trpt.hinditotal = "Ab";
                                    else if (sub1.Equals("-") && sub2.Equals("-"))
                                        trpt.hinditotal = "-";
                                }
                                else if (subjectname.Equals(ResultSubjectLookup.sanskrit))
                                {
                                    string hinmarkw = "0", hinmaria = "0", sanmarkw = "0", sanmarkia = "0";
                                    if (!string.IsNullOrEmpty(markEntry.formativetotal))
                                        hinmarkw = markEntry.formativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.summativetotal))
                                        hinmaria = markEntry.summativetotal;
                                    sanmarkw = "";
                                    sanmarkia = "";
                                    if (examname == ResultExamLookup.SemesterI)
                                    {
                                        if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                            sub1 = Convert.ToString(markEntry.grandtotal);
                                    }
                                    if (examname == ResultExamLookup.SemesterII)
                                    {
                                        if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                            sub2 = Convert.ToString(markEntry.grandtotal);
                                    }
                                    if (!string.IsNullOrEmpty(trpt.hiniw) && trpt.hiniw.All(char.IsDigit)
                                        && !string.IsNullOrEmpty(hinmarkw) && hinmarkw.All(char.IsDigit))
                                    {
                                        trpt.hiniw = (Convert.ToInt32(trpt.hiniw) + Convert.ToInt32(hinmarkw)).ToString();
                                    }
                                    else if (hinmarkw.All(char.IsDigit) && !trpt.hiniw.All(char.IsDigit))
                                    {
                                        trpt.hiniw = hinmarkw;
                                    }
                                    else if (!hinmarkw.All(char.IsDigit) && trpt.hiniw.All(char.IsDigit) && trpt.hiniw != "0")
                                    {
                                        trpt.hiniw = trpt.hiniw;
                                    }
                                    else if (!hinmarkw.All(char.IsDigit) && (!trpt.hiniw.All(char.IsDigit) || trpt.hiniw == "0"))
                                    {
                                        trpt.hiniw = hinmarkw;
                                    }
                                    if (!string.IsNullOrEmpty(trpt.hinia) && trpt.hinia.All(char.IsDigit)
                                        && !string.IsNullOrEmpty(hinmaria) && hinmaria.All(char.IsDigit))
                                    {
                                        trpt.hinia = (Convert.ToInt32(trpt.hinia) + Convert.ToInt32(hinmaria)).ToString();
                                    }
                                    else if (hinmaria.All(char.IsDigit) && !trpt.hinia.All(char.IsDigit))
                                    {
                                        trpt.hinia = hinmaria;
                                    }
                                    else if (!hinmaria.All(char.IsDigit) && trpt.hinia.All(char.IsDigit) && trpt.hinia != "0")
                                    {
                                        trpt.hinia = trpt.hinia;
                                    }
                                    else if (!hinmaria.All(char.IsDigit) && (!trpt.hinia.All(char.IsDigit) || trpt.hinia == "0"))
                                    {
                                        trpt.hinia = hinmaria;
                                    }
                                    if (!string.IsNullOrEmpty(trpt.sanw) && trpt.sanw.All(char.IsDigit)
                                        && !string.IsNullOrEmpty(sanmarkw) && sanmarkw.All(char.IsDigit))
                                    {
                                        trpt.sanw = (Convert.ToInt32(trpt.sanw) + Convert.ToInt32(sanmarkw)).ToString();
                                    }
                                    else if (sanmarkw.All(char.IsDigit) && !trpt.sanw.All(char.IsDigit))
                                    {
                                        trpt.sanw = sanmarkw;
                                    }
                                    else if (!sanmarkw.All(char.IsDigit) && trpt.sanw.All(char.IsDigit) && trpt.sanw != "0")
                                    {
                                        trpt.sanw = trpt.sanw;
                                    }
                                    else if (!sanmarkw.All(char.IsDigit) && (!trpt.sanw.All(char.IsDigit) || trpt.sanw == "0"))
                                    {
                                        trpt.sanw = sanmarkw;
                                    }
                                    if (!string.IsNullOrEmpty(trpt.sania) && trpt.sania.All(char.IsDigit) &&
                                        !string.IsNullOrEmpty(sanmarkia) && sanmarkia.All(char.IsDigit))
                                    {
                                        trpt.sania = (Convert.ToInt32(trpt.sania) + Convert.ToInt32(sanmarkia)).ToString();
                                    }
                                    else if (sanmarkia.All(char.IsDigit) && !trpt.sania.All(char.IsDigit))
                                    {
                                        trpt.sania = sanmarkia;
                                    }
                                    else if (!sanmarkia.All(char.IsDigit) && trpt.sania.All(char.IsDigit) && trpt.sania != "0")
                                    {
                                        trpt.sania = trpt.sania;
                                    }
                                    else if (!sanmarkia.All(char.IsDigit) && (!trpt.sania.All(char.IsDigit) || trpt.sania == "0"))
                                    {
                                        trpt.sania = sanmarkia;
                                    }
                                    if (!string.IsNullOrEmpty(sub1) && sub1.All(char.IsDigit))
                                    {
                                        trpt.hinsantotal = (Convert.ToInt32(trpt.hinsantotal) + Convert.ToInt32(sub1)).ToString();
                                        sub1 = "0"; hinmarkw = "0"; hinmaria = "0"; sanmarkw = "0"; sanmarkia = "";
                                    }
                                    if (!string.IsNullOrEmpty(sub2) && sub2.All(char.IsDigit))
                                    {
                                        trpt.hinsantotal = (Convert.ToInt32(trpt.hinsantotal) + Convert.ToInt32(sub2)).ToString();
                                        sub2 = "0"; hinmarkw = "0"; hinmaria = "0"; sanmarkw = "0"; sanmarkia = "";
                                    }
                                    if (sub1.ToLower().Equals("ab") && sub2.ToLower().Equals("ab"))
                                        trpt.hinsantotal = "Ab";
                                    else if (sub1.Equals("-") && sub2.Equals("-"))
                                        trpt.hinsantotal = "-";
                                }
                                else if (subjectname.Equals(ResultSubjectLookup.maths))
                                {
                                    string math1markw = "0", math1maria = "0", math2markw = "0", math2markia = "0";
                                    if (!string.IsNullOrEmpty(markEntry.formativetotal))
                                        math1markw = markEntry.formativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.summativetotal))
                                        math1maria = markEntry.summativetotal;
                                    math2markw = string.Empty;
                                    math2markia = string.Empty;
                                    if (examname == ResultExamLookup.SemesterI)
                                    {
                                        if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                            sub1 = Convert.ToString(markEntry.grandtotal);
                                    }
                                    if (examname == ResultExamLookup.SemesterII)
                                    {
                                        if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                            sub2 = Convert.ToString(markEntry.grandtotal);
                                    }
                                    if (!string.IsNullOrEmpty(trpt.math1w) && trpt.math1w.All(char.IsDigit) &&
                                       !string.IsNullOrEmpty(math1markw) && math1markw.All(char.IsDigit))
                                    {
                                        trpt.math1w = (Convert.ToInt32(trpt.math1w) + Convert.ToInt32(math1markw)).ToString();
                                    }
                                    else if (!string.IsNullOrEmpty(trpt.math1w) && !string.IsNullOrEmpty(math1markw) &&
                                        math1markw.All(char.IsDigit) && !trpt.math1w.All(char.IsDigit))
                                    {
                                        trpt.math1w = math1markw;
                                    }
                                    else if (!string.IsNullOrEmpty(math1markw) && !math1markw.All(char.IsDigit) &&
                                        trpt.math1w.All(char.IsDigit) && trpt.math1w != "0")
                                    {
                                        trpt.math1w = trpt.math1w;
                                    }
                                    else if (!string.IsNullOrEmpty(math1markw) && !math1markw.All(char.IsDigit) && (!trpt.math1w.All(char.IsDigit) || trpt.math1w == "0"))
                                    {
                                        trpt.math1w = math1markw;
                                    }
                                    if (!string.IsNullOrEmpty(trpt.math1ia) && trpt.math1ia.All(char.IsDigit) &&
                                        !string.IsNullOrEmpty(math1maria) && math1maria.All(char.IsDigit))
                                    {
                                        trpt.math1ia = (Convert.ToInt32(trpt.math1ia) + Convert.ToInt32(math1maria)).ToString();
                                    }
                                    else if (!string.IsNullOrEmpty(math1maria) && math1maria.All(char.IsDigit) &&
                                        !trpt.math1ia.All(char.IsDigit))
                                    {
                                        trpt.math1ia = math1maria;
                                    }
                                    else if (!string.IsNullOrEmpty(math1maria) && !math1maria.All(char.IsDigit) &&
                                        trpt.math1ia.All(char.IsDigit) && trpt.math1ia != "0")
                                    {
                                        trpt.math1ia = trpt.math1ia;
                                    }
                                    else if (!string.IsNullOrEmpty(math1maria) && !math1maria.All(char.IsDigit)
                                        && (!trpt.math1ia.All(char.IsDigit) || trpt.math1ia == "0"))
                                    {
                                        trpt.math1ia = math1maria;
                                    }
                                    if (!string.IsNullOrEmpty(trpt.math2w) && trpt.math2w.All(char.IsDigit)
                                        && !string.IsNullOrEmpty(math2markw) && math2markw.All(char.IsDigit))
                                    {
                                        trpt.math2w = (Convert.ToInt32(trpt.math2w) + Convert.ToInt32(math2markw)).ToString();
                                    }
                                    else if (math2markw.All(char.IsDigit) && !trpt.math2w.All(char.IsDigit))
                                    {
                                        trpt.math2w = math2markw;
                                    }
                                    else if (!math2markw.All(char.IsDigit) && trpt.math2w.All(char.IsDigit) && trpt.math2w != "0")
                                    {
                                        trpt.math2w = trpt.math2w;
                                    }
                                    else if (!math2markw.All(char.IsDigit) && (!trpt.math2w.All(char.IsDigit) || trpt.math2w == "0"))
                                    {
                                        trpt.math2w = math2markw;
                                    }
                                    if (!string.IsNullOrEmpty(trpt.math2ia) && trpt.math2ia.All(char.IsDigit) &&
                                        !string.IsNullOrEmpty(math2markia) && math2markia.All(char.IsDigit))
                                    {
                                        trpt.math2ia = (Convert.ToInt32(trpt.math2ia) + Convert.ToInt32(math2markia)).ToString();
                                    }
                                    else if (math2markia.All(char.IsDigit) && !trpt.math2ia.All(char.IsDigit))
                                    {
                                        trpt.math2ia = math2markia;
                                    }
                                    else if (!math2markia.All(char.IsDigit) && trpt.math2ia.All(char.IsDigit) && trpt.math2ia != "0")
                                    {
                                        trpt.math2ia = trpt.math2ia;
                                    }
                                    else if (!math2markia.All(char.IsDigit) && (!trpt.math2ia.All(char.IsDigit) || trpt.math2ia == "0"))
                                    {
                                        trpt.math2ia = math2markia;
                                    }
                                    if (!string.IsNullOrEmpty(sub1) && sub1.All(char.IsDigit))
                                    {
                                        trpt.mathstotal = (Convert.ToInt32(trpt.mathstotal) + Convert.ToInt32(sub1)).ToString();
                                        sub1 = "0"; math1markw = "0"; math1maria = "0"; math2markw = "0"; math2markia = "0";
                                    }
                                    if (!string.IsNullOrEmpty(sub2) && sub2.All(char.IsDigit))
                                    {
                                        trpt.mathstotal = (Convert.ToInt32(trpt.mathstotal) + Convert.ToInt32(sub2)).ToString();
                                        sub2 = "0"; math1markw = "0"; math1maria = "0"; math2markw = "0"; math2markia = "0";
                                    }
                                    if (sub1.ToLower().Equals("ab") && sub2.ToLower().Equals("ab"))
                                        trpt.mathstotal = "Ab";
                                    else if (sub1.Equals("-") && sub2.Equals("-"))
                                        trpt.mathstotal = "-";

                                }
                                else if (subjectname.Equals(ResultSubjectLookup.sci))
                                {
                                    string sci1markw = "0", sci1maria = "0", sci2markw = "0", sci2markia = "0";
                                    if (!string.IsNullOrEmpty(markEntry.formativetotal))
                                        sci1markw = markEntry.formativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.summativetotal))
                                        sci1maria = markEntry.summativetotal;
                                    sci2markw = string.Empty;
                                    sci2markia = string.Empty;
                                    if (!string.IsNullOrEmpty(trpt.sci1w) && trpt.sci1w.All(char.IsDigit) &&
                                        !string.IsNullOrEmpty(sci1markw) && sci1markw.All(char.IsDigit))
                                    {
                                        trpt.sci1w = (Convert.ToInt32(trpt.sci1w) + Convert.ToInt32(sci1markw)).ToString();
                                    }
                                    else if (sci1markw.All(char.IsDigit) && !trpt.sci1w.All(char.IsDigit))
                                    {
                                        trpt.sci1w = sci1markw;
                                    }
                                    else if (!sci1markw.All(char.IsDigit) && trpt.sci1w.All(char.IsDigit) && trpt.sci1w != "0")
                                    {
                                        trpt.sci1w = trpt.sci1w;
                                    }
                                    else if (!sci1markw.All(char.IsDigit) && (!trpt.sci1w.All(char.IsDigit) || trpt.sci1w == "0"))
                                    {
                                        trpt.sci1w = sci1markw;
                                    }
                                    if (!string.IsNullOrEmpty(trpt.sci1ia) && trpt.sci1ia.All(char.IsDigit)
                                        && !string.IsNullOrEmpty(sci1maria) && sci1maria.All(char.IsDigit))
                                    {
                                        trpt.sci1ia = (Convert.ToInt32(trpt.sci1ia) + Convert.ToInt32(sci1maria)).ToString();
                                    }
                                    else if (sci1maria.All(char.IsDigit) && !trpt.sci1ia.All(char.IsDigit))
                                    {
                                        trpt.sci1ia = sci1maria;
                                    }
                                    else if (!sci1maria.All(char.IsDigit) && trpt.sci1ia.All(char.IsDigit) && trpt.sci1ia != "0")
                                    {
                                        trpt.sci1ia = trpt.sci1ia;
                                    }
                                    else if (!sci1maria.All(char.IsDigit) && (!trpt.sci1ia.All(char.IsDigit) || trpt.sci1ia == "0"))
                                    {
                                        trpt.sci1ia = sci1maria;
                                    }
                                    if (!string.IsNullOrEmpty(trpt.sci2w) && trpt.sci2w.All(char.IsDigit) &&
                                        !string.IsNullOrEmpty(sci2markw) && sci2markw.All(char.IsDigit))
                                    {
                                        trpt.sci2w = (Convert.ToInt32(trpt.sci2w) + Convert.ToInt32(sci2markw)).ToString();
                                    }
                                    else if (sci2markw.All(char.IsDigit) && !trpt.sci2w.All(char.IsDigit))
                                    {
                                        trpt.sci2w = sci2markw;
                                    }
                                    else if (!sci2markw.All(char.IsDigit) && trpt.sci2w.All(char.IsDigit) && trpt.sci2w != "0")
                                    {
                                        trpt.sci2w = trpt.sci2w;
                                    }
                                    else if (!sci2markw.All(char.IsDigit) && (!trpt.sci2w.All(char.IsDigit) || trpt.sci2w == "0"))
                                    {
                                        trpt.sci2w = sci2markw;
                                    }
                                    if (!string.IsNullOrEmpty(trpt.sci2ia) && trpt.sci2ia.All(char.IsDigit)
                                        && !string.IsNullOrEmpty(sci2markia) && sci2markia.All(char.IsDigit))
                                    {
                                        trpt.sci2ia = (Convert.ToInt32(trpt.sci2ia) + Convert.ToInt32(sci2markia)).ToString();
                                    }
                                    else if (sci2markia.All(char.IsDigit) && !trpt.sci2ia.All(char.IsDigit))
                                    {
                                        trpt.sci2ia = sci2markia;
                                    }
                                    else if (!sci2markia.All(char.IsDigit) && trpt.sci2ia.All(char.IsDigit) && trpt.sci2ia != "0")
                                    {
                                        trpt.sci2ia = trpt.sci2ia;
                                    }
                                    else if (!sci2markia.All(char.IsDigit) && (!trpt.sci2ia.All(char.IsDigit) || trpt.sci2ia == "0"))
                                    {
                                        trpt.sci2ia = sci2markia;
                                    }
                                    if (examname == ResultExamLookup.SemesterI)
                                    {
                                        if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                            sub1 = Convert.ToString(markEntry.grandtotal);
                                    }
                                    if (examname == ResultExamLookup.SemesterII)
                                    {
                                        if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                            sub2 = Convert.ToString(markEntry.grandtotal);
                                    }
                                    if (!string.IsNullOrEmpty(sub1) && sub1.All(char.IsDigit))
                                    {
                                        trpt.sciencetotal = (Convert.ToInt32(trpt.sciencetotal) + Convert.ToInt32(sub1)).ToString();
                                        sub1 = "0"; sci1markw = "0"; sci1maria = "0"; sci2markw = "0"; sci2markia = "0";
                                    }
                                    if (!string.IsNullOrEmpty(sub2) && sub2.All(char.IsDigit))
                                    {
                                        trpt.sciencetotal = (Convert.ToInt32(trpt.sciencetotal) + Convert.ToInt32(sub2)).ToString();
                                        sub2 = "0"; sci1markw = "0"; sci1maria = "0"; sci2markw = "0"; sci2markia = "0";
                                    }
                                    if (sub1.ToLower().Equals("ab") && sub2.ToLower().Equals("ab"))
                                        trpt.sciencetotal = "Ab";
                                    else if (sub1.Equals("-") && sub2.Equals("-"))
                                        trpt.sciencetotal = "-";
                                }
                                else if (subjectname.Equals(ResultSubjectLookup.socstudy))
                                {
                                    string ss1markw = "0", ss1maria = "0", ss2markw = "0", ss2markia = "0";
                                    if (!string.IsNullOrEmpty(markEntry.formativetotal))
                                        ss1markw = markEntry.formativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.summativetotal))
                                        ss1maria = markEntry.summativetotal;
                                    ss2markw = string.Empty;
                                    ss2markia = string.Empty;
                                    if (examname == ResultExamLookup.SemesterI)
                                    {
                                        if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                            sub1 = Convert.ToString(markEntry.grandtotal);
                                    }
                                    if (examname == ResultExamLookup.SemesterII)
                                    {
                                        if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                            sub2 = Convert.ToString(markEntry.grandtotal);
                                    }
                                    if (!string.IsNullOrEmpty(trpt.ss1w) && trpt.ss1w.All(char.IsDigit) &&
                                        !string.IsNullOrEmpty(ss1markw) && ss1markw.All(char.IsDigit))
                                    {
                                        trpt.ss1w = (Convert.ToInt32(trpt.ss1w) + Convert.ToInt32(ss1markw)).ToString();
                                    }
                                    else if (ss1markw.All(char.IsDigit) && !trpt.ss1w.All(char.IsDigit))
                                    {
                                        trpt.ss1w = ss1markw;
                                    }
                                    else if (!ss1markw.All(char.IsDigit) && trpt.ss1w.All(char.IsDigit) && trpt.ss1w != "0")
                                    {
                                        trpt.ss1w = trpt.ss1w;
                                    }
                                    else if (!ss1markw.All(char.IsDigit) && (!trpt.ss1w.All(char.IsDigit) || trpt.ss1w == "0"))
                                    {
                                        trpt.ss1w = ss1markw;
                                    }

                                    if (!string.IsNullOrEmpty(trpt.ss1ia) && trpt.ss1ia.All(char.IsDigit) &&
                                        !string.IsNullOrEmpty(ss1maria) && ss1maria.All(char.IsDigit))
                                    {
                                        trpt.ss1ia = (Convert.ToInt32(trpt.ss1ia) + Convert.ToInt32(ss1maria)).ToString();
                                    }
                                    else if (ss1maria.All(char.IsDigit) && !trpt.ss1ia.All(char.IsDigit))
                                    {
                                        trpt.ss1ia = ss1maria;
                                    }
                                    else if (!ss1maria.All(char.IsDigit) && trpt.ss1ia.All(char.IsDigit) && trpt.ss1ia != "0")
                                    {
                                        trpt.ss1ia = trpt.ss1ia;
                                    }
                                    else if (!ss1maria.All(char.IsDigit) && (!trpt.ss1ia.All(char.IsDigit) || trpt.ss1ia == "0"))
                                    {
                                        trpt.ss1ia = ss1maria;
                                    }

                                    if (!string.IsNullOrEmpty(trpt.ss2w) && trpt.ss2w.All(char.IsDigit) &&
                                        !string.IsNullOrEmpty(ss2markw) && ss2markw.All(char.IsDigit))
                                    {
                                        trpt.ss2w = (Convert.ToInt32(trpt.ss2w) + Convert.ToInt32(ss2markw)).ToString();
                                    }
                                    else if (ss2markw.All(char.IsDigit) && !trpt.ss2w.All(char.IsDigit))
                                    {
                                        trpt.ss2w = ss2markw;
                                    }
                                    else if (!ss2markw.All(char.IsDigit) && trpt.ss2w.All(char.IsDigit) && trpt.ss2w != "0")
                                    {
                                        trpt.ss2w = trpt.ss2w;
                                    }
                                    else if (!ss2markw.All(char.IsDigit) && (!trpt.ss2w.All(char.IsDigit) || trpt.ss2w == "0"))
                                    {
                                        trpt.ss2w = ss2markw;
                                    }

                                    if (!string.IsNullOrEmpty(trpt.ss2ia) && trpt.ss2ia.All(char.IsDigit)
                                        && !string.IsNullOrEmpty(ss2markia) && ss2markia.All(char.IsDigit))
                                    {
                                        trpt.ss2ia = (Convert.ToInt32(trpt.ss2ia) + Convert.ToInt32(ss2markia)).ToString();
                                    }
                                    else if (ss2markia.All(char.IsDigit) && !trpt.ss2ia.All(char.IsDigit))
                                    {
                                        trpt.ss2ia = ss2markia;
                                    }
                                    else if (!ss2markia.All(char.IsDigit) && trpt.ss2ia.All(char.IsDigit) && trpt.ss2ia != "0")
                                    {
                                        trpt.ss2ia = trpt.ss2ia;
                                    }
                                    else if (!ss2markia.All(char.IsDigit) && (!trpt.ss2ia.All(char.IsDigit) || trpt.ss2ia == "0"))
                                    {
                                        trpt.ss2ia = ss2markia;
                                    }
                                    if (!string.IsNullOrEmpty(sub1) && sub1.All(char.IsDigit))
                                    {
                                        trpt.socstudtotal = (Convert.ToInt32(trpt.socstudtotal) + Convert.ToInt32(sub1)).ToString();
                                        sub1 = "0"; ss1markw = "0"; ss1maria = "0"; ss2markw = "0"; ss2markia = "0";
                                    }
                                    if (!string.IsNullOrEmpty(sub2) && sub2.All(char.IsDigit))
                                    {
                                        trpt.socstudtotal = (Convert.ToInt32(trpt.socstudtotal) + Convert.ToInt32(sub2)).ToString();
                                        sub2 = "0"; ss1markw = "0"; ss1maria = "0"; ss2markw = "0"; ss2markia = "0";
                                    }
                                    if (sub1.ToLower().Equals("ab") && sub2.ToLower().Equals("ab"))
                                        trpt.socstudtotal = "Ab";
                                    else if (sub1.Equals("-") && sub2.Equals("-"))
                                        trpt.socstudtotal = "-";
                                }
                                else if (subjectname.Equals(ResultSubjectLookup.physicaleducation))
                                {
                                    if (examname == ResultExamLookup.SemesterI)
                                    {
                                        if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                            alpha1 = Convert.ToString(markEntry.grandtotal);
                                    }
                                    if (examname == ResultExamLookup.SemesterII)
                                    {
                                        if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                            alpha2 = Convert.ToString(markEntry.grandtotal);
                                    }
                                    if (alpha1.Length == 1 && alpha2.Length == 1)
                                        trpt.physicalgrade = StringHelper.checkAlphabetPrecedence(alpha1, alpha1);
                                    else if (alpha1.Length == 1)
                                        trpt.physicalgrade = alpha1;
                                    else if (alpha2.Length == 1)
                                        trpt.physicalgrade = alpha2;
                                    else
                                        trpt.physicalgrade = alpha2;

                                }
                                else if (subjectname.Equals(ResultSubjectLookup.sdaa) || subj.Equals(ResultSubjectLookup.waterrducation))
                                {
                                    if (examname == ResultExamLookup.SemesterI)
                                    {
                                        if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                            alpha1 = Convert.ToString(markEntry.grandtotal);
                                    }
                                    if (examname == ResultExamLookup.SemesterII)
                                    {
                                        if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                            alpha2 = Convert.ToString(markEntry.grandtotal);
                                    }

                                    if (alpha1.Length == 1 && alpha2.Length == 1)
                                        trpt.sdaagrade = StringHelper.checkAlphabetPrecedence(alpha1, alpha1);
                                    else if (alpha1.Length == 1)
                                        trpt.sdaagrade = alpha1;
                                    else if (alpha2.Length == 1)
                                        trpt.sdaagrade = alpha2;
                                    else
                                        trpt.sdaagrade = alpha2;//For absent students

                                }
                                else if (subjectname.Equals(ResultSubjectLookup.ds))
                                {
                                    if (examname == ResultExamLookup.SemesterI)
                                    {
                                        if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                            alpha1 = Convert.ToString(markEntry.grandtotal);
                                    }
                                    if (examname == ResultExamLookup.SemesterII)
                                    {
                                        if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                            alpha2 = Convert.ToString(markEntry.grandtotal);
                                    }

                                    if (alpha1.Length == 1 && alpha2.Length == 1)
                                        trpt.dsgrade = StringHelper.checkAlphabetPrecedence(alpha1, alpha1);
                                    else if (alpha1.Length == 1)
                                        trpt.dsgrade = alpha1;
                                    else if (alpha2.Length == 1)
                                        trpt.dsgrade = alpha2;
                                    else
                                        trpt.dsgrade = alpha2;//For absent students
                                }
                            }
                        }
                    }
                    // English Avg
                    if (!string.IsNullOrEmpty(trpt.engw) && trpt.engw.All(char.IsDigit))
                    {
                        trpt.engw = (Convert.ToDouble(trpt.engw) / 2).ToString("##.#");

                        if (trpt.engw.Length > 0)
                            trpt.engavg = (Convert.ToDouble(trpt.engavg) + Convert.ToDouble(trpt.engw)).ToString();
                    }

                    if (!string.IsNullOrEmpty(trpt.engia) && trpt.engia.All(char.IsDigit))
                    {
                        trpt.engia = (Convert.ToDouble(trpt.engia) / 2).ToString("##.#");

                        if (trpt.engia.Length > 0)
                            trpt.engavg = (Convert.ToDouble(trpt.engavg) + Convert.ToDouble(trpt.engia)).ToString();
                    }

                    if (!string.IsNullOrEmpty(trpt.engavg) && (trpt.engavg.Contains(".") || trpt.engavg.All(char.IsDigit)))
                    {
                        trpt.engavg = Convert.ToDouble(trpt.engavg).ToString("#");
                    }

                    if (!string.IsNullOrEmpty(trpt.engtotal) && trpt.engtotal.All(char.IsDigit))
                    {
                    }
                    else
                    {
                        trpt.engavg = trpt.engtotal;
                    }

                    // Marathi Avg
                    if (!string.IsNullOrEmpty(trpt.marw) && trpt.marw.All(char.IsDigit))
                    {
                        trpt.marw = (Convert.ToDouble(trpt.marw) / 2).ToString("##.#");

                        if (trpt.marw.Length > 0)
                            trpt.maravg = (Convert.ToDouble(trpt.maravg) + Convert.ToDouble(trpt.marw)).ToString();
                    }

                    if (!string.IsNullOrEmpty(trpt.maria) && trpt.maria.All(char.IsDigit))
                    {
                        trpt.maria = (Convert.ToDouble(trpt.maria) / 2).ToString("##.#");
                        if (!string.IsNullOrEmpty(trpt.maria))
                            trpt.maravg = (Convert.ToDouble(trpt.maravg) + Convert.ToDouble(trpt.maria)).ToString();
                    }

                    if (!string.IsNullOrEmpty(trpt.maravg) && (trpt.maravg.Contains(".")
                        || trpt.maravg.All(char.IsDigit)))
                    {
                        trpt.maravg = Convert.ToDouble(trpt.maravg).ToString("#");
                    }

                    if (!string.IsNullOrEmpty(trpt.martotal) && trpt.martotal.All(char.IsDigit))
                    {
                    }
                    else
                    {
                        trpt.maravg = trpt.martotal;
                    }

                    //Hindi Avg
                    if (!string.IsNullOrEmpty(trpt.hindiw) && trpt.hindiw.All(char.IsDigit))
                    {
                        trpt.hindiw = (Convert.ToDouble(trpt.hindiw) / 2).ToString("##.#");
                        if (!string.IsNullOrEmpty(trpt.hindiw))
                            trpt.hindiavg = (Convert.ToDouble(trpt.hindiavg) + Convert.ToDouble(trpt.hindiw)).ToString();
                    }

                    if (!string.IsNullOrEmpty(trpt.hindiia) && trpt.hindiia.All(char.IsDigit))
                    {
                        trpt.hindiia = (Convert.ToDouble(trpt.hindiia) / 2).ToString("##.#");
                        if (!string.IsNullOrEmpty(trpt.hindiia))
                            trpt.hindiavg = (Convert.ToDouble(trpt.hindiavg) + Convert.ToDouble(trpt.hindiia)).ToString();
                    }

                    if (!string.IsNullOrEmpty(trpt.hindiavg) && (trpt.hindiavg.Contains(".") || trpt.hindiavg.All(char.IsDigit)))
                    {
                        trpt.hindiavg = Convert.ToDouble(trpt.hindiavg).ToString("#");
                    }

                    if (!string.IsNullOrEmpty(trpt.hinditotal) && trpt.hinditotal.All(char.IsDigit))
                    {
                    }
                    else
                    {
                        trpt.hindiavg = trpt.hinditotal;
                    }

                    //Hindi Sanskrit Avg
                    if (!string.IsNullOrEmpty(trpt.hiniw) && trpt.hiniw.All(char.IsDigit))
                    {
                        trpt.hiniw = (Convert.ToDouble(trpt.hiniw) / 2).ToString("##.#");
                        if (!string.IsNullOrEmpty(trpt.hiniw))
                            trpt.hinsanavg = (Convert.ToDouble(trpt.hinsanavg) + Convert.ToDouble(trpt.hiniw)).ToString();
                    }

                    if (!string.IsNullOrEmpty(trpt.hinia) && trpt.hinia.All(char.IsDigit))
                    {
                        trpt.hinia = (Convert.ToDouble(trpt.hinia) / 2).ToString("##.#");
                        if (!string.IsNullOrEmpty(trpt.hinia))
                            trpt.hinsanavg = (Convert.ToDouble(trpt.hinsanavg) + Convert.ToDouble(trpt.hinia)).ToString();
                    }

                    if (!string.IsNullOrEmpty(trpt.sanw) && trpt.sanw.All(char.IsDigit))
                    {
                        trpt.sanw = (Convert.ToDouble(trpt.sanw) / 2).ToString("##.#");
                        if (!string.IsNullOrEmpty(trpt.sanw))
                            trpt.hinsanavg = (Convert.ToDouble(trpt.hinsanavg) + Convert.ToDouble(trpt.sanw)).ToString();
                    }

                    if (!string.IsNullOrEmpty(trpt.sania) && trpt.sania.All(char.IsDigit))
                    {
                        trpt.sania = (Convert.ToDouble(trpt.sania) / 2).ToString("##.#");
                        if (!string.IsNullOrEmpty(trpt.sania))
                            trpt.hinsanavg = (Convert.ToDouble(trpt.hinsanavg) + Convert.ToDouble(trpt.sania)).ToString();
                    }

                    if (!string.IsNullOrEmpty(trpt.hinsanavg) && (trpt.hinsanavg.Contains(".")
                        || trpt.hinsanavg.All(char.IsDigit)))
                    {
                        trpt.hinsanavg = Convert.ToDouble(trpt.hinsanavg).ToString("#");
                    }

                    if (!string.IsNullOrEmpty(trpt.hinsantotal) && trpt.hinsantotal.All(char.IsDigit))
                    {
                    }
                    else
                    {
                        trpt.hinsanavg = trpt.hinsantotal;
                    }

                    //Maths Avg
                    if (!string.IsNullOrEmpty(trpt.math1w) && trpt.math1w.All(char.IsDigit))
                    {
                        trpt.math1w = (Convert.ToDouble(trpt.math1w) / 2).ToString("##.#");
                        if (!string.IsNullOrEmpty(trpt.math1w))
                            trpt.mathsavg = (Convert.ToDouble(trpt.mathsavg) + Convert.ToDouble(trpt.math1w)).ToString();
                    }

                    if (!string.IsNullOrEmpty(trpt.math1ia) && trpt.math1ia.All(char.IsDigit))
                    {
                        trpt.math1ia = (Convert.ToDouble(trpt.math1ia) / 2).ToString("##.#");
                        if (!string.IsNullOrEmpty(trpt.math1ia))
                            trpt.mathsavg = (Convert.ToDouble(trpt.mathsavg) + Convert.ToDouble(trpt.math1ia)).ToString();
                    }

                    if (!string.IsNullOrEmpty(trpt.math2w) && trpt.math2w.All(char.IsDigit))
                    {
                        trpt.math2w = (Convert.ToDouble(trpt.math2w) / 2).ToString("##.#");
                        if (!string.IsNullOrEmpty(trpt.math2w))
                            trpt.mathsavg = (Convert.ToDouble(trpt.mathsavg) + Convert.ToDouble(trpt.math2w)).ToString();
                    }

                    if (!string.IsNullOrEmpty(trpt.math2ia) && trpt.math2ia.All(char.IsDigit))
                    {
                        trpt.math2ia = (Convert.ToDouble(trpt.math2ia) / 2).ToString("##.#");
                        if (!string.IsNullOrEmpty(trpt.math2ia))
                            trpt.mathsavg = (Convert.ToDouble(trpt.mathsavg) + Convert.ToDouble(trpt.math2ia)).ToString();
                    }

                    if (!string.IsNullOrEmpty(trpt.mathsavg) && (trpt.mathsavg.Contains(".") || trpt.mathsavg.All(char.IsDigit)))
                    {
                        trpt.mathsavg = Convert.ToDouble(trpt.mathsavg).ToString("#");
                    }

                    if (!string.IsNullOrEmpty(trpt.mathstotal) && trpt.mathstotal.All(char.IsDigit))
                    {
                    }
                    else
                    {
                        trpt.mathsavg = trpt.mathstotal;
                    }

                    //Science Avg
                    if (!string.IsNullOrEmpty(trpt.sci1w) && trpt.sci1w.All(char.IsDigit))
                    {
                        trpt.sci1w = (Convert.ToDouble(trpt.sci1w) / 2).ToString("##.#");
                        if (!string.IsNullOrEmpty(trpt.sci1w))
                            trpt.scienceavg = (Convert.ToDouble(trpt.scienceavg) + Convert.ToDouble(trpt.sci1w)).ToString();
                    }

                    if (!string.IsNullOrEmpty(trpt.sci1ia) && trpt.sci1ia.All(char.IsDigit))
                    {
                        trpt.sci1ia = (Convert.ToDouble(trpt.sci1ia) / 2).ToString("##.#");
                        if (!string.IsNullOrEmpty(trpt.sci1ia))
                            trpt.scienceavg = (Convert.ToDouble(trpt.scienceavg) + Convert.ToDouble(trpt.sci1ia)).ToString();
                    }

                    if (!string.IsNullOrEmpty(trpt.sci2w) && trpt.sci2w.All(char.IsDigit))
                    {
                        trpt.sci2w = (Convert.ToDouble(trpt.sci2w) / 2).ToString("##.#");
                        if (!string.IsNullOrEmpty(trpt.sci2w))
                            trpt.scienceavg = (Convert.ToDouble(trpt.scienceavg) + Convert.ToDouble(trpt.sci2w)).ToString();
                    }

                    if (!string.IsNullOrEmpty(trpt.sci2ia) && trpt.sci2ia.All(char.IsDigit))
                    {
                        trpt.sci2ia = (Convert.ToDouble(trpt.sci2ia) / 2).ToString("##.#");
                        if (!string.IsNullOrEmpty(trpt.sci2ia))
                            trpt.scienceavg = (Convert.ToDouble(trpt.scienceavg) + Convert.ToDouble(trpt.sci2ia)).ToString();
                    }
                    if (!string.IsNullOrEmpty(trpt.scienceavg) && (trpt.scienceavg.Contains(".") || trpt.scienceavg.All(char.IsDigit)))
                    {
                        trpt.scienceavg = Convert.ToDouble(trpt.scienceavg).ToString("#");
                    }
                    if (!string.IsNullOrEmpty(trpt.sciencetotal) && trpt.sciencetotal.All(char.IsDigit))
                    {
                    }
                    else
                    {
                        trpt.scienceavg = trpt.sciencetotal;
                    }

                    //Social Studies Avg
                    if (!string.IsNullOrEmpty(trpt.ss1w) && trpt.ss1w.All(char.IsDigit))
                    {
                        trpt.ss1w = (Convert.ToDouble(trpt.ss1w) / 2).ToString("##.#");
                        if (!string.IsNullOrEmpty(trpt.ss1w))
                            trpt.socstudavg = (Convert.ToDouble(trpt.socstudavg) + Convert.ToDouble(trpt.ss1w)).ToString();
                    }

                    if (!string.IsNullOrEmpty(trpt.ss1ia) && trpt.ss1ia.All(char.IsDigit))
                    {
                        trpt.ss1ia = (Convert.ToDouble(trpt.ss1ia) / 2).ToString("##.#");
                        if (!string.IsNullOrEmpty(trpt.ss1ia))
                            trpt.socstudavg = (Convert.ToDouble(trpt.socstudavg) + Convert.ToDouble(trpt.ss1ia)).ToString();
                    }

                    if (!string.IsNullOrEmpty(trpt.ss2w) && trpt.ss2w.All(char.IsDigit))
                    {
                        trpt.ss2w = (Convert.ToDouble(trpt.ss2w) / 2).ToString("##.#");
                        if (!string.IsNullOrEmpty(trpt.ss2w))
                            trpt.socstudavg = (Convert.ToDouble(trpt.socstudavg) + Convert.ToDouble(trpt.ss2w)).ToString();
                    }

                    if (!string.IsNullOrEmpty(trpt.ss2ia) && trpt.ss2ia.All(char.IsDigit))
                    {
                        trpt.ss2ia = (Convert.ToDouble(trpt.ss2ia) / 2).ToString("##.#");
                        if (!string.IsNullOrEmpty(trpt.ss2ia))
                            trpt.socstudavg = (Convert.ToDouble(trpt.socstudavg) + Convert.ToDouble(trpt.ss2ia)).ToString();
                    }

                    if (!string.IsNullOrEmpty(trpt.socstudavg) && (trpt.socstudavg.Contains(".")
                        || trpt.socstudavg.All(char.IsDigit)))
                    {
                        trpt.socstudavg = Convert.ToDouble(trpt.socstudavg).ToString("#");
                    }

                    if (!string.IsNullOrEmpty(trpt.socstudtotal) && trpt.socstudtotal.All(char.IsDigit))
                    {
                    }
                    else
                    {
                        trpt.socstudavg = trpt.socstudtotal;
                    }

                    //calculate total
                    //as per principal instruction extra should should be given to the students.
                    trpt.total = "0";
                    if (!string.IsNullOrEmpty(trpt.engavg) && trpt.engavg.All(char.IsDigit))
                    {
                        trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.engavg)).ToString();
                    }
                    if (!string.IsNullOrEmpty(trpt.maravg) && trpt.maravg.All(char.IsDigit))
                    {
                        trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.maravg)).ToString();
                    }
                    if (!string.IsNullOrEmpty(trpt.hindiavg) && trpt.hindiavg.All(char.IsDigit))
                    {
                        trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.hindiavg)).ToString();
                    }
                    if (!string.IsNullOrEmpty(trpt.hinsanavg) && trpt.hinsanavg.All(char.IsDigit))
                    {
                        trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.hinsanavg)).ToString();
                    }
                    if (!string.IsNullOrEmpty(trpt.mathsavg) && trpt.mathsavg.All(char.IsDigit))
                    {
                        trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.mathsavg)).ToString();
                    }
                    if (!string.IsNullOrEmpty(trpt.scienceavg) && trpt.scienceavg.All(char.IsDigit))
                    {
                        trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.scienceavg)).ToString();
                    }
                    if (!string.IsNullOrEmpty(trpt.socstudavg) && trpt.socstudavg.All(char.IsDigit))
                    {
                        trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.socstudavg)).ToString();
                    }
                    trpt.percentage = ((Convert.ToDouble(trpt.total) * 100) / Convert.ToDouble(600)).ToString("0.00");
                    string attendance = "0";
                    var attendanceEntry = _context.MarksheetAttendances.Where(ae => ae.isactive == true &&
                                           ae.academicyear == GetAcademicYear() && ae.student == student.Id).FirstOrDefault();
                    if (attendanceEntry != null)
                        attendance = attendanceEntry.grandtotal;
                    _std9avgds.Tables[0].Rows.Add(trpt.rollno, trpt.grno, trpt.studentname,
                     trpt.std, trpt.div, trpt.engw, trpt.engia, trpt.engavg, trpt.marw,
                     trpt.maria, trpt.maravg, trpt.hiniw, trpt.hinia, trpt.sanw, trpt.sania,
                     trpt.hinsanavg, trpt.hindiw, trpt.hindiia, trpt.hindiavg, trpt.math1w,
                     trpt.math1ia, trpt.math2w, trpt.math2ia, trpt.mathsavg, trpt.sci1w,
                     trpt.sci1ia, trpt.sci2w, trpt.sci2ia, trpt.scienceavg, trpt.ss1w,
                     trpt.ss1ia, trpt.ss2w, trpt.ss2ia, trpt.socstudavg, trpt.physicalgrade,
                     trpt.sdaagrade, trpt.dsgrade, trpt.total, trpt.percentage, trpt.remark,
                     attendance);
                }

                string schoolname = "", year = ""; string teachername = "";
                year = GetAcademicYear();
                var schooldetails = _context.Schools.FirstOrDefault();
                if (schooldetails != null)
                {
                    schoolname = schooldetails.schoolname;
                }
                var teacherdetails = _context.TeacherDetails.Where(t => t.std == standard &&
                                    t.div == div && t.academicyear == GetAcademicYear()).FirstOrDefault();
                if (teacherdetails != null)
                    teachername = teacherdetails.teachername;

                if (_std9avgds != null && _std9avgds.Tables.Count > 0 && _std9avgds.Tables[0].Rows.Count > 0)
                    return _marksheetReportService.GetAverageReport(_configuration.GetSection("ReportsApi").Value
                    + ApiLookup.Report_Marksheet_AverageReport_STD_9, _std9avgds.Tables[0], schoolname,
                    year, teachername);
                else
                    return Report_Messages.NoData;
            }
            else
                return Report_Messages.NoData;
        }

        public string GetAvergageReportForXICommerce(ResultReportViewModel model, string standard, string div, string examname, int outoftotal)
        {
            var _context = GetContext();
            string schoolname = "", year = ""; string teachername = "";
            year = GetAcademicYear();
            var schooldetails = _context.Schools.FirstOrDefault();
            if (schooldetails != null)
            {
                schoolname = schooldetails.schoolname;
            }
            var teacherdetails = _context.TeacherDetails.Where(t => t.std == standard &&
                                t.div == div && t.academicyear == GetAcademicYear()).FirstOrDefault();
            if (teacherdetails != null)
                teachername = teacherdetails.teachername;

            StdXICommds _stdxicommds = new StdXICommds();
            var students = GetStudents(model.Standard, model.Division);
            var Exams = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                       && e.std == model.Standard);
            if (Exams != null && Exams.Count() > 0)
            {
                var examSubjects = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                   && s.examname == Exams.FirstOrDefault().id && s.std == model.Standard);

                foreach (var student in students)
                {
                    var trpt = new AverageReportXIModel();
                    trpt.rollno = student.rollno;
                    trpt.grno = student.grno;
                    trpt.studentname = student.fullname;
                    trpt.std = student.state;
                    trpt.div = student.div;

                    foreach (var examSubject in examSubjects)
                    {
                        var subject = _context.Subjects.Where(s => s.isactive == true && s.acamdeicyear == GetAcademicYear()
                                     && s.id == examSubject.subject).FirstOrDefault();
                        var markEntry = _context.StudentMarksheets.Where(sm => sm.isactive == true && sm.academicyear == GetAcademicYear()
                                        && sm.student == student.Id && sm.examsubject == examSubject.subject).FirstOrDefault();
                        if (markEntry != null && subject != null)
                        {
                            if (subject.subject.Equals(ResultCollageSubjectLookup.english))
                            {
                                if (!string.IsNullOrEmpty(markEntry.average))
                                    trpt.english = markEntry.average;
                            }
                            if (subject.subject.Equals(ResultCollageSubjectLookup.hindi))
                            {
                                if (!string.IsNullOrEmpty(markEntry.average))
                                    trpt.hindi = markEntry.average;
                            }
                            if (subject.subject.Equals(ResultCollageSubjectLookup.marathi))
                            {
                                if (!string.IsNullOrEmpty(markEntry.average))
                                    trpt.marathi = markEntry.average;
                            }
                            if (subject.subject.Equals(ResultCollageSubjectLookup.it))
                            {
                                if (!string.IsNullOrEmpty(markEntry.average))
                                    trpt.IT = markEntry.average;
                            }
                            if (subject.subject.Equals(ResultCollageSubjectLookup.eco))
                            {
                                if (!string.IsNullOrEmpty(markEntry.average))
                                    trpt.economics = markEntry.average;
                            }
                            if (subject.subject.Equals(ResultCollageSubjectLookup.bk))
                            {
                                if (!string.IsNullOrEmpty(markEntry.average))
                                    trpt.bk = markEntry.average;
                            }
                            if (subject.subject.Equals(ResultCollageSubjectLookup.oc))
                            {
                                if (!string.IsNullOrEmpty(markEntry.average))
                                    trpt.oc = markEntry.average;
                            }
                            if (subject.subject.Equals(ResultCollageSubjectLookup.sp))
                            {
                                if (!string.IsNullOrEmpty(markEntry.average))
                                    trpt.sp = markEntry.average;
                            }
                            if (subject.subject.Equals(ResultCollageSubjectLookup.math))
                            {
                                if (!string.IsNullOrEmpty(markEntry.average))
                                    trpt.maths = markEntry.average;
                            }
                            if (subject.subject.Equals(ResultCollageSubjectLookup.evs))
                            {
                                if (!string.IsNullOrEmpty(markEntry.average))
                                    trpt.evs = markEntry.average;
                            }
                            if (subject.subject.Equals(ResultCollageSubjectLookup.pt))
                            {
                                if (!string.IsNullOrEmpty(markEntry.average))
                                    trpt.pt = markEntry.average;
                            }
                        }
                    }
                    //calculate total
                    trpt.total = "0";
                    if (trpt.english.All(char.IsDigit) && trpt.english.Length > 0)
                    {
                        trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.english)).ToString();
                    }
                    if (trpt.marathi.All(char.IsDigit) && trpt.marathi.Length > 0)
                    {
                        trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.marathi)).ToString();
                    }

                    if (trpt.hindi.All(char.IsDigit) && trpt.hindi.Length > 0)
                    {
                        trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.hindi)).ToString();
                    }

                    if (trpt.IT.All(char.IsDigit) && trpt.IT.Length > 0)
                    {
                        trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.IT)).ToString();
                    }
                    if (trpt.economics.All(char.IsDigit) && trpt.economics.Length > 0)
                    {
                        trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.economics)).ToString();
                    }
                    if (trpt.bk.All(char.IsDigit) && trpt.bk.Length > 0)
                    {
                        trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.bk)).ToString();
                    }
                    if (trpt.oc.All(char.IsDigit) && trpt.oc.Length > 0)
                    {
                        trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.oc)).ToString();
                    }
                    if (trpt.sp.All(char.IsDigit) && trpt.sp.Length > 0)
                    {
                        trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.sp)).ToString();
                    }
                    if (trpt.maths.All(char.IsDigit) && trpt.maths.Length > 0)
                    {
                        trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.maths)).ToString();
                    }
                    trpt.percentage = ((Convert.ToDouble(trpt.total) * 100) / outoftotal).ToString("0.00");
                    _stdxicommds.Tables[0].Rows.Add(trpt.rollno, trpt.grno, trpt.studentname, trpt.std, trpt.div, "", trpt.english, trpt.hindi, trpt.marathi, trpt.IT, trpt.economics, trpt.bk, trpt.oc, trpt.sp, trpt.maths, trpt.evs, trpt.pt, trpt.total, trpt.percentage, trpt.grade, trpt.remark, "");
                }

                if (_stdxicommds != null && _stdxicommds.Tables.Count > 0 && _stdxicommds.Tables[0].Rows.Count > 0)
                    return _marksheetReportService.GetAverageReportCollage(_configuration.GetSection("ReportsApi").Value
                    + ApiLookup.Report_Marksheet_AverageReport_XICommerce, _stdxicommds.Tables[0], schoolname,
                    year, teachername, outoftotal);
                else
                    return Report_Messages.NoData;
            }
            else
                return Report_Messages.NoData;
        }

        public string GetAvergageReportForXIScience(ResultReportViewModel model, string standard, string div, string examname, int outoftotal)
        {
            var _context = GetContext();
            string schoolname = "", year = ""; string teachername = "";
            year = GetAcademicYear();
            var schooldetails = _context.Schools.FirstOrDefault();
            if (schooldetails != null)
            {
                schoolname = schooldetails.schoolname;
            }
            var teacherdetails = _context.TeacherDetails.Where(t => t.std == standard &&
                                t.div == div && t.academicyear == GetAcademicYear()).FirstOrDefault();
            if (teacherdetails != null)
                teachername = teacherdetails.teachername;

            StdXIScids _stdxiscids = new StdXIScids();
            var students = GetStudents(model.Standard, model.Division);
            var Exams = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                       && e.std == model.Standard);
            if (Exams != null && Exams.Count() > 0)
            {
                var examSubjects = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                   && s.examname == Exams.FirstOrDefault().id && s.std == model.Standard);

                foreach (var student in students)
                {
                    var trpt = new AverageReportXIModel();
                    trpt.rollno = student.rollno;
                    trpt.grno = student.grno;
                    trpt.studentname = student.fullname;
                    trpt.std = student.state;
                    trpt.div = student.div;

                    foreach (var examSubject in examSubjects)
                    {
                        var subject = _context.Subjects.Where(s => s.isactive == true && s.acamdeicyear == GetAcademicYear()
                                     && s.id == examSubject.subject).FirstOrDefault();
                        var markEntry = _context.StudentMarksheets.Where(sm => sm.isactive == true && sm.academicyear == GetAcademicYear()
                                        && sm.student == student.Id && sm.examsubject == examSubject.subject).FirstOrDefault();
                        if (markEntry != null && subject != null)
                        {
                            if (subject.subject.Equals(ResultCollageSubjectLookup.english))
                            {
                                if (!string.IsNullOrEmpty(markEntry.average))
                                    trpt.english = markEntry.average;
                            }
                            if (subject.subject.Equals(ResultCollageSubjectLookup.hindi))
                            {
                                if (!string.IsNullOrEmpty(markEntry.average))
                                    trpt.hindi = markEntry.average;
                            }
                            if (subject.subject.Equals(ResultCollageSubjectLookup.marathi))
                            {
                                if (!string.IsNullOrEmpty(markEntry.average))
                                    trpt.marathi = markEntry.average;
                            }
                            if (subject.subject.Equals(ResultCollageSubjectLookup.it))
                            {
                                if (!string.IsNullOrEmpty(markEntry.average))
                                    trpt.IT = markEntry.average;
                            }
                            if (subject.subject.Equals(ResultCollageSubjectLookup.eco))
                            {
                                if (!string.IsNullOrEmpty(markEntry.average))
                                    trpt.economics = markEntry.average;
                            }
                            if (subject.subject.Equals(ResultCollageSubjectLookup.math))
                            {
                                if (!string.IsNullOrEmpty(markEntry.average))
                                    trpt.maths = markEntry.average;
                            }
                            if (subject.subject.Equals(ResultCollageSubjectLookup.geog))
                            {
                                if (!string.IsNullOrEmpty(markEntry.average))
                                    trpt.geog = markEntry.average;
                            }
                            if (subject.subject.Equals(ResultCollageSubjectLookup.physics))
                            {
                                if (!string.IsNullOrEmpty(markEntry.average))
                                    trpt.physics = markEntry.average;
                            }
                            if (subject.subject.Equals(ResultCollageSubjectLookup.chemistry))
                            {
                                if (!string.IsNullOrEmpty(markEntry.average))
                                    trpt.chemistry = markEntry.average;
                            }
                            if (subject.subject.Equals(ResultCollageSubjectLookup.biology))
                            {
                                if (!string.IsNullOrEmpty(markEntry.average))
                                    trpt.biology = markEntry.average;
                            }
                            if (subject.subject.Equals(ResultCollageSubjectLookup.evs))
                            {
                                if (!string.IsNullOrEmpty(markEntry.average))
                                    trpt.evs = markEntry.average;
                            }
                            else if (subject.subject.Equals(ResultCollageSubjectLookup.pt))
                            {
                                if (!string.IsNullOrEmpty(markEntry.average))
                                    trpt.pt = markEntry.average;
                            }
                        }
                    }
                    //calculate total
                    trpt.total = "0";
                    if (trpt.english.All(char.IsDigit) && trpt.english.Length > 0)
                    {
                        trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.english)).ToString();
                    }
                    if (trpt.marathi.All(char.IsDigit) && trpt.marathi.Length > 0)
                    {
                        trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.marathi)).ToString();
                    }
                    if (trpt.hindi.All(char.IsDigit) && trpt.hindi.Length > 0)
                    {
                        trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.hindi)).ToString();
                    }
                    if (trpt.IT.All(char.IsDigit) && trpt.IT.Length > 0)
                    {
                        trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.IT)).ToString();
                    }
                    if (trpt.maths.All(char.IsDigit) && trpt.maths.Length > 0)
                    {
                        trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.maths)).ToString();
                    }
                    if (trpt.geog.All(char.IsDigit) && trpt.geog.Length > 0)
                    {
                        trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.geog)).ToString();
                    }
                    if (trpt.physics.All(char.IsDigit) && trpt.physics.Length > 0)
                    {
                        trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.physics)).ToString();
                    }
                    if (trpt.chemistry.All(char.IsDigit) && trpt.chemistry.Length > 0)
                    {
                        trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.chemistry)).ToString();
                    }
                    if (trpt.biology.All(char.IsDigit) && trpt.biology.Length > 0)
                    {
                        trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.biology)).ToString();
                    }
                    trpt.percentage = ((Convert.ToDouble(trpt.total) * 100) / outoftotal).ToString("0.00");
                    _stdxiscids.Tables[0].Rows.Add(trpt.rollno, trpt.grno, trpt.studentname,
                     trpt.std, trpt.div, "", trpt.english, trpt.hindi, trpt.marathi, trpt.IT,
                     trpt.maths, trpt.geog, trpt.physics, trpt.chemistry, trpt.biology,
                     trpt.evs, trpt.pt, trpt.total, trpt.percentage, trpt.grade, trpt.remark,
                     "");

                }

                if (_stdxiscids != null && _stdxiscids.Tables.Count > 0 && _stdxiscids.Tables[0].Rows.Count > 0)
                    return _marksheetReportService.GetAverageReportCollage(_configuration.GetSection("ReportsApi").Value
                    + ApiLookup.Report_Marksheet_AverageReport_XIScience, _stdxiscids.Tables[0], schoolname,
                    year, teachername, outoftotal);
                else
                    return Report_Messages.NoData;
            }
            else
                return Report_Messages.NoData;
        }

        private string GetConsolidatedReportForStd9(ResultReportViewModel model, string standard, string div, string examname)
        {
            var _context = GetContext();
            int sem1total = 600, sem2total = 600;
            var _std9consolidatedds = new Std9ConsolidateddsNew();
            var students = GetStudents(model.Standard, model.Division);

            var Exams = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                       && e.std == model.Standard);
            if (Exams != null && Exams.Count() > 0)
            {
                var examSubjects = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                   && s.examname == Exams.FirstOrDefault().id && s.std == model.Standard);

                foreach (var student in students)
                {
                    string attendance = "";
                    string engtotal = "0", hinditotal = "0", marathitotal = "0", hindisantotal = "0", mathtotal = "0", scitotal = "0", socstudytotal = "0";
                    string engwtotal = "0", engototal = "0", hindiwtotal = "0", hindiototal = "0", marathiwtotal = "0", marathiototal = "0", hinwtotal = "0", hinototal = "0", sanwtotal = "0", sanototal = "0", math1wtotal = "0", math1ototal = "0", math2wtotal = "0", math2ototal = "0", sci1wtotal = "0", sci1ototal = "0", sci2wtotal = "0", sci2ototal = "0", ss1wtotal = "0", ss1ototal = "0", ss2wtotal = "0", ss2ototal = "0";
                    string engwtotal2 = "0", engototal2 = "0", hindiwtotal2 = "0", hindiototal2 = "0", marathiwtotal2 = "0", marathiototal2 = "0", hinwtotal2 = "0", hinototal2 = "0", sanwtotal2 = "0", sanototal2 = "0", math1wtotal2 = "0", math1ototal2 = "0", math2wtotal2 = "0", math2ototal2 = "0", sci1wtotal2 = "0", sci1ototal2 = "0", sci2wtotal2 = "0", sci2ototal2 = "0", ss1wtotal2 = "0", ss1ototal2 = "0", ss2wtotal2 = "0", ss2ototal2 = "0";
                    string engtotal2 = "", hinditotal2 = "", marathitotal2 = "", hindisantotal2 = "", mathtotal2 = "", scitotal2 = "", socstudytotal2 = "";

                    var attendaceEntry = _context.MarksheetAttendances.Where(ma => ma.isactive == true && ma.academicyear == GetAcademicYear()
                                         && ma.student == student.Id).FirstOrDefault();
                    if (attendaceEntry != null)
                    {
                        attendance = attendaceEntry.grandtotal;
                    }
                    ConsolidatedReportStd9Model trpt = null;
                    foreach (var exam in Exams)
                    {
                        DataTable dbtable = new DataTable();
                        trpt = new ConsolidatedReportStd9Model();
                        trpt.rollno = student.rollno;
                        trpt.grno = student.grno;
                        trpt.studentname = student.fullname;
                        trpt.std = student.std;
                        trpt.div = student.div;
                        trpt.examname = exam.examname;
                        trpt.attendance = attendance;
                        var markEntries = _context.StudentMarksheets.Where(sm => sm.isactive == true && sm.academicyear == GetAcademicYear()
                                          && sm.student == student.Id && sm.exam == exam.id);
                        foreach (var mkrows in markEntries)
                        {
                            var subject = string.Empty;
                            var subjectEntry = _context.Subjects.Where(s => s.isactive == true && s.acamdeicyear == GetAcademicYear()
                                          && s.id == mkrows.examsubject).FirstOrDefault();
                            if (subjectEntry != null) subject = subjectEntry.subject;
                            if (subject.Equals(ResultSubjectLookup.eng))
                            {
                                if (!string.IsNullOrEmpty(mkrows.formativetotal))
                                    trpt.engw = mkrows.formativetotal;
                                if (!string.IsNullOrEmpty(mkrows.summativetotal))
                                    trpt.engo = mkrows.summativetotal;
                                if (!string.IsNullOrEmpty(mkrows.grandtotal))
                                    trpt.engt = mkrows.grandtotal;
                                if (!string.IsNullOrEmpty(trpt.engt) && trpt.engt.All(char.IsDigit))
                                {
                                    engtotal = (Convert.ToInt32(engtotal) + Convert.ToInt32(trpt.engt)).ToString();
                                }
                                if (!string.IsNullOrEmpty(trpt.engw) && trpt.engw.All(char.IsDigit))
                                {
                                    engwtotal = (Convert.ToInt32(engwtotal) + Convert.ToInt32(trpt.engw)).ToString();
                                }
                                if (!string.IsNullOrEmpty(trpt.engo) && trpt.engo.All(char.IsDigit))
                                {
                                    engototal = (Convert.ToInt32(engototal) + Convert.ToInt32(trpt.engo)).ToString();
                                }
                            }
                            else if (subject.Equals(ResultSubjectLookup.mar))
                            {
                                if (!string.IsNullOrEmpty(mkrows.formativetotal))
                                    trpt.marw = mkrows.formativetotal;
                                if (!string.IsNullOrEmpty(mkrows.summativetotal))
                                    trpt.maro = mkrows.summativetotal;
                                if (!string.IsNullOrEmpty(mkrows.grandtotal))
                                    trpt.mart = mkrows.grandtotal;
                                if (!string.IsNullOrEmpty(trpt.mart) && trpt.mart.All(char.IsDigit))
                                {
                                    marathitotal = (Convert.ToInt32(marathitotal) + Convert.ToInt32(trpt.mart)).ToString();
                                }
                                if (!string.IsNullOrEmpty(trpt.marw) && trpt.marw.All(char.IsDigit))
                                {
                                    marathiwtotal = (Convert.ToInt32(marathiwtotal) + Convert.ToInt32(trpt.marw)).ToString();
                                }
                                if (!string.IsNullOrEmpty(trpt.maro) && trpt.maro.All(char.IsDigit))
                                {
                                    marathiototal = (Convert.ToInt32(marathiototal) + Convert.ToInt32(trpt.maro)).ToString();
                                }
                            }
                            else if (subject.Equals(ResultSubjectLookup.hindi))
                            {
                                if (!string.IsNullOrEmpty(mkrows.formativetotal))
                                    trpt.hinw = mkrows.formativetotal;
                                if (!string.IsNullOrEmpty(mkrows.summativetotal))
                                    trpt.hino = mkrows.summativetotal;
                                if (!string.IsNullOrEmpty(mkrows.grandtotal))
                                    trpt.hint = mkrows.grandtotal;
                                if (!string.IsNullOrEmpty(trpt.hint) && trpt.hint.All(char.IsDigit))
                                {
                                    hinditotal = (Convert.ToInt32(hinditotal) + Convert.ToInt32(trpt.hint)).ToString();
                                }
                                if (!string.IsNullOrEmpty(trpt.hinw) && trpt.hinw.All(char.IsDigit))
                                {
                                    hindiwtotal = (Convert.ToInt32(hindiwtotal) + Convert.ToInt32(trpt.hinw)).ToString();
                                }
                                if (!string.IsNullOrEmpty(trpt.hino) && trpt.hino.All(char.IsDigit))
                                {
                                    hindiototal = (Convert.ToInt32(hindiototal) + Convert.ToInt32(trpt.hino)).ToString();
                                }
                            }
                            else if (subject.Equals(ResultSubjectLookup.sanskrit))
                            {
                                if (!string.IsNullOrEmpty(mkrows.formativetotal))
                                    trpt.hinw = mkrows.formativetotal;
                                if (!string.IsNullOrEmpty(mkrows.formativetotal))
                                    trpt.hino = mkrows.summativetotal;
                                //trpt.sanw = mkrows["marks40"].ToString();
                                //trpt.sani = mkrows["marks10"].ToString();
                                if (!string.IsNullOrEmpty(mkrows.formativetotal))
                                    trpt.hindisant = mkrows.grandtotal;
                                if (!string.IsNullOrEmpty(trpt.hindisant) && trpt.hindisant.All(char.IsDigit))
                                {
                                    hindisantotal = (Convert.ToInt32(hindisantotal) + Convert.ToInt32(trpt.hindisant)).ToString();
                                }
                                if (!string.IsNullOrEmpty(trpt.hinw) && trpt.hinw.All(char.IsDigit))
                                {
                                    hinwtotal = (Convert.ToInt32(hinwtotal) + Convert.ToInt32(trpt.hinw)).ToString();
                                }
                                if (!string.IsNullOrEmpty(trpt.hino) && trpt.hino.All(char.IsDigit))
                                {
                                    hinototal = (Convert.ToInt32(hinototal) + Convert.ToInt32(trpt.hino)).ToString();
                                }
                                if (!string.IsNullOrEmpty(trpt.sanw) && trpt.sanw.All(char.IsDigit))
                                {
                                    sanwtotal = (Convert.ToInt32(sanwtotal) + Convert.ToInt32(trpt.sanw)).ToString();
                                }
                                if (!string.IsNullOrEmpty(trpt.sani) && trpt.sani.All(char.IsDigit))
                                {
                                    sanototal = (Convert.ToInt32(sanototal) + Convert.ToInt32(trpt.sani)).ToString();
                                }
                            }
                            else if (subject.Equals(ResultSubjectLookup.maths))
                            {
                                if (!string.IsNullOrEmpty(mkrows.formativetotal))
                                    trpt.mathsw = mkrows.formativetotal;
                                if (!string.IsNullOrEmpty(mkrows.summativetotal))
                                    trpt.mathso = mkrows.summativetotal;
                                //trpt.maths2w = mkrows["marks40"].ToString();
                                //trpt.maths2o = mkrows["marks10"].ToString();
                                if (!string.IsNullOrEmpty(mkrows.grandtotal))
                                    trpt.mathst = mkrows.grandtotal;

                                if (!string.IsNullOrEmpty(trpt.mathst) && trpt.mathst.All(char.IsDigit))
                                {
                                    mathtotal = (Convert.ToInt32(mathtotal) + Convert.ToInt32(trpt.mathst)).ToString();
                                }
                                if (!string.IsNullOrEmpty(trpt.mathsw) && trpt.mathsw.All(char.IsDigit))
                                {
                                    math1wtotal = (Convert.ToInt32(math1wtotal) + Convert.ToInt32(trpt.mathsw)).ToString();
                                }
                                if (!string.IsNullOrEmpty(trpt.mathso) && trpt.mathso.All(char.IsDigit))
                                {
                                    math1ototal = (Convert.ToInt32(math1ototal) + Convert.ToInt32(trpt.mathso)).ToString();
                                }
                                if (!string.IsNullOrEmpty(trpt.maths2w) && trpt.maths2w.All(char.IsDigit))
                                {
                                    math2wtotal = (Convert.ToInt32(math2wtotal) + Convert.ToInt32(trpt.maths2w)).ToString();
                                }
                                if (!string.IsNullOrEmpty(trpt.maths2o) && trpt.maths2o.All(char.IsDigit))
                                {
                                    math2ototal = (Convert.ToInt32(math2ototal) + Convert.ToInt32(trpt.maths2o)).ToString();
                                }
                            }
                            else if (subject.Equals(ResultSubjectLookup.sci))
                            {
                                if (!string.IsNullOrEmpty(mkrows.formativetotal))
                                    trpt.sciw = mkrows.formativetotal;
                                if (!string.IsNullOrEmpty(mkrows.summativetotal))
                                    trpt.scio = mkrows.summativetotal;
                                //trpt.sci2w = mkrows["marks40"].ToString();
                                //trpt.sci2o = mkrows["marks10"].ToString();
                                if (!string.IsNullOrEmpty(mkrows.grandtotal))
                                    trpt.scit = mkrows.grandtotal;

                                if (!string.IsNullOrEmpty(trpt.scit) && trpt.scit.All(char.IsDigit))
                                {
                                    scitotal = (Convert.ToInt32(scitotal) + Convert.ToInt32(trpt.scit)).ToString();
                                }
                                if (!string.IsNullOrEmpty(trpt.sciw) && trpt.sciw.All(char.IsDigit))
                                {
                                    sci1wtotal = (Convert.ToInt32(sci1wtotal) + Convert.ToInt32(trpt.sciw)).ToString();
                                }
                                if (!string.IsNullOrEmpty(trpt.scio) && trpt.scio.All(char.IsDigit))
                                {
                                    sci1ototal = (Convert.ToInt32(sci1ototal) + Convert.ToInt32(trpt.scio)).ToString();
                                }
                                if (!string.IsNullOrEmpty(trpt.sci2w) && trpt.sci2w.All(char.IsDigit))
                                {
                                    sci2wtotal = (Convert.ToInt32(sci2wtotal) + Convert.ToInt32(trpt.sci2w)).ToString();
                                }
                                if (trpt.sci2o.All(char.IsDigit) && trpt.sci2o.Length > 0)
                                {
                                    sci2ototal = (Convert.ToInt32(sci2ototal) + Convert.ToInt32(trpt.sci2o)).ToString();
                                }
                            }
                            else if (subject.Equals(ResultSubjectLookup.socstudy))
                            {
                                if (!string.IsNullOrEmpty(mkrows.formativetotal))
                                    trpt.ss1w = mkrows.formativetotal;
                                if (!string.IsNullOrEmpty(mkrows.summativetotal))
                                    trpt.ss1o = mkrows.summativetotal;
                                //trpt.ss2w = mkrows["marks40"].ToString();
                                //trpt.ss2o = mkrows["marks10"].ToString();
                                if (!string.IsNullOrEmpty(mkrows.grandtotal))
                                    trpt.socstudt = mkrows.grandtotal;

                                if (!string.IsNullOrEmpty(trpt.socstudt) && trpt.socstudt.All(char.IsDigit))
                                {
                                    socstudytotal = (Convert.ToInt32(socstudytotal) + Convert.ToInt32(trpt.socstudt)).ToString();
                                }

                                if (!string.IsNullOrEmpty(trpt.ss1w) && trpt.ss1w.All(char.IsDigit))
                                {
                                    ss1wtotal = (Convert.ToInt32(ss1wtotal) + Convert.ToInt32(trpt.ss1w)).ToString();
                                }
                                if (!string.IsNullOrEmpty(trpt.ss1o) && trpt.ss1o.All(char.IsDigit))
                                {
                                    ss1ototal = (Convert.ToInt32(ss1ototal) + Convert.ToInt32(trpt.ss1o)).ToString();
                                }
                                if (!string.IsNullOrEmpty(trpt.ss2w) && trpt.ss2w.All(char.IsDigit))
                                {
                                    ss2wtotal = (Convert.ToInt32(ss2wtotal) + Convert.ToInt32(trpt.ss2w)).ToString();
                                }
                                if (!string.IsNullOrEmpty(trpt.ss2o) && trpt.ss2o.All(char.IsDigit))
                                {
                                    ss2ototal = (Convert.ToInt32(ss2ototal) + Convert.ToInt32(trpt.ss2o)).ToString();
                                }
                            }
                            else if (subject.Equals(ResultSubjectLookup.physicaleducation))
                            {
                                if (!string.IsNullOrEmpty(mkrows.grandtotal))
                                    trpt.pedugrade = mkrows.grandtotal;
                            }
                            else if (subject.Equals(ResultSubjectLookup.sdaa)
                                || subject.Equals(ResultSubjectLookup.we))
                            {
                                if (!string.IsNullOrEmpty(mkrows.grandtotal))
                                    trpt.sdagrade = mkrows.grandtotal;
                            }
                            else if (subject.Equals(ResultSubjectLookup.ds))
                            {
                                if (!string.IsNullOrEmpty(mkrows.grandtotal))
                                    trpt.dsgrade = mkrows.grandtotal;
                            }
                        }
                        //calculate total
                        trpt.total = "0";
                        if (trpt.engt.All(char.IsDigit) && trpt.engt.Length > 0)
                        {
                            trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.engt)).ToString();
                        }
                        if (trpt.mart.All(char.IsDigit) && trpt.mart.Length > 0)
                        {
                            trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.mart)).ToString();
                        }
                        if (trpt.hindit.All(char.IsDigit) && trpt.hindit.Length > 0)
                        {
                            trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.hindit)).ToString();
                        }
                        if (trpt.hindisant.All(char.IsDigit) && trpt.hindisant.Length > 0)
                        {
                            trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.hindisant)).ToString();
                        }
                        if (trpt.mathst.All(char.IsDigit) && trpt.mathst.Length > 0)
                        {
                            trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.mathst)).ToString();
                        }
                        if (trpt.scit.All(char.IsDigit) && trpt.scit.Length > 0)
                        {
                            trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.scit)).ToString();
                        }
                        if (trpt.socstudt.All(char.IsDigit) && trpt.socstudt.Length > 0)
                        {
                            trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.socstudt)).ToString();
                        }
                        if (trpt.examname.Equals(ResultExamLookup.SemesterI))
                        {
                            trpt.percentage = ((Convert.ToDouble(trpt.total) * 100) / sem1total).ToString("0.00");
                        }
                        else if (trpt.examname.Equals(ResultExamLookup.SemesterII))
                        {
                            trpt.percentage = ((Convert.ToDouble(trpt.total) * 100) / sem2total).ToString("0.00");
                        }
                        _std9consolidatedds.Tables[0].Rows.Add(trpt.rollno, trpt.grno, trpt.studentname, trpt.std, trpt.div, trpt.examname, trpt.engw, trpt.engo, trpt.engt, trpt.marw, trpt.maro, trpt.mart, trpt.hinw, trpt.hino, trpt.sanw, trpt.sani, trpt.hindisant, trpt.hindiw, trpt.hindio, trpt.hindit, trpt.mathsw, trpt.mathso, trpt.maths2w, trpt.maths2o, trpt.mathst, trpt.sciw, trpt.scio, trpt.sci2w, trpt.sci2o, trpt.scit, trpt.ss1w, trpt.ss1o, trpt.ss2w, trpt.ss2o, trpt.socstudt, trpt.pedugrade, trpt.sdagrade, trpt.dsgrade, trpt.total, trpt.percentage, trpt.attendance);
                    }
                    engtotal2 = (Convert.ToDouble(engtotal) / 2).ToString("#");
                    marathitotal2 = (Convert.ToDouble(marathitotal) / 2).ToString("#");
                    hinditotal2 = (Convert.ToDouble(hinditotal) / 2).ToString("#");
                    hindisantotal2 = (Convert.ToDouble(hindisantotal) / 2).ToString("#");
                    mathtotal2 = (Convert.ToDouble(mathtotal) / 2).ToString("#");
                    scitotal2 = (Convert.ToDouble(scitotal) / 2).ToString("#");
                    socstudytotal2 = (Convert.ToDouble(socstudytotal) / 2).ToString("#");
                    int total = 0, averagetotal = 0;
                    double percenttotal = 0, averagepercent = 0;
                    total = Convert.ToInt32(engtotal) + Convert.ToInt32(marathitotal) + Convert.ToInt32(hinditotal) + Convert.ToInt32(hindisantotal) + Convert.ToInt32(mathtotal) + Convert.ToInt32(scitotal) + Convert.ToInt32(socstudytotal);
                    // As per principal instruction extra marks should be given to children
                    if (engtotal2.Length > 0 && engtotal2.All(char.IsDigit))
                        averagetotal = averagetotal + Convert.ToInt32(engtotal2);
                    if (marathitotal2.Length > 0 && marathitotal2.All(char.IsDigit))
                        averagetotal = averagetotal + Convert.ToInt32(marathitotal2);
                    if (hinditotal2.Length > 0 && hinditotal2.All(char.IsDigit))
                        averagetotal = averagetotal + Convert.ToInt32(hinditotal2);
                    if (hindisantotal2.Length > 0 && hindisantotal2.All(char.IsDigit))
                        averagetotal = averagetotal + Convert.ToInt32(hindisantotal2);
                    if (mathtotal2.Length > 0 && mathtotal2.All(char.IsDigit))
                        averagetotal = averagetotal + Convert.ToInt32(mathtotal2);
                    if (scitotal2.Length > 0 && scitotal2.All(char.IsDigit))
                        averagetotal = averagetotal + Convert.ToInt32(scitotal2);
                    if (socstudytotal2.Length > 0 && socstudytotal2.All(char.IsDigit))
                        averagetotal = averagetotal + Convert.ToInt32(socstudytotal2);
                    percenttotal = (Convert.ToDouble(total) * 100) / (sem1total + sem2total);
                    averagepercent = (Convert.ToDouble(averagetotal) * 100) / (sem1total);
                    //written and oral average
                    engwtotal2 = (Convert.ToDouble(engwtotal) / 2).ToString("#");
                    engototal2 = (Convert.ToDouble(engototal) / 2).ToString("#");
                    marathiwtotal2 = (Convert.ToDouble(marathiwtotal) / 2).ToString("#");
                    marathiototal2 = (Convert.ToDouble(marathiototal) / 2).ToString("#");
                    hindiwtotal2 = (Convert.ToDouble(hindiwtotal) / 2).ToString("#");
                    hindiototal2 = (Convert.ToDouble(hindiototal) / 2).ToString("#");
                    hinwtotal2 = (Convert.ToDouble(hinwtotal) / 2).ToString("#");
                    hinototal2 = (Convert.ToDouble(hinototal) / 2).ToString("#");
                    sanwtotal2 = (Convert.ToDouble(sanwtotal) / 2).ToString("#");
                    sanototal2 = (Convert.ToDouble(sanototal) / 2).ToString("#");
                    math1wtotal2 = (Convert.ToDouble(math1wtotal) / 2).ToString("#");
                    math1ototal2 = (Convert.ToDouble(math1ototal) / 2).ToString("#");
                    math2wtotal2 = (Convert.ToDouble(math2wtotal) / 2).ToString("#");
                    math2ototal2 = (Convert.ToDouble(math2ototal) / 2).ToString("#");
                    sci1wtotal2 = (Convert.ToDouble(sci1wtotal) / 2).ToString("#");
                    sci1ototal2 = (Convert.ToDouble(sci1ototal) / 2).ToString("#");
                    sci2wtotal2 = (Convert.ToDouble(sci2wtotal) / 2).ToString("#");
                    sci2ototal2 = (Convert.ToDouble(sci2ototal) / 2).ToString("#");
                    ss1wtotal2 = (Convert.ToDouble(ss1wtotal) / 2).ToString("#");
                    ss1ototal2 = (Convert.ToDouble(ss1ototal) / 2).ToString("#");
                    ss2wtotal2 = (Convert.ToDouble(ss2wtotal) / 2).ToString("#");
                    ss2ototal2 = (Convert.ToDouble(ss2ototal) / 2).ToString("#");
                    if (engtotal.Equals("0"))
                    {
                        engtotal = "";
                        engtotal2 = "";
                    }
                    if (marathitotal.Equals("0"))
                    {
                        marathitotal = "";
                        marathitotal2 = "";
                    }
                    if (hinditotal.Equals("0"))
                    {
                        hinditotal = "";
                        hinditotal2 = "";
                    }
                    if (hindisantotal.Equals("0"))
                    {
                        hindisantotal = "";
                        hindisantotal2 = "";
                    }
                    if (mathtotal.Equals("0"))
                    {
                        mathtotal = "";
                        mathtotal2 = "";
                    }
                    if (scitotal.Equals("0"))
                    {
                        scitotal = "";
                        scitotal2 = "";
                    }
                    if (socstudytotal.Equals("0"))
                    {
                        socstudytotal = "";
                        socstudytotal2 = "";
                    }
                    //add total and average
                    _std9consolidatedds.Tables[0].Rows.Add(trpt.rollno, trpt.grno, trpt.studentname, trpt.std, trpt.div, "Total", engwtotal, engototal, engtotal, marathiwtotal, marathiototal, marathitotal, hinwtotal, hinototal, sanwtotal, sanototal, hindisantotal, hindiwtotal, hindiototal, hinditotal, math1wtotal, math1ototal, math2wtotal, math2ototal, mathtotal, sci1wtotal, sci1ototal, sci2wtotal, sci2ototal, scitotal, ss1wtotal, ss1ototal, ss2wtotal, ss2ototal, socstudytotal, "", "", "", total.ToString(), percenttotal.ToString("0.00"), "");
                    _std9consolidatedds.Tables[0].Rows.Add(trpt.rollno, trpt.grno, trpt.studentname, trpt.std, trpt.div, "Average", engwtotal2, engototal2, engtotal2, marathiwtotal2, marathiototal2, marathitotal2, hinwtotal2, hinototal2, sanwtotal2, sanototal2, hindisantotal2, hindiwtotal2, hindiototal2, hinditotal2, math1wtotal2, math1ototal2, math2wtotal2, math2ototal2, mathtotal2, sci1wtotal2, sci1ototal2, sci2wtotal2, sci2ototal2, scitotal2, ss1wtotal2, ss1ototal2, ss2wtotal2, ss2ototal2, socstudytotal2, "", "", "", averagetotal.ToString(), averagepercent.ToString("0.00"), "");
                    _std9consolidatedds.Tables[0].Rows.Add(trpt.rollno, trpt.grno, trpt.studentname, trpt.std, trpt.div, "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "");
                }
                string sddaorwe = "WS";
                string schoolname = "", year = ""; string teachername = "";
                year = GetAcademicYear();
                var schooldetails = _context.Schools.FirstOrDefault();
                if (schooldetails != null)
                {
                    schoolname = schooldetails.schoolname;
                }
                var teacherdetails = _context.TeacherDetails.Where(t => t.std == standard &&
                                    t.div == div && t.academicyear == GetAcademicYear()).FirstOrDefault();
                if (teacherdetails != null)
                    teachername = teacherdetails.teachername;
                if (_std9consolidatedds != null && _std9consolidatedds.Tables.Count > 0 && _std9consolidatedds.Tables[0].Rows.Count > 0)
                    return _marksheetReportService.GetConsolidatedReport(_configuration.GetSection("ReportsApi").Value
                    + ApiLookup.Report_Marksheet_ConsolidatedReport_STD_9, _std9consolidatedds.Tables[0], schoolname,
                    year, teachername, sddaorwe);
                else
                    return Report_Messages.NoData;
            }
            else
                return Report_Messages.NoData;
        }

        private string GetMarkListReportXICommerce(ResultReportViewModel model, string standard, string div, string examname)
        {
            var _context = GetContext();
            int unittotal = 150, sem1total = 300, sem2total = 600;
            StdXICommMarklistds _StdXICommMarklistds = new StdXICommMarklistds();
            var students = GetStudents(model.Standard, model.Division);
            var Exams = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear() &&
                        e.std == model.Standard);
            var examSubjects = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                   && s.examname == Exams.FirstOrDefault().id && s.std == model.Standard);

            if (Exams != null && Exams.Count() > 0)
            {
                foreach (var student in students)
                {
                    string engtotal = "0", hinditotal = "0", marathitotal = "0", ittotal = "0", ecototal = "0", bktotal = "0", octotal = "0", sptotal = "0", mathtotal = "0";
                    string engtotal2 = "", hinditotal2 = "", marathitotal2 = "", ittotal2 = "", ecototal2 = "", bktotal2 = "", octotal2 = "", sptotal2 = "", mathtotal2 = "";
                    MarkListReportCollageModel trpt = null;
                    foreach (var exam in Exams)
                    {
                        DataTable dbtable = new DataTable();
                        trpt = new MarkListReportCollageModel();
                        trpt.rollno = student.rollno;
                        trpt.grno = student.grno;
                        trpt.studentname = student.fullname;
                        trpt.std = student.std;
                        trpt.div = student.div;
                        trpt.examname = exam.examname;
                        foreach (var examsubject in examSubjects)
                        {
                            var subject = string.Empty;
                            var subjectEntry = _context.Subjects.Where(s => s.isactive == true && s.acamdeicyear == GetAcademicYear()
                                          && s.id == examsubject.subject).FirstOrDefault();
                            if (subjectEntry != null) subject = subjectEntry.subject;
                            var markEntry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                            && s.exam == exam.id && s.examsubject == examsubject.subject
                                            && s.student == student.Id).FirstOrDefault();
                            if (markEntry != null)
                            {
                                if (subject.Equals(ResultCollageSubjectLookup.english))
                                {
                                    if (!string.IsNullOrEmpty(markEntry.formativetotal))
                                        trpt.engw = markEntry.formativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.summativetotal))
                                        trpt.engo = markEntry.summativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                        trpt.engt = markEntry.grandtotal;
                                    if (trpt.engt.All(char.IsDigit) && trpt.engt.Length > 0)
                                    {
                                        engtotal = (Convert.ToInt32(engtotal) + Convert.ToInt32(trpt.engt)).ToString();
                                    }
                                }
                                if (subject.Equals(ResultCollageSubjectLookup.hindi))
                                {
                                    if (!string.IsNullOrEmpty(markEntry.formativetotal))
                                        trpt.hindiw = markEntry.formativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.summativetotal))
                                        trpt.hindio = markEntry.summativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                        trpt.hindit = markEntry.grandtotal;
                                    if (trpt.hindit.All(char.IsDigit) && trpt.hindit.Length > 0)
                                    {
                                        hinditotal = (Convert.ToInt32(hinditotal) + Convert.ToInt32(trpt.hindit)).ToString();
                                    }
                                }
                                if (subject.Equals(ResultCollageSubjectLookup.marathi))
                                {
                                    if (!string.IsNullOrEmpty(markEntry.formativetotal))
                                        trpt.marw = markEntry.formativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.summativetotal))
                                        trpt.maro = markEntry.summativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                        trpt.mart = markEntry.grandtotal;
                                    if (trpt.mart.All(char.IsDigit) && trpt.mart.Length > 0)
                                    {
                                        marathitotal = (Convert.ToInt32(marathitotal) + Convert.ToInt32(trpt.mart)).ToString();
                                    }
                                }
                                if (subject.Equals(ResultCollageSubjectLookup.it))
                                {
                                    if (!string.IsNullOrEmpty(markEntry.formativetotal))
                                        trpt.itw = markEntry.formativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.summativetotal))
                                        trpt.ito = markEntry.summativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                        trpt.itt = markEntry.grandtotal;
                                    if (trpt.itt.All(char.IsDigit) && trpt.itt.Length > 0)
                                    {
                                        ittotal = (Convert.ToInt32(ittotal) + Convert.ToInt32(trpt.itt)).ToString();
                                    }
                                }
                                if (subject.Equals(ResultCollageSubjectLookup.eco))
                                {
                                    if (!string.IsNullOrEmpty(markEntry.formativetotal))
                                        trpt.ecow = markEntry.formativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.summativetotal))
                                        trpt.ecoo = markEntry.summativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                        trpt.ecot = markEntry.grandtotal;
                                    if (trpt.ecot.All(char.IsDigit) && trpt.ecot.Length > 0)
                                    {
                                        ecototal = (Convert.ToInt32(ecototal) + Convert.ToInt32(trpt.ecot)).ToString();
                                    }
                                }
                                if (subject.Equals(ResultCollageSubjectLookup.bk))
                                {
                                    if (!string.IsNullOrEmpty(markEntry.formativetotal))
                                        trpt.bkw = markEntry.formativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.summativetotal))
                                        trpt.bko = markEntry.summativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                        trpt.bkt = markEntry.grandtotal;
                                    if (trpt.bkt.All(char.IsDigit) && trpt.bkt.Length > 0)
                                    {
                                        bktotal = (Convert.ToInt32(bktotal) + Convert.ToInt32(trpt.bkt)).ToString();
                                    }
                                }
                                if (subject.Equals(ResultCollageSubjectLookup.oc))
                                {
                                    if (!string.IsNullOrEmpty(markEntry.formativetotal))
                                        trpt.ocw = markEntry.formativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.summativetotal))
                                        trpt.oco = markEntry.summativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                        trpt.oct = markEntry.grandtotal;
                                    if (trpt.oct.All(char.IsDigit) && trpt.oct.Length > 0)
                                    {
                                        octotal = (Convert.ToInt32(octotal) + Convert.ToInt32(trpt.oct)).ToString();
                                    }
                                }
                                if (subject.Equals(ResultCollageSubjectLookup.sp))
                                {
                                    if (!string.IsNullOrEmpty(markEntry.formativetotal))
                                        trpt.spw = markEntry.formativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.summativetotal))
                                        trpt.spo = markEntry.summativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                        trpt.spt = markEntry.grandtotal;
                                    if (trpt.spt.All(char.IsDigit) && trpt.spt.Length > 0)
                                    {
                                        sptotal = (Convert.ToInt32(sptotal) + Convert.ToInt32(trpt.spt)).ToString();
                                    }
                                }
                                if (subject.Equals(ResultCollageSubjectLookup.math))
                                {
                                    if (!string.IsNullOrEmpty(markEntry.formativetotal))
                                        trpt.mathsw = markEntry.formativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.summativetotal))
                                        trpt.mathso = markEntry.summativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                        trpt.mathst = markEntry.grandtotal;
                                    if (trpt.mathst.All(char.IsDigit) && trpt.mathst.Length > 0)
                                    {
                                        mathtotal = (Convert.ToInt32(mathtotal) + Convert.ToInt32(trpt.mathst)).ToString();
                                    }
                                }
                                if (subject.Equals(ResultCollageSubjectLookup.evs))
                                {
                                    if (trpt.examname == ResultCollageExamLookup.u1
                                        || trpt.examname == ResultCollageExamLookup.u2)
                                    {
                                        trpt.evsgrade = " ";
                                    }
                                    else
                                    {
                                        trpt.evsgrade = markEntry.grade;
                                    }
                                }
                                if (subject.Equals(ResultCollageSubjectLookup.pt))
                                {
                                    if (trpt.examname == ResultCollageExamLookup.u1
                                        || trpt.examname == ResultCollageExamLookup.u2)
                                    {
                                        trpt.ptgrade = " ";
                                    }
                                    else
                                    {
                                        trpt.ptgrade = markEntry.grade;
                                    }
                                }
                            }
                        }
                        //calculate total
                        trpt.total = "0";
                        if (trpt.engt.All(char.IsDigit) && trpt.engt.Length > 0)
                        {
                            trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.engt)).ToString();
                        }
                        if (trpt.mart.All(char.IsDigit) && trpt.mart.Length > 0)
                        {
                            trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.mart)).ToString();
                        }
                        if (trpt.hindit.All(char.IsDigit) && trpt.hindit.Length > 0)
                        {
                            trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.hindit)).ToString();
                        }
                        if (trpt.itt.All(char.IsDigit) && trpt.itt.Length > 0)
                        {
                            trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.itt)).ToString();
                        }
                        if (trpt.ecot.All(char.IsDigit) && trpt.ecot.Length > 0)
                        {
                            trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.ecot)).ToString();
                        }
                        if (trpt.bkt.All(char.IsDigit) && trpt.bkt.Length > 0)
                        {
                            trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.bkt)).ToString();
                        }
                        if (trpt.oct.All(char.IsDigit) && trpt.oct.Length > 0)
                        {
                            trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.oct)).ToString();
                        }
                        if (trpt.spt.All(char.IsDigit) && trpt.spt.Length > 0)
                        {
                            trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.spt)).ToString();
                        }
                        if (trpt.mathst.All(char.IsDigit) && trpt.mathst.Length > 0)
                        {
                            trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.mathst)).ToString();
                        }
                        if (trpt.examname.Equals(ResultCollageExamLookup.u1) ||
                            trpt.examname.Equals(ResultCollageExamLookup.u2))
                        {
                            trpt.percentage = ((Convert.ToDouble(trpt.total) * 100) / unittotal).ToString("0.00");
                            trpt.percentage = " ";
                            trpt.total = " ";
                        }
                        else if (trpt.examname.Equals(ResultCollageExamLookup.sem1))
                        {
                            trpt.percentage = ((Convert.ToDouble(trpt.total) * 100) / sem1total).ToString("0.00");
                        }
                        else if (trpt.examname.Equals(ResultCollageExamLookup.sem2))
                        {
                            trpt.percentage = ((Convert.ToDouble(trpt.total) * 100) / sem2total).ToString("0.00");
                        }
                        _StdXICommMarklistds.Tables[0].Rows.Add(trpt.rollno, trpt.grno, trpt.studentname, trpt.std, trpt.div, trpt.examname, trpt.engw, trpt.engo, trpt.engt, trpt.hindiw, trpt.hindio, trpt.hindit, trpt.marw, trpt.maro, trpt.mart, trpt.itw, trpt.ito, trpt.itt, trpt.ecow, trpt.ecoo, trpt.ecot, trpt.bkw, trpt.bko, trpt.bkt, trpt.ocw, trpt.oco, trpt.oct, trpt.spw, trpt.spo, trpt.spt, trpt.mathsw, trpt.mathso, trpt.mathst, trpt.evsgrade, trpt.ptgrade, trpt.total, trpt.percentage);
                    }
                    engtotal2 = (Convert.ToDouble(engtotal) / 2).ToString("##");
                    hinditotal2 = (Convert.ToDouble(hinditotal) / 2).ToString("##");
                    marathitotal2 = (Convert.ToDouble(marathitotal) / 2).ToString("##");
                    ittotal2 = (Convert.ToDouble(ittotal) / 2).ToString("##");
                    ecototal2 = (Convert.ToDouble(ecototal) / 2).ToString("##");
                    octotal2 = (Convert.ToDouble(octotal) / 2).ToString("##");
                    bktotal2 = (Convert.ToDouble(bktotal) / 2).ToString("##");
                    sptotal2 = (Convert.ToDouble(sptotal) / 2).ToString("##");
                    mathtotal2 = (Convert.ToDouble(mathtotal) / 2).ToString("##");

                    string avgtotal = "0", avgpercentage = "0";
                    //avgtotal = (Convert.ToInt32(engtotal2) + Convert.ToInt32(hinditotal2) + Convert.ToInt32(marathitotal2) + Convert.ToInt32(ittotal2) + Convert.ToInt32(ecototal2) + Convert.ToInt32(octotal2) + Convert.ToInt32(bktotal2) + Convert.ToInt32(sptotal2) + Convert.ToInt32(mathtotal2)).ToString();
                    if (engtotal2.Length > 0 && engtotal2.All(char.IsDigit))
                    {
                        avgtotal = (Convert.ToInt32(avgtotal) + Convert.ToInt32(engtotal2)).ToString();
                    }
                    if (hinditotal2.Length > 0 && hinditotal2.All(char.IsDigit))
                    {
                        avgtotal = (Convert.ToInt32(avgtotal) + Convert.ToInt32(hinditotal2)).ToString();
                    }
                    if (marathitotal2.Length > 0 && marathitotal2.All(char.IsDigit))
                    {
                        avgtotal = (Convert.ToInt32(avgtotal) + Convert.ToInt32(marathitotal2)).ToString();
                    }
                    if (ittotal2.Length > 0 && ittotal2.All(char.IsDigit))
                    {
                        avgtotal = (Convert.ToInt32(avgtotal) + Convert.ToInt32(ittotal2)).ToString();
                    }
                    if (ecototal2.Length > 0 && ecototal2.All(char.IsDigit))
                    {
                        avgtotal = (Convert.ToInt32(avgtotal) + Convert.ToInt32(ecototal2)).ToString();
                    }
                    if (octotal2.Length > 0 && octotal2.All(char.IsDigit))
                    {
                        avgtotal = (Convert.ToInt32(avgtotal) + Convert.ToInt32(octotal2)).ToString();
                    }
                    if (bktotal2.Length > 0 && bktotal2.All(char.IsDigit))
                    {
                        avgtotal = (Convert.ToInt32(avgtotal) + Convert.ToInt32(bktotal2)).ToString();
                    }
                    if (sptotal2.Length > 0 && sptotal2.All(char.IsDigit))
                    {
                        avgtotal = (Convert.ToInt32(avgtotal) + Convert.ToInt32(sptotal2)).ToString();
                    }
                    if (mathtotal2.Length > 0 && mathtotal2.All(char.IsDigit))
                    {
                        avgtotal = (Convert.ToInt32(avgtotal) + Convert.ToInt32(mathtotal2)).ToString();
                    }
                    avgpercentage = (Convert.ToDouble(avgtotal) / 6).ToString("0.00");
                    if (engtotal.Equals("0"))
                    {
                        engtotal = "";
                        engtotal2 = "";
                    }
                    if (hinditotal.Equals("0"))
                    {
                        hinditotal = "";
                        hinditotal2 = "";
                    }
                    if (marathitotal.Equals("0"))
                    {
                        marathitotal = "";
                        marathitotal2 = "";
                    }
                    if (ittotal.Equals("0"))
                    {
                        ittotal = "";
                        ittotal2 = "";
                    }
                    if (ecototal.Equals("0"))
                    {
                        ecototal = "";
                        ecototal2 = "";
                    }
                    if (bktotal.Equals("0"))
                    {
                        bktotal = "";
                        bktotal2 = "";
                    }
                    if (octotal.Equals("0"))
                    {
                        octotal = "";
                        octotal2 = "";
                    }
                    if (sptotal.Equals("0"))
                    {
                        sptotal = "";
                        sptotal2 = "";
                    }
                    if (mathtotal.Equals("0"))
                    {
                        mathtotal = "";
                        mathtotal2 = "";
                    }
                    //add total and average
                    _StdXICommMarklistds.Tables[0].Rows.Add(trpt.rollno, trpt.grno, trpt.studentname, trpt.std, trpt.div, "Total", "", "", engtotal, "", "", hinditotal, "", "", marathitotal, "", "", ittotal, "", "", ecototal, "", "", bktotal, "", "", octotal, "", "", sptotal, "", "", mathtotal, "", "", "", "");
                    _StdXICommMarklistds.Tables[0].Rows.Add(trpt.rollno, trpt.grno, trpt.studentname, trpt.std, trpt.div, "Average", "", "", engtotal2, "", "", hinditotal2, "", "", marathitotal2, "", "", ittotal2, "", "", ecototal2, "", "", bktotal2, "", "", octotal2, "", "", sptotal2, "", "", mathtotal2, "", "", avgtotal, avgpercentage);
                    _StdXICommMarklistds.Tables[0].Rows.Add(trpt.rollno, trpt.grno, trpt.studentname, trpt.std, trpt.div, "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "");
                }
            }
            string year = GetAcademicYear();
            string schoolname = string.Empty;
            string teachername = string.Empty;
            var schooldetails = _context.Schools.FirstOrDefault();
            if (schooldetails != null)
            {
                schoolname = schooldetails.schoolname;
            }

            if (_StdXICommMarklistds != null && _StdXICommMarklistds.Tables.Count > 0 && _StdXICommMarklistds.Tables[0].Rows.Count > 0)
                return _marksheetReportService.GetMarkListReport(_configuration.GetSection("ReportsApi").Value
                + ApiLookup.Report_Marksheet_MarkListReport_XICommerce, _StdXICommMarklistds.Tables[0], schoolname,
                year);
            else
                return Report_Messages.NoData;
        }

        private string GetMarkListReportXIScience(ResultReportViewModel model, string standard, string div, string examname)
        {
            var _context = GetContext();
            int unittotal = 150, sem1total = 300, sem2total = 600;
            StdXISciMarklistds _StdXISciMarklistds = new StdXISciMarklistds();
            var students = GetStudents(model.Standard, model.Division);
            var Exams = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear() &&
                        e.std == model.Standard);
            var examSubjects = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                   && s.examname == Exams.FirstOrDefault().id && s.std == model.Standard);

            if (Exams != null && Exams.Count() > 0)
            {
                foreach (var student in students)
                {
                    string engtotal = "0", hinditotal = "0", marathitotal = "0", ittotal = "0", geogtotal = "0", physicstotal = "0", chemtotal = "0", biototal = "0", mathtotal = "0";
                    string engtotal2 = "0", hinditotal2 = "0", marathitotal2 = "0", ittotal2 = "0", geogtotal2 = "0", physicstotal2 = "0", chemtotal2 = "0", biototal2 = "0", mathtotal2 = "0";
                    MarkListReportCollageModel trpt = null;
                    foreach (var exam in Exams)
                    {
                        DataTable dbtable = new DataTable();
                        trpt = new MarkListReportCollageModel();
                        trpt.rollno = student.rollno;
                        trpt.grno = student.grno;
                        trpt.studentname = student.fullname;
                        trpt.std = student.std;
                        trpt.div = student.div;
                        trpt.examname = exam.examname;
                        foreach (var examsubject in examSubjects)
                        {
                            var subject = string.Empty;
                            var subjectEntry = _context.Subjects.Where(s => s.isactive == true && s.acamdeicyear == GetAcademicYear()
                                          && s.id == examsubject.subject).FirstOrDefault();
                            if (subjectEntry != null) subject = subjectEntry.subject;
                            var markEntry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                            && s.exam == exam.id && s.examsubject == examsubject.subject
                                            && s.student == student.Id).FirstOrDefault();
                            if (markEntry != null)
                            {
                                if (subject.Equals(ResultCollageSubjectLookup.english))
                                {
                                    if (!string.IsNullOrEmpty(markEntry.formativetotal))
                                        trpt.engw = markEntry.formativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.summativetotal))
                                        trpt.engo = markEntry.summativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                        trpt.engt = markEntry.grandtotal;
                                    if (trpt.engt.All(char.IsDigit) && trpt.engt.Length > 0)
                                    {
                                        engtotal = (Convert.ToInt32(engtotal) + Convert.ToInt32(trpt.engt)).ToString();
                                    }
                                }
                                if (subject.Equals(ResultCollageSubjectLookup.hindi))
                                {
                                    if (!string.IsNullOrEmpty(markEntry.formativetotal))
                                        trpt.hindiw = markEntry.formativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.summativetotal))
                                        trpt.hindio = markEntry.summativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                        trpt.hindit = markEntry.grandtotal;
                                    if (trpt.hindit.All(char.IsDigit) && trpt.hindit.Length > 0)
                                    {
                                        hinditotal = (Convert.ToInt32(hinditotal) + Convert.ToInt32(trpt.hindit)).ToString();
                                    }
                                }
                                if (subject.Equals(ResultCollageSubjectLookup.marathi))
                                {
                                    if (!string.IsNullOrEmpty(markEntry.formativetotal))
                                        trpt.marw = markEntry.formativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.summativetotal))
                                        trpt.maro = markEntry.summativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                        trpt.mart = markEntry.grandtotal;
                                    if (trpt.mart.All(char.IsDigit) && trpt.mart.Length > 0)
                                    {
                                        marathitotal = (Convert.ToInt32(marathitotal) + Convert.ToInt32(trpt.mart)).ToString();
                                    }
                                }
                                if (subject.Equals(ResultCollageSubjectLookup.it))
                                {
                                    if (!string.IsNullOrEmpty(markEntry.formativetotal))
                                        trpt.itw = markEntry.formativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.summativetotal))
                                        trpt.ito = markEntry.summativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                        trpt.itt = markEntry.grandtotal;
                                    if (trpt.itt.All(char.IsDigit) && trpt.itt.Length > 0)
                                    {
                                        ittotal = (Convert.ToInt32(ittotal) + Convert.ToInt32(trpt.itt)).ToString();
                                    }
                                }
                                if (subject.Equals(ResultCollageSubjectLookup.math))
                                {
                                    if (!string.IsNullOrEmpty(markEntry.formativetotal))
                                        trpt.mathsw = markEntry.formativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.summativetotal))
                                        trpt.mathso = markEntry.summativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                        trpt.mathst = markEntry.grandtotal;
                                    if (trpt.mathst.All(char.IsDigit) && trpt.mathst.Length > 0)
                                    {
                                        mathtotal = (Convert.ToInt32(mathtotal) + Convert.ToInt32(trpt.mathst)).ToString();
                                    }
                                }
                                if (subject.Equals(ResultCollageSubjectLookup.geog))
                                {
                                    if (!string.IsNullOrEmpty(markEntry.formativetotal))
                                        trpt.geogw = markEntry.formativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.summativetotal))
                                        trpt.geogo = markEntry.summativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                        trpt.geogt = markEntry.grandtotal;
                                    if (trpt.geogt.All(char.IsDigit) && trpt.geogt.Length > 0)
                                    {
                                        geogtotal = (Convert.ToInt32(geogtotal) + Convert.ToInt32(trpt.geogt)).ToString();
                                    }
                                }
                                if (subject.Equals(ResultCollageSubjectLookup.physics))
                                {
                                    if (!string.IsNullOrEmpty(markEntry.formativetotal))
                                        trpt.physicsw = markEntry.formativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.summativetotal))
                                        trpt.physicso = markEntry.summativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                        trpt.physicst = markEntry.grandtotal;
                                    if (trpt.physicst.All(char.IsDigit) && trpt.physicst.Length > 0)
                                    {
                                        physicstotal = (Convert.ToInt32(physicstotal) + Convert.ToInt32(trpt.physicst)).ToString();
                                    }
                                }
                                if (subject.Equals(ResultCollageSubjectLookup.chemistry))
                                {
                                    if (!string.IsNullOrEmpty(markEntry.formativetotal))
                                        trpt.chemw = markEntry.formativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.summativetotal))
                                        trpt.chemo = markEntry.summativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                        trpt.chemt = markEntry.grandtotal;
                                    if (trpt.chemt.All(char.IsDigit) && trpt.chemt.Length > 0)
                                    {
                                        chemtotal = (Convert.ToInt32(chemtotal) + Convert.ToInt32(trpt.chemt)).ToString();
                                    }
                                }
                                if (subject.Equals(ResultCollageSubjectLookup.biology))
                                {
                                    if (!string.IsNullOrEmpty(markEntry.formativetotal))
                                        trpt.biow = markEntry.formativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.summativetotal))
                                        trpt.bioo = markEntry.summativetotal;
                                    if (!string.IsNullOrEmpty(markEntry.grandtotal))
                                        trpt.biot = markEntry.grandtotal;
                                    if (trpt.biot.All(char.IsDigit) && trpt.biot.Length > 0)
                                    {
                                        biototal = (Convert.ToInt32(biototal) + Convert.ToInt32(trpt.biot)).ToString();
                                    }
                                }
                                if (subject.Equals(ResultCollageSubjectLookup.evs))
                                {
                                    if (trpt.examname == ResultCollageExamLookup.u1
                                        || trpt.examname == ResultCollageExamLookup.u2)
                                    {
                                        trpt.evsgrade = " ";
                                    }
                                    else
                                    {
                                        trpt.evsgrade = markEntry.grade;
                                    }
                                }
                                if (subject.Equals(ResultCollageSubjectLookup.pt))
                                {
                                    if (trpt.examname == ResultCollageExamLookup.u1
                                        || trpt.examname == ResultCollageExamLookup.u2)
                                    {
                                        trpt.ptgrade = " ";
                                    }
                                    else
                                    {
                                        trpt.ptgrade = markEntry.grade;
                                    }
                                }
                            }
                        }
                        //calculate total
                        trpt.total = "0";
                        if (trpt.engt.All(char.IsDigit) && trpt.engt.Length > 0)
                        {
                            trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.engt)).ToString();
                        }
                        if (trpt.mart.All(char.IsDigit) && trpt.mart.Length > 0)
                        {
                            trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.mart)).ToString();
                        }
                        if (trpt.hindit.All(char.IsDigit) && trpt.hindit.Length > 0)
                        {
                            trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.hindit)).ToString();
                        }
                        if (trpt.itt.All(char.IsDigit) && trpt.itt.Length > 0)
                        {
                            trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.itt)).ToString();
                        }
                        if (trpt.geogt.All(char.IsDigit) && trpt.geogt.Length > 0)
                        {
                            trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.geogt)).ToString();
                        }
                        if (trpt.physicst.All(char.IsDigit) && trpt.physicst.Length > 0)
                        {
                            trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.physicst)).ToString();
                        }
                        if (trpt.chemt.All(char.IsDigit) && trpt.chemt.Length > 0)
                        {
                            trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.chemt)).ToString();
                        }
                        if (trpt.biot.All(char.IsDigit) && trpt.biot.Length > 0)
                        {
                            trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.biot)).ToString();
                        }
                        if (trpt.mathst.All(char.IsDigit) && trpt.mathst.Length > 0)
                        {
                            trpt.total = (Convert.ToInt32(trpt.total) + Convert.ToInt32(trpt.mathst)).ToString();
                        }
                        if (trpt.examname.Equals(ResultCollageExamLookup.u1) || trpt.examname.Equals(ResultCollageExamLookup.u2))
                        {
                            trpt.percentage = ((Convert.ToDouble(trpt.total) * 100) / unittotal).ToString("0.00");
                            trpt.percentage = " ";
                            trpt.total = " ";
                        }
                        else if (trpt.examname.Equals(ResultCollageExamLookup.sem1))
                        {
                            trpt.percentage = ((Convert.ToDouble(trpt.total) * 100) / sem1total).ToString("0.00");
                        }
                        else if (trpt.examname.Equals(ResultCollageExamLookup.sem2))
                        {
                            trpt.percentage = ((Convert.ToDouble(trpt.total) * 100) / sem2total).ToString("0.00");
                        }
                        _StdXISciMarklistds.Tables[0].Rows.Add(trpt.rollno, trpt.grno,
                        trpt.studentname, trpt.std, trpt.div, trpt.examname, trpt.engw,
                        trpt.engo, trpt.engt, trpt.hindiw, trpt.hindio, trpt.hindit,
                        trpt.marw, trpt.maro, trpt.mart, trpt.itw, trpt.ito, trpt.itt,
                        trpt.mathsw, trpt.mathso, trpt.mathst, trpt.geogw, trpt.geogo,
                        trpt.geogt, trpt.physicsw, trpt.physicso, trpt.physicst, trpt.chemw,
                        trpt.chemo, trpt.chemt, trpt.biow, trpt.bioo, trpt.biot,
                        trpt.evsgrade, trpt.ptgrade, trpt.total, trpt.percentage);
                    }

                    engtotal2 = (Convert.ToDouble(engtotal) / 2).ToString("##");
                    hinditotal2 = (Convert.ToDouble(hinditotal) / 2).ToString("##");
                    marathitotal2 = (Convert.ToDouble(marathitotal) / 2).ToString("##");
                    ittotal2 = (Convert.ToDouble(ittotal) / 2).ToString("##");
                    geogtotal2 = (Convert.ToDouble(geogtotal) / 2).ToString("##");
                    physicstotal2 = (Convert.ToDouble(physicstotal) / 2).ToString("##");
                    chemtotal2 = (Convert.ToDouble(chemtotal) / 2).ToString("##");
                    biototal2 = (Convert.ToDouble(biototal) / 2).ToString("##");
                    mathtotal2 = (Convert.ToDouble(mathtotal) / 2).ToString("##");

                    string avgtotal = "0", avgpercentage = "0";
                    if (engtotal2.Length > 0 && engtotal2.All(char.IsDigit))
                    {
                        avgtotal = (Convert.ToInt32(avgtotal) + Convert.ToInt32(engtotal2)).ToString();
                    }
                    if (hinditotal2.Length > 0 && hinditotal2.All(char.IsDigit))
                    {
                        avgtotal = (Convert.ToInt32(avgtotal) + Convert.ToInt32(hinditotal2)).ToString();
                    }
                    if (marathitotal2.Length > 0 && marathitotal2.All(char.IsDigit))
                    {
                        avgtotal = (Convert.ToInt32(avgtotal) + Convert.ToInt32(marathitotal2)).ToString();
                    }
                    if (ittotal2.Length > 0 && ittotal2.All(char.IsDigit))
                    {
                        avgtotal = (Convert.ToInt32(avgtotal) + Convert.ToInt32(ittotal2)).ToString();
                    }
                    if (geogtotal2.Length > 0 && geogtotal2.All(char.IsDigit))
                    {
                        avgtotal = (Convert.ToInt32(avgtotal) + Convert.ToInt32(geogtotal2)).ToString();
                    }
                    if (physicstotal2.Length > 0 && physicstotal2.All(char.IsDigit))
                    {
                        avgtotal = (Convert.ToInt32(avgtotal) + Convert.ToInt32(physicstotal2)).ToString();
                    }
                    if (chemtotal2.Length > 0 && chemtotal2.All(char.IsDigit))
                    {
                        avgtotal = (Convert.ToInt32(avgtotal) + Convert.ToInt32(chemtotal2)).ToString();
                    }
                    if (biototal2.Length > 0 && biototal2.All(char.IsDigit))
                    {
                        avgtotal = (Convert.ToInt32(avgtotal) + Convert.ToInt32(biototal2)).ToString();
                    }
                    if (mathtotal2.Length > 0 && mathtotal2.All(char.IsDigit))
                    {
                        avgtotal = (Convert.ToInt32(avgtotal) + Convert.ToInt32(mathtotal2)).ToString();
                    }
                    avgpercentage = (Convert.ToDouble(avgtotal) / 6).ToString("0.00");
                    if (engtotal.Equals("0"))
                    {
                        engtotal = "";
                        engtotal2 = "";
                    }
                    if (hinditotal.Equals("0"))
                    {
                        hinditotal = "";
                        hinditotal2 = "";
                    }
                    if (marathitotal.Equals("0"))
                    {
                        marathitotal = "";
                        marathitotal2 = "";
                    }
                    if (ittotal.Equals("0"))
                    {
                        ittotal = "";
                        ittotal2 = "";
                    }
                    if (geogtotal.Equals("0"))
                    {
                        geogtotal = "";
                        geogtotal2 = "";
                    }
                    if (physicstotal.Equals("0"))
                    {
                        physicstotal = "";
                        physicstotal2 = "";
                    }
                    if (chemtotal.Equals("0"))
                    {
                        chemtotal = "";
                        chemtotal2 = "";
                    }
                    if (biototal.Equals("0"))
                    {
                        biototal = "";
                        biototal2 = "";
                    }
                    if (mathtotal.Equals("0"))
                    {
                        mathtotal = "";
                        mathtotal2 = "";
                    }

                    //add total and average
                    _StdXISciMarklistds.Tables[0].Rows.Add(trpt.rollno, trpt.grno, trpt.studentname, trpt.std, trpt.div, "Total", "", "", engtotal, "", "", hinditotal, "", "", marathitotal, "", "", ittotal, "", "", mathtotal, "", "", geogtotal, "", "", physicstotal, "", "", chemtotal, "", "", biototal, "", "", "", "");
                    _StdXISciMarklistds.Tables[0].Rows.Add(trpt.rollno, trpt.grno, trpt.studentname, trpt.std, trpt.div, "Average", "", "", engtotal2, "", "", hinditotal2, "", "", marathitotal2, "", "", ittotal2, "", "", mathtotal2, "", "", geogtotal2, "", "", physicstotal2, "", "", chemtotal2, "", "", biototal2, "", "", avgtotal, avgpercentage);
                    _StdXISciMarklistds.Tables[0].Rows.Add(trpt.rollno, trpt.grno, trpt.studentname, trpt.std, trpt.div, "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "");
                }
            }
            string year = GetAcademicYear();
            string schoolname = string.Empty;
            string teachername = string.Empty;
            var schooldetails = _context.Schools.FirstOrDefault();
            if (schooldetails != null)
            {
                schoolname = schooldetails.schoolname;
            }

            if (_StdXISciMarklistds != null && _StdXISciMarklistds.Tables.Count > 0 && _StdXISciMarklistds.Tables[0].Rows.Count > 0)
                return _marksheetReportService.GetMarkListReport(_configuration.GetSection("ReportsApi").Value
                + ApiLookup.Report_Marksheet_MarkListReport_XIScience, _StdXISciMarklistds.Tables[0], schoolname,
                year);
            else
                return Report_Messages.NoData;
        }

        public JsonResult GetDynamicReport(int StandardId)
        {
            var _conetxt = GetContext();
            var dyanmicReports = new List<ValuePairModel>();
            var Standard = _conetxt.Standards.Where(s => s.isactive == true && s.id == StandardId).FirstOrDefault();
            if (Standard != null)
            {
                if (Standard.std == "I" || Standard.std == "II" || Standard.std == "III"
                   || Standard.std == "IV" || Standard.std == "V" || Standard.std == "VI"
                   || Standard.std == "VII")
                {
                    dyanmicReports.Add(new ValuePairModel
                    { Name = MarkSheetDynamicReports_Std1To7.Overall_Summery, Value = MarkSheetDynamicReports_Std1To7.Overall_Summery });
                    dyanmicReports.Add(new ValuePairModel
                    { Name = MarkSheetDynamicReports_Std1To7.Learning_Outcomes_Annual, Value = MarkSheetDynamicReports_Std1To7.Learning_Outcomes_Annual });
                    dyanmicReports.Add(new ValuePairModel
                    { Name = MarkSheetDynamicReports_Std1To7.Class_Teacher, Value = MarkSheetDynamicReports_Std1To7.Class_Teacher });
                    dyanmicReports.Add(new ValuePairModel
                    { Name = MarkSheetDynamicReports_Std1To7.Caste_Percentage, Value = MarkSheetDynamicReports_Std1To7.Caste_Percentage });
                    dyanmicReports.Add(new ValuePairModel
                    { Name = MarkSheetDynamicReports_Std1To7.Std_Grade_Total, Value = MarkSheetDynamicReports_Std1To7.Std_Grade_Total });
                }
                else if (Standard.std == "VIII")
                {
                    dyanmicReports.Add(new ValuePairModel
                    { Name = MarkSheetDynamicReports_Std8.Overall_Summery, Value = MarkSheetDynamicReports_Std8.Overall_Summery });
                    dyanmicReports.Add(new ValuePairModel
                    { Name = MarkSheetDynamicReports_Std8.Learning_Outcomes_Annual, Value = MarkSheetDynamicReports_Std8.Learning_Outcomes_Annual });
                    dyanmicReports.Add(new ValuePairModel
                    { Name = MarkSheetDynamicReports_Std8.Class_Teacher, Value = MarkSheetDynamicReports_Std8.Class_Teacher });
                    dyanmicReports.Add(new ValuePairModel
                    { Name = MarkSheetDynamicReports_Std8.Caste_Percentage, Value = MarkSheetDynamicReports_Std8.Caste_Percentage });
                }
                else if (Standard.std == "IX")
                {
                    dyanmicReports.Add(new ValuePairModel
                    { Name = MarkSheetDynamicReports_Std9.Performance_In_Key_Subjects, Value = MarkSheetDynamicReports_Std9.Performance_In_Key_Subjects });
                    dyanmicReports.Add(new ValuePairModel
                    { Name = MarkSheetDynamicReports_Std9.Learning_Outcomes_Annual, Value = MarkSheetDynamicReports_Std9.Learning_Outcomes_Annual });
                    dyanmicReports.Add(new ValuePairModel
                    { Name = MarkSheetDynamicReports_Std9.Caste_Percentage, Value = MarkSheetDynamicReports_Std9.Caste_Percentage });
                }
                else if (Standard.std == "XI-Commerce")
                {
                    dyanmicReports.Add(new ValuePairModel
                    { Name = MarkSheetDynamicReports_StdXI.Learning_Outcomes_Annual, Value = MarkSheetDynamicReports_StdXI.Learning_Outcomes_Annual });
                    dyanmicReports.Add(new ValuePairModel
                    { Name = MarkSheetDynamicReports_StdXI.Caste_Percentage, Value = MarkSheetDynamicReports_StdXI.Caste_Percentage });
                }
                else if (Standard.std == "XI-Science")
                {
                    dyanmicReports.Add(new ValuePairModel
                    { Name = MarkSheetDynamicReports_StdXI.Learning_Outcomes_Annual, Value = MarkSheetDynamicReports_StdXI.Learning_Outcomes_Annual });
                    dyanmicReports.Add(new ValuePairModel
                    { Name = MarkSheetDynamicReports_StdXI.Caste_Percentage, Value = MarkSheetDynamicReports_StdXI.Caste_Percentage });
                }
                return Json(dyanmicReports);
            }
            else
            {
                return Json(dyanmicReports);
            }
        }

        private string GetOVerallSummaryReportForStdVItoVII(ResultReportViewModel model, string standard, string division)
        {
            var _context = GetContext();
            var exams = new List<ExamModel>();
            if (standard == "V")
            {
                exams = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                           && e.std == model.Standard && (e.examname == ResultExamLookup.Second_Term)).ToList();
            }
            else
            {
                exams = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                          && e.std == model.Standard && (e.examname == ResultExamLookup.Second_Term || e.examname == ResultExamLookup.First_Term)).ToList();
            }
            if (exams.Any())
            {
                string examids = string.Empty;
                int examid = 0;
                foreach (var exam in exams)
                {
                    if (string.IsNullOrEmpty(examids))
                        examids = exam.id.ToString();
                    else
                        examids = examids + "," + exam.id.ToString();

                    examid = exam.id;
                }

                if (model.GeneratePercentage)
                    _reportDbService.CalcuatePercentageIToVII(standard, division, GetAcademicYear(),
                model.Standard, examid, examids);

                int i = 0;
                string Grade = "";
                int eng1 = 0, eng2 = 0, mar1 = 0, mar2 = 0, hin2 = 0, hin1 = 0, evs1 = 0, evs2 = 0, math1 = 0, math2 = 0, sci1 = 0, sci2 = 0, art1 = 0, art2 = 0, wrk1 = 0, wrk2 = 0, pt1 = 0, pt2 = 0, ss1 = 0, ss2 = 0, comp1 = 0, comp2 = 0, mrl1 = 0, mrl2 = 0;
                OverallSummeryData DS = new OverallSummeryData();
                var studentdt = _reportDbService.GetStudentAndMarksTableByStandardAndDiv(standard, division, GetAcademicYear());
                if (exams.Any() && studentdt.Rows.Count > 0)
                {
                    for (i = 1; i <= 10; i++)
                    {
                        int cnt = 0;
                        switch (i)
                        {
                            case 1:
                                Grade = "A-1";
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                eng1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                mar1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                hin1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                math1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                evs1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                art1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                wrk1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                pt1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                sci1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                ss1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                eng2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                mar2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                hin2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                math2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                evs2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                art2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                wrk2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                pt2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                sci2 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                ss2 = cnt;


                                DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                                break;
                            case 2:
                                Grade = "A-2";
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                eng1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                mar1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                hin1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                math1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                evs1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                art1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                wrk1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                pt1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                sci1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                ss1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                eng2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                hin2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                mar2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                math2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                evs2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                art2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                wrk2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                pt2 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                sci2 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                ss2 = cnt;
                                DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                                break;

                            case 3:
                                Grade = "B-1";
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                eng1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                mar1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                hin1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                math1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                evs1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                art1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                wrk1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                pt1 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                sci1 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                ss1 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                eng2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                mar2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                hin2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                math2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                evs2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                art2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                wrk2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                pt2 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                sci2 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                ss2 = cnt;
                                DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                                break;
                            case 4:
                                Grade = "B-2";
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                eng1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                mar1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                hin1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                math1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                evs1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                art1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                wrk1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                pt1 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                sci1 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                ss1 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                eng2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                hin2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                mar2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                math2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                evs2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                art2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                wrk2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                pt2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                sci2 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                ss2 = cnt;
                                DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                                break;
                            case 5:
                                Grade = "C-1";
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                eng1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                mar1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                hin1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                math1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                evs1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                art1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                wrk1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                pt1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                sci1 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                ss1 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                eng2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                mar2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                hin2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                math2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                evs2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                art2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                wrk2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                pt2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                sci2 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                ss2 = cnt;

                                DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                                break;
                            case 6:
                                Grade = "C-2";
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                eng1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                mar1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                hin1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                math1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                evs1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                art1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                wrk1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                pt1 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                sci1 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                ss1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                eng2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                mar2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                hin2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                math2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                evs2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                art2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                wrk2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                pt2 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                sci2 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                ss2 = cnt;

                                DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                                break;
                            case 7:
                                Grade = "D";
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                                eng1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                                mar1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                                hin1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                                math1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                                evs1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                                art1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                                wrk1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                                pt1 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                                sci1 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                                ss1 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                                eng2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                                hin2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                                mar2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                                math2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                                evs2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                                art2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                                wrk2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                                pt2 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                                sci2 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                                ss2 = cnt;
                                DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                                break;
                            case 8:
                                Grade = "E-1";
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                eng1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                mar1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                hin1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                math1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                evs1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                art1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                wrk1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                pt1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                sci1 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                ss1 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                eng2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                hin2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                mar2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                math2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                evs2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                art2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                wrk2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                pt2 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                sci2 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                ss2 = cnt;
                                DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                                break;
                            case 9:
                                Grade = "E-2";
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                eng1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                mar1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                hin1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                math1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                evs1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                art1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                wrk1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                pt1 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                sci1 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                ss1 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                eng2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                mar2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                hin2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                math2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                evs2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                art2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                wrk2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                pt2 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                sci2 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                ss2 = cnt;

                                DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                                break;

                            case 10:
                                Grade = "AB";
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                                eng1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                                mar1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                                hin1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                                math1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                                evs1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                                art1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                                wrk1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                                pt1 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                                sci1 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                                ss1 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                                eng2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                                hin2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                                mar2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                                math2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                                evs2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                                art2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                                wrk2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                                pt2 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                                sci2 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                                ss2 = cnt;
                                DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                                break;
                        }
                    }
                    string engtr = "", martr = "", hin = "", mathtr = "", evstr = "", hintr = "", arttr = "", wrktr = "", pttr = "", scitr = "", sstr = "", mrtr = "";

                    var engtrEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                     && t.std == standard && t.div == division &&
                                     t.subjectname == ResultSubjectLookup.eng).FirstOrDefault();
                    if (engtrEntry != null)
                        engtr = engtrEntry.teachername;

                    var martrEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                     && t.std == standard && t.div == division &&
                                     t.subjectname == ResultSubjectLookup.mar).FirstOrDefault();
                    if (martrEntry != null)
                        martr = martrEntry.teachername;

                    var hintrEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                     && t.std == standard && t.div == division &&
                                     t.subjectname == ResultSubjectLookup.hindi).FirstOrDefault();
                    if (hintrEntry != null)
                        hintr = hintrEntry.teachername;

                    var mathtrEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                     && t.std == standard && t.div == division &&
                                     t.subjectname == ResultSubjectLookup.maths).FirstOrDefault();
                    if (mathtrEntry != null)
                        mathtr = mathtrEntry.teachername;

                    var sciEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                     && t.std == standard && t.div == division &&
                                     t.subjectname == ResultSubjectLookup.sci).FirstOrDefault();
                    if (sciEntry != null)
                        scitr = sciEntry.teachername;

                    var socstdEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                     && t.std == standard && t.div == division &&
                                     t.subjectname == ResultSubjectLookup.socstudy).FirstOrDefault();
                    if (socstdEntry != null)
                        sstr = socstdEntry.teachername;

                    var evsEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                     && t.std == standard && t.div == division &&
                                     t.subjectname == ResultSubjectLookup.evs).FirstOrDefault();
                    if (evsEntry != null)
                        evstr = evsEntry.teachername;

                    var arttrEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                     && t.std == standard && t.div == division &&
                                     t.subjectname == ResultSubjectLookup.art).FirstOrDefault();
                    if (arttrEntry != null)
                        arttr = arttrEntry.teachername;

                    var wrktrEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                     && t.std == standard && t.div == division &&
                                     t.subjectname == ResultSubjectLookup.we).FirstOrDefault();
                    if (wrktrEntry != null)
                        wrktr = wrktrEntry.teachername;

                    var pttrEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                     && t.std == standard && t.div == division &&
                                     t.subjectname == ResultSubjectLookup.pt).FirstOrDefault();
                    if (pttrEntry != null)
                        pttr = pttrEntry.teachername;


                    string teachername = "";
                    string schoolname = string.Empty;
                    var schoolEntry = _context.Schools.FirstOrDefault();
                    if (schoolEntry != null)
                        schoolname = schoolEntry.schoolname;
                    var teacherEntry = _context.TeacherDetails.Where(a => a.isactive == true && a.academicyear == GetAcademicYear()
                                       && a.std == standard && a.div == division).FirstOrDefault();
                    if (teacherEntry != null)
                        teachername = teacherEntry.teachername;

                    var hm_name = string.Empty;
                    var year = GetAcademicYear();

                    if (DS != null && DS.Tables.Count > 0 && DS.Tables[0].Rows.Count > 0)
                        return _marksheetReportService.GetVIToVIIOverallSummaryReport(_configuration.GetSection("ReportsApi").Value
                        + ApiLookup.Report_Marksheet_SummaryReport_VIToVIIOverallSummaryReport, DS.Tables[0],
                        standard, division, teachername, hm_name, schoolname, scitr, sstr, pttr, hintr,
                        martr, engtr, mathtr, wrktr, arttr, year);
                    else
                        return Report_Messages.NoData;
                }
                else
                    return Report_Messages.NoData;
            }
            else
                return Report_Messages.NoData;
        }

        private string GetOVerallSummaryReportForStdIIItoV(ResultReportViewModel model, string standard, string division)
        {
            var _context = GetContext();
            var exams = new List<ExamModel>();
            if (standard == "V")
            {
                exams = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                           && e.std == model.Standard && (e.examname == ResultExamLookup.Second_Term)).ToList();
            }
            else
            {
                exams = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                          && e.std == model.Standard && (e.examname == ResultExamLookup.Second_Term || e.examname == ResultExamLookup.First_Term)).ToList();
            }
            if (exams.Any())
            {
                string examids = string.Empty;
                int examid = 0;
                foreach (var exam in exams)
                {
                    if (string.IsNullOrEmpty(examids))
                        examids = exam.id.ToString();
                    else
                        examids = examids + "," + exam.id.ToString();

                    examid = exam.id;
                }

                if (model.GeneratePercentage)
                    _reportDbService.CalcuatePercentageIToVII(standard, division, GetAcademicYear(),
                model.Standard, examid, examids);

                int i = 0;
                string Grade = "";
                int eng1 = 0, eng2 = 0, mar1 = 0, mar2 = 0, hin2 = 0, hin1 = 0, evs1 = 0, evs2 = 0, math1 = 0, math2 = 0, sci1 = 0, sci2 = 0, art1 = 0, art2 = 0, wrk1 = 0, wrk2 = 0, pt1 = 0, pt2 = 0, ss1 = 0, ss2 = 0, comp1 = 0, comp2 = 0, mrl1 = 0, mrl2 = 0;
                OverallSummeryData DS = new OverallSummeryData();
                var studentdt = _reportDbService.GetStudentAndMarksTableByStandardAndDiv(standard, division, GetAcademicYear());
                if (exams.Any() && studentdt.Rows.Count > 0)
                {
                    for (i = 1; i <= 10; i++)
                    {
                        int cnt = 0;
                        switch (i)
                        {
                            case 1:
                                Grade = "A-1";
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                eng1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                mar1 = cnt;
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                hin1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                math1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                evs1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                art1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                wrk1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                pt1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                eng2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                mar2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                hin2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                math2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                evs2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                art2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                wrk2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                pt2 = cnt;

                                DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                                break;
                            case 2:
                                Grade = "A-2";
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                eng1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                mar1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                hin1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                math1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                evs1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                art1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                wrk1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                pt1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                eng2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                hin2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                mar2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                math2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                evs2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                art2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                wrk2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                pt2 = cnt;

                                DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                                break;

                            case 3:
                                Grade = "B-1";
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                eng1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                mar1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                hin1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                math1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                evs1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                art1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                wrk1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                pt1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                eng2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                mar2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                hin2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                math2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                evs2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                art2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                wrk2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                pt2 = cnt;

                                DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                                break;
                            case 4:
                                Grade = "B-2";
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                eng1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                mar1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                hin1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                math1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                evs1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                art1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                wrk1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                pt1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                eng2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                hin2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                mar2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                math2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                evs2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                art2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                wrk2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                pt2 = cnt;

                                DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                                break;
                            case 5:
                                Grade = "C-1";
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                eng1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                mar1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                hin1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                math1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                evs1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                art1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                wrk1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                pt1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                eng2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                mar2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                hin2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                math2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                evs2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                art2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                wrk2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                pt2 = cnt;

                                DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                                break;
                            case 6:
                                Grade = "C-2";
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                eng1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                mar1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                hin1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                math1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                evs1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                art1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                wrk1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                pt1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                eng2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                mar2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                hin2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                math2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                evs2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                art2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                wrk2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                pt2 = cnt;

                                DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                                break;
                            case 7:
                                Grade = "D";
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                                eng1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                                mar1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                                hin1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                                math1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                                evs1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                                art1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                                wrk1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                                pt1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                                eng2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                                hin2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                                mar2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                                math2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                                evs2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                                art2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                                wrk2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                                pt2 = cnt;

                                DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                                break;
                            case 8:
                                Grade = "E-1";
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                eng1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                mar1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                hin1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                math1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                evs1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                art1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                wrk1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                pt1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                eng2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                hin2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                mar2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                math2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                evs2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                art2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                wrk2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                pt2 = cnt;

                                DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                                break;
                            case 9:
                                Grade = "E-2";
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                eng1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                mar1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                hin1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                math1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                evs1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                art1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                wrk1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                pt1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                eng2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                mar2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                hin2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                math2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                evs2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                art2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                wrk2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                pt2 = cnt;

                                DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                                break;

                            case 10:
                                Grade = "AB";
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                                eng1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                                mar1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                                hin1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                                math1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                                evs1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                                art1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                                wrk1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                                pt1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                                eng2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                                hin2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                                mar2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                                math2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                                evs2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                                art2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                                wrk2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                                pt2 = cnt;

                                DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                                break;
                        }
                    }

                    string engtr = "", martr = "", hin = "", mathtr = "", evstr = "", hintr = "", arttr = "", wrktr = "", pttr = "", sgtr = "", comptr = "", mrtr = "";

                    var engtrEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                     && t.std == standard && t.div == division &&
                                     t.subjectname == ResultSubjectLookup.eng).FirstOrDefault();
                    if (engtrEntry != null)
                        engtr = engtrEntry.teachername;

                    var martrEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                     && t.std == standard && t.div == division &&
                                     t.subjectname == ResultSubjectLookup.mar).FirstOrDefault();
                    if (martrEntry != null)
                        martr = martrEntry.teachername;

                    var hinditrEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                    && t.std == standard && t.div == division &&
                                    t.subjectname == ResultSubjectLookup.hindi).FirstOrDefault();
                    if (hinditrEntry != null)
                        hintr = hinditrEntry.teachername;

                    var mathtrEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                     && t.std == standard && t.div == division &&
                                     t.subjectname == ResultSubjectLookup.maths).FirstOrDefault();
                    if (mathtrEntry != null)
                        mathtr = mathtrEntry.teachername;

                    var evsEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                     && t.std == standard && t.div == division &&
                                     t.subjectname == ResultSubjectLookup.evs).FirstOrDefault();
                    if (evsEntry != null)
                        evstr = evsEntry.teachername;

                    var arttrEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                     && t.std == standard && t.div == division &&
                                     t.subjectname == ResultSubjectLookup.art).FirstOrDefault();
                    if (arttrEntry != null)
                        arttr = arttrEntry.teachername;

                    var wrktrEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                     && t.std == standard && t.div == division &&
                                     t.subjectname == ResultSubjectLookup.we).FirstOrDefault();
                    if (wrktrEntry != null)
                        wrktr = wrktrEntry.teachername;

                    var pttrEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                     && t.std == standard && t.div == division &&
                                     t.subjectname == ResultSubjectLookup.pt).FirstOrDefault();
                    if (pttrEntry != null)
                        pttr = pttrEntry.teachername;


                    string teachername = "";
                    string schoolname = string.Empty;
                    var schoolEntry = _context.Schools.FirstOrDefault();
                    if (schoolEntry != null)
                        schoolname = schoolEntry.schoolname;
                    var teacherEntry = _context.TeacherDetails.Where(a => a.isactive == true && a.academicyear == GetAcademicYear()
                                       && a.std == standard && a.div == division).FirstOrDefault();
                    if (teacherEntry != null)
                        teachername = teacherEntry.teachername;

                    var hm_name = string.Empty;
                    var year = GetAcademicYear();

                    if (DS != null && DS.Tables.Count > 0 && DS.Tables[0].Rows.Count > 0)
                        return _marksheetReportService.GetIIIToVOverallSummaryReport(_configuration.GetSection("ReportsApi").Value
                        + ApiLookup.Report_Marksheet_SummaryReport_IIIToVOverallSummaryReport, DS.Tables[0],
                        standard, division, teachername, hm_name, schoolname, pttr, hintr, martr, engtr, mathtr, evstr,
                        wrktr, arttr, year);
                    else
                        return Report_Messages.NoData;
                }
                else
                    return Report_Messages.NoData;
            }
            else
                return Report_Messages.NoData;
        }

        private string GetOVerallSummaryReportForStdItoII(ResultReportViewModel model, string standard, string division)
        {
            var _context = GetContext();
            var exams = new List<ExamModel>();
            if (standard == "V")
            {
                exams = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                           && e.std == model.Standard && (e.examname == ResultExamLookup.Second_Term)).ToList();
            }
            else
            {
                exams = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                          && e.std == model.Standard && (e.examname == ResultExamLookup.Second_Term || e.examname == ResultExamLookup.First_Term)).ToList();
            }
            if (exams.Any())
            {
                string examids = string.Empty;
                int examid = 0;
                foreach (var exam in exams)
                {
                    if (string.IsNullOrEmpty(examids))
                        examids = exam.id.ToString();
                    else
                        examids = examids + "," + exam.id.ToString();

                    examid = exam.id;
                }

                if (model.GeneratePercentage)
                    _reportDbService.CalcuatePercentageIToVII(standard, division, GetAcademicYear(),
                model.Standard, examid, examids);

                int i = 0;
                string Grade = "";
                int eng1 = 0, eng2 = 0, mar1 = 0, mar2 = 0, hin2 = 0, hin1 = 0, evs1 = 0, evs2 = 0, math1 = 0, math2 = 0, sci1 = 0, sci2 = 0, art1 = 0, art2 = 0, wrk1 = 0, wrk2 = 0, pt1 = 0, pt2 = 0, ss1 = 0, ss2 = 0, comp1 = 0, comp2 = 0, mrl1 = 0, mrl2 = 0;
                OverallSummeryData DS = new OverallSummeryData();
                var studentdt = _reportDbService.GetStudentAndMarksTableByStandardAndDiv(standard, division, GetAcademicYear());
                if (exams.Any() && studentdt.Rows.Count > 0)
                {
                    for (i = 1; i <= 10; i++)
                    {
                        int cnt = 0;
                        switch (i)
                        {
                            case 1:
                                Grade = "A-1";
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                eng1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                mar1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                math1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                evs1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                art1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                wrk1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                pt1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                eng2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                mar2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                math2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                evs2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                art2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                wrk2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                                pt2 = cnt;

                                DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                                break;
                            case 2:
                                Grade = "A-2";
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                eng1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                mar1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                math1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                evs1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                art1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                wrk1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                pt1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                eng2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                mar2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                math2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                evs2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                art2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                wrk2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                                pt2 = cnt;

                                DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                                break;

                            case 3:
                                Grade = "B-1";
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                eng1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                mar1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                math1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                evs1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                art1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                wrk1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                pt1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                eng2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                mar2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                math2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                evs2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                art2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                wrk2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                                pt2 = cnt;

                                DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                                break;
                            case 4:
                                Grade = "B-2";
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                eng1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                mar1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                math1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                evs1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                art1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                wrk1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                pt1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                eng2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                mar2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                math2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                evs2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                art2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                wrk2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                                pt2 = cnt;

                                DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                                break;
                            case 5:
                                Grade = "C-1";
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                eng1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                mar1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                math1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                evs1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                art1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                wrk1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                pt1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                eng2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                mar2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                math2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                evs2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                art2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                wrk2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                                pt2 = cnt;

                                DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                                break;
                            case 6:
                                Grade = "C-2";
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                eng1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                mar1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                math1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                evs1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                art1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                wrk1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                pt1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                eng2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                mar2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                math2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                evs2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                art2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                wrk2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                                pt2 = cnt;

                                DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                                break;
                            case 7:
                                Grade = "D";
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                                eng1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                                mar1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                                math1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                                evs1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                                art1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                                wrk1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                                pt1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                                eng2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                                mar2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                                math2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                                evs2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                                art2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                                wrk2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                                pt2 = cnt;

                                DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                                break;
                            case 8:
                                Grade = "E-1";
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                eng1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                mar1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                math1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                evs1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                art1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                wrk1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                pt1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                eng2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                mar2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                math2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                evs2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                art2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                wrk2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                                pt2 = cnt;

                                DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                                break;
                            case 9:
                                Grade = "E-2";
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                eng1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                mar1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                math1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                evs1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                art1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                wrk1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                pt1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                eng2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                mar2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                math2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                evs2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                art2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                wrk2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                                pt2 = cnt;

                                DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                                break;

                            case 10:
                                Grade = "AB";
                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                                eng1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                                mar1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                                math1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                                evs1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                                art1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                                wrk1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                                pt1 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                                eng2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                                mar2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                                math2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.evs) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                                evs2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                                art2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                                wrk2 = cnt;

                                cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                                pt2 = cnt;

                                DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                                break;
                        }
                    }

                    string engtr = "", martr = "", hin = "", mathtr = "", evstr = "", evs2tr = "", arttr = "", wrktr = "", pttr = "", sgtr = "", comptr = "", mrtr = "";

                    var engtrEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                     && t.std == standard && t.div == division &&
                                     t.subjectname == ResultSubjectLookup.eng).FirstOrDefault();
                    if (engtrEntry != null)
                        engtr = engtrEntry.teachername;

                    var martrEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                     && t.std == standard && t.div == division &&
                                     t.subjectname == ResultSubjectLookup.mar).FirstOrDefault();
                    if (martrEntry != null)
                        martr = martrEntry.teachername;

                    var mathtrEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                     && t.std == standard && t.div == division &&
                                     t.subjectname == ResultSubjectLookup.maths).FirstOrDefault();
                    if (mathtrEntry != null)
                        mathtr = mathtrEntry.teachername;

                    var evsEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                     && t.std == standard && t.div == division &&
                                     t.subjectname == ResultSubjectLookup.evs).FirstOrDefault();
                    if (evsEntry != null)
                        evstr = evsEntry.teachername;

                    var arttrEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                     && t.std == standard && t.div == division &&
                                     t.subjectname == ResultSubjectLookup.art).FirstOrDefault();
                    if (arttrEntry != null)
                        arttr = arttrEntry.teachername;

                    var wrktrEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                     && t.std == standard && t.div == division &&
                                     t.subjectname == ResultSubjectLookup.we).FirstOrDefault();
                    if (wrktrEntry != null)
                        wrktr = wrktrEntry.teachername;

                    var pttrEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                     && t.std == standard && t.div == division &&
                                     t.subjectname == ResultSubjectLookup.pt).FirstOrDefault();
                    if (pttrEntry != null)
                        pttr = pttrEntry.teachername;


                    string teachername = "";
                    string schoolname = string.Empty;
                    var schoolEntry = _context.Schools.FirstOrDefault();
                    if (schoolEntry != null)
                        schoolname = schoolEntry.schoolname;
                    var teacherEntry = _context.TeacherDetails.Where(a => a.isactive == true && a.academicyear == GetAcademicYear()
                                       && a.std == standard && a.div == division).FirstOrDefault();
                    if (teacherEntry != null)
                        teachername = teacherEntry.teachername;

                    var hm_name = string.Empty;
                    var year = GetAcademicYear();

                    if (DS != null && DS.Tables.Count > 0 && DS.Tables[0].Rows.Count > 0)
                        return _marksheetReportService.GetIToIIOverallSummaryReport(_configuration.GetSection("ReportsApi").Value
                        + ApiLookup.Report_Marksheet_SummaryReport_IToIIOverallSummaryReport, DS.Tables[0],
                        standard, division, teachername, hm_name, schoolname, pttr, martr, engtr, mathtr, evstr,
                        wrktr, arttr, year);
                    else
                        return Report_Messages.NoData;
                }
                else
                    return Report_Messages.NoData;
            }
            else
                return Report_Messages.NoData;
        }

        private string GetLearingOutcomeAnnualReportForStdV(ResultReportViewModel model, string standard, string division)
        {
            var _context = GetContext();
            var exams = new List<ExamModel>();
            if (standard == "V")
            {
                exams = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                           && e.std == model.Standard && (e.examname == ResultExamLookup.Second_Term)).ToList();
            }
            else
            {
                exams = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                          && e.std == model.Standard && (e.examname == ResultExamLookup.Second_Term || e.examname == ResultExamLookup.First_Term)).ToList();
            }
            if (exams.Any())
            {
                string examids = string.Empty;
                int examid = 0;
                foreach (var exam in exams)
                {
                    if (string.IsNullOrEmpty(examids))
                        examids = exam.id.ToString();
                    else
                        examids = examids + "," + exam.id.ToString();

                    examid = exam.id;
                }

                if (model.GeneratePercentage)
                    _reportDbService.CalcuatePercentageIToVII(standard, division, GetAcademicYear(),
                model.Standard, examid, examids);

                string lessthirty = "0", thirtythee = "0", fourtyione = "0", fiftyone = "0", sixtyone = "0", seventyone = "0", eightyone = "0", nintyone = "0";
                lessthirty = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                             GetAcademicYear(), "0", "32.49");

                thirtythee = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                             GetAcademicYear(), "32.50", "40.49");

                fourtyione = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                             GetAcademicYear(), "40.50", "50.49");

                fiftyone = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                             GetAcademicYear(), "50.50", "60.49");

                sixtyone = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                             GetAcademicYear(), "60.50", "70.49");

                seventyone = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                             GetAcademicYear(), "70.50", "80.49");

                eightyone = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                             GetAcademicYear(), "80.50", "90.49");

                nintyone = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                             GetAcademicYear(), "90.50", "100.00");

                string schoolname = "", year = "", teachername = "";
                year = GetAcademicYear();
                var schooldetails = _context.Schools.FirstOrDefault();
                if (schooldetails != null)
                {
                    schoolname = schooldetails.schoolname;
                }
                var teacherdetails = _context.TeacherDetails.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                     && t.std == standard && t.div == division).FirstOrDefault();
                if (teacherdetails != null)
                {
                    teachername = teacherdetails.teachername;
                }
                var classstrenth = _context.Students.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.std == standard && s.div == division).Count();
                return _marksheetReportService.GetLearingOutcomeItoVII(_configuration.GetSection("ReportsApi").Value
               + ApiLookup.Report_Marksheet_SummaryReport_VLearningOutcome, standard,
               division, lessthirty, thirtythee, fourtyione, fiftyone, sixtyone, seventyone, eightyone,
               nintyone, schoolname, teachername, classstrenth, year);

            }
            else
                return Report_Messages.NoData;
        }

        private string GetLearingOutcomeAnnualReportForStd1to7(ResultReportViewModel model, string standard, string division)
        {
            var _context = GetContext();
            var exams = new List<ExamModel>();
            if (standard == "V")
            {
                exams = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                           && e.std == model.Standard && (e.examname == ResultExamLookup.Second_Term)).ToList();
            }
            else
            {
                exams = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                          && e.std == model.Standard && (e.examname == ResultExamLookup.Second_Term || e.examname == ResultExamLookup.First_Term)).ToList();
            }
            if (exams.Any())
            {
                string examids = string.Empty;
                int examid = 0;
                foreach (var exam in exams)
                {
                    if (string.IsNullOrEmpty(examids))
                        examids = exam.id.ToString();
                    else
                        examids = examids + "," + exam.id.ToString();

                    examid = exam.id;
                }

                if (model.GeneratePercentage)
                    _reportDbService.CalcuatePercentageIToVII(standard, division, GetAcademicYear(),
                model.Standard, examid, examids);

                string lessthirty = "0", thirtythee = "0", fourtyione = "0", fiftyone = "0", sixtyone = "0", seventyone = "0", eightyone = "0", nintyone = "0";
                lessthirty = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                             GetAcademicYear(), "0", "32.49");

                thirtythee = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                             GetAcademicYear(), "32.50", "40.49");

                fourtyione = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                             GetAcademicYear(), "40.50", "50.49");

                fiftyone = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                             GetAcademicYear(), "50.50", "60.49");

                sixtyone = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                             GetAcademicYear(), "60.50", "70.49");

                seventyone = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                             GetAcademicYear(), "70.50", "80.49");

                eightyone = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                             GetAcademicYear(), "80.50", "90.49");

                nintyone = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                             GetAcademicYear(), "90.50", "100.00");

                string schoolname = "", year = "", teachername = "";
                year = GetAcademicYear();
                var schooldetails = _context.Schools.FirstOrDefault();
                if (schooldetails != null)
                {
                    schoolname = schooldetails.schoolname;
                }
                var teacherdetails = _context.TeacherDetails.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                     && t.std == standard && t.div == division).FirstOrDefault();
                if (teacherdetails != null)
                {
                    teachername = teacherdetails.teachername;
                }
                var classstrenth = _context.Students.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.std == standard && s.div == division).Count();
                return _marksheetReportService.GetLearingOutcomeItoVII(_configuration.GetSection("ReportsApi").Value
               + ApiLookup.Report_Marksheet_SummaryReport_ItoVIILearningOutcome, standard,
               division, lessthirty, thirtythee, fourtyione, fiftyone, sixtyone, seventyone, eightyone,
               nintyone, schoolname, teachername, classstrenth, year);

                return Report_Messages.NoData;
            }
            else
                return Report_Messages.NoData;
        }

        private string GetClaasTeacherReportForStd1to7(ResultReportViewModel model, string standard, string division)
        {
            var _context = GetContext();
            var exams = new List<ExamModel>();
            if (standard == "V")
            {
                exams = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                           && e.std == model.Standard && (e.examname == ResultExamLookup.Second_Term)).ToList();
            }
            else
            {
                exams = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                          && e.std == model.Standard && (e.examname == ResultExamLookup.Second_Term || e.examname == ResultExamLookup.First_Term)).ToList();
            }
            if (exams.Any())
            {
                string examids = string.Empty;
                int examid = 0;
                var _evalds = new EvaluationDs();
                foreach (var exam in exams)
                {
                    if (string.IsNullOrEmpty(examids))
                        examids = exam.id.ToString();
                    else
                        examids = examids + "," + exam.id.ToString();

                    examid = exam.id;
                }

                if (model.GeneratePercentage)
                    _reportDbService.CalcuatePercentageIToVII(standard, division, GetAcademicYear(),
                model.Standard, examid, examids);

                var students = _context.Students.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                            && s.std == standard && s.div == division);

                var examSubjects = _context.SubjectMarks.Where(sm => sm.isactive == true && sm.academicyear == GetAcademicYear()
                                    && sm.std == model.Standard && sm.examname == exams.FirstOrDefault().id);


                foreach (var student in students)
                {
                    int subject_total = 0; int subject_total_5 = 0;
                    string attendance = "", conduct = "", progress = "";
                    var attendanceEntry = _context.MarksheetAttendances.Where(att => att.isactive == true && att.academicyear == GetAcademicYear()
                                 && att.student == student.Id).FirstOrDefault();
                    if (attendanceEntry != null)
                        attendance = attendanceEntry.grandtotal;

                    int i = 1;
                    foreach (var examsubject in examSubjects)
                    {
                        var em = new MarkesheetReportEvaluationModel();
                        em.rollno = student.rollno;
                        em.grno = student.grno;
                        em.studentname = student.fullname;

                        var subjectEntry = _context.Subjects.Where(s => s.id == examsubject.subject).FirstOrDefault();
                        if (subjectEntry != null)
                            em.subject = subjectEntry.subject;

                        var firstSemExam = exams.Where(e => e.examname == ResultExamLookup.First_Term).FirstOrDefault();
                        if (firstSemExam != null)
                        {
                            var firstSemMarkEntry = _context.StudentMarksheets.Where(sme => sme.isactive == true && sme.academicyear == GetAcademicYear()
                                                    && sme.student == student.Id && sme.examsubject == examsubject.subject &&
                                                    sme.exam == firstSemExam.id).FirstOrDefault();
                            if (firstSemMarkEntry != null)
                            {
                                em.ow1 = firstSemMarkEntry.oral;
                                em.prac1 = firstSemMarkEntry.practical;
                                em.activity1 = firstSemMarkEntry.activity;
                                em.project1 = firstSemMarkEntry.project;
                                em.test1 = firstSemMarkEntry.unittest;
                                em.totalA1 = firstSemMarkEntry.formativetotal;
                                em.theory1 = firstSemMarkEntry.summativewriteen;
                                em.oralprac1 = firstSemMarkEntry.summativeoral;
                                em.totalB1 = firstSemMarkEntry.summativetotal;
                                em.AB1 = firstSemMarkEntry.grandtotal;
                                em.grade1 = firstSemMarkEntry.grade;

                                if (!string.IsNullOrEmpty(em.AB1) && em.AB1.All(char.IsDigit))
                                {
                                    if ((standard == "III" || standard == "IV") && em.subject.Equals(ResultSubjectLookup.hindi))
                                    {
                                    }
                                    else if ((standard == "I" || standard == "II") && em.subject.Equals(ResultSubjectLookup.evs))
                                    {
                                    }
                                    else
                                    {
                                        subject_total = subject_total + Convert.ToInt32(em.AB1);
                                    }
                                }
                            }
                        }

                        var secondSemExam = exams.Where(e => e.examname == ResultExamLookup.Second_Term).FirstOrDefault();
                        if (secondSemExam != null)
                        {
                            var secondSemMarkEntry = _context.StudentMarksheets.Where(sme => sme.isactive == true && sme.academicyear == GetAcademicYear()
                                                    && sme.student == student.Id && sme.examsubject == examsubject.subject &&
                                                    sme.exam == secondSemExam.id).FirstOrDefault();
                            if (secondSemMarkEntry != null)
                            {
                                em.ow2 = secondSemMarkEntry.oral;
                                em.prac2 = secondSemMarkEntry.practical;
                                em.activity2 = secondSemMarkEntry.activity;
                                em.project2 = secondSemMarkEntry.project;
                                em.test2 = secondSemMarkEntry.unittest;
                                em.totalA2 = secondSemMarkEntry.formativetotal;
                                em.theory2 = secondSemMarkEntry.summativewriteen;
                                em.oralprac2 = secondSemMarkEntry.summativeoral;
                                em.totalB2 = secondSemMarkEntry.summativetotal;
                                em.AB2 = secondSemMarkEntry.grandtotal;
                                em.grade2 = secondSemMarkEntry.grade;

                                if (!string.IsNullOrEmpty(em.AB2) && em.AB2.All(char.IsDigit))
                                {
                                    if ((standard == "III" || standard == "IV") && em.subject.Equals(ResultSubjectLookup.hindi))
                                    {
                                    }
                                    else if ((standard == "I" || standard == "II") && em.subject.Equals(ResultSubjectLookup.evs))
                                    {
                                    }
                                    else
                                    {
                                        subject_total = subject_total + Convert.ToInt32(em.AB2);
                                    }
                                }
                                if (standard == "V")
                                    em.grade2 = ""; //for 5 std no grade to shown
                            }
                        }

                        //get gracemarks details
                        if (standard == "V")
                        {
                            var graceMarkEntry = _context.GraceMarks.Where(gm => gm.isactive == true && gm.academicyear == GetAcademicYear()
                                     && gm.student == student.Id && gm.subjectname == examsubject.subject
                                     && gm.examname == secondSemExam.id).FirstOrDefault();
                            if (graceMarkEntry != null)
                            {
                                em.gracemrks = graceMarkEntry.gracemrk;
                                em.AB2 = (Convert.ToInt32(em.AB2) + Convert.ToInt32(em.gracemrks)).ToString();
                                em.grade2 = "";
                                em.gracemrks = em.gracemrks == "0" ? "" : em.gracemrks;

                                if (!string.IsNullOrEmpty(em.AB2) && em.AB2.All(char.IsDigit))
                                {
                                    if (em.subject.Equals(ResultSubjectLookup.art)
                                        || em.subject.Equals(ResultSubjectLookup.we)
                                        || em.subject.Equals(ResultSubjectLookup.pt))
                                    {
                                    }
                                    else
                                    {
                                        subject_total_5 = subject_total_5 + Convert.ToInt32(em.AB2);
                                    }
                                }
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(em.AB2) && em.AB2.All(char.IsDigit))
                                {
                                    if (em.subject.Equals(ResultSubjectLookup.art)
                                        || em.subject.Equals(ResultSubjectLookup.we)
                                        || em.subject.Equals(ResultSubjectLookup.pt))
                                    {
                                    }
                                    else
                                    {
                                        subject_total_5 = subject_total_5 + Convert.ToInt32(em.AB2);
                                    }
                                }
                            }
                        }

                        switch (i)
                        {
                            case 1:
                                em.Attendance = attendance; break;
                        }
                        if (!string.IsNullOrEmpty(em.subject))
                        {
                            if (examSubjects.Count() == i)
                            {
                                if (standard == "VI" || standard == "VII")
                                    em.Percentage = ((Convert.ToDouble(subject_total) * 100) / Convert.ToDouble(1800)).ToString("##.##");
                                else if (standard == "I" || standard == "II")
                                    em.Percentage = ((Convert.ToDouble(subject_total) * 100) / Convert.ToDouble(1200)).ToString("##.##");
                                else if (standard == "III" || standard == "IV")
                                    em.Percentage = ((Convert.ToDouble(subject_total) * 100) / Convert.ToDouble(1400)).ToString("##.##");
                                else if (standard == "V")
                                    em.Percentage = ((Convert.ToDouble(subject_total_5) * 100) / Convert.ToDouble(250)).ToString("##.##");
                            }
                            _evalds.Tables[0].Rows.Add(em.rollno, em.grno, em.studentname, em.subject, em.obs1, em.ow1, em.prac1, em.activity1, em.project1, em.test1, em.hw1, em.other1, em.totalA1, em.theory1, em.oralprac1, em.totalB1, em.AB1, em.grade1, em.obs2, em.ow2, em.prac2, em.activity2, em.project2, em.test2, em.hw2, em.other2, em.totalA2, em.theory2, em.oralprac2, em.totalB2, em.AB2, em.grade2, em.remark, em.Attendance, em.Percentage, em.Passfail, em.gracemrks);
                        }
                        i = i + 1;
                    }
                }
                string schoolname = string.Empty;
                string teachername = string.Empty;
                string year = GetAcademicYear();
                var schooldetails = _context.Schools.FirstOrDefault();
                if (schooldetails != null)
                {
                    schoolname = schooldetails.schoolname;
                }
                var teacherdetails = _context.TeacherDetails.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                     && t.std == standard && t.div == division).FirstOrDefault();
                if (teacherdetails != null)
                {
                    teachername = teacherdetails.teachername;
                }
                if (_evalds.Tables != null && _evalds.Tables.Count > 0 && _evalds.Tables[0].Rows.Count > 0)
                    return _marksheetReportService.GetDynamicClassTeacherReport(_configuration.GetSection("ReportsApi").Value
                    + ApiLookup.Report_Marksheet_SummaryReport_ItoVIIClassTeacherReport, _evalds.Tables[0], standard,
                    division, teachername, year, schoolname, string.Empty);
                else
                    return Report_Messages.NoData;
            }
            else
                return Report_Messages.NoData;
        }

        private string GetCastePercentageReportForStd1to7(ResultReportViewModel model, string standard, string division)
        {
            var _context = GetContext();
            var exams = new List<ExamModel>();
            if (standard == "V")
            {
                exams = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                           && e.std == model.Standard && (e.examname == ResultExamLookup.Second_Term)).ToList();
            }
            else
            {
                exams = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                          && e.std == model.Standard && (e.examname == ResultExamLookup.Second_Term || e.examname == ResultExamLookup.First_Term)).ToList();
            }
            if (exams.Any())
            {
                string examids = string.Empty;
                int examid = 0;
                foreach (var exam in exams)
                {
                    if (string.IsNullOrEmpty(examids))
                        examids = exam.id.ToString();
                    else
                        examids = examids + "," + exam.id.ToString();

                    examid = exam.id;
                }

                if (model.GeneratePercentage)
                    _reportDbService.CalcuatePercentageIToVII(standard, division, GetAcademicYear(),
                model.Standard, examid, examids);

                CasteStd _casteDS = _reportDbService.GetCastePerecentageDatasetForSchool(standard, division, GetAcademicYear());
                List<string> listpercentage = new List<string>();
                listpercentage.Add("Less than 35");
                listpercentage.Add("35 to 40%");
                listpercentage.Add("41 to 50%");
                listpercentage.Add("51 to 60%");
                listpercentage.Add("61 to 70%");
                listpercentage.Add("71 to 80%");
                listpercentage.Add("81 to 90%");
                listpercentage.Add("91 to 100%");
                listpercentage.Add("TOTAL PASS");
                listpercentage.Add("TOTAL FAIL");
                listpercentage.Add("TOTAL");

                _casteDS.Tables["table1"].Rows.Add("TOTAL PASS");
                _casteDS.Tables["table1"].Rows.Add("TOTAL FAIL");
                _casteDS.Tables["table1"].Rows.Add("TOTAL");

                string teachername = "", totalgirls = "", totalboys = "", totalstud = "";
                var girlsAndBoysCount = _reportDbService.GetGirlandBoysCounts(standard, division, GetAcademicYear());
                if (model != null)
                {
                    totalgirls = girlsAndBoysCount.totalgirls;
                    totalboys = girlsAndBoysCount.totalboys;
                }

                string schoolname = "", year = "";
                year = GetAcademicYear();
                var schooldetails = _context.Schools.FirstOrDefault();
                if (schooldetails != null)
                {
                    schoolname = schooldetails.schoolname;
                }
                totalstud = (Convert.ToInt32(totalgirls) + Convert.ToInt32(totalboys)).ToString();
                var teacherdetails = _context.TeacherDetails.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                     && t.std == standard && t.div == division).FirstOrDefault();
                if (teacherdetails != null)
                {
                    teachername = teacherdetails.teachername;
                }
                if (_casteDS != null && _casteDS.Tables.Count > 0)
                    return _marksheetReportService.GetCastePercentageCollage(_configuration.GetSection("ReportsApi").Value
                    + ApiLookup.Report_Marksheet_SummaryReport_IToVIICasteReport, _casteDS.Tables["table1"], standard,
                    division, teachername, totalgirls, totalboys, totalstud, year, schoolname);
                else
                    return Report_Messages.NoData;
            }
            else
                return Report_Messages.NoData;
        }

        private string GetStandardGradeReportForStd1to7(ResultReportViewModel model, string standard, string division)
        {
            var _context = GetContext();
            var exams = new List<ExamModel>();
            if (standard == "V")
            {
                exams = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                           && e.std == model.Standard && (e.examname == ResultExamLookup.Second_Term)).ToList();
            }
            else
            {
                exams = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                          && e.std == model.Standard && (e.examname == ResultExamLookup.Second_Term || e.examname == ResultExamLookup.First_Term)).ToList();
            }
            if (exams.Any())
            {
                string examids = string.Empty;
                int examid = 0;
                foreach (var exam in exams)
                {
                    if (string.IsNullOrEmpty(examids))
                        examids = exam.id.ToString();
                    else
                        examids = examids + "," + exam.id.ToString();

                    examid = exam.id;
                }

                if (model.GeneratePercentage)
                    _reportDbService.CalcuatePercentageIToVII(standard, division, GetAcademicYear(),
                model.Standard, examid, examids);


                var DS = _reportDbService.GetStandardGradeDatasetForStdIToVII(standard, division, GetAcademicYear());
                var academicyear = GetAcademicYear();
                var schoolname = string.Empty;
                string hm_name = string.Empty;
                var schooldetails = _context.Schools.FirstOrDefault();
                if (schooldetails != null)
                {
                    schoolname = schooldetails.schoolname;
                }

                if (DS != null && DS.Tables.Count > 0 && DS.Tables["DataTable1"].Rows.Count > 0)
                    return _marksheetReportService.GetStandardGradeReportStdItoVII(_configuration.GetSection("ReportsApi").Value
                    + ApiLookup.Report_Marksheet_SummaryReport_IToVIIStandardGradeReport, DS.Tables["DataTable1"], schoolname, academicyear, hm_name);
                else
                    return Report_Messages.NoData;
            }
            else
                return Report_Messages.NoData;
        }

        private string GetOVerallSummaryReportForStd8(ResultReportViewModel model, string standard, string division)
        {
            var _context = GetContext();
            int i = 0;
            string Grade = "";
            int eng1 = 0, eng2 = 0, mar1 = 0, mar2 = 0, hin2 = 0, hin1 = 0, evs1 = 0, evs2 = 0, math1 = 0, math2 = 0, sci1 = 0, sci2 = 0, art1 = 0, art2 = 0, wrk1 = 0, wrk2 = 0, pt1 = 0, pt2 = 0, ss1 = 0, ss2 = 0, comp1 = 0, comp2 = 0, mrl1 = 0, mrl2 = 0;
            OverallSummeryData DS = new OverallSummeryData();

            var exams = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                        && e.std == model.Standard && (e.examname == ResultExamLookup.Regular || e.examname == ResultExamLookup.First_Term));

            if (exams.Any())
            {
                string examids = string.Empty;
                int examid = 0;
                foreach (var exam in exams)
                {
                    if (string.IsNullOrEmpty(examids))
                        examids = exam.id.ToString();
                    else
                        examids = examids + "," + exam.id.ToString();

                    examid = exam.id;
                }

                if (model.GeneratePercentage)
                    _reportDbService.CalcuatePercentageVIII(standard, division, GetAcademicYear(),
                model.Standard, examid, examids);
            }

            var studentdt = _reportDbService.GetStudentAndMarksTableByStandardAndDiv(standard, division, GetAcademicYear());
            if (exams.Any() && studentdt.Rows.Count > 0)
            {
                for (i = 1; i <= 10; i++)
                {
                    int cnt = 0;
                    switch (i)
                    {
                        case 1:
                            Grade = "A-1";
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                            eng1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                            mar1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                            hin1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                            math1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sanskrit) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                            evs1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                            art1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                            wrk1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                            pt1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                            sci1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-1")).Count();
                            ss1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                            eng2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                            mar2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                            hin2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                            math2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sanskrit) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                            evs2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                            art2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                            wrk2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                            pt2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                            sci2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-1")).Count();
                            ss2 = cnt;


                            DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                            break;
                        case 2:
                            Grade = "A-2";
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                            eng1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                            mar1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                            hin1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                            math1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sanskrit) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                            evs1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                            art1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                            wrk1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                            pt1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                            sci1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("A-2")).Count();
                            ss1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                            eng2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                            hin2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                            mar2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                            math2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sanskrit) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                            evs2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                            art2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                            wrk2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                            pt2 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                            sci2 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("A-2")).Count();
                            ss2 = cnt;
                            DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                            break;

                        case 3:
                            Grade = "B-1";
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                            eng1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                            mar1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                            hin1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                            math1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sanskrit) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                            evs1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                            art1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                            wrk1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                            pt1 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                            sci1 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-1")).Count();
                            ss1 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                            eng2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                            mar2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                            hin2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                            math2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sanskrit) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                            evs2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                            art2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                            wrk2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                            pt2 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                            sci2 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-1")).Count();
                            ss2 = cnt;
                            DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                            break;
                        case 4:
                            Grade = "B-2";
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                            eng1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                            mar1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                            hin1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                            math1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sanskrit) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                            evs1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                            art1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                            wrk1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                            pt1 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                            sci1 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("B-2")).Count();
                            ss1 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                            eng2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                            hin2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                            mar2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                            math2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sanskrit) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                            evs2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                            art2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                            wrk2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                            pt2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                            sci2 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("B-2")).Count();
                            ss2 = cnt;
                            DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                            break;
                        case 5:
                            Grade = "C-1";
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                            eng1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                            mar1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                            hin1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                            math1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sanskrit) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                            evs1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                            art1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                            wrk1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                            pt1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                            sci1 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-1")).Count();
                            ss1 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                            eng2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                            mar2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                            hin2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                            math2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sanskrit) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                            evs2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                            art2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                            wrk2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                            pt2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                            sci2 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-1")).Count();
                            ss2 = cnt;

                            DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                            break;
                        case 6:
                            Grade = "C-2";
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                            eng1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                            mar1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                            hin1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                            math1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sanskrit) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                            evs1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                            art1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                            wrk1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                            pt1 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                            sci1 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("C-2")).Count();
                            ss1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                            eng2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                            mar2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                            hin2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                            math2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sanskrit) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                            evs2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                            art2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                            wrk2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                            pt2 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                            sci2 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("C-2")).Count();
                            ss2 = cnt;

                            DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                            break;
                        case 7:
                            Grade = "D";
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                            eng1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                            mar1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                            hin1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                            math1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sanskrit) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                            evs1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                            art1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                            wrk1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                            pt1 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                            sci1 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("D")).Count();
                            ss1 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                            eng2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                            hin2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                            mar2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                            math2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sanskrit) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                            evs2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                            art2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                            wrk2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                            pt2 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                            sci2 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("D")).Count();
                            ss2 = cnt;
                            DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                            break;
                        case 8:
                            Grade = "E-1";
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                            eng1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                            mar1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                            hin1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                            math1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sanskrit) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                            evs1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                            art1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                            wrk1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                            pt1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                            sci1 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-1")).Count();
                            ss1 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                            eng2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                            hin2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                            mar2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                            math2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sanskrit) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                            evs2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                            art2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                            wrk2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                            pt2 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                            sci2 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-1")).Count();
                            ss2 = cnt;
                            DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                            break;
                        case 9:
                            Grade = "E-2";
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                            eng1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                            mar1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                            hin1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                            math1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sanskrit) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                            evs1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                            art1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                            wrk1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                            pt1 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                            sci1 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("grade").Equals("E-2")).Count();
                            ss1 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                            eng2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                            mar2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                            hin2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                            math2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sanskrit) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                            evs2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                            art2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                            wrk2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                            pt2 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                            sci2 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("grade").Equals("E-2")).Count();
                            ss2 = cnt;

                            DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                            break;

                        case 10:
                            Grade = "AB";
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                            eng1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                            mar1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                            hin1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                            math1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sanskrit) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                            evs1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                            art1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                            wrk1 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                            pt1 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                            sci1 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("I Term") && x.Field<string>("Total").Equals("AB")).Count();
                            ss1 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                            eng2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                            hin2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                            mar2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                            math2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sanskrit) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                            evs2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.art) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                            art2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.we) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                            wrk2 = cnt;

                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.pt) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                            pt2 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                            sci2 = cnt;
                            cnt = studentdt.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy) && x.Field<string>("Examname").Equals("II Term") && x.Field<string>("Total").Equals("AB")).Count();
                            ss2 = cnt;
                            DS.Tables[0].Rows.Add(Grade, eng1, eng2, mar1, mar2, hin1, hin2, math1, math2, evs1, evs2, sci1, sci2, ss1, ss2, wrk1, wrk2, art1, art2, pt1, pt2);
                            break;
                    }
                }

                string engtr = "", martr = "", hin = "", mathtr = "", santr = "", hintr = "", arttr = "", wrktr = "", pttr = "", scitr = "", sstr = "", mrtr = "";

                var engtrEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                 && t.std == standard && t.div == division &&
                                 t.subjectname == ResultSubjectLookup.eng).FirstOrDefault();
                if (engtrEntry != null)
                    engtr = engtrEntry.teachername;

                var martrEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                 && t.std == standard && t.div == division &&
                                 t.subjectname == ResultSubjectLookup.mar).FirstOrDefault();
                if (martrEntry != null)
                    martr = martrEntry.teachername;

                var hintrEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                 && t.std == standard && t.div == division &&
                                 t.subjectname == ResultSubjectLookup.hindi).FirstOrDefault();
                if (hintrEntry != null)
                    hintr = hintrEntry.teachername;

                var mathtrEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                 && t.std == standard && t.div == division &&
                                 t.subjectname == ResultSubjectLookup.maths).FirstOrDefault();
                if (mathtrEntry != null)
                    mathtr = mathtrEntry.teachername;

                var scitrEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                 && t.std == standard && t.div == division &&
                                 t.subjectname == ResultSubjectLookup.sci).FirstOrDefault();
                if (scitrEntry != null)
                    scitr = scitrEntry.teachername;

                var sstrEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                 && t.std == standard && t.div == division &&
                                 t.subjectname == ResultSubjectLookup.socstudy).FirstOrDefault();
                if (sstrEntry != null)
                    sstr = sstrEntry.teachername;

                var santrEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                 && t.std == standard && t.div == division &&
                                 t.subjectname == ResultSubjectLookup.sanskrit).FirstOrDefault();
                if (santrEntry != null)
                    santr = santrEntry.teachername;

                var arttrEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                 && t.std == standard && t.div == division &&
                                 t.subjectname == ResultSubjectLookup.art).FirstOrDefault();
                if (arttrEntry != null)
                    arttr = arttrEntry.teachername;

                var wrktrEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                 && t.std == standard && t.div == division &&
                                 t.subjectname == ResultSubjectLookup.we).FirstOrDefault();
                if (wrktrEntry != null)
                    wrktr = wrktrEntry.teachername;

                var pttrEntry = _context.SubjectTeachers.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                 && t.std == standard && t.div == division &&
                                 t.subjectname == ResultSubjectLookup.pt).FirstOrDefault();
                if (pttrEntry != null)
                    pttr = pttrEntry.teachername;


                string teachername = "";
                var teacherEntry = _context.TeacherDetails.Where(a => a.isactive == true && a.academicyear == GetAcademicYear()
                                   && a.std == standard && a.div == division).FirstOrDefault();
                if (teacherEntry != null)
                    teachername = teacherEntry.teachername;

                var hm_name = string.Empty;
                var year = GetAcademicYear();

                if (DS != null && DS.Tables.Count > 0 && DS.Tables[0].Rows.Count > 0)
                    return _marksheetReportService.GetOverallSummaryReport(_configuration.GetSection("ReportsApi").Value
                    + ApiLookup.Report_Marksheet_SummaryReport_VIIIOverallSummaryReport, DS.Tables[0],
                    standard, division, teachername, hm_name, scitr, sstr, pttr, hintr, martr,
                    engtr, mathtr, santr, wrktr, arttr, year);
                else
                    return Report_Messages.NoData;
            }
            else
                return Report_Messages.NoData;
        }

        private string GetLearingOutcomeAnnualReportForStd8(ResultReportViewModel model, string standard, string division)
        {
            var _context = GetContext();
            if (model.GeneratePercentage)
            {
                int examid = 0;
                var examids = string.Empty;
                var exams = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                        && e.std == model.Standard && (e.examname == ResultExamLookup.Regular || e.examname == ResultExamLookup.First_Term));
                if (exams.Any())
                {
                    foreach (var exam in exams)
                    {
                        if (string.IsNullOrEmpty(examids))
                            examids = exam.id.ToString();
                        else
                            examids = examids + "," + exam.id.ToString();

                        examid = exam.id;
                    }

                    if (model.GeneratePercentage)
                        _reportDbService.CalcuatePercentageVIII(standard, division, GetAcademicYear(),
                    model.Standard, examid, examids);
                }

            }
            string lessthirty = "0", thirtythee = "0", fourtyione = "0", fiftyone = "0", sixtyone = "0", seventyone = "0", eightyone = "0", nintyone = "0";
            lessthirty = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                         GetAcademicYear(), "0", "32.49");

            thirtythee = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                         GetAcademicYear(), "32.50", "40.49");

            fourtyione = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                         GetAcademicYear(), "40.50", "50.49");

            fiftyone = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                         GetAcademicYear(), "50.50", "60.49");

            sixtyone = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                         GetAcademicYear(), "60.50", "70.49");

            seventyone = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                         GetAcademicYear(), "70.50", "80.49");

            eightyone = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                         GetAcademicYear(), "80.50", "90.49");

            nintyone = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                         GetAcademicYear(), "90.50", "100.00");

            string schoolname = "", year = "", teachername = "";
            year = GetAcademicYear();
            var schooldetails = _context.Schools.FirstOrDefault();
            if (schooldetails != null)
            {
                schoolname = schooldetails.schoolname;
            }
            var teacherdetails = _context.TeacherDetails.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                 && t.std == standard && t.div == division).FirstOrDefault();
            if (teacherdetails != null)
            {
                teachername = teacherdetails.teachername;
            }
            var classstrenth = _context.Students.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                && s.std == standard && s.div == division).Count();
            return _marksheetReportService.GetLearingOutcomeCollage(_configuration.GetSection("ReportsApi").Value
           + ApiLookup.Report_Marksheet_SummaryReport_VIIILearningOutcome, standard,
           division, lessthirty, thirtythee, fourtyione, fiftyone, sixtyone, seventyone, eightyone,
           nintyone, schoolname, teachername, classstrenth);
        }

        private string GetClaasTeacherReportForStd8(ResultReportViewModel model, string standard, string division)
        {
            var _context = GetContext();
            EvaluationDs _evalds = new EvaluationDs();
            string teachername = "";
            string schoolname = "", year = "";



            var exams = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                       && e.std == model.Standard && (e.examname == ResultExamLookup.Regular || e.examname == ResultExamLookup.First_Term));
            if (exams != null && exams.Count() > 0)
            {
                int examid = 0;
                string examids = string.Empty;
                foreach (var exam in exams)
                {
                    if (string.IsNullOrEmpty(examids))
                        examids = exam.id.ToString();
                    else
                        examids = examids + "," + exam.id.ToString();

                    examid = exam.id;
                }
                if (model.GeneratePercentage)
                    _reportDbService.CalcuatePercentageVIII(standard, division, GetAcademicYear(),
                model.Standard, examid, examids);

                var students = _context.Students.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                            && s.std == standard && s.div == division);

                var examSubjects = _context.SubjectMarks.Where(sm => sm.isactive == true && sm.academicyear == GetAcademicYear()
                                    && sm.std == model.Standard && sm.examname == exams.FirstOrDefault().id);


                foreach (var student in students)
                {
                    int subject_total = 0;
                    string attendance = "", conduct = "", progress = "";
                    var attendanceEntry = _context.MarksheetAttendances.Where(att => att.isactive == true && att.academicyear == GetAcademicYear()
                                 && att.student == student.Id).FirstOrDefault();
                    if (attendanceEntry != null)
                        attendance = attendanceEntry.grandtotal;

                    int i = 1;
                    foreach (var examsubject in examSubjects)
                    {
                        var em = new MarkesheetReportEvaluationModel();
                        em.rollno = student.rollno;
                        em.grno = student.grno;
                        em.studentname = student.fullname;

                        var subjectEntry = _context.Subjects.Where(s => s.id == examsubject.subject).FirstOrDefault();
                        if (subjectEntry != null)
                            em.subject = subjectEntry.subject;

                        var firstSemExam = exams.Where(e => e.examname == ResultExamLookup.First_Term).FirstOrDefault();
                        if (firstSemExam != null)
                        {
                            var firstSemMarkEntry = _context.StudentMarksheets.Where(sme => sme.isactive == true && sme.academicyear == GetAcademicYear()
                                                    && sme.student == student.Id && sme.examsubject == examsubject.subject &&
                                                    sme.exam == firstSemExam.id).FirstOrDefault();
                            if (firstSemMarkEntry != null)
                            {
                                em.ow1 = firstSemMarkEntry.oral;
                                em.prac1 = firstSemMarkEntry.practical;
                                em.activity1 = firstSemMarkEntry.activity;
                                em.project1 = firstSemMarkEntry.project;
                                em.test1 = firstSemMarkEntry.unittest;
                                em.totalA1 = firstSemMarkEntry.formativetotal;
                                em.theory1 = firstSemMarkEntry.summativewriteen;
                                em.oralprac1 = firstSemMarkEntry.summativeoral;
                                em.totalB1 = firstSemMarkEntry.summativetotal;
                                em.AB1 = firstSemMarkEntry.grandtotal;
                                em.grade1 = firstSemMarkEntry.grade;
                            }
                        }

                        var secondSemExam = exams.Where(e => e.examname == ResultExamLookup.Regular).FirstOrDefault();
                        if (secondSemExam != null)
                        {
                            var secondSemMarkEntry = _context.StudentMarksheets.Where(sme => sme.isactive == true && sme.academicyear == GetAcademicYear()
                                                    && sme.student == student.Id && sme.examsubject == examsubject.subject &&
                                                    sme.exam == secondSemExam.id).FirstOrDefault();
                            if (secondSemMarkEntry != null)
                            {
                                em.ow2 = secondSemMarkEntry.oral;
                                em.prac2 = secondSemMarkEntry.practical;
                                em.activity2 = secondSemMarkEntry.activity;
                                em.project2 = secondSemMarkEntry.project;
                                em.test2 = secondSemMarkEntry.unittest;
                                em.totalA2 = secondSemMarkEntry.formativetotal;
                                em.theory2 = secondSemMarkEntry.summativewriteen;
                                em.oralprac2 = secondSemMarkEntry.summativeoral;
                                em.totalB2 = secondSemMarkEntry.summativetotal;
                                em.AB2 = secondSemMarkEntry.grandtotal;
                                em.grade2 = secondSemMarkEntry.grade;
                            }
                        }

                        //get gracemarks details
                        var graceMarkEntry = _context.GraceMarks.Where(gm => gm.isactive == true && gm.academicyear == GetAcademicYear()
                                     && gm.student == student.Id && gm.subjectname == examsubject.subject
                                     && gm.examname == secondSemExam.id).FirstOrDefault();
                        if (graceMarkEntry != null)
                        {
                            em.gracemrks = graceMarkEntry.gracemrk;
                            em.AB2 = (Convert.ToInt32(em.AB2) + Convert.ToInt32(em.gracemrks)).ToString();
                            em.grade2 = "";
                            em.gracemrks = em.gracemrks == "0" ? "" : em.gracemrks;
                        }

                        if (!string.IsNullOrEmpty(em.AB2) && em.AB2.All(char.IsDigit))
                        {
                            if (em.subject.Equals(ResultSubjectLookup.art)
                                || em.subject.Equals(ResultSubjectLookup.we)
                                || em.subject.Equals(ResultSubjectLookup.pt))
                            {
                            }
                            else
                            {
                                subject_total = subject_total + Convert.ToInt32(em.AB2);
                            }
                        }
                        switch (i)
                        {
                            case 1:
                                em.Attendance = attendance; break;
                        }
                        if (!string.IsNullOrEmpty(em.subject))
                        {
                            if (examSubjects.Count() == i)
                            {
                                em.Percentage = ((Convert.ToDouble(subject_total) * 100) / Convert.ToDouble(360)).ToString("##.##");
                            }
                            _evalds.Tables[0].Rows.Add(em.rollno, em.grno, em.studentname, em.subject, em.obs1, em.ow1, em.prac1, em.activity1, em.project1, em.test1, em.hw1, em.other1, em.totalA1, em.theory1, em.oralprac1, em.totalB1, em.AB1, em.grade1, em.obs2, em.ow2, em.prac2, em.activity2, em.project2, em.test2, em.hw2, em.other2, em.totalA2, em.theory2, em.oralprac2, em.totalB2, em.AB2, em.grade2, em.remark, em.Attendance, em.Percentage, em.Passfail, em.gracemrks);
                        }
                        i = i + 1;
                    }
                }
                year = GetAcademicYear();
                var schooldetails = _context.Schools.FirstOrDefault();
                if (schooldetails != null)
                {
                    schoolname = schooldetails.schoolname;
                }
                var teacherdetails = _context.TeacherDetails.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                     && t.std == standard && t.div == division).FirstOrDefault();
                if (teacherdetails != null)
                {
                    teachername = teacherdetails.teachername;
                }
                if (_evalds.Tables != null && _evalds.Tables.Count > 0 && _evalds.Tables[0].Rows.Count > 0)
                    return _marksheetReportService.GetDynamicClassTeacherReport(_configuration.GetSection("ReportsApi").Value
                    + ApiLookup.Report_Marksheet_SummaryReport_VIIIClassTeacherReport, _evalds.Tables[0], standard,
                    division, teachername, year, schoolname, string.Empty);
                else
                    return Report_Messages.NoData;
            }
            return Report_Messages.NoData;
        }

        private string GetCastePercentageReportForStd8(ResultReportViewModel model, string standard, string division)
        {
            var _context = GetContext();
            if (model.GeneratePercentage)
            {
                int examid = 0;
                var examids = string.Empty;
                var exams = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                       && e.std == model.Standard && (e.examname == ResultExamLookup.Regular || e.examname == ResultExamLookup.First_Term));
                if (exams.Any())
                {
                    foreach (var exam in exams)
                    {
                        if (string.IsNullOrEmpty(examids))
                            examids = exam.id.ToString();
                        else
                            examids = examids + "," + exam.id.ToString();

                        examid = exam.id;
                    }
                }
                _reportDbService.CalcuatePercentageVIII(standard, division, GetAcademicYear(), model.Standard, examid, examids);
            }
            CasteStd _casteDS = _reportDbService.GetCastePerecentageDatasetForSchool(standard, division, GetAcademicYear());
            List<string> listpercentage = new List<string>();
            listpercentage.Add("Less than 35");
            listpercentage.Add("35 to 40%");
            listpercentage.Add("41 to 50%");
            listpercentage.Add("51 to 60%");
            listpercentage.Add("61 to 70%");
            listpercentage.Add("71 to 80%");
            listpercentage.Add("81 to 90%");
            listpercentage.Add("91 to 100%");
            listpercentage.Add("TOTAL PASS");
            listpercentage.Add("TOTAL FAIL");
            listpercentage.Add("TOTAL");

            _casteDS.Tables["table1"].Rows.Add("TOTAL PASS");
            _casteDS.Tables["table1"].Rows.Add("TOTAL FAIL");
            _casteDS.Tables["table1"].Rows.Add("TOTAL");

            string teachername = "", totalgirls = "", totalboys = "", totalstud = "";
            var girlsAndBoysCount = _reportDbService.GetGirlandBoysCounts(standard, division, GetAcademicYear());
            if (model != null)
            {
                totalgirls = girlsAndBoysCount.totalgirls;
                totalboys = girlsAndBoysCount.totalboys;
            }

            string schoolname = "", year = "";
            year = GetAcademicYear();
            var schooldetails = _context.Schools.FirstOrDefault();
            if (schooldetails != null)
            {
                schoolname = schooldetails.schoolname;
            }
            totalstud = (Convert.ToInt32(totalgirls) + Convert.ToInt32(totalboys)).ToString();
            var teacherdetails = _context.TeacherDetails.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                 && t.std == standard && t.div == division).FirstOrDefault();
            if (teacherdetails != null)
            {
                teachername = teacherdetails.teachername;
            }
            if (_casteDS != null && _casteDS.Tables.Count > 0)
                return _marksheetReportService.GetCastePercentageCollage(_configuration.GetSection("ReportsApi").Value
                + ApiLookup.Report_Marksheet_SummaryReport_VIIICasteReport, _casteDS.Tables["table1"], standard,
                division, teachername, totalgirls, totalboys, totalstud, year, schoolname);
            else
                return Report_Messages.NoData;
        }

        private string GetPerformanceInKeySubjectsReportForStd9(ResultReportViewModel model, string standard, string division)
        {
            var _context = GetContext();
            if (model.GeneratePercentage)
            {
                int examid = 0;
                var examids = string.Empty;
                var exams = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                            && e.std == model.Standard);
                if (exams.Any())
                {
                    foreach (var exam in exams)
                    {
                        if (string.IsNullOrEmpty(examids))
                            examids = exam.id.ToString();
                        else
                            examids = examids + "," + exam.id.ToString();

                        examid = exam.id;
                    }
                }
                _reportDbService.CalcuatePercentageIX(standard, division, GetAcademicYear(), model.Standard, examid, examids);
            }
            string lang1a = "0", lang1b = "0", lang1c = "0", lang1d = "0", lang1e = "0", lang2a = "0", lang2b = "0", lang2c = "0", lang2d = "0", lang2e = "0", lang3a = "0", lang3b = "0", lang3c = "0", lang3d = "0", lang3e = "0";
            string matha = "0", mathb = "0", mathc = "0", mathd = "0", mathe = "0", scia = "0", scib = "0", scic = "0", scid = "0", scie = "0", ssa = "0", ssb = "0", ssc = "0", ssd = "0", sse = "0";
            string teachername = "";
            int classstrenth = 0;
            DataTable perfform_key = new DataTable();

            classstrenth = _context.Students.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                            && s.std == standard && s.div == division).Count();

            perfform_key = _reportDbService.GetPerformKeyRecordsByStdAndDiv(standard, division, GetAcademicYear(), "80.50", "100");

            var datarow = perfform_key.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng)).DefaultIfEmpty(null).First();
            if (datarow != null)
            {
                lang1a = datarow["cnt"].ToString();

            }

            var datarow1 = perfform_key.AsEnumerable().Where(x => (x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) || x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sanskrit)));

            foreach (DataRow dr in datarow1)
            {
                lang2a = dr["cnt"].ToString();
            }
            var datarow5 = perfform_key.AsEnumerable().Where(x => (x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar)));

            foreach (DataRow dr in datarow5)
            {
                lang3a = dr["cnt"].ToString();
            }

            var datarow2 = perfform_key.AsEnumerable().Where(x => (x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths)));

            foreach (DataRow dr in datarow2)
            {
                matha = dr["cnt"].ToString();
            }

            var datarow3 = perfform_key.AsEnumerable().Where(x => (x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci)));

            foreach (DataRow dr in datarow3)
            {
                scia = dr["cnt"].ToString();
            }


            var datarow4 = perfform_key.AsEnumerable().Where(x => (x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy)));
            foreach (DataRow dr in datarow4)
            {
                ssa = dr["cnt"].ToString();
            }

            DataTable perfform_key1 = new DataTable();
            perfform_key1 = _reportDbService.GetPerformKeyRecordsByStdAndDiv(standard,
                            division, GetAcademicYear(), "60.50", "80.49");

            var datarow6 = perfform_key1.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng)).DefaultIfEmpty(null).First();
            if (datarow6 != null)
            {
                lang1b = datarow6["cnt"].ToString();

            }

            var datarow7 = perfform_key1.AsEnumerable().Where(x => (x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) || x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sanskrit)));

            foreach (DataRow dr in datarow7)
            {
                lang2b = dr["cnt"].ToString();
            }
            var datarow8 = perfform_key1.AsEnumerable().Where(x => (x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar)));

            foreach (DataRow dr in datarow8)
            {
                lang3b = dr["cnt"].ToString();
            }

            var datarow9 = perfform_key1.AsEnumerable().Where(x => (x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths)));

            foreach (DataRow dr in datarow9)
            {
                mathb = dr["cnt"].ToString();
            }

            var datarow10 = perfform_key1.AsEnumerable().Where(x => (x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci)));

            foreach (DataRow dr in datarow10)
            {
                scib = dr["cnt"].ToString();
            }


            var datarow11 = perfform_key1.AsEnumerable().Where(x => (x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy)));
            foreach (DataRow dr in datarow11)
            {
                ssb = dr["cnt"].ToString();
            }

            DataTable perfform_key2 = new DataTable();
            perfform_key2 = _reportDbService.GetPerformKeyRecordsByStdAndDiv(standard,
                            division, GetAcademicYear(), "40.50", "60.49");

            var datarow12 = perfform_key2.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng)).DefaultIfEmpty(null).First();
            if (datarow12 != null)
            {
                lang1c = datarow12["cnt"].ToString();
            }

            var datarow13 = perfform_key2.AsEnumerable().Where(x => (x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) || x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sanskrit)));

            foreach (DataRow dr in datarow13)
            {
                lang2c = dr["cnt"].ToString();
            }
            var datarow14 = perfform_key2.AsEnumerable().Where(x => (x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar)));

            foreach (DataRow dr in datarow14)
            {
                lang3c = dr["cnt"].ToString();
            }

            var datarow15 = perfform_key2.AsEnumerable().Where(x => (x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths)));

            foreach (DataRow dr in datarow15)
            {
                mathc = dr["cnt"].ToString();
            }

            var datarow16 = perfform_key2.AsEnumerable().Where(x => (x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci)));

            foreach (DataRow dr in datarow16)
            {
                scic = dr["cnt"].ToString();
            }

            var datarow17 = perfform_key2.AsEnumerable().Where(x => (x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy)));
            foreach (DataRow dr in datarow17)
            {
                ssc = dr["cnt"].ToString();
            }

            DataTable perfform_key3 = new DataTable();
            perfform_key3 = _reportDbService.GetPerformKeyRecordsByStdAndDiv(standard,
                            division, GetAcademicYear(), "32.50", "40.49");

            var datarow18 = perfform_key3.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng)).DefaultIfEmpty(null).First();
            if (datarow18 != null)
            {
                lang1d = datarow18["cnt"].ToString();

            }

            var datarow19 = perfform_key3.AsEnumerable().Where(x => (x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) || x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sanskrit)));

            foreach (DataRow dr in datarow19)
            {
                lang2d = dr["cnt"].ToString();
            }
            var datarow20 = perfform_key3.AsEnumerable().Where(x => (x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar)));

            foreach (DataRow dr in datarow20)
            {
                lang3d = dr["cnt"].ToString();
            }

            var datarow21 = perfform_key3.AsEnumerable().Where(x => (x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths)));

            foreach (DataRow dr in datarow21)
            {
                mathd = dr["cnt"].ToString();
            }

            var datarow22 = perfform_key3.AsEnumerable().Where(x => (x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci)));

            foreach (DataRow dr in datarow22)
            {
                scid = dr["cnt"].ToString();
            }


            var datarow23 = perfform_key3.AsEnumerable().Where(x => (x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy)));
            foreach (DataRow dr in datarow23)
            {
                ssd = dr["cnt"].ToString();
            }

            DataTable perfform_key4 = new DataTable();
            perfform_key4 = _reportDbService.GetPerformKeyRecordsByStdAndDiv(standard,
                            division, GetAcademicYear(), "0", "32.49");

            var datarow24 = perfform_key4.AsEnumerable().Where(x => x.Field<string>("Subjectname").Equals(ResultSubjectLookup.eng)).DefaultIfEmpty(null).First();
            if (datarow24 != null)
            {
                lang1e = datarow24["cnt"].ToString();

            }

            var datarow25 = perfform_key4.AsEnumerable().Where(x => (x.Field<string>("Subjectname").Equals(ResultSubjectLookup.hindi) || x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sanskrit)));

            foreach (DataRow dr in datarow25)
            {
                lang2e = dr["cnt"].ToString();
            }
            var datarow26 = perfform_key4.AsEnumerable().Where(x => (x.Field<string>("Subjectname").Equals(ResultSubjectLookup.mar)));

            foreach (DataRow dr in datarow26)
            {
                lang3e = dr["cnt"].ToString();
            }

            var datarow27 = perfform_key4.AsEnumerable().Where(x => (x.Field<string>("Subjectname").Equals(ResultSubjectLookup.maths)));

            foreach (DataRow dr in datarow27)
            {
                mathe = dr["cnt"].ToString();
            }

            var datarow28 = perfform_key4.AsEnumerable().Where(x => (x.Field<string>("Subjectname").Equals(ResultSubjectLookup.sci)));

            foreach (DataRow dr in datarow28)
            {
                scie = dr["cnt"].ToString();
            }

            var datarow29 = perfform_key4.AsEnumerable().Where(x => (x.Field<string>("Subjectname").Equals(ResultSubjectLookup.socstudy)));
            foreach (DataRow dr in datarow29)
            {
                sse = dr["cnt"].ToString();
            }

            var teacherdetails = _context.TeacherDetails.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                 && t.std == standard && t.div == division).FirstOrDefault();
            if (teacherdetails != null)
            {
                teachername = teacherdetails.teachername;
            }

            return _marksheetReportService.GetPerformanceKeySubjectReport(_configuration.GetSection("ReportsApi").Value
                + ApiLookup.Report_Marksheet_SummaryReport_IXPerformanceKeySubjectReport, new MarksheetPerformanceReportViewModel
                {
                    classstrenth = classstrenth,
                    div = division,
                    hm_name = string.Empty,
                    lang1a = lang1a,
                    lang1b = lang1b,
                    lang1c = lang1c,
                    lang1d = lang1d,
                    lang1e = lang1e,
                    lang2a = lang2a,
                    lang2b = lang2b,
                    lang2c = lang2c,
                    lang2d = lang2d,
                    lang2e = lang2e,
                    lang3a = lang3a,
                    lang3b = lang3b,
                    lang3c = lang3c,
                    lang3d = lang3d,
                    lang3e = lang3e,
                    matha = matha,
                    mathb = mathb,
                    mathc = mathc,
                    mathd = mathd,
                    mathe = mathe,
                    scia = scia,
                    scib = scib,
                    scic = scic,
                    scid = scid,
                    scie = scie,
                    ssa = ssa,
                    ssb = ssb,
                    ssc = ssc,
                    ssd = ssd,
                    sse = sse,
                    std = standard,
                    teachername = teachername,
                    year = GetAcademicYear(),
                });
        }

        private string GetLearingOutcomeAnnualReportForStd9(ResultReportViewModel model, string standard, string division)
        {
            var _context = GetContext();
            if (model.GeneratePercentage)
            {
                int examid = 0;
                var examids = string.Empty;
                var exams = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                            && e.std == model.Standard);
                if (exams.Any())
                {
                    foreach (var exam in exams)
                    {
                        if (string.IsNullOrEmpty(examids))
                            examids = exam.id.ToString();
                        else
                            examids = examids + "," + exam.id.ToString();

                        examid = exam.id;
                    }
                }
                _reportDbService.CalcuatePercentageIX(standard, division, GetAcademicYear(), model.Standard, examid, examids);
            }
            string lessthirty = "0", thirtythee = "0", fourtyione = "0", fiftyone = "0", sixtyone = "0", seventyone = "0", eightyone = "0", nintyone = "0";
            lessthirty = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                         GetAcademicYear(), "0", "32.49");

            thirtythee = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                         GetAcademicYear(), "32.50", "40.49");

            fourtyione = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                         GetAcademicYear(), "40.50", "50.49");

            fiftyone = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                         GetAcademicYear(), "50.50", "60.49");

            sixtyone = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                         GetAcademicYear(), "60.50", "70.49");

            seventyone = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                         GetAcademicYear(), "70.50", "80.49");

            eightyone = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                         GetAcademicYear(), "80.50", "90.49");

            nintyone = _reportDbService.GetPerformKeyCountByStdAndDiv(standard, division,
                         GetAcademicYear(), "90.50", "100.00");


            string schoolname = "", year = "", teachername = "";
            year = GetAcademicYear();
            var schooldetails = _context.Schools.FirstOrDefault();
            if (schooldetails != null)
            {
                schoolname = schooldetails.schoolname;
            }
            var teacherdetails = _context.TeacherDetails.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                 && t.std == standard && t.div == division).FirstOrDefault();
            if (teacherdetails != null)
            {
                teachername = teacherdetails.teachername;
            }
            var classstrenth = _context.Students.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                && s.std == standard && s.div == division).Count();
            return _marksheetReportService.GetLearingOutcomeCollage(_configuration.GetSection("ReportsApi").Value
           + ApiLookup.Report_Marksheet_SummaryReport_IXLearningOutcome, standard,
           division, lessthirty, thirtythee, fourtyione, fiftyone, sixtyone, seventyone, eightyone,
           nintyone, schoolname, teachername, classstrenth);
        }

        private string GetCastePercentageReportForStd9(ResultReportViewModel model, string standard, string division)
        {
            var _context = GetContext();
            if (model.GeneratePercentage)
            {
                int examid = 0;
                var examids = string.Empty;
                var exams = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                            && e.std == model.Standard);
                if (exams.Any())
                {
                    foreach (var exam in exams)
                    {
                        if (string.IsNullOrEmpty(examids))
                            examids = exam.id.ToString();
                        else
                            examids = examids + "," + exam.id.ToString();

                        examid = exam.id;
                    }
                }
                _reportDbService.CalcuatePercentageIX(standard, division, GetAcademicYear(), model.Standard, examid, examids);
            }
            CasteStd _casteDS = _reportDbService.GetCastePerecentageDatasetForSchool(standard, division, GetAcademicYear());
            List<string> listpercentage = new List<string>();
            listpercentage.Add("Less than 35");
            listpercentage.Add("35 to 40%");
            listpercentage.Add("41 to 50%");
            listpercentage.Add("51 to 60%");
            listpercentage.Add("61 to 70%");
            listpercentage.Add("71 to 80%");
            listpercentage.Add("81 to 90%");
            listpercentage.Add("91 to 100%");
            listpercentage.Add("TOTAL PASS");
            listpercentage.Add("TOTAL FAIL");
            listpercentage.Add("TOTAL");

            _casteDS.Tables["table1"].Rows.Add("TOTAL PASS");
            _casteDS.Tables["table1"].Rows.Add("TOTAL FAIL");
            _casteDS.Tables["table1"].Rows.Add("TOTAL");

            string teachername = "", totalgirls = "", totalboys = "", totalstud = "";
            var girlsAndBoysCount = _reportDbService.GetGirlandBoysCounts(standard, division, GetAcademicYear());
            if (model != null)
            {
                totalgirls = girlsAndBoysCount.totalgirls;
                totalboys = girlsAndBoysCount.totalboys;
            }

            string schoolname = "", year = "";
            year = GetAcademicYear();
            var schooldetails = _context.Schools.FirstOrDefault();
            if (schooldetails != null)
            {
                schoolname = schooldetails.schoolname;
            }
            totalstud = (Convert.ToInt32(totalgirls) + Convert.ToInt32(totalboys)).ToString();
            var teacherdetails = _context.TeacherDetails.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                 && t.std == standard && t.div == division).FirstOrDefault();
            if (teacherdetails != null)
            {
                teachername = teacherdetails.teachername;
            }
            if (_casteDS != null && _casteDS.Tables.Count > 0)
                return _marksheetReportService.GetCastePercentageCollage(_configuration.GetSection("ReportsApi").Value
                + ApiLookup.Report_Marksheet_SummaryReport_IXCasteReport, _casteDS.Tables["table1"], standard,
                division, teachername, totalgirls, totalboys, totalstud, year, schoolname);
            else
                return Report_Messages.NoData;
        }

        private string GetLearingOutcomeAnnualReportForStdXI(ResultReportViewModel model, string standard, string division)
        {
            if (model.GeneratePercentage)
                _reportDbService.CalcuatePercentageXI(standard, division, GetAcademicYear());
            string lessthirty = "0", thirtythree = "0", fourtyone = "0", fiftyone = "0", sixtyone = "0", seventyone = "0", eightyone = "0", nintyone = "0";
            lessthirty = _reportDbService.GetPercentageCountBetween0to35(standard, division, GetAcademicYear());
            thirtythree = _reportDbService.GetPercentageCountBetween35to40(standard, division, GetAcademicYear());
            fourtyone = _reportDbService.GetPercentageCountBetween41to51(standard, division, GetAcademicYear());
            fiftyone = _reportDbService.GetPercentageCountBetween51to61(standard, division, GetAcademicYear());
            sixtyone = _reportDbService.GetPercentageCountBetween61to71(standard, division, GetAcademicYear());
            seventyone = _reportDbService.GetPercentageCountBetween71to81(standard, division, GetAcademicYear());
            eightyone = _reportDbService.GetPercentageCountBetween71to81(standard, division, GetAcademicYear());
            nintyone = _reportDbService.GetPercentageCountBetween91to100(standard, division, GetAcademicYear());

            var _context = GetContext();
            string schoolname = "", year = "", teachername = "";
            int classstrenth = 0;
            classstrenth = _context.Students.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                            && s.std == standard && s.div == division).Count();
            var schooldetails = _context.Schools.FirstOrDefault();
            if (schooldetails != null)
            {
                schoolname = schooldetails.schoolname;
            }
            var teacherdetails = _context.TeacherDetails.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                 && t.std == standard && t.div == division).FirstOrDefault();
            if (teacherdetails != null)
            {
                teachername = teacherdetails.teachername;
            }
            return _marksheetReportService.GetLearingOutcomeCollage(_configuration.GetSection("ReportsApi").Value
            + ApiLookup.Report_Marksheet_SummaryReport_XILearningOutcome, standard,
            division, lessthirty, thirtythree, fourtyone, fiftyone, sixtyone, seventyone, eightyone,
            nintyone, schoolname, teachername, classstrenth);
        }

        private string GetCastePercentageReportForStdXI(ResultReportViewModel model, string standard, string division)
        {
            if (model.GeneratePercentage)
                _reportDbService.CalcuatePercentageXI(standard, division, GetAcademicYear());
            var _context = GetContext();
            CasteStd _casteDS = _reportDbService.GetCastePerecentageDatasetForCollage(standard, division, GetAcademicYear());
            List<string> listpercentage = new List<string>();
            listpercentage.Add("Less than 35");
            listpercentage.Add("35 to 40%");
            listpercentage.Add("41 to 50%");
            listpercentage.Add("51 to 60%");
            listpercentage.Add("61 to 70%");
            listpercentage.Add("71 to 80%");
            listpercentage.Add("81 to 90%");
            listpercentage.Add("91 to 100%");
            listpercentage.Add("TOTAL PASS");
            listpercentage.Add("TOTAL FAIL");
            listpercentage.Add("TOTAL");

            _casteDS.Tables["table1"].Rows.Add("TOTAL PASS");
            _casteDS.Tables["table1"].Rows.Add("TOTAL FAIL");
            _casteDS.Tables["table1"].Rows.Add("TOTAL");

            string teachername = "", totalgirls = "", totalboys = "", totalstud = "";
            var girlsAndBoysCount = _reportDbService.GetGirlandBoysCounts(standard, division, GetAcademicYear());
            if (model != null)
            {
                totalgirls = girlsAndBoysCount.totalgirls;
                totalboys = girlsAndBoysCount.totalboys;
            }

            string schoolname = "", year = "";
            year = GetAcademicYear();
            var schooldetails = _context.Schools.FirstOrDefault();
            if (schooldetails != null)
            {
                schoolname = schooldetails.schoolname;
            }
            totalstud = (Convert.ToInt32(totalgirls) + Convert.ToInt32(totalboys)).ToString();
            var teacherdetails = _context.TeacherDetails.Where(t => t.isactive == true && t.academicyear == GetAcademicYear()
                                 && t.std == standard && t.div == division).FirstOrDefault();
            if (teacherdetails != null)
            {
                teachername = teacherdetails.teachername;
            }
            if (_casteDS != null && _casteDS.Tables.Count > 0)
                return _marksheetReportService.GetCastePercentageCollage(_configuration.GetSection("ReportsApi").Value
                + ApiLookup.Report_Marksheet_SummaryReport_XICasteReport, _casteDS.Tables["table1"], standard,
                division, teachername, totalgirls, totalboys, totalstud, year, schoolname);
            else
                return Report_Messages.NoData;
        }
    }
}
