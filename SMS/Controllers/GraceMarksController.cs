using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SMS.EF;
using SMS.Helpers;
using SMS.Models.Infrastucture;
using SMS.Models.Lookups;
using SMS.Models.ViewModels.Exams;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Student;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SMS.Controllers
{
    public class GraceMarksController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public GraceMarksController(IConfiguration configuration, IMapper mapper,SMSAppDBContext context)
        {
            this._context = context;
            _configuration = configuration;
            _mapper = mapper;
        }

        public IActionResult All()
        {
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            ViewBag.Standards = GetStandards();
            ViewBag.Divisions = GetDivisions();
            ViewBag.Exams = new List<ValuePairModel>();
            ViewBag.Subjects = new List<ValuePairModel>();
            return View();
        }

        public IActionResult GetExams(int std)
        {
            
            var exams = _context.Exams.Where(a => a.isactive == true && a.std == std && a.academicyear == GetAcademicYear()).Select(s => new ValuePairModel
            {
                Name = s.examname,
                Value = s.id.ToString(),
            }).OrderBy(a => a.Name).ToList();
            return Json(exams);
        }

        public IActionResult GetSubjects(int exam, int standard)
        {
            
            var subjects = new List<ValuePairModel>();
            var examSubjects = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                               && s.examname == exam && s.std == standard);
            if (examSubjects.Any())
            {
                foreach (var examSubject in examSubjects)
                {
                    var subject = _context.Subjects.Where(s => s.isactive == true && s.acamdeicyear == GetAcademicYear()
                                  && s.id == examSubject.subject).FirstOrDefault();
                    if (subject != null)
                    {
                        subjects.Add(new ValuePairModel { Name = subject.subject, Value = subject.id.ToString() });
                    }
                }
            }
            return Json(subjects);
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
            var Exam = (!string.IsNullOrEmpty(Request.Form["Exam"])) ? Convert.ToString(Request.Form["Exam"]).Trim() : string.Empty;
            var Subject = (!string.IsNullOrEmpty(Request.Form["Subject"])) ? Convert.ToString(Request.Form["Subject"]).Trim() : string.Empty;
            if (string.IsNullOrEmpty(Exam))
                Exam = "0";
            if (string.IsNullOrEmpty(Subject))
                Subject = "0";
            if (string.IsNullOrEmpty(Standard))
                Standard = "0";
            if (string.IsNullOrEmpty(Division))
                Division = "0";
            var entities = GetWorkingDays(Convert.ToInt16(Standard), Convert.ToInt16(Division), Convert.ToInt16(Exam), Convert.ToInt16(Subject));

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(GraceMarkViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<GraceMarkViewModel> GetWorkingDays(int Standard, int Division, int Exam, int Subejct)
        {
            
            if (Standard > 0 && Division > 0 && Exam > 0 && Subejct > 0)
            {
                var std = GetStandards().Where(s => s.Value == Standard.ToString()).FirstOrDefault();
                var div = GetDivisions().Where(s => s.Value == Division.ToString()).FirstOrDefault();
                var graceMarks = new List<GraceMarkViewModel>();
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
                    var graceMarkEntry = _context.GraceMarks.Where(g => g.isactive == true && g.academicyear == GetAcademicYear()
                                        && g.std == Standard && g.div == Division && g.student == student.Id
                                        && g.examname == Exam && g.subjectname == Subejct).FirstOrDefault();
                    string graceMark = string.Empty;
                    if (graceMarkEntry != null)
                    {
                        graceMark = graceMarkEntry.gracemrk;
                    }
                    else
                    {
                        graceMark = "0";
                    }
                    graceMarks.Add(new GraceMarkViewModel
                    {
                        rollno = student.rollno,
                        grno = student.grno,
                        studentname = student.fullname,
                        gracemrk = graceMark,
                        student = student.Id,
                        number = Convert.ToInt16(student.rollno),
                    });
                }
                return graceMarks.OrderBy(o => o.number).ToList();
            }
            else
            {
                return new List<GraceMarkViewModel>();
            }
        }

        public JsonResult SaveGraceMarks(List<GraceMarkViewModel> model)
        {
            if (model != null && model.Count > 0)
            {
                
                foreach (var graceMark in model)
                {
                    var entry = _context.GraceMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear() &&
                                s.std == graceMark.std && s.div == graceMark.div && s.subjectname == graceMark.subjectname
                                && s.student == graceMark.student).FirstOrDefault();
                    if (entry == null)
                    {
                        if (!string.IsNullOrEmpty(graceMark.gracemrk) && Convert.ToInt16(graceMark.gracemrk) > 0)
                        {
                            _context.GraceMarks.Add(new Models.Database.Exams.GraceMarkModel
                            {
                                academicyear = GetAcademicYear(),
                                student = graceMark.student,
                                std = graceMark.std,
                                div = graceMark.div,
                                subjectname = graceMark.subjectname,
                                examname = graceMark.examname,
                                gracemrk = graceMark.gracemrk,
                                createdby = GetUsername(),
                                createdon = DateTime.Now,
                                isactive = true,
                                lastupdatedby = GetUsername(),
                                lastupdatedon = DateTime.Now,
                            });
                        }
                    }
                    else
                    {
                        entry.lastupdatedby = GetUsername();
                        entry.lastupdatedon = DateTime.Now;
                        entry.gracemrk = graceMark.gracemrk;
                        _context.GraceMarks.Update(entry);
                    }
                }
                _context.SaveChanges();
                return Json(new JsonResultModel { status = ResponseMessages.success, });
            }
            return Json(new JsonResultModel { status = ResponseMessages.nodata, });
        }
    }
}
