using AutoMapper;
using DocumentFormat.OpenXml.Office2013.Excel;
using Microsoft.AspNetCore.Mvc;
using SMS.DAL;
using SMS.DAL.Interfaces;
using SMS.EF;
using SMS.Models.Infrastucture;
using SMS.Models.Lookups;
using SMS.Models.ViewModels.Attendance;
using SMS.Models.ViewModels.Helpers;
using SMS.Services.Interfaces;

namespace SMS.Controllers
{
    public class StaffAttendanceReportsController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;
        readonly IStaffAttendanceReportDBService _staffDBService;
        readonly IStaffAttendanceReportService _staffReportService;
        public StaffAttendanceReportsController(IConfiguration configuration, IMapper mapper,
            IStaffAttendanceReportDBService staffDBService, IStaffAttendanceReportService staffReportService)
        {
            _configuration = configuration;
            _mapper = mapper;
            _staffDBService = staffDBService;
            _staffReportService = staffReportService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [Route("StaffAttendanceReports/_Presentiesm/{subreport}")]
        public IActionResult _Presentiesm(string subreport)
        {
            var _context = GetContext();
            ViewBag.SubReport = subreport;
            ViewBag.Shifts = _context.Shifts.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.shiftname,
                Value = s.shiftname,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Staff = _context.Staffs.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.fname,
                Value = s.fname,
            }).Distinct().OrderBy(a => a.Name).ToList();
            return PartialView();
        }

        [Route("StaffAttendanceReports/_Absentiesm/{subreport}")]
        public IActionResult _Absentiesm(string subreport)
        {
            var _context = GetContext();
            ViewBag.Shifts = _context.Shifts.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.shiftname,
                Value = s.shiftname,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Staff = _context.Staffs.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.fname,
                Value = s.fname,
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

        [Route("StaffAttendanceReports/_Late_Comers/{subreport}")]
        public IActionResult _Late_Comers(string subreport)
        {
            var _context = GetContext();
            ViewBag.Shifts = _context.Shifts.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.shiftname,
                Value = s.shiftname,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Staff = _context.Staffs.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.fname,
                Value = s.fname,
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

        [Route("StaffAttendanceReports/_Early_Goers/{subreport}")]
        public IActionResult _Early_Goers(string subreport)
        {
            var _context = GetContext();
            ViewBag.Shifts = _context.Shifts.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.shiftname,
                Value = s.shiftname,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Staff = _context.Staffs.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.fname,
                Value = s.fname,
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

        [Route("StaffAttendanceReports/_Monthly_Report/{subreport}")]
        public IActionResult _Monthly_Report(string subreport)
        {
            var _context = GetContext();
            ViewBag.Shifts = _context.Shifts.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.shiftname,
                Value = s.shiftname,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Staff = _context.Staffs.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.fname,
                Value = s.fname,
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

        [Route("StaffAttendanceReports/_Consolidated_Report/{subreport}")]
        public IActionResult _Consolidated_Report(string subreport)
        {
            var _context = GetContext();
            ViewBag.Shifts = _context.Shifts.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.shiftname,
                Value = s.shiftname,
            }).Distinct().OrderBy(a => a.Name).ToList();
            return PartialView();
        }

        [Route("StaffAttendanceReports/_Monthly_InOut_Punch/{subreport}")]
        public IActionResult _Monthly_InOut_Punch(string subreport)
        {
            var _context = GetContext();
            ViewBag.Shifts = _context.Shifts.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.shiftname,
                Value = s.shiftname,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Staff = _context.Staffs.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.fname,
                Value = s.fname,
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

        public JsonResult GetReport(StaffAttendanceReportSearchModel model)
        {
            if (!string.IsNullOrEmpty(model.ReportType))
            {
                if (model.ReportType == Lookup_Attendance_ReportsTypes.Presentiesm)
                {
                    var report = GetPresentiesmReport(model);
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
                    var report = GetAbsentiesmReport(model);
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
                    var report = GetLateComersReport(model);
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
                    var report = GetEarlyGoersReport(model);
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
                    var report = GetMonthlyReport(model);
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
                    var report = GetMonthlyInOutPunchReport(model);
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
                    var report = GetConsolidatedReport(model);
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

        public string GetPresentiesmReport(StaffAttendanceReportSearchModel model)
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

            var table = _staffDBService.GetPresentisomReportDataSet(model.Shift, model.Staff, model.FromDate, model.ToDate);

            if (table != null && table.Rows.Count > 0)
                return _staffReportService.GetPresentisomReport
                     (_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_StaffAttendance_PresentisomReport, table,
                     schoolname, address, schoolDetails.logopath, model.FromDate, model.ToDate);
            else
                return Report_Messages.NoData;
        }

        public string GetAbsentiesmReport(StaffAttendanceReportSearchModel model)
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

            var table = _staffDBService.GetAbsentisomReportDataSet(model.Shift, model.Staff, model.FromDate, model.ToDate);

            if (table != null && table.Rows.Count > 0)
                return _staffReportService.GetAbsentisomReport
                     (_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_StaffAttendance_AbsentisomReport, table,
                     schoolname, address, schoolDetails.logopath, model.FromDate, model.ToDate);
            else
                return Report_Messages.NoData;
        }

        public string GetLateComersReport(StaffAttendanceReportSearchModel model)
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

            var table = _staffDBService.GetLateStaffReportDataSet(model.Shift, model.Staff, model.FromDate, model.ToDate);

            if (table != null && table.Rows.Count > 0)
                return _staffReportService.GetLateComersReport
                     (_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_StaffAttendance_LateComers, table,
                     schoolname, address, schoolDetails.logopath, model.FromDate, model.ToDate);
            else
                return Report_Messages.NoData;
        }

        public string GetEarlyGoersReport(StaffAttendanceReportSearchModel model)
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

            var table = _staffDBService.GetEarlyGoersStaffReportDataSet(model.Shift, model.Staff, model.FromDate, model.ToDate);

            if (table != null && table.Rows.Count > 0)
                return _staffReportService.GetEarlyGoersReport
                     (_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_StaffAttendance_LateComers, table,
                     schoolname, address, schoolDetails.logopath, model.FromDate, model.ToDate);
            else
                return Report_Messages.NoData;
        }

        public string GetMonthlyReport(StaffAttendanceReportSearchModel model)
        {
            var _context = GetContext();
            string report = string.Empty;
            var schoolname = string.Empty;
            var address = string.Empty;
            var logopath = string.Empty;
            var schoolDetails = _context.Schools.FirstOrDefault();
            if (schoolDetails != null)
            {
                schoolname = schoolDetails.schoolname;
                address = schoolDetails.address;
                logopath = schoolDetails.logopath;
            }

            string year = model.FromDate.Substring(0, 4);
            var datamodel = _staffDBService.GetMonthlyStaffReportDataSet(model.Shift, model.Staff,
                                           model.Month, year, model.FromDate, model.ToDate);

            if (datamodel != null && datamodel.table != null && datamodel.table.Rows.Count > 0)
            {
                datamodel.schoolname = schoolname;
                datamodel.address = address;
                datamodel.logopath = logopath;
                return _staffReportService.GetMonthlyReport
                     (_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_StaffAttendance_MonthlyReport, datamodel);
            }
            else
                return Report_Messages.NoData;
        }

        public string GetConsolidatedReport(StaffAttendanceReportSearchModel model)
        {
            var _context = GetContext();
            string report = string.Empty;
            var schoolname = string.Empty;
            var address = string.Empty;
            var logopath = string.Empty;
            var schoolDetails = _context.Schools.FirstOrDefault();
            if (schoolDetails != null)
            {
                schoolname = schoolDetails.schoolname;
                address = schoolDetails.address;
                logopath = schoolDetails.logopath;
            }

            var table = _staffDBService.GetConsolidatedStaffReportDataSet(model.days, model.Shift, model.Staff,
                                                                            model.FromDate, model.ToDate);

            if (table != null && table.Rows.Count > 0)
            {
                return _staffReportService.GetConsolidatedReport
                     (_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_StaffAttendance_ConsolidatedReport,
                                        table, model.days, schoolname, address, logopath);
            }
            else
                return Report_Messages.NoData;
        }

        public string GetMonthlyInOutPunchReport(StaffAttendanceReportSearchModel model)
        {
            var _context = GetContext();
            string report = string.Empty;
            var schoolname = string.Empty;
            var address = string.Empty;
            var logopath = string.Empty;
            var schoolDetails = _context.Schools.FirstOrDefault();
            if (schoolDetails != null)
            {
                schoolname = schoolDetails.schoolname;
                address = schoolDetails.address;
                logopath = schoolDetails.logopath;
            }

            var table = _staffDBService.GetMonthlyInOutStaffReportDataSet(model.Shift, model.Staff, model.Month,
                                                                            model.FromDate, model.ToDate);

            if (table != null && table.Rows.Count > 0)
            {
                return _staffReportService.GetMonthlyInOutStaffReport
                     (_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_StaffAttendance_MonthlyInOutPunchReport,
                                        table, schoolname, address, logopath, model.FromDate, model.ToDate);
            }
            else
                return Report_Messages.NoData;
        }

    }
}
