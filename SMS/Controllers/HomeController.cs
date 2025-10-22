using AutoMapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
using System.Data.Entity;
using System.Diagnostics;
using System.Globalization;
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
           
            var model = new MonthlyCollectionViewModel();
            model.academicyear = GetAcademicYear();
            model.months = new List<MonthAndAmountViewModel>();
            var details = _reportDBService.GetFeesDetailsByAcademicYear(GetAcademicYear());
            var months = new string[12];
            months[0] = "Apr";
            months[1] = "May";
            months[2] = "Jun";
            months[3] = "July";
            months[4] = "Aug";
            months[5] = "Sep";
            months[6] = "Oct";
            months[7] = "Now";
            months[8] = "Dec";
            months[9] = "Jan";
            months[10] = "Feb";
            months[11] = "Mar";
            foreach (var month in months)
            {
                if (month == "Jan")
                {
                    if (details.Any())
                    {
                        var entry = details.Where(a => a.month == "1").FirstOrDefault();
                        if (entry != null)
                        {
                            model.months.Add(new MonthAndAmountViewModel
                            {
                                amount = entry.amount,
                                monthname = month,
                            });
                            model.total = model.total + Convert.ToDecimal(entry.amount);
                        }
                        else
                        {
                            model.months.Add(new MonthAndAmountViewModel
                            {
                                amount = "0",
                                monthname = month,
                            });
                        }
                    }
                    else
                    {
                        model.months.Add(new MonthAndAmountViewModel
                        {
                            amount = "0",
                            monthname = month,
                        });
                    }
                }
                if (month == "Feb")
                {
                    if (details.Any())
                    {
                        var entry = details.Where(a => a.month == "2").FirstOrDefault();
                        if (entry != null)
                        {
                            model.months.Add(new MonthAndAmountViewModel
                            {
                                amount = entry.amount,
                                monthname = month,
                            });
                            model.total = model.total + Convert.ToDecimal(entry.amount);
                        }
                        else
                        {
                            model.months.Add(new MonthAndAmountViewModel
                            {
                                amount = "0",
                                monthname = month,
                            });
                        }
                    }
                    else
                    {
                        model.months.Add(new MonthAndAmountViewModel
                        {
                            amount = "0",
                            monthname = month,
                        });
                    }
                }
                if (month == "Mar")
                {
                    if (details.Any())
                    {
                        var entry = details.Where(a => a.month == "3").FirstOrDefault();
                        if (entry != null)
                        {
                            model.months.Add(new MonthAndAmountViewModel
                            {
                                amount = entry.amount,
                                monthname = month,
                            });
                            model.total = model.total + Convert.ToDecimal(entry.amount);
                        }
                        else
                        {
                            model.months.Add(new MonthAndAmountViewModel
                            {
                                amount = "0",
                                monthname = month,
                            });
                        }
                    }
                    else
                    {
                        model.months.Add(new MonthAndAmountViewModel
                        {
                            amount = "0",
                            monthname = month,
                        });
                    }
                }
                if (month == "Apr")
                {
                    if (details.Any())
                    {
                        var entry = details.Where(a => a.month == "4").FirstOrDefault();
                        if (entry != null)
                        {
                            model.months.Add(new MonthAndAmountViewModel
                            {
                                amount = entry.amount,
                                monthname = month,
                            });
                            model.total = model.total + Convert.ToDecimal(entry.amount);
                        }
                        else
                        {
                            model.months.Add(new MonthAndAmountViewModel
                            {
                                amount = "0",
                                monthname = month,
                            });
                        }
                    }
                    else
                    {
                        model.months.Add(new MonthAndAmountViewModel
                        {
                            amount = "0",
                            monthname = month,
                        });
                    }
                }
                if (month == "May")
                {
                    if (details.Any())
                    {
                        var entry = details.Where(a => a.month == "5").FirstOrDefault();
                        if (entry != null)
                        {
                            model.months.Add(new MonthAndAmountViewModel
                            {
                                amount = entry.amount,
                                monthname = month,
                            });
                            model.total = model.total + Convert.ToDecimal(entry.amount);
                        }
                        else
                        {
                            model.months.Add(new MonthAndAmountViewModel
                            {
                                amount = "0",
                                monthname = month,
                            });
                        }
                    }
                    else
                    {
                        model.months.Add(new MonthAndAmountViewModel
                        {
                            amount = "0",
                            monthname = month,
                        });
                    }
                }
                if (month == "Jun")
                {
                    if (details.Any())
                    {
                        var entry = details.Where(a => a.month == "6").FirstOrDefault();
                        if (entry != null)
                        {
                            model.months.Add(new MonthAndAmountViewModel
                            {
                                amount = entry.amount,
                                monthname = month,
                            });
                            model.total = model.total + Convert.ToDecimal(entry.amount);
                        }
                        else
                        {
                            model.months.Add(new MonthAndAmountViewModel
                            {
                                amount = "0",
                                monthname = month,
                            });
                        }
                    }
                    else
                    {
                        model.months.Add(new MonthAndAmountViewModel
                        {
                            amount = "0",
                            monthname = month,
                        });
                    }
                }
                if (month == "July")
                {
                    if (details.Any())
                    {
                        var entry = details.Where(a => a.month == "7").FirstOrDefault();
                        if (entry != null)
                        {
                            model.months.Add(new MonthAndAmountViewModel
                            {
                                amount = entry.amount,
                                monthname = month,
                            });
                            model.total = model.total + Convert.ToDecimal(entry.amount);
                        }
                        else
                        {
                            model.months.Add(new MonthAndAmountViewModel
                            {
                                amount = "0",
                                monthname = month,
                            });
                        }
                    }
                    else
                    {
                        model.months.Add(new MonthAndAmountViewModel
                        {
                            amount = "0",
                            monthname = month,
                        });
                    }
                }
                if (month == "Aug")
                {
                    if (details.Any())
                    {
                        var entry = details.Where(a => a.month == "8").FirstOrDefault();
                        if (entry != null)
                        {
                            model.months.Add(new MonthAndAmountViewModel
                            {
                                amount = entry.amount,
                                monthname = month,
                            });
                            model.total = model.total + Convert.ToDecimal(entry.amount);
                        }
                        else
                        {
                            model.months.Add(new MonthAndAmountViewModel
                            {
                                amount = "0",
                                monthname = month,
                            });
                        }
                    }
                    else
                    {
                        model.months.Add(new MonthAndAmountViewModel
                        {
                            amount = "0",
                            monthname = month,
                        });
                    }
                }
                if (month == "Sep")
                {
                    if (details.Any())
                    {
                        var entry = details.Where(a => a.month == "9").FirstOrDefault();
                        if (entry != null)
                        {
                            model.months.Add(new MonthAndAmountViewModel
                            {
                                amount = entry.amount,
                                monthname = month,
                            });
                            model.total = model.total + Convert.ToDecimal(entry.amount);
                        }
                        else
                        {
                            model.months.Add(new MonthAndAmountViewModel
                            {
                                amount = "0",
                                monthname = month,
                            });
                        }
                    }
                    else
                    {
                        model.months.Add(new MonthAndAmountViewModel
                        {
                            amount = "0",
                            monthname = month,
                        });
                    }
                }
                if (month == "Oct")
                {
                    if (details.Any())
                    {
                        var entry = details.Where(a => a.month == "10").FirstOrDefault();
                        if (entry != null)
                        {
                            model.months.Add(new MonthAndAmountViewModel
                            {
                                amount = entry.amount,
                                monthname = month,
                            });
                            model.total = model.total + Convert.ToDecimal(entry.amount);
                        }
                        else
                        {
                            model.months.Add(new MonthAndAmountViewModel
                            {
                                amount = "0",
                                monthname = month,
                            });
                        }
                    }
                    else
                    {
                        model.months.Add(new MonthAndAmountViewModel
                        {
                            amount = "0",
                            monthname = month,
                        });
                    }
                }
                if (month == "Now")
                {
                    if (details.Any())
                    {
                        var entry = details.Where(a => a.month == "11").FirstOrDefault();
                        if (entry != null)
                        {
                            model.months.Add(new MonthAndAmountViewModel
                            {
                                amount = entry.amount,
                                monthname = month,
                            });
                            model.total = model.total + Convert.ToDecimal(entry.amount);
                        }
                        else
                        {
                            model.months.Add(new MonthAndAmountViewModel
                            {
                                amount = "0",
                                monthname = month,
                            });
                        }
                    }
                    else
                    {
                        model.months.Add(new MonthAndAmountViewModel
                        {
                            amount = "0",
                            monthname = month,
                        });
                    }
                }
                if (month == "Dec")
                {
                    if (details.Any())
                    {
                        var entry = details.Where(a => a.month == "12").FirstOrDefault();
                        if (entry != null)
                        {
                            model.months.Add(new MonthAndAmountViewModel
                            {
                                amount = entry.amount,
                                monthname = month,
                            });
                            model.total = model.total + Convert.ToDecimal(entry.amount);
                        }
                        else
                        {
                            model.months.Add(new MonthAndAmountViewModel
                            {
                                amount = "0",
                                monthname = month,
                            });
                        }
                    }
                    else
                    {
                        model.months.Add(new MonthAndAmountViewModel
                        {
                            amount = "0",
                            monthname = month,
                        });
                    }
                }
            }
            var currentMonth = DateTime.Now.Month;
            if (details.Any())
            {
                var entry = details.Where(m => m.month == currentMonth.ToString()).FirstOrDefault();
                if (entry == null)
                {
                    model.lastmonth = "0";
                }
                else
                {
                    model.lastmonth = entry.amount;
                }
            }
            else
            {
                model.lastmonth = "0";
            }
            foreach (var item in model.months)
            {
                if (string.IsNullOrEmpty(model.monthstring))
                    model.monthstring = "'" + item.monthname + "'";
                else
                    model.monthstring = model.monthstring + "," + "'" + item.monthname + "'";

                if (string.IsNullOrEmpty(model.amountstring))
                    model.amountstring = "'" + item.amount + "'";
                else
                    model.amountstring = model.amountstring + "," + "'" + item.amount + "'";
            }
            GetMenuAsync();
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

     

        //[HttpGet("APIdashboard")]
        //public IActionResult APIdashboard()
        //{
        //    var dashBoard = new DashBoard();
        // var Students = _context.Students.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()).
        //                   Select(s => new StudentViewModel
        //                   { gender = s.gender });
        //        dashBoard.TotalStudent = Students.Count();
        //        dashBoard.TotalTeachers = _context.Staffs.Where(s => s.isactive == true).Count();
        //        var AbsentStudents = 0;
        //        var PresentStudents = 0;
        //        var Boys = 0;
        //        var Girls = 0;
        //        if (Students.Any())
        //        {
        //            Girls = Students.Where(s => s.gender == Gender_Code_Lookup.Female).Count();
        //            Boys = Students.Where(s => s.gender == Gender_Code_Lookup.Male).Count();
        //        }
        //        dashBoard.TotalGirl = Girls;
        //        dashBoard.TotalBoy = Boys;
        //        dashBoard.AbsentStudents = AbsentStudents;
        //        dashBoard.PresentStudents = PresentStudents;
        //        return Ok(new { Status = StatusCodes.Status200OK, Data = dashBoard });
        //}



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
                // You should fetch states based on the country id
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

        public  List<MenuMasterModel> GetMenuAsync()
        {

            var query = _context.menuMaster.ToList();
            //var allMenus = await _context.menuMaster.ToListAsync();

            var rootItems = query
                .Where(m => m.ParentId == null)
                .Select(m => new MenuMasterModel
                {
                    Id = m.Id,
                    Title = m.Title,
                    ControllerName = m.ControllerName,
                    ActionName=m.ActionName,
                    IconClass = m.IconClass,
                    ParentId = m.ParentId,
                    Children = query
                        .Where(x => x.ParentId == m.Id)
                        .Select(x => new MenuMasterModel
                        {
                            Id = m.Id,
                            Title = m.Title,
                            ControllerName = m.ControllerName,
                            ActionName = m.ActionName,
                            IconClass = m.IconClass,
                            ParentId = m.ParentId,
                        }).ToList()
                }).ToList();

            return rootItems;
        }


    }
}