using AutoMapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SMS.DAL;
using SMS.DAL.Interfaces;
using SMS.EF;
using SMS.Models;
using SMS.Models.Database.Audite;
using SMS.Models.Database.Menu;
using SMS.Models.Lookups;
using SMS.Models.ViewModels.Audit;
using SMS.Models.ViewModels.Fees;
using SMS.Models.ViewModels.Masters;
using SMS.Models.ViewModels.Student;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace SMS.Controllers
{
   
    public class HomeController : BaseController
    {
        private readonly ILogger<HomeController> _logger;
        readonly IConfiguration _configuration;
        readonly IFeesReportDBService _reportDBService;
        private readonly SMSAppDBContext _context;
        private readonly IStaffDBService _staffDBService;
 

        public HomeController(ILogger<HomeController> logger, IConfiguration configuration, IFeesReportDBService reportDBService,SMSAppDBContext context, IStaffDBService staffDBService)
        {
            _logger = logger;
            _configuration = configuration;
            _reportDBService = reportDBService;
            _context = context;
            _staffDBService = staffDBService;
        }

        public async Task<JsonResult> GetFeeData()
        {
            var academicYear = GetAcademicYear();

            var details = await _reportDBService.GetFeesDetailsByAcademicYearAsync(academicYear);

            var model = new MonthlyCollectionViewModel
            {
                academicyear = academicYear,
                months = new List<MonthAndAmountViewModel>()
            };

            var monthMap = new Dictionary<int, string>
    {
        {4, "Apr"}, {5, "May"}, {6, "Jun"}, {7, "July"}, {8, "Aug"},
        {9, "Sep"}, {10, "Oct"}, {11, "Now"}, {12, "Dec"},
        {1, "Jan"}, {2, "Feb"}, {3, "Mar"}
    };

            foreach (var kv in monthMap)
            {
                int monthNumber = kv.Key;
                string monthName = kv.Value;

                var entry = details?.FirstOrDefault(x => x.month == monthNumber.ToString());
                string amount = entry?.amount ?? "0";

                model.months.Add(new MonthAndAmountViewModel
                {
                    monthname = monthName,
                    amount = amount
                });

                model.total += Convert.ToDecimal(amount);
            }

            int currentMonth = DateTime.Now.Month;
            var lastEntry = details?.FirstOrDefault(x => x.month == currentMonth.ToString());
            model.lastmonth = lastEntry?.amount ?? "0";

            model.monthstring = string.Join(",", model.months.Select(m => $"'{m.monthname}'"));
            model.amountstring = string.Join(",", model.months.Select(m => $"'{m.amount}'"));

            return Json(model);
        }


        public IActionResult dashboard()
        
        {
          
            var Students = _context.Students.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()).
                           Select(s => new StudentViewModel
                           {
                               gender = s.gender,
                           });
            ViewBag.Students = Students.Count();
            ViewBag.Teachers = _context.Staffs.Where(s => s.isactive == true).Count();
            var AbsentStudents = 0;
            var PresentStudents = 0;
            var Boys = 0;
            var Girls = 0;
            if (Students.Any())
            {
                Girls = Students.Where(s => s.gender == Gender_Code_Lookup.Female).Count();
                Boys = Students.Where(s => s.gender == Gender_Code_Lookup.Male).Count();
            }
            ViewBag.Girls = Girls;
            ViewBag.Boys = Boys;
            ViewBag.AbsentStudents = AbsentStudents;
            ViewBag.PresentStudents = PresentStudents;
            return View();
        }


        public IActionResult Index()
        {
            return View(); 
        }

        [HttpGet]
        public JsonResult GetTrafficData()
        {
            var data = new
            {
                labels = new[] { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul" },
                visits = new[] { 50, 70, 60, 90, 120, 100, 140 },
                pageViews = new[] { 80, 60, 90, 110, 130, 150, 170 },
                currentdata = new[] { 90, 40, 100, 80, 120, 140, 180 },
            };

            return Json(data);
        }






        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }


        [HttpPost]
        public JsonResult GetState(int id)
        {
            if (id > 0)
            {
                var filteredStates = _context.States.Where(x => x.isactive == true && x.CountryId == id).ToList();
                return Json(filteredStates);
            }
            return Json("");
        }

        [HttpPost]
        public JsonResult GetCityName(int id)
        {
            if (id > 0)
            {
                var query = _context.cityModels.Where(x => x.isactive == true && x.StateId == id).ToList();
                return Json(query);
            }
            return Json("");
        }
        public async Task<IActionResult> Delete(int Id,string tbl)
        {
            int result = await _staffDBService.DeleteAsync(tbl, Id);

            if (result > 0 )
            {
                return Json(new { success = true, message = "Data deleted successfully", icon = "success" });
            }
            if(result==0)
            {
                return Json(new { success = false, message = "Failed to delete data", icon = "error" });
            }
            return Json(new { sucess = "" });
        }


    }
}
