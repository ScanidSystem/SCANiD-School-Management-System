using AutoMapper;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Mvc;
using SMS.Helpers;
using SMS.Models.Database.Exams;
using SMS.Models.Database.Masters;
using SMS.Models.ViewModels.Exams;
using SMS.Models.ViewModels.Helpers;

namespace SMS.Controllers
{
    public class ExamMasterController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public object MonthsHelper { get; private set; }

        public ExamMasterController(IConfiguration configuration, IMapper mapper)
        {
            _configuration = configuration;
            _mapper = mapper;
        }

        public IActionResult All()
        {
            var _context = GetContext();
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            var Exams = _context.Exams.Where(a => a.isactive == true).ToList();

            ViewBag.Exams = Exams.Select(s => new ValuePairModel
            {
                Name = s.examname,
                Value = s.examname,
            }).Distinct().OrderBy(a => a.Name).ToList();
           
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

          
            var exam = (!string.IsNullOrEmpty(Request.Form["exam"])) ? Convert.ToString(Request.Form["exam"]).Trim() : string.Empty;
         
            var entities = GetExams(exam);

            //Sorting  
            if (!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection))
            {
                var sortValue = typeof(ExamMasterViewModel).GetProperty(sortColumn,
                    System.Reflection.BindingFlags.IgnoreCase |
                    System.Reflection.BindingFlags.Instance |
                    System.Reflection.BindingFlags.Public);

                if (sortValue != null)
                {
                    entities = sortColumnDirection == "asc"
                        ? entities.OrderBy(c => sortValue.GetValue(c, null)).ToList()
                        : entities.OrderByDescending(c => sortValue.GetValue(c, null)).ToList();
                }
            }


            //total number of rows count 
            recordsTotal = entities.Count();
            //Paging   
            var data = entities.Skip(skip).Take(length).ToList();

            //Returning Json Data  
            return Json(new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = data });
        }

        private List<ExamMasterViewModel> GetExams(string exam)
        {
            var _context = GetContext();

            var query = _context.Exams.Where(x => x.isactive == true && x.academicyear == GetAcademicYear());

            if (!string.IsNullOrEmpty(exam))
                query = query.Where(x => x.examname == exam);

            var records = _mapper.Map<List<ExamMasterViewModel>>(query.OrderBy(o => o.examname).ToList());

            if (records.Any())
            {
                foreach (var record in records)
                {
                    record.examcode = record.examcode ?? string.Empty;
                    record.examname = record.examname ?? string.Empty;
                    record.examorder = record.examorder == 0 ? 1 : record.examorder; // or handle gracefully
                }
            }

            return records;
        }

        [HttpGet]
        public IActionResult Create()
        {
            var model = new ExamMasterViewModel() ;
          
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(ExamMasterViewModel model)
        {
            if (ModelState.IsValid)
            {
                model.examname = model.examname?.ToUpper();
                var _context = GetContext();
                if (_context.Exams.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                    && s.examname.ToLower() == model.examname.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Exam with same name already exists.";
                  
                    return View(model);
                }
               
                model.academicyear = GetAcademicYear();
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.Exams.Add(_mapper.Map<ExamModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "New Exam created successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

        [HttpGet]
        [Route("exams/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var _context = GetContext();
            var model = _mapper.Map<ExamMasterViewModel>(_context.Exams.Where(s => s.id == id).FirstOrDefault());
           
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(ExamMasterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.Exams.Where(s => s.isactive == true && s.id != model.id
                    && s.academicyear == GetAcademicYear() && s.examname.ToLower() == model.examname.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Exam with same name already exists.";
                  
                    return View(model);
                }
            
                model.academicyear = GetAcademicYear();
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.Exams.Update(_mapper.Map<ExamModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Exam record updated successfully";
                return RedirectToAction("all");
            }
        
            return View(model);
        }

        [HttpGet]
        [Route("exams/preview/{id}")]
        public IActionResult Preview(int id)
        {
            var _context = GetContext();
            var model = _mapper.Map<ExamMasterViewModel>(_context.Exams.Where(s => s.id == id).FirstOrDefault());
            if (model != null)
            {
             
            }
            return View(model);
        }
        private List<ValuePairModel> GetStandards()
        {
            var _context = GetContext();
            return _context.Standards.Where(s => s.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.id.ToString(),
            }).OrderBy(a => a.Name).ToList();
        }

    }
}
