using AutoMapper;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SMS.EF;
using SMS.Models.Database.Exams;
using SMS.Models.Infrastucture;
using SMS.Models.Lookups;
using SMS.Models.ViewModels.Exams;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Student;
using System.Text;

namespace SMS.Controllers
{
    public class MarksheetAttendanceController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public MarksheetAttendanceController(IConfiguration configuration, IMapper mapper,SMSAppDBContext context)
        {
            _configuration = configuration;
            _mapper = mapper;
            _context = context;
        }

        public IActionResult All()
        {
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            ViewBag.Standards = GetStandards();
            ViewBag.Divisions = GetDivisions();
            return View();
        }

        private List<ValuePairModel> GetStandards()
        {
           
            return _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.id.ToString(),
            }).OrderBy(a => a.Name).ToList();
        }

        private List<ValuePairModel> GetDivisions()
        {
           
            return _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.id.ToString(),
            }).OrderBy(a => a.Name).ToList();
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
            if (string.IsNullOrEmpty(Standard))
                Standard = "0";
            if (string.IsNullOrEmpty(Division))
                Division = "0";
            var entities = GetAttendancess(Convert.ToInt16(Standard), Convert.ToInt16(Division));

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(MarksheetAttendanceViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<MarksheetAttendanceViewModel> GetAttendancess(int Standard, int Division)
        {
           
            if (Standard > 0 && Division > 0)
            {
                var std = GetStandards().Where(s => s.Value == Standard.ToString()).FirstOrDefault();
                var div = GetDivisions().Where(s => s.Value == Division.ToString()).FirstOrDefault();
                var attendances = new List<MarksheetAttendanceViewModel>();
                var students = _mapper.Map<List<StudentViewModel>>(_context.Students.Where(x => x.isactive == true
                                                                && x.std == std.Name && x.div == div.Name
                                                                && x.academicyear == GetAcademicYear())
                                                                .Select(s => new StudentViewModel
                                                                {
                                                                    rollno = s.rollno,
                                                                    grno = s.grno,
                                                                    fullname = s.fullname,
                                                                    Id = s.Id,
                                                                }).ToList());

                foreach (var student in students)
                {
                    var attendaceEntry = _context.MarksheetAttendances.Where(g => g.isactive == true && g.academicyear == GetAcademicYear()
                                        && g.std == Standard && g.div == Division && g.student == student.Id).FirstOrDefault();
                    var attendance = new MarksheetAttendanceViewModel
                    {
                        rollno = student.rollno,
                        grno = student.grno,
                        studentname = student.fullname,
                        student = student.Id,
                        number = Convert.ToInt16(student.rollno),
                    };
                    if (attendaceEntry != null)
                    {
                        attendance.june = (!string.IsNullOrEmpty(attendaceEntry.june)) ? attendaceEntry.june : "0";
                        attendance.july = (!string.IsNullOrEmpty(attendaceEntry.july)) ? attendaceEntry.july : "0";
                        attendance.august = (!string.IsNullOrEmpty(attendaceEntry.august)) ? attendaceEntry.august : "0";
                        attendance.september = (!string.IsNullOrEmpty(attendaceEntry.september)) ? attendaceEntry.september : "0";
                        attendance.october = (!string.IsNullOrEmpty(attendaceEntry.october)) ? attendaceEntry.october : "0";
                        attendance.midtotal = (!string.IsNullOrEmpty(attendaceEntry.midtotal)) ? attendaceEntry.midtotal : "0";
                        attendance.november = (!string.IsNullOrEmpty(attendaceEntry.november)) ? attendaceEntry.november : "0";
                        attendance.december = (!string.IsNullOrEmpty(attendaceEntry.december)) ? attendaceEntry.december : "0";
                        attendance.january = (!string.IsNullOrEmpty(attendaceEntry.january)) ? attendaceEntry.january : "0";
                        attendance.february = (!string.IsNullOrEmpty(attendaceEntry.february)) ? attendaceEntry.february : "0";
                        attendance.march = (!string.IsNullOrEmpty(attendaceEntry.march)) ? attendaceEntry.march : "0";
                        attendance.april = (!string.IsNullOrEmpty(attendaceEntry.april)) ? attendaceEntry.april : "0";
                        attendance.may = (!string.IsNullOrEmpty(attendaceEntry.may)) ? attendaceEntry.may : "0";
                        attendance.endtotal = (!string.IsNullOrEmpty(attendaceEntry.endtotal)) ? attendaceEntry.endtotal : "0";
                        attendance.grandtotal = (!string.IsNullOrEmpty(attendaceEntry.grandtotal)) ? attendaceEntry.grandtotal : "0";
                    }
                    else
                    {
                        attendance.june = "0";
                        attendance.july = "0";
                        attendance.august = "0";
                        attendance.september = "0";
                        attendance.october = "0";
                        attendance.midtotal = "0";
                        attendance.november = "0";
                        attendance.december = "0";
                        attendance.january = "0";
                        attendance.february = "0";
                        attendance.march = "0";
                        attendance.april = "0";
                        attendance.may = "0";
                        attendance.endtotal = "0";
                        attendance.grandtotal = "0";
                    }
                    attendances.Add(attendance);
                }
                return attendances.OrderBy(o => o.number).ToList();
            }
            else
            {
                return new List<MarksheetAttendanceViewModel>();
            }
        }

        [HttpPost]
        public JsonResult SaveAttendances(int Standard, int Division, List<MarksheetAttendanceViewModel> model)
        {
            if (model != null && model.Count > 0)
            {
               
                foreach (var attendance in model)
                {
                    var entry = _context.MarksheetAttendances.Where(s => s.isactive == true && s.academicyear == GetAcademicYear() &&
                                s.std == Standard && s.div == Division
                                && s.student == attendance.student).FirstOrDefault();
                    if (entry == null)
                    {
                        _context.MarksheetAttendances.Add(new Models.Database.Exams.MarksheetAttendanceModel
                        {
                            academicyear = GetAcademicYear(),
                            student = attendance.student,
                            std = Standard,
                            div = Division,
                            june = attendance.june,
                            july = attendance.july,
                            august = attendance.august,
                            september = attendance.september,
                            october = attendance.october,
                            midtotal = attendance.midtotal,
                            november = attendance.november,
                            december = attendance.december,
                            january = attendance.january,
                            february = attendance.february,
                            march = attendance.march,
                            april = attendance.april,
                            may = attendance.may,
                            endtotal = attendance.endtotal,
                            grandtotal = attendance.grandtotal,
                            createdby = GetUsername(),
                            createdon = DateTime.Now,
                            isactive = true,
                            lastupdatedby = GetUsername(),
                            lastupdatedon = DateTime.Now,
                        });
                    }
                    else
                    {
                        entry.june = attendance.june;
                        entry.july = attendance.july;
                        entry.august = attendance.august;
                        entry.september = attendance.september;
                        entry.october = attendance.october;
                        entry.midtotal = attendance.midtotal;
                        entry.november = attendance.november;
                        entry.december = attendance.december;
                        entry.january = attendance.january;
                        entry.february = attendance.february;
                        entry.march = attendance.march;
                        entry.april = attendance.april;
                        entry.may = attendance.may;
                        entry.endtotal = attendance.endtotal;
                        entry.grandtotal = attendance.grandtotal;
                        entry.lastupdatedby = GetUsername();
                        entry.lastupdatedon = DateTime.Now;
                        _context.MarksheetAttendances.Update(entry);
                    }
                }
                _context.SaveChanges();
                return Json(new JsonResultModel { status = ResponseMessages.success, });
            }
            return Json(new JsonResultModel { status = ResponseMessages.nodata, });
        }
    }
}
