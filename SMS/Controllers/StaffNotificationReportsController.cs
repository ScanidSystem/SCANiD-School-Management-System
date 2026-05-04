using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SMS.DAL.Interfaces;
using SMS.EF;
using SMS.Helpers;
using SMS.Models.Infrastucture;
using SMS.Models.Lookups;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Notifications;
using SMS.Services.Interfaces;
using System.Linq;

namespace SMS.Controllers
{
    public class StaffNotificationReportsController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;
        readonly IStaffNotificationReportDBService _dbService;
        readonly IStaffNotificationReportService _reportService;
        private readonly SMSAppDBContext _context;
        public StaffNotificationReportsController(IConfiguration configuration, IMapper mapper, IStaffNotificationReportDBService
            dbService, IStaffNotificationReportService reportService,SMSAppDBContext context)
        {
            _configuration = configuration;
            _mapper = mapper;
            _dbService = dbService;
            _reportService = reportService;
            _context = context;
        }

        public IActionResult Index()
        {
           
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
            model.staffs = new List<ValuePairModel>();
            model.smstype = true;
            model.months = MonthHelper.GetMonths();
            return View(model);
        }

        public IActionResult GetStaffByShift(string Shift)
        {
           
            var names = _context.Staffs.Where(a => a.isactive == true && a.shiftname == Shift).Select(s => new ValuePairModel
            {
                Name = s.fname,
                Value = s.fname,

            }).OrderBy(a => a.Name).ToList();
            names.Insert(0, new ValuePairModel { Name = "ALL", Value = "ALL" });
            return Json(names);
        }

        public IActionResult GetReport(NotificationRequestModel model)
        {
            if (!string.IsNullOrEmpty(model.ReportType))
            {
                if (model.ReportType == Lookup_SMS_Reports.StaffReport)
                {
                    var report = GetStffReport(model);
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

        private string GetStffReport(NotificationRequestModel model)
        {
            var smstype = 1;
            var table = _dbService.GetStaffReport(model, smstype);
            if (table != null && table.Rows.Count > 0)
            {
                return _reportService.GetStaffReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_StaffNotification_StaffReport, table);
            }
            return Report_Messages.NoData;
        }
    }
}
