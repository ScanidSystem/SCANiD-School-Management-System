using AutoMapper;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Office2013.Excel;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Vml;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SMS.DAL.Interfaces;
using SMS.DataTransfer.Models.DataSetXsds;
using SMS.DataTransfer.Models.DataSetXsds.Students;
using SMS.EF;
using SMS.Models.Infrastucture;
using SMS.Models.Lookups;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Attendance;
using SMS.Models.ViewModels.Helpers;
using SMS.Services.Interfaces;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SMS.Controllers
{
    public class AttendanceReportsController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;
        readonly IStudentAttendanceReportDBService _studentAttendanceReportDbService;
        readonly IStudentAttendanceReportService _attendanceStudentReportService;
        public AttendanceReportsController(IConfiguration configuration, IMapper mapper,
            IStudentAttendanceReportDBService studentAttendanceReportDbService, IStudentAttendanceReportService attendanceStudentReportService)
        {
            _configuration = configuration;
            _mapper = mapper;
            _studentAttendanceReportDbService = studentAttendanceReportDbService;
            _attendanceStudentReportService = attendanceStudentReportService;
        }

        public IActionResult Index()
        {

            return View();
        }

        [Route("AttendanceReports/_Presentiesm/{subreport}")]
        public IActionResult _Presentiesm(string subreport)
        {
            var _context = GetContext();
            ViewBag.SubReport = subreport;
            ViewBag.Shifts = _context.Shifts.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.shiftname,
                Value = s.shiftname,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Standards = _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Divisions = _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).Distinct().OrderBy(a => a.Name).ToList();
            return PartialView();
        }

        [Route("AttendanceReports/_Absentiesm/{subreport}")]
        public IActionResult _Absentiesm(string subreport)
        {
            var _context = GetContext();
            ViewBag.Shifts = _context.Shifts.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.shiftname,
                Value = s.shiftname,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Standards = _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Divisions = _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Students = _context.Students.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.fullname,
                Value = s.fullname,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Months = new List<ValuePairModel>
            {
                new ValuePairModel{ Name = "Jan", Value = "Jan" },
                new ValuePairModel{ Name = "Feb", Value = "Feb" },
                new ValuePairModel{ Name = "Mar", Value = "Mar" },
                new ValuePairModel{ Name = "Apr", Value = "Apr" },
                new ValuePairModel{ Name = "May", Value = "May" },
                new ValuePairModel{ Name = "June", Value = "June" },
                new ValuePairModel{ Name = "July", Value = "July" },
                new ValuePairModel{ Name = "Aug", Value = "Aug" },
                new ValuePairModel{ Name = "Sep", Value = "Sep" },
                new ValuePairModel{ Name = "Oct", Value = "Oct" },
                new ValuePairModel{ Name = "Nov", Value = "Nov" },
                new ValuePairModel{ Name = "Dec", Value = "Dec" },
            };
            return PartialView();
        }

        [Route("AttendanceReports/_Late_Comers/{subreport}")]
        public IActionResult _Late_Comers(string subreport)
        {
            var _context = GetContext();
            ViewBag.Shifts = _context.Shifts.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.shiftname,
                Value = s.shiftname,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Standards = _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Divisions = _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Students = _context.Students.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.fullname,
                Value = s.fullname,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Months = new List<ValuePairModel>
            {
                new ValuePairModel{ Name = "Jan", Value = "Jan" },
                new ValuePairModel{ Name = "Feb", Value = "Feb" },
                new ValuePairModel{ Name = "Mar", Value = "Mar" },
                new ValuePairModel{ Name = "Apr", Value = "Apr" },
                new ValuePairModel{ Name = "May", Value = "May" },
                new ValuePairModel{ Name = "June", Value = "June" },
                new ValuePairModel{ Name = "July", Value = "July" },
                new ValuePairModel{ Name = "Aug", Value = "Aug" },
                new ValuePairModel{ Name = "Sep", Value = "Sep" },
                new ValuePairModel{ Name = "Oct", Value = "Oct" },
                new ValuePairModel{ Name = "Nov", Value = "Nov" },
                new ValuePairModel{ Name = "Dec", Value = "Dec" },
            };
            return PartialView();
        }

        [Route("AttendanceReports/_Monthly_Report/{subreport}")]
        public IActionResult _Monthly_Report(string subreport)
        {
            var _context = GetContext();
            ViewBag.Shifts = _context.Shifts.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.shiftname,
                Value = s.shiftname,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Standards = _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Divisions = _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Students = _context.Students.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.fullname,
                Value = s.fullname,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Months = new List<ValuePairModel>
            {
                new ValuePairModel{ Name = "Jan", Value = "Jan" },
                new ValuePairModel{ Name = "Feb", Value = "Feb" },
                new ValuePairModel{ Name = "Mar", Value = "Mar" },
                new ValuePairModel{ Name = "Apr", Value = "Apr" },
                new ValuePairModel{ Name = "May", Value = "May" },
                new ValuePairModel{ Name = "June", Value = "June" },
                new ValuePairModel{ Name = "July", Value = "July" },
                new ValuePairModel{ Name = "Aug", Value = "Aug" },
                new ValuePairModel{ Name = "Sep", Value = "Sep" },
                new ValuePairModel{ Name = "Oct", Value = "Oct" },
                new ValuePairModel{ Name = "Nov", Value = "Nov" },
                new ValuePairModel{ Name = "Dec", Value = "Dec" },
            };
            return PartialView();
        }

        [Route("AttendanceReports/_Monthly_Late_Staff/{subreport}")]
        public IActionResult _Monthly_Late_Staff(string subreport)
        {
            var _context = GetContext();
            ViewBag.Shifts = _context.Shifts.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.shiftname,
                Value = s.shiftname,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Standards = _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Divisions = _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Students = _context.Students.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.fullname,
                Value = s.fullname,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Months = new List<ValuePairModel>
            {
                new ValuePairModel{ Name = "Jan", Value = "Jan" },
                new ValuePairModel{ Name = "Feb", Value = "Feb" },
                new ValuePairModel{ Name = "Mar", Value = "Mar" },
                new ValuePairModel{ Name = "Apr", Value = "Apr" },
                new ValuePairModel{ Name = "May", Value = "May" },
                new ValuePairModel{ Name = "June", Value = "June" },
                new ValuePairModel{ Name = "July", Value = "July" },
                new ValuePairModel{ Name = "Aug", Value = "Aug" },
                new ValuePairModel{ Name = "Sep", Value = "Sep" },
                new ValuePairModel{ Name = "Oct", Value = "Oct" },
                new ValuePairModel{ Name = "Nov", Value = "Nov" },
                new ValuePairModel{ Name = "Dec", Value = "Dec" },
            };
            return PartialView();
        }

        [Route("AttendanceReports/_Early_Goers/{subreport}")]
        public IActionResult _Early_Goers(string subreport)
        {
            var _context = GetContext();
            ViewBag.Shifts = _context.Shifts.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.shiftname,
                Value = s.shiftname,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Standards = _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Divisions = _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Students = _context.Students.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.fullname,
                Value = s.fullname,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Months = new List<ValuePairModel>
            {
                new ValuePairModel{ Name = "Jan", Value = "Jan" },
                new ValuePairModel{ Name = "Feb", Value = "Feb" },
                new ValuePairModel{ Name = "Mar", Value = "Mar" },
                new ValuePairModel{ Name = "Apr", Value = "Apr" },
                new ValuePairModel{ Name = "May", Value = "May" },
                new ValuePairModel{ Name = "June", Value = "June" },
                new ValuePairModel{ Name = "July", Value = "July" },
                new ValuePairModel{ Name = "Aug", Value = "Aug" },
                new ValuePairModel{ Name = "Sep", Value = "Sep" },
                new ValuePairModel{ Name = "Oct", Value = "Oct" },
                new ValuePairModel{ Name = "Nov", Value = "Nov" },
                new ValuePairModel{ Name = "Dec", Value = "Dec" },
            };
            return PartialView();
        }

        [Route("AttendanceReports/_Consolidated_Report/{subreport}")]
        public IActionResult _Consolidated_Report(string subreport)
        {
            var _context = GetContext();
            ViewBag.Shifts = _context.Shifts.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.shiftname,
                Value = s.shiftname,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Standards = _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Divisions = _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Students = _context.Students.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.fullname,
                Value = s.fullname,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Months = new List<ValuePairModel>
            {
                new ValuePairModel{ Name = "Jan", Value = "Jan" },
                new ValuePairModel{ Name = "Feb", Value = "Feb" },
                new ValuePairModel{ Name = "Mar", Value = "Mar" },
                new ValuePairModel{ Name = "Apr", Value = "Apr" },
                new ValuePairModel{ Name = "May", Value = "May" },
                new ValuePairModel{ Name = "June", Value = "June" },
                new ValuePairModel{ Name = "July", Value = "July" },
                new ValuePairModel{ Name = "Aug", Value = "Aug" },
                new ValuePairModel{ Name = "Sep", Value = "Sep" },
                new ValuePairModel{ Name = "Oct", Value = "Oct" },
                new ValuePairModel{ Name = "Nov", Value = "Nov" },
                new ValuePairModel{ Name = "Dec", Value = "Dec" },
            };
            return PartialView();
        }

        [Route("AttendanceReports/_Monthly_InOut_Punch/{subreport}")]
        public IActionResult _Monthly_InOut_Punch(string subreport)
        {
            var _context = GetContext();
            ViewBag.Shifts = _context.Shifts.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.shiftname,
                Value = s.shiftname,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Standards = _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Divisions = _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Students = _context.Students.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.fullname,
                Value = s.fullname,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Months = new List<ValuePairModel>
            {
                new ValuePairModel{ Name = "Jan", Value = "Jan" },
                new ValuePairModel{ Name = "Feb", Value = "Feb" },
                new ValuePairModel{ Name = "Mar", Value = "Mar" },
                new ValuePairModel{ Name = "Apr", Value = "Apr" },
                new ValuePairModel{ Name = "May", Value = "May" },
                new ValuePairModel{ Name = "June", Value = "June" },
                new ValuePairModel{ Name = "July", Value = "July" },
                new ValuePairModel{ Name = "Aug", Value = "Aug" },
                new ValuePairModel{ Name = "Sep", Value = "Sep" },
                new ValuePairModel{ Name = "Oct", Value = "Oct" },
                new ValuePairModel{ Name = "Nov", Value = "Nov" },
                new ValuePairModel{ Name = "Dec", Value = "Dec" },
            };
            return PartialView();
        }

        public JsonResult GetReport(AttendanceReportSearchModel model)
        {
            if (!string.IsNullOrEmpty(model.ReportType))
            {
                if (model.ReportType == Lookup_Attendance_ReportsTypes.Presentiesm)
                {
                    var report = string.Empty;
                    if (!string.IsNullOrEmpty(model.SubType) && model.SubType == Lookup_Attendance_Reports.Student_In_Out)
                    {
                        report = Presentiesm_GetStudentInOutReport(model);
                    }
                    else if (!string.IsNullOrEmpty(model.SubType) && model.SubType == Lookup_Attendance_Reports.Student_Daybook)
                    {
                        report = Presentiesm_GetStudentDaybookReport(model);
                    }
                    else if (!string.IsNullOrEmpty(model.SubType) && model.SubType == Lookup_Attendance_Reports.Weekly_Attendance)
                    {
                        report = Presentiesm_GetStudentWeeklyReport(model);
                    }
                    else if (!string.IsNullOrEmpty(model.SubType) && model.SubType == Lookup_Attendance_Reports.Educational_Department)
                    {
                        report = Presentiesm_GetEducationalDepartmentReport(model);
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
                else if (model.ReportType == Lookup_Attendance_ReportsTypes.Absentiesm)
                {
                    var report = GetStudentAbsentiesmReport(model);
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
                else if (model.ReportType == Lookup_Attendance_ReportsTypes.Late_Comers)
                {
                    var report = GetStudentLateComersReport(model);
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
                else if (model.ReportType == Lookup_Attendance_ReportsTypes.Early_Goers)
                {
                    var report = GetStudentearlyGoersReport(model);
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
                else if (model.ReportType == Lookup_Attendance_ReportsTypes.Consolidated_Report)
                {
                    var report = GetStudentConsolidatedReport(model);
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
                else if (model.ReportType == Lookup_Attendance_ReportsTypes.Monthly_Report)
                {
                    var report = GetStudentMonthlyReport(model);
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
                else if (model.ReportType == Lookup_Attendance_ReportsTypes.Monthly_InOut_Punch)
                {
                    var report = GetStudentMonthlyInOutPunchReport(model);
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

        private string GetStudentMonthlyInOutPunchReport(AttendanceReportSearchModel model)
        {
            var _context = GetContext();
            string report = string.Empty;
            var schoolname = string.Empty;
            var address = string.Empty;
            var schoolDetails = _context.Schools.FirstOrDefault();
            if (schoolDetails != null)
            {
                schoolname = schoolDetails.schoolname;
                address = schoolDetails.address;
            }
            var year = model.FromDate.Substring(0, 4);
            var table = _studentAttendanceReportDbService.GetStudentMonthlyInOutPunchDataset(model.Std, model.Div, model.Month, model.FromDate, model.ToDate, GetAcademicYear());

            if (table != null && table.Rows.Count > 0)
                return _attendanceStudentReportService.GetStudentMonthlyInOutPunchReport
                     (_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Attendance_StudentMonthlyInOutPunchReport,
                     table, schoolname, address, model.FromDate, model.ToDate);
            else
                return Report_Messages.NoData;
        }

        private string GetStudentMonthlyReport(AttendanceReportSearchModel model)
        {
            var _context = GetContext();
            string report = string.Empty;
            var schoolname = string.Empty;
            var address = string.Empty;
            var schoolDetails = _context.Schools.FirstOrDefault();
            if (schoolDetails != null)
            {
                schoolname = schoolDetails.schoolname;
                address = schoolDetails.address;
            }
            var year = model.FromDate.Substring(0, 4);
            var datamodel = _studentAttendanceReportDbService.GetStudentMonthlyReportDataSet(model.Shift, model.Std, model.Div, model.Month, model.FromDate, model.ToDate, year);

            if (datamodel != null && datamodel.table.Rows.Count > 0)
                return _attendanceStudentReportService.GetStudentMonthlyReport
                     (_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Attendance_StudentMonthlyReport, datamodel);
            else
                return Report_Messages.NoData;
        }

        private string GetStudentConsolidatedReport(AttendanceReportSearchModel model)
        {
            var _context = GetContext();
            string report = string.Empty;
            var schoolname = string.Empty;
            var address = string.Empty;
            var schoolDetails = _context.Schools.FirstOrDefault();
            if (schoolDetails != null)
            {
                schoolname = schoolDetails.schoolname;
                address = schoolDetails.address;
            }

            var table = _studentAttendanceReportDbService.GetStudentConsolidatedReportDataSet(model.Shift, model.Std, model.Div,
                model.FromDate, model.ToDate);

            if (table != null && table.Rows.Count > 0)
                return _attendanceStudentReportService.GetConsolidatedReport
                     (_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Attendance_StudentConsolidatedReport, table,
                     schoolname, address, model.FromDate, model.ToDate);
            else
                return Report_Messages.NoData;
        }

        private string GetStudentearlyGoersReport(AttendanceReportSearchModel model)
        {
            var _context = GetContext();
            string report = string.Empty;
            var schoolname = string.Empty;
            var address = string.Empty;
            var schoolDetails = _context.Schools.FirstOrDefault();
            if (schoolDetails != null)
            {
                schoolname = schoolDetails.schoolname;
                address = schoolDetails.address;
            }

            var table = _studentAttendanceReportDbService.GetStudentEarlyGoersReportDataSet(model.Shift, model.Std, model.Div,
                model.Student, model.FromDate, model.ToDate);

            if (table != null && table.Rows.Count > 0)
                return _attendanceStudentReportService.GetEarlyGoersReport
                     (_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Attendance_StudentEarlyGoersReport, table,
                     schoolname, address, model.FromDate, model.ToDate);
            else
                return Report_Messages.NoData;
        }

        private string GetStudentLateComersReport(AttendanceReportSearchModel model)
        {
            var _context = GetContext();
            string report = string.Empty;
            var schoolname = string.Empty;
            var address = string.Empty;
            var schoolDetails = _context.Schools.FirstOrDefault();
            if (schoolDetails != null)
            {
                schoolname = schoolDetails.schoolname;
                address = schoolDetails.address;
            }

            var table = _studentAttendanceReportDbService.GetStudentLateReportDataSet(model.Shift, model.Std, model.Div,
                model.Student, model.FromDate, model.ToDate);

            if (table != null && table.Rows.Count > 0)
                return _attendanceStudentReportService.GetStudentLateComersReport
                     (_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Attendance_StudentLateComersReport, table,
                     schoolname, address, model.FromDate, model.ToDate);
            else
                return Report_Messages.NoData;
        }

        private string GetStudentAbsentiesmReport(AttendanceReportSearchModel model)
        {
            var _context = GetContext();
            string report = string.Empty;
            var schoolname = string.Empty;
            var address = string.Empty;
            var schoolDetails = _context.Schools.FirstOrDefault();
            if (schoolDetails != null)
            {
                schoolname = schoolDetails.schoolname;
                address = schoolDetails.address;
            }

            var table = _studentAttendanceReportDbService.GetStudentAbsentReportDataSet(model.Shift, model.Std, model.Div,
                model.Student, model.FromDate, model.ToDate, GetAcademicYear());

            if (table != null && table.Rows.Count > 0)
                return _attendanceStudentReportService.GetStudentAbsentReport
                     (_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Attendance_StudentAbsentReport, table,
                     schoolname, address, model.FromDate, model.ToDate);
            else
                return Report_Messages.NoData;
        }

        private string Presentiesm_GetEducationalDepartmentReport(AttendanceReportSearchModel model)
        {
            var _context = GetContext();
            string report = string.Empty;
            var schoolname = string.Empty;
            var address = string.Empty;
            var schoolDetails = _context.Schools.FirstOrDefault();
            if (schoolDetails != null)
            {
                schoolname = schoolDetails.schoolname;
                address = schoolDetails.address;
            }

            var table = _studentAttendanceReportDbService.GetStudentEducationalReportDataSet(model.Shift, model.FromDate);

            if (table != null && table.Rows.Count > 0)
                return _attendanceStudentReportService.GetStudentEducationalReport
                     (_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Attendance_StudentEducationalReport, table,
                     schoolname, address, model.FromDate);
            else
                return Report_Messages.NoData;
        }

        private string Presentiesm_GetStudentWeeklyReport(AttendanceReportSearchModel model)
        {
            var _context = GetContext();
            string report = string.Empty;
            var schoolname = string.Empty;
            var address = string.Empty;
            var schoolDetails = _context.Schools.FirstOrDefault();
            if (schoolDetails != null)
            {
                schoolname = schoolDetails.schoolname;
                address = schoolDetails.address;
            }
            var dataModel = _studentAttendanceReportDbService.GetStudentWeeklyReportDataSet(model.Shift, model.FromDate, model.ToDate);
            if (dataModel.dataTable != null && dataModel.dataTable.Rows.Count > 0)
                return _attendanceStudentReportService.GetStudentWeeklyReport
                     (_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Attendance_StudentWeeklyReport, dataModel.dataTable,
                     schoolname, address, model.FromDate, model.ToDate, dataModel.dates);
            else
                return Report_Messages.NoData;
        }

        private string Presentiesm_GetStudentDaybookReport(AttendanceReportSearchModel model)
        {
            string report = string.Empty;
            var table = _studentAttendanceReportDbService.GetStudentDayBookDataSet(model.Shift, model.FromDate);
            if (table != null && table.Rows.Count > 0)
                return _attendanceStudentReportService.GetStudentDayBookReport
                     (_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Attendance_StudentDayBookReport, table);
            else
                return Report_Messages.NoData;
        }

        private string Presentiesm_GetStudentInOutReport(AttendanceReportSearchModel model)
        {
            var _context = GetContext();
            string report = string.Empty;
            List<string> divs = new List<string>();
            string schoolname = string.Empty;
            string address = string.Empty;
            string logopath = string.Empty;
            var inoutds = new Inoutds();
            var inoutds2 = new Inoutds();
            var schoolDetails = _context.Schools.FirstOrDefault();
            if (schoolDetails != null)
            {
                schoolname = schoolDetails.schoolname;
                address = schoolDetails.address;
                logopath = schoolDetails.logopath;
            }

            if (string.IsNullOrEmpty(model.Div))
            {
                divs = _context.Divisions.Where(d => d.isactive == true).Select(s => s.div).ToList();
            }
            else
            {
                divs.Add(model.Div);
            }

            if (divs.Any())
            {
                foreach (var div in divs)
                {
                    _studentAttendanceReportDbService.GetStudentInOutFirstDataset(true, model.Shift, model.Std, div, GetAcademicYear(), model.FromDate, ref inoutds);
                    _studentAttendanceReportDbService.GetStudentInOutFirstDataset(false, model.Shift, model.Std, div, GetAcademicYear(), model.FromDate, ref inoutds2);
                }
            }

            if (inoutds.Tables[0] != null && inoutds.Tables[0].Rows.Count > 0)
                return _attendanceStudentReportService.GetStudentInOutReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Attendance_StudentInOutReport,
                                                 inoutds.Tables[0], inoutds2.Tables[0], model.Std + "-" + model.Div, schoolname, address, logopath, model.FromDate);
            else
                return Report_Messages.NoData;
        }
    }
}
