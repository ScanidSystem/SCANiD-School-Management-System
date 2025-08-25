using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SMS.Models.Database.Exams;
using SMS.Models.ViewModels.Exams;
using SMS.Models.ViewModels.Helpers;

namespace SMS.Controllers
{
    public class SubjectTeachersController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public SubjectTeachersController(IConfiguration configuration, IMapper mapper)
        {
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
            var _context = GetContext();
            return _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).OrderBy(a => a.Name).ToList();
        }

        private List<ValuePairModel> GetDivisions()
        {
            var _context = GetContext();
            return _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).OrderBy(a => a.Name).ToList();
        }

        private List<ValuePairModel> GetTeachers()
        {
            var _context = GetContext();
            return _context.Staffs.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.fname + " - " + s.empcode,
                Value = s.fname,
            }).OrderBy(a => a.Name).ToList();
        }

        private List<ValuePairModel> GetSubjects()
        {
            var _context = GetContext();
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
            var _context = GetContext();
            if (!string.IsNullOrEmpty(Standard) || !string.IsNullOrEmpty(Division) ||
                !string.IsNullOrEmpty(Subject) || !string.IsNullOrEmpty(Teacher))
            {
                return _mapper.Map<List<SubjectTeacherDetailViewModel>>(_context.SubjectTeachers.Where(x => x.isactive == true
                                                                && (!string.IsNullOrEmpty(Standard) ? x.std == Standard : x.std == x.std)
                                                                && (!string.IsNullOrEmpty(Division) ? x.div == Division : x.div == x.div)
                                                                && (!string.IsNullOrEmpty(Subject) ? x.subjectname == Subject : x.subjectname == x.subjectname)
                                                                && (!string.IsNullOrEmpty(Teacher) ? x.teachername == Teacher : x.teachername == x.teachername)
                                                                && x.academicyear == GetAcademicYear()).OrderBy(o => o.std).ToList());
            }
            else
            {
                return _mapper.Map<List<SubjectTeacherDetailViewModel>>(_context.SubjectTeachers.Where(m => m.isactive == true && m.academicyear == GetAcademicYear()).OrderBy(o => o.std).ToList());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            var model = new SubjectTeacherDetailViewModel();
            model.teachernames = GetTeachers();
            model.stds = GetStandards();
            model.divs = GetDivisions();
            model.subjectnames = GetSubjects();
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(SubjectTeacherDetailViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.SubjectTeachers.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                 && s.std.ToLower() == model.std.ToLower() && s.div.ToLower() == model.div.ToLower()
                 && s.subjectname.ToLower() == model.subjectname.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Teacher for selected Standard, Division and Subject already exists.";
                    model.teachernames = GetTeachers();
                    model.stds = GetStandards();
                    model.divs = GetDivisions();
                    model.subjectnames = GetSubjects();
                    return View(model);
                }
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
            model.teachernames = GetTeachers();
            model.stds = GetStandards();
            model.divs = GetDivisions();
            model.subjectnames = GetSubjects();
            return View(model);
        }

        [HttpGet]
        [Route("subjectteachers/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var _context = GetContext();
            var model = _mapper.Map<SubjectTeacherDetailViewModel>(_context.SubjectTeachers.Where(s => s.id == id).FirstOrDefault());
            if (model != null)
            {
                model.teachernames = GetTeachers();
                model.stds = GetStandards();
                model.divs = GetDivisions();
                model.subjectnames = GetSubjects();
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(SubjectTeacherDetailViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.SubjectTeachers.Where(s => s.isactive == true && s.id != model.id && s.academicyear == GetAcademicYear() &&
                    s.std.ToLower() == model.std.ToLower() && s.div.ToLower() == model.div.ToLower()
                    && s.subjectname.ToLower() == model.subjectname.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Teacher for selected Standard, Division and Subject already exists.";
                    model.teachernames = GetTeachers();
                    model.stds = GetStandards();
                    model.divs = GetDivisions();
                    model.subjectnames = GetSubjects();
                    return View(model);
                }
                model.academicyear = GetAcademicYear();
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.SubjectTeachers.Update(_mapper.Map<SubjectTeacherDetailModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Subject Teacher record updated successfully.";
                return RedirectToAction("all");
            }
            model.teachernames = GetTeachers();
            model.stds = GetStandards();
            model.divs = GetDivisions();
            model.subjectnames = GetSubjects();
            return View(model);
        }
    }
}
