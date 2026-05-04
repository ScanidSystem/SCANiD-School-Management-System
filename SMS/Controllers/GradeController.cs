using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SMS.EF;
using SMS.Models.Database.Exams;
using SMS.Models.Database.Masters;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Exams;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;
using Microsoft.Extensions.Configuration;

namespace SMS.Controllers
{
    public class GradeController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public GradeController(IConfiguration configuration, IMapper mapper,SMSAppDBContext context)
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
            ViewBag.Masters = _context.Grades.Where(a => a.isactive == true && a.academicyear == GetAcademicYear()).Select(s => new ValuePairModel
            {
                Name = s.grade,
                Value = s.grade,
            }).OrderBy(a => a.Name).ToList();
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


            var Grade = (!string.IsNullOrEmpty(Request.Form["Division"])) ? Convert.ToString(Request.Form["Division"]).Trim() : string.Empty;
            var entities = GetGrades(Grade);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(GradeViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<GradeViewModel> GetGrades(string Grade)
        {
             
            if (!string.IsNullOrEmpty(Grade))
            {
                return _mapper.Map<List<GradeViewModel>>(_context.Grades.Where(a => a.grade == Grade && a.isactive == true && a.academicyear == GetAcademicYear()).OrderBy(o => o.grade).ToList());
            }
            else
            {
                return _mapper.Map<List<GradeViewModel>>(_context.Grades.Where(m => m.isactive == true && m.academicyear == GetAcademicYear()).OrderBy(o => o.grade).ToList());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new GradeViewModel());
        }

        [HttpPost]
        public IActionResult Create(GradeViewModel model)
        {
            if (ModelState.IsValid)
            {
                 
                if (_context.Grades.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                && s.grade.ToLower() == model.grade.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Grade with same name already exists";
                    return View(model);
                }
                model.academicyear = GetAcademicYear();
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.Grades.Add(_mapper.Map<GradeModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "New Grade created successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

        [HttpGet]
        [Route("grade/edit/{id}")]
        public IActionResult Edit(int id)
        {
             
            var model = _mapper.Map<GradeViewModel>(_context.Grades.Where(s => s.id == id).FirstOrDefault());
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(GradeViewModel model)
        {
            if (ModelState.IsValid)
            {
                 
                if (_context.Grades.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                && s.id != model.id && s.grade.ToLower() == model.grade.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Grade with same name already exists";
                    return View(model);
                }
                model.academicyear = GetAcademicYear();
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.Grades.Update(_mapper.Map<GradeModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Grade record updated successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }
    }
}
