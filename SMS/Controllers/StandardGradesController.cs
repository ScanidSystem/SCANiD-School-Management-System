using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SMS.EF;
using SMS.Models.Database.Exams;
using SMS.Models.ViewModels.Exams;
using SMS.Models.ViewModels.Helpers;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Linq;
using System;

namespace SMS.Controllers
{
    public class StandardGradesController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public StandardGradesController(IConfiguration configuration, IMapper mapper,SMSAppDBContext context)
        {
            this._context = context;
            this._configuration = configuration;
            this._mapper = mapper;
        }

        public IActionResult All()
        {
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            ViewBag.Grades = GetGrades();
            ViewBag.Standards = GetStandards();
            return View();
        }

        private List<ValuePairModel> GetGrades()
        {
            return _context.Grades.Where(a => a.isactive == true && a.academicyear == GetAcademicYear()).Select(s => new ValuePairModel
            {
                Name = s.grade??string.Empty,
                Value = s.id.ToString(),
            }).OrderBy(a => a.Name).ToList();
        }

        private List<ValuePairModel> GetStandards()
        {
            return _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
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


            var Grade = (!string.IsNullOrEmpty(Request.Form["Grade"])) ? Convert.ToString(Request.Form["Grade"]).Trim() : string.Empty;
            var Standard = (!string.IsNullOrEmpty(Request.Form["Standard"])) ? Convert.ToString(Request.Form["Standard"]).Trim() : string.Empty;
            if (string.IsNullOrEmpty(Grade))
                Grade = "0";
            if (string.IsNullOrEmpty(Standard))
                Standard = "0";
            var entities = GetGrades(Convert.ToInt16(Grade), Convert.ToInt16(Standard));

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(StandardGradeViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<StandardGradeViewModel> GetGrades(int Grade, int Standard)
        {
           
            var records = new List<StandardGradeViewModel>();
            if (Grade > 0 || Standard > 0)
            {
                records = _mapper.Map<List<StandardGradeViewModel>>(_context.StandardGrades.Where(a => a.isactive == true && a.academicyear == GetAcademicYear()
                                                          && (Grade > 0) ? a.grade == Grade : a.grade == a.grade
                                                          && (Standard > 0) ? a.standard == Standard : a.grade == a.standard
                                                          ));
            }
            else
            {
                records = _mapper.Map<List<StandardGradeViewModel>>(_context.StandardGrades.Where(m => m.isactive == true && m.academicyear == GetAcademicYear()).OrderBy(o => o.grade).ToList());
            }
            if (records.Any())
            {
                var standards = GetStandards();
                var grades = GetGrades();
                foreach (var record in records)
                {
                    record.gradename = grades.Where(g => g.Value == record.grade.ToString()).FirstOrDefault().Name;
                    record.standardname = standards.Where(g => g.Value == record.standard.ToString()).FirstOrDefault().Name;
                }
            }
            return records.OrderBy(o => o.standard).ThenBy(o => o.gradename).ToList();
        }

        [HttpGet]
        public IActionResult Create()
        {
            var model = new StandardGradeViewModel()
            {
                grades = GetGrades(),
                standards = GetStandards(),
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(StandardGradeViewModel model)
        {
            if (ModelState.IsValid)
            {
               
                if (_context.StandardGrades.Where(s => s.isactive == true && s.academicyear == GetAcademicYear() && s.grade == model.grade
                    && s.standard == model.standard).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Standard and Grade with same name already exists.";
                    model.grades = GetGrades();
                    model.standards = GetStandards();
                    return View(model);
                }
                model.academicyear = GetAcademicYear();
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.StandardGrades.Add(_mapper.Map<StandardGradeModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "New Grade for Standard created successfully.";
                return RedirectToAction("all");
            }
            model.grades = GetGrades();
            model.standards = GetStandards();
            return View(model);
        }

        [HttpGet]
        [Route("standardgrades/edit/{id}")]
        public IActionResult Edit(int id)
        {
           
            var model = _mapper.Map<StandardGradeViewModel>(_context.StandardGrades.Where(s => s.id == id).FirstOrDefault());
            model.grades = GetGrades();
            model.standards = GetStandards();
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(StandardGradeViewModel model)
        {
            if (ModelState.IsValid)
            {
               
                if (_context.StandardGrades.Where(s => s.isactive == true && s.id != model.id
                && s.academicyear == GetAcademicYear() && s.grade == model.grade
                    && s.standard == model.standard).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Standard and Grade with same name already exists.";
                    model.grades = GetGrades();
                    model.standards = GetStandards();
                    return View(model);
                }
                model.academicyear = GetAcademicYear();
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.StandardGrades.Update(_mapper.Map<StandardGradeModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "New Grade for Standard created successfully.";
                return RedirectToAction("all");
            }
            model.grades = GetGrades();
            model.standards = GetStandards();
            return View(model);
        }
    }
}
