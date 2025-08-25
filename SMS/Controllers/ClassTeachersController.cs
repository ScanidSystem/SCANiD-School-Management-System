using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SMS.Models.Database.Exams;
using SMS.Models.Database.Masters;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Exams;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;

namespace SMS.Controllers
{
    public class ClassTeachersController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public ClassTeachersController(IConfiguration configuration, IMapper mapper)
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

        private List<ValuePairModel> GetDisignations()
        {
            var _context = GetContext();
            return new List<ValuePairModel>
            {
                new ValuePairModel{ Name = "Class Teacher", Value = "Class Teacher" }
            };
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
            var entities = GetTeachersDetails(Standard, Division);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(TeacherDetailViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<TeacherDetailViewModel> GetTeachersDetails(string Standard, string Division)
        {
            var _context = GetContext();
            if (!string.IsNullOrEmpty(Standard) || !string.IsNullOrEmpty(Division))
            {
                return _mapper.Map<List<TeacherDetailViewModel>>(_context.TeacherDetails.Where(x => x.isactive == true
                                                                && (!string.IsNullOrEmpty(Standard) ? x.std == Standard : x.std == x.std)
                                                                && (!string.IsNullOrEmpty(Division) ? x.div == Division : x.div == x.div)
                                                                && x.academicyear == GetAcademicYear()).OrderBy(o => o.std).ToList());
            }
            else
            {
                return _mapper.Map<List<TeacherDetailViewModel>>(_context.TeacherDetails.Where(m => m.isactive == true && m.academicyear == GetAcademicYear()).OrderBy(o => o.std).ToList());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            var model = new TeacherDetailViewModel();
            model.teachernames = GetTeachers();
            model.stds = GetStandards();
            model.divs = GetDivisions();
            model.designations = GetDisignations();
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(TeacherDetailViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.TeacherDetails.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                 && s.std.ToLower() == model.std.ToLower() && s.div.ToLower() == model.div.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Class Teacher for same Standard and Division already exists.";
                    model.teachernames = GetTeachers();
                    model.stds = GetStandards();
                    model.divs = GetDivisions();
                    model.designations = GetDisignations();
                    return View(model);
                }
                model.academicyear = GetAcademicYear();
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.TeacherDetails.Add(_mapper.Map<TeacherDetailModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Class Teacher created successfully.";
                return RedirectToAction("all");
            }
            model.teachernames = GetTeachers();
            model.stds = GetStandards();
            model.divs = GetDivisions();
            model.designations = GetDisignations();
            return View(model);
        }

        [HttpGet]
        [Route("classteachers/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var _context = GetContext();
            var model = _mapper.Map<TeacherDetailViewModel>(_context.TeacherDetails.Where(s => s.id == id).FirstOrDefault());
            if (model != null)
            {
                model.teachernames = GetTeachers();
                model.stds = GetStandards();
                model.divs = GetDivisions();
                model.designations = GetDisignations();
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(TeacherDetailViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.TeacherDetails.Where(s => s.isactive == true && s.id != model.id
                    && s.academicyear == GetAcademicYear() &&
                    s.std.ToLower() == model.std.ToLower() && s.div.ToLower() == model.div.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Class Teacher for same Standard and Division already exists.";
                    model.teachernames = GetTeachers();
                    model.stds = GetStandards();
                    model.divs = GetDivisions();
                    model.designations = GetDisignations();
                    return View(model);
                }
                model.academicyear = GetAcademicYear();
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.TeacherDetails.Update(_mapper.Map<TeacherDetailModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Class Teacher record updated successfully";
                return RedirectToAction("all");
            }
            model.teachernames = GetTeachers();
            model.stds = GetStandards();
            model.divs = GetDivisions();
            model.designations = GetDisignations();
            return View(model);
        }
    }
}
