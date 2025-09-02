using AutoMapper;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Mvc;
using SMS.Helpers;
using SMS.Models.Database.Exams;
using SMS.Models.Database.Masters;
using SMS.Models.ViewModels.Exams;
using SMS.Models.ViewModels.Helpers;
using System.Collections.Immutable;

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
            try
            {
                var _context = GetContext();
                if (TempData["SuccessMessage"] != null)
                {
                    ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
                }
                var Exams = (from exam in _context.Examsmaster
                             where exam.isactive == true && exam.academicyear == GetAcademicYear()
                             select new
                             {
                                 examnme = exam.examname
                             }).ToList();

                ViewBag.Exams = Exams.Select(s => new ValuePairModel
                {
                    Name = s.examnme,
                    Value = s.examnme,
                }).Distinct().OrderBy(a => a.Name).ToList();

                ViewBag.Standards = GetStandards();
                ViewBag.Months = MonthHelper.GetMonths();
                return View();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return View();
        }

        public IActionResult Read(string draw, string start, int length)
        {
            var sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
            var sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
            var searchValue = Request.Form["search[value]"].FirstOrDefault();

            int skip = start != null ? Convert.ToInt32(start) : 0;
            int recordsTotal = 0;

            var exam = (!string.IsNullOrEmpty(Request.Form["txtExams"]))
                        ? Convert.ToString(Request.Form["txtExams"]).Trim()
                        : string.Empty;
            var standard = (!string.IsNullOrEmpty(Request.Form["standard"])) ? Convert.ToString(Request.Form["standard"]).Trim() : string.Empty;
            var month = (!string.IsNullOrEmpty(Request.Form["month"])) ? Convert.ToString(Request.Form["month"]).Trim() : string.Empty;

            var entities = GetExams(standard, exam, month);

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

            recordsTotal = entities.Count();
            var data = entities.Skip(skip).Take(length).ToList();

            return Json(new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = data });
        }

        private List<ExamMasterViewModel> GetExams(string standard, string exam, string month)
        {
            var _context = GetContext();
            if (!string.IsNullOrEmpty(standard) || !string.IsNullOrEmpty(exam) || !string.IsNullOrEmpty(month))
            {
                var records = _mapper.Map<List<ExamMasterViewModel>>(_context.Examsmaster.Where(x =>
                                                    x.isactive == true && x.academicyear == GetAcademicYear()
                                                    && (string.IsNullOrEmpty(exam) || x.examname == exam)).ToList());
                if (records.Any())
                {
                    var standards = GetStandards();
                    if (standards.Any())
                    {
                        foreach (var record in records)
                        {
                            var standardentry = standards.Where(s => s.Value == record.std.ToString()).FirstOrDefault();
                            if (standardentry != null)
                                record.standard = standardentry.Name;
                        }
                    }
                }
                return records.OrderBy(o => o.standard).ThenBy(o => o.examname).ToList();
            }
            else
            {
                var records = _mapper.Map<List<ExamMasterViewModel>>(_context.Examsmaster.Where(m => m.isactive == true && m.academicyear == GetAcademicYear()).OrderBy(o => o.examname).ToList());
                if (records.Any())
                {
                    var standards = GetStandards();
                    if (standards.Any())
                    {
                        foreach (var record in records)
                        {
                            var standardentry = standards.Where(s => s.Value == record.std.ToString()).FirstOrDefault();
                            if (standardentry != null)
                                record.standard = standardentry.Name;
                        }
                    }
                }
                return records.OrderBy(o => o.standard).ThenBy(o => o.examname).ToList();
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            var model = new ExamMasterViewModel() { grandtotal = true };
            model.months = MonthHelper.GetMonths();
            model.stds = GetStandards();
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(ExamMasterViewModel model)
        {
            if (ModelState.IsValid)
            {
                model.examname = model.examname?.ToUpper();
                var _context = GetContext();
                if (_context.Examsmaster.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                    && s.examname.ToLower() == model.examname.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Exam with same name already exists.";
                    model.months = MonthHelper.GetMonths();
                    model.stds = GetStandards();
                    return View(model);
                }
                model.grandtotal = true;
                model.academicyear = GetAcademicYear();
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.Examsmaster.Add(_mapper.Map<ExamsMasterModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "New Exam created successfully";
                return RedirectToAction("all");
            }
            model.months = MonthHelper.GetMonths();
            model.stds = GetStandards();
            return View(model);
        }

        [HttpGet]
    
        [Route("exammaster/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var _context = GetContext();
            var model = _mapper.Map<ExamMasterViewModel>(
                _context.Examsmaster.Where(s => s.id == id).FirstOrDefault()
            );

            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(ExamMasterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.Examsmaster
                    .Where(s => s.isactive == true
                        && s.id != model.id
                        && s.academicyear == GetAcademicYear()
                        && s.examname.ToLower() == model.examname.ToLower())
                    .FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Exam with same name already exists.";
                    return View(model);
                }
                model.examname = model.examname?.ToUpper();
                model.academicyear = GetAcademicYear();
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();

                _context.Examsmaster.Update(_mapper.Map<ExamsMasterModel>(model));
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Exam record updated successfully";
                return RedirectToAction("all");
            }

            return View(model);
        }
        [HttpPost]

        [Route("exammaster/delete")]
        public IActionResult Delete(int id)
        {
            var _context = GetContext();
            var exam = _context.Examsmaster.FirstOrDefault(e => e.id == id);
            if (exam != null)
            {
                exam.isactive = false; 
                _context.Examsmaster.Update(exam);
                _context.SaveChanges();
                return Json("success");
            }
            return Json("error");
        }


        [HttpGet]
        [Route("exammaster/preview/{id}")]
        public IActionResult Preview(int id)
        {
            var _context = GetContext();
            var model = _mapper.Map<ExamMasterViewModel>(_context.Examsmaster.Where(s => s.id == id).FirstOrDefault());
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
