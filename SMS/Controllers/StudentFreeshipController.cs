using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SMS.EF;
using SMS.Models.Database.Student;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SMS.Controllers
{
    public class StudentFreeshipController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public StudentFreeshipController(IConfiguration configuration, IMapper mapper, SMSAppDBContext context)
        {
            this._configuration = configuration;
            this._mapper = mapper;
            this._context = context;
        }

        public IActionResult Index()
        {
            ViewBag.FreeshipTypes = _context.FreeshipTypes.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.freeshiptype,
                Value = s.freeshiptype,
            }).OrderBy(a => a.Name).Distinct().ToList();
            ViewBag.Standards = _context.FeesStandard.Where(a => a.isactive == true && a.accountname == GetFeesAccount()).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).OrderBy(a => a.Name).Distinct().ToList();
            ViewBag.Divisions = _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).OrderBy(a => a.Name).Distinct().ToList();
            if (string.IsNullOrEmpty(GetFeesAccount()))
                ViewBag.FeesAccountValidation = "You have not selected fees account, please select to continue using this feaure.";
            return View();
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

            var GrNo = (!string.IsNullOrEmpty(Request.Form["GrNo"])) ? Convert.ToString(Request.Form["GrNo"]).Trim() : string.Empty;
            var Name = (!string.IsNullOrEmpty(Request.Form["Name"])) ? Convert.ToString(Request.Form["Name"]).Trim() : string.Empty;

            var entities = GetStudents(GrNo, Name);
            if (entities != null && entities.Count > 0)
            {
                entities.ForEach(e => e.photopath = _configuration.GetSection("StudentsPhotoPath").Value +  GetSchoolName() + "//" + e.photopath);
            }

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(StudentModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<StudentModel> GetStudents(string GrNo, string Name)
        {
            if (!string.IsNullOrEmpty(GrNo) || !string.IsNullOrEmpty(Name))
            {
                 
                return _context.Students.Where(x => x.academicyear == GetAcademicYear() && (!string.IsNullOrWhiteSpace(GrNo) ? x.grno == GrNo : x.grno == x.grno)
                                                    && (!string.IsNullOrWhiteSpace(Name) ? x.fullname.Contains(Name) : x.fullname == x.fullname)
                                                    ).OrderBy(s => s.std).ThenBy(s => s.div).ThenBy(s => s.rollno).ToList();
            }
            else
            {
                return new List<StudentModel>();
            }
        }

        public JsonResult SaveFreeship(string Std, string Gr, string FreeshipType)
        {
            if (!string.IsNullOrEmpty(Std) && !string.IsNullOrEmpty(Gr) && !string.IsNullOrEmpty(FreeshipType))
            {
                 
                var student = _context.Students.Where(s => s.isactive == true && s.academicyear == GetAcademicYear() && s.std == Std && s.grno == Gr).FirstOrDefault();
                if (student != null)
                {
                    student.freeshiptype = FreeshipType;
                    _context.Students.Update(student);
                    _context.SaveChanges();
                    return Json("success");
                }
                return Json("validation");
            }
            return Json("validation");
        }

        public JsonResult CancelFreeship(string Std, string Gr)
        {
            if (!string.IsNullOrEmpty(Std) && !string.IsNullOrEmpty(Gr))
            {
                 
                var student = _context.Students.Where(s => s.isactive == true && s.academicyear == GetAcademicYear() && s.std == Std && s.grno == Gr).FirstOrDefault();
                if (student != null)
                {
                    student.freeshiptype = string.Empty;
                    _context.Students.Update(student);
                    _context.SaveChanges();
                    return Json("success");
                }
                return Json("validation");
            }
            return Json("validation");
        }

        public JsonResult ApplyFreeshipToStandard(string Std, string FreeshipType)
        {
            if (!string.IsNullOrEmpty(Std) && !string.IsNullOrEmpty(FreeshipType))
            {
                 
                var students = _context.Students.Where(s => s.isactive == true && s.academicyear == GetAcademicYear() && s.std == Std);
                if (students.Any())
                {
                    foreach (var student in students)
                    {
                        student.freeshiptype = FreeshipType;
                        _context.Students.Update(student);
                        _context.SaveChanges();
                    }
                    return Json("success");
                }
                return Json("validation");
            }
            return Json("validation");
        }
    }
}
