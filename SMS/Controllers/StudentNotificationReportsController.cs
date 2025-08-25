using AutoMapper;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SMS.DAL;
using SMS.DAL.Interfaces;
using SMS.DataTransfer.Models.DataSetXsds.Notifications;
using SMS.Helpers;
using SMS.Models.Infrastucture;
using SMS.Models.Lookups;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Notifications;
using SMS.Services.Interfaces;
using System.Runtime.InteropServices.JavaScript;

namespace SMS.Controllers
{
    public class StudentNotificationReportsController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;
        readonly IStudentNotificationReportDBService _dbService;
        readonly IStudentNotificationReportService _reportService;
        public StudentNotificationReportsController(IConfiguration configuration, IMapper mapper, IStudentNotificationReportDBService
            dbService, IStudentNotificationReportService reportService)
        {
            _configuration = configuration;
            _mapper = mapper;
            _dbService = dbService;
            _reportService = reportService;
        }

        public IActionResult Auto()
        {
            var _context = GetContext();
            var model = new NotificationReportModel();
            model.shifts = _context.Shifts.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.shiftname,
                Value = s.shiftname,
            }).OrderBy(a => a.Name).ToList();
            model.stds = _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).OrderBy(a => a.Name).ToList();
            model.divs = _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).OrderBy(a => a.Name).ToList();
            model.students = new List<ValuePairModel>();
            model.smstype = true;
            model.months = MonthHelper.GetMonths();
            return View(model);
        }

        public IActionResult Manual()
        {
            var _context = GetContext();
            var model = new NotificationReportModel();
            model.shifts = _context.Shifts.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.shiftname,
                Value = s.shiftname,
            }).OrderBy(a => a.Name).ToList();
            model.stds = _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).OrderBy(a => a.Name).ToList();
            model.divs = _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).OrderBy(a => a.Name).ToList();
            model.students = new List<ValuePairModel>();
            model.smstype = true;
            model.months = MonthHelper.GetMonths();
            return View(model);
        }

        public IActionResult GetReport(NotificationRequestModel model)
        {
            if (!string.IsNullOrEmpty(model.ReportType))
            {
                if (model.ReportType == Lookup_SMS_Reports.Preview)
                {
                    var report = GetPreviewReport(model);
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
                else if (model.ReportType == Lookup_SMS_Reports.SMSNotSent)
                {
                    var report = GetSMSNotSentReport(model);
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
                else if (model.ReportType == Lookup_SMS_Reports.InOut)
                {
                    var report = GetInOutReport(model);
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
                else if (model.ReportType == Lookup_SMS_Reports.Punch)
                {
                    var report = GetPunchReport(model);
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
                else if (model.ReportType == Lookup_SMS_Reports.Total)
                {
                    var report = GetTotalReport(model);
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
                else if (model.ReportType == Lookup_SMS_Reports.AutoPreview)
                {
                    var report = GetAutoPreviewReport(model);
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
                else if (model.ReportType == Lookup_SMS_Reports.AutoInOut)
                {
                    var report = GetAutoInOutReport(model);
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

        public string GetAutoInOutReport(NotificationRequestModel model)
        {
            var dataSet = _dbService.GetAutoInOutReport(model.Shift, model.Standard, model.FromDate, model.ToDate,
                GetAcademicYear());
            if (dataSet != null && dataSet.Tables != null && dataSet.Tables[0].Rows.Count > 0)
            {
                return _reportService.GetAutoInOutReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_StudentNotification_AutoInOutReport
                    , dataSet.Tables[0]);
            }
            return Report_Messages.NoData;
        }

        public string GetAutoPreviewReport(NotificationRequestModel model)
        {
            var dataSet = _dbService.GetAutoPreviewReport(model.Standard, model.Division, model.StudentId, model.FromDate, model.ToDate);
            if (dataSet != null && dataSet.Rows.Count > 0)
            {
                return _reportService.GetAutoPreviewReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_StudentNotification_AutoPreviewReport
                    , dataSet);
            }
            return Report_Messages.NoData;
        }

        public string GetPunchReport(NotificationRequestModel model)
        {
            var _context = GetContext();
            var shift = _context.Shifts.Where(s => s.isactive == true && s.shiftname == model.Shift).FirstOrDefault();
            if (shift != null)
            {
                Punchsmsds punchds = new Punchsmsds();
                List<string> standards = new List<string>();
                for (DateTime date = Convert.ToDateTime(model.FromDate); date <= Convert.ToDateTime(model.ToDate);
                    date += TimeSpan.FromDays(1))
                {
                    standards = _dbService.GetPunchReport(shift.shiftname, shift.spanintime, shift.graceintime, shift.endtime, date.ToString("yyyy/MM/dd"),
                        GetAcademicYear(), ref punchds);
                }

                if (punchds != null && punchds.Tables != null && punchds.Tables.Count > 0
                    && punchds.Tables[0].Rows.Count > 0)
                {
                    var schoolname = string.Empty;
                    var schooladdress = string.Empty;
                    var schoolDetails = _context.Schools.FirstOrDefault();
                    if (schoolDetails != null)
                    {
                        schooladdress = schoolDetails.address;
                        schoolname = schoolDetails.schoolname;
                    }
                    return _reportService.GetPunchReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_StudentNotification_PunchReport
                        , punchds.Tables[0], standards, schoolname, schooladdress);
                }
            }
            return Report_Messages.NoData;
        }

        public string GetInOutReport(NotificationRequestModel model)
        {
            var dataSet = _dbService.GetInOutReport(model.Shift, model.Standard, model.FromDate, model.ToDate, GetAcademicYear());
            if (dataSet != null && dataSet.Tables != null && dataSet.Tables.Count > 0
                && dataSet.Tables["smspunch"].Rows.Count > 0)
            {
                return _reportService.GetInOutReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_StudentNotification_InOutReport
                    , dataSet.Tables[0]);
            }
            return Report_Messages.NoData;
        }

        public string GetTotalReport(NotificationRequestModel model)
        {
            var dataSet = _dbService.GetTotalReport(model.Shift, GetAcademicYear());
            if (dataSet != null && dataSet.Tables != null && dataSet.Tables.Count > 0
                && dataSet.Tables[0].Rows.Count > 0)
            {
                var _context = GetContext();
                var schoolname = string.Empty;
                var address = string.Empty;
                var logopath = string.Empty;
                var schoolDetails = _context.Schools.FirstOrDefault();
                if (schoolDetails != null)
                {
                    schoolname = schoolDetails.schoolname;
                    address = schoolDetails.address;
                    logopath = _configuration.GetSection("SchoolDocsWebPath").Value + GetSchoolName() + "//" + schoolDetails.logopath;
                }
                return _reportService.GetTotalReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_StudentNotification_TotalReport
                    , dataSet.Tables[0], schoolname, address, logopath);
            }
            return Report_Messages.NoData;
        }

        private string GetSMSNotSentReport(NotificationRequestModel model)
        {
            var smstype = 0;
            if (!string.IsNullOrEmpty(model.SMSType))
            {
                if (model.SMSType == "InSMS")
                {
                    smstype = 1;
                }
                else if (model.SMSType == "OutSMS")
                {
                    smstype = 2;
                }
            }
            var dtTable = _dbService.GetSMSNotSentReport(model, smstype, GetAcademicYear(), Notification_Types_Lookup.SMS);
            if (dtTable != null && dtTable.Rows.Count > 0)
            {
                return _reportService.GetSMSNotSentReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_StudentNotification_SMSNotSentReport
                    , dtTable);
            }
            return Report_Messages.NoData;
        }

        private string GetPreviewReport(NotificationRequestModel model)
        {
            var smstype = 0;
            if (!string.IsNullOrEmpty(model.SMSType))
            {
                if (model.SMSType == "InSMS")
                {
                    smstype = 1;
                }
                else if (model.SMSType == "OutSMS")
                {
                    smstype = 2;
                }
            }
            var dtTable = _dbService.GetPreviewReport(model, smstype, GetAcademicYear(), Notification_Types_Lookup.SMS);
            if (dtTable != null && dtTable.Rows.Count > 0)
            {
                return _reportService.GetPreviewReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_StudentNotification_PreviewReport
                    , dtTable);
            }
            return Report_Messages.NoData;
        }

        public IActionResult GetStudentByStandardAndDivision(string Standard, string Division)
        {
            var _context = GetContext();
            var names = _context.Students.Where(a => a.isactive == true && a.std == Standard && a.div == Division && a.academicyear == GetAcademicYear()).Select(s => new ValuePairModel
            {
                Name = s.fullname,
                Value = s.fullname,

            }).OrderBy(a => a.Name).ToList();
            names.Insert(0, new ValuePairModel { Name = "ALL", Value = "ALL" });
            return Json(names);
        }
    }
}
