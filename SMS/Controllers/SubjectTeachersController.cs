using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using SMS.EF;
using SMS.Models.Database.Exams;
using SMS.Models.ViewModels.Exams;
using SMS.Models.ViewModels.Helpers;
using System.Collections.Generic;
using System.Linq;

namespace SMS.Controllers
{
    public class SubjectTeachersController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public SubjectTeachersController(IConfiguration configuration, IMapper mapper,SMSAppDBContext context)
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
            ViewBag.Subjects = GetSubjects();
            ViewBag.Teachers = GetTeachers();
            return View();
        }

        private List<ValuePairModel> GetStandards()
        {
            return _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).OrderBy(a => a.Name).ToList();
        }

        private List<ValuePairModel> GetDivisions()
        {
            return _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).OrderBy(a => a.Name).ToList();
        }

        private List<ValuePairModel> GetTeachers()
        {
            return _context.Staffs.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.fname + " - " + s.empcode,
                Value = s.fname
            }).OrderBy(a => a.Name).ToList();
        }

        private List<ValuePairModel> GetSubjects()
        {
            return _context.Subjects.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.subject,
                Value = s.subject,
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
            var Subject = (!string.IsNullOrEmpty(Request.Form["Subject"])) ? Convert.ToString(Request.Form["Subject"]).Trim() : string.Empty;
            var Teacher = (!string.IsNullOrEmpty(Request.Form["Teacher"])) ? Convert.ToString(Request.Form["Teacher"]).Trim() : string.Empty;
            var entities = GetSubjectTeachersDetails(Standard, Division, Subject, Teacher);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(SubjectTeacherDetailViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<SubjectTeacherDetailViewModel> GetSubjectTeachersDetails(string Standard, string Division, string
            Subject, string Teacher)
        {
            
            if (!string.IsNullOrEmpty(Standard) || !string.IsNullOrEmpty(Division) ||
                !string.IsNullOrEmpty(Subject) || !string.IsNullOrEmpty(Teacher))
            {
                return _mapper.Map<List<SubjectTeacherDetailViewModel>>(GetList().Where(x => x.isactive == true
                                                                && (!string.IsNullOrEmpty(Standard) ? x.std == Standard : x.std == x.std)
                                                                && (!string.IsNullOrEmpty(Division) ? x.div == Division : x.div == x.div)
                                                                && (!string.IsNullOrEmpty(Subject) ? x.subjectname == Subject : x.subjectname == x.subjectname)
                                                                && (!string.IsNullOrEmpty(Teacher) ? x.teachername == Teacher : x.teachername == x.teachername)
                                                                && x.academicyear == GetAcademicYear()).OrderBy(o => o.std).ToList());
            }
            else
            {
                return _mapper.Map<List<SubjectTeacherDetailViewModel>>(GetList().Where(m =>  m.academicyear == GetAcademicYear()).OrderBy(o => o.std).ToList());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Teacher = new SelectList(_context.Staffs.Where(x => x.isactive == true).ToList(), "id", "FullName");
            ViewBag.Divisions = new SelectList(_context.Divisions.Where(x => x.isactive == true).ToList(), "id", "div");
            ViewBag.Standards = new SelectList(_context.Standards.Where(x => x.isactive == true).ToList(), "id", "std");
            ViewBag.Subjects = new SelectList(_context.Subjects.Where(x => x.isactive == true).ToList(), "id", "subject");

            return View(new SubjectTeacherDetailViewModel());
        }

        [HttpPost]
        public IActionResult Create(SubjectTeacherDetailViewModel model)
        {
            if (ModelState.IsValid)
            {
                model.academicyear = GetAcademicYear();
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.SubjectTeachers.Add(_mapper.Map<SubjectTeacherDetailModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Subject Teacher created successfully.";
                return RedirectToAction("all");
            }
            ViewBag.Teacher = new SelectList(_context.Staffs.Where(x => x.isactive == true).ToList(), "id", "FullName",model.TeacheId);
            ViewBag.Divisions = new SelectList(_context.Divisions.Where(x => x.isactive == true).ToList(), "id", "div", model.divisionId);
            ViewBag.Standards = new SelectList(_context.Standards.Where(x => x.isactive == true).ToList(), "id", "std", model.StanderdId);
            ViewBag.Subjects = new SelectList(_context.Subjects.Where(x => x.isactive == true).ToList(), "id", "subject", model.SubjectId);
            return View(model);
        }

        [HttpGet]
        [Route("subjectteachers/edit/{id}")]
        public IActionResult Edit(int id)
        {
            
            var model = _mapper.Map<SubjectTeacherDetailViewModel>(_context.SubjectTeachers.Where(s => s.id == id).FirstOrDefault());
            if (model != null)
            {
                ViewBag.Teacher = new SelectList(_context.Staffs.Where(x => x.isactive == true).ToList(), "id", "FullName", model.TeacheId);
                ViewBag.Divisions = new SelectList(_context.Divisions.Where(x => x.isactive == true).ToList(), "id", "div", model.divisionId);
                ViewBag.Standards = new SelectList(_context.Standards.Where(x => x.isactive == true).ToList(), "id", "std", model.StanderdId);
                ViewBag.Subjects = new SelectList(_context.Subjects.Where(x => x.isactive == true).ToList(), "id", "subject", model.SubjectId);
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(SubjectTeacherDetailViewModel model)
        {
            if (ModelState.IsValid)
            { 
                model.academicyear = GetAcademicYear();
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.SubjectTeachers.Update(_mapper.Map<SubjectTeacherDetailModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Subject Teacher record updated successfully.";
                return RedirectToAction("all");
            }
            ViewBag.Teacher = new SelectList(_context.Staffs.Where(x => x.isactive == true).ToList(), "id", "FullName", model.TeacheId);
            ViewBag.Divisions = new SelectList(_context.Divisions.Where(x => x.isactive == true).ToList(), "id", "div", model.divisionId);
            ViewBag.Standards = new SelectList(_context.Standards.Where(x => x.isactive == true).ToList(), "id", "std", model.StanderdId);
            ViewBag.Subjects = new SelectList(_context.Subjects.Where(x => x.isactive == true).ToList(), "id", "subject", model.SubjectId);
            return View(model);
        }

        public List<SubjectTeacherDetailViewModel> GetList()
        {
            var query = (from subtech in _context.SubjectTeachers
                         where subtech.isactive == true
                         join stf in _context.Staffs.Where(x => x.isactive == true)
             on subtech.TeacheId equals stf.id into stfgroup
                         from stf in stfgroup.DefaultIfEmpty()

                         join divi in _context.Divisions.Where(x => x.isactive == true)
                       on subtech.divisionId equals divi.id into diviGroup
                         from divi in diviGroup.DefaultIfEmpty()

                         join stds in _context.Standards.Where(x => x.isactive == true)
              on subtech.StanderdId equals stds.id into stdsGroup
                         from stds in stdsGroup.DefaultIfEmpty()

                         join sub in _context.Subjects.Where(x => x.isactive == true)
               on subtech.SubjectId equals sub.id into subGroup
                         from sub in subGroup.DefaultIfEmpty()
                         select new SubjectTeacherDetailViewModel
                         {
                             id=subtech.id,
                             TeacheId=subtech.TeacheId,
                             teachername= (string.IsNullOrEmpty(stf.FullName)) ? null : stf.FullName,
                             divisionId=subtech.divisionId,
                             div= (string.IsNullOrEmpty(divi.div)) ? null : divi.div,
                             SubjectId=subtech.SubjectId,
                             subjectname= (string.IsNullOrEmpty(sub.subject)) ? null : sub.subject,
                             StanderdId= subtech.StanderdId,
                             std =(string.IsNullOrEmpty(stds.std))?null: stds.std,
                             academicyear=subtech.academicyear,
                             createdby= subtech.createdby,
                             createdon=subtech.createdon,
                             lastupdatedby=subtech.lastupdatedby,
                             lastupdatedon=subtech.lastupdatedon,

                         }).ToList();
            return query;
        }
    }
}
