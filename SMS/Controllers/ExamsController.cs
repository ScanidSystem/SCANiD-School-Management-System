using AutoMapper;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Mvc;
using SMS.EF;
using SMS.Helpers;
using SMS.Models.Database.Exams;
using SMS.Models.Database.Masters;
using SMS.Models.ViewModels.Exams;
using SMS.Models.ViewModels.Helpers;

namespace SMS.Controllers
{
    public class ExamsController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public object MonthsHelper { get; private set; }

        public ExamsController(IConfiguration configuration, IMapper mapper,SMSAppDBContext context)
        {
            _context = context;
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
            var Exams = _context.Exams.Where(a => a.isactive == true);
            ViewBag.Exams = Exams.Select(s => new ValuePairModel
            {
                Name = s.examname,
                Value = s.examname,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Standards = GetStandards();
            ViewBag.Months = MonthHelper.GetMonths();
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

            var standard = (!string.IsNullOrEmpty(Request.Form["standard"])) ? Convert.ToString(Request.Form["standard"]).Trim() : string.Empty;
            var exam = (!string.IsNullOrEmpty(Request.Form["exam"])) ? Convert.ToString(Request.Form["exam"]).Trim() : string.Empty;
            var month = (!string.IsNullOrEmpty(Request.Form["month"])) ? Convert.ToString(Request.Form["month"]).Trim() : string.Empty;
            var entities = GetExams(standard, exam, month);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(ExamViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<ExamViewModel> GetExams(string standard, string exam, string month)
        {
            var _context = GetContext();
            if (!string.IsNullOrEmpty(standard) || !string.IsNullOrEmpty(exam) || !string.IsNullOrEmpty(month))
            {
                var records = _mapper.Map<List<ExamViewModel>>(_context.Exams.Where(x =>
                                                    x.isactive == true && x.academicyear == GetAcademicYear()
                                                    && (!string.IsNullOrEmpty(standard) ? x.std.ToString() == standard : x.std == x.std)
                                                    && (!string.IsNullOrEmpty(exam) ? x.examname == exam : x.examname == x.examname)
                                                    && (!string.IsNullOrEmpty(month) ? x.month == month : x.month == x.month)
                                                    ).ToList());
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
                var records = _mapper.Map<List<ExamViewModel>>(_context.Exams.Where(m => m.isactive == true).OrderBy(o => o.examname).ToList());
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
            var model = new ExamViewModel() { grandtotal = true };
            model.months = MonthHelper.GetMonths();
            model.stds = GetStandards();
            model.ExamList = GetExamname();
            return View(model);
        }

        
        [HttpPost]
        public IActionResult Create(ExamViewModel model)
        {
            if (ModelState.IsValid)
            {
                model.examname = model.examname?.ToUpper();
                var _context = GetContext();

                // Check duplicates
                if (_context.Exams.Any(s => s.isactive == true
                    && s.academicyear == GetAcademicYear()
                    && s.examname.ToLower() == model.examname.ToLower()
                    && s.std == model.std
                    && s.month.ToLower() == model.month.ToLower()))
                {
                    ViewBag.ErrorMessage = "Exam with same name, month and standard already exists.";
                    model.months = MonthHelper.GetMonths();
                    model.stds = GetStandards();
                    return View(model);
                }

                // ✅ Fetch examcode from Examsmaster
                var masterExam = _context.Examsmaster
                    .FirstOrDefault(e => e.examname.ToLower() == model.examname.ToLower());
                if (masterExam != null)
                {
                    model.examcode = masterExam.examcode;
                    model.examorder = masterExam.examorder; // keep consistency
                }

                model.grandtotal = true;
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

            model.months = MonthHelper.GetMonths();
            model.stds = GetStandards();
            return View(model);
        }

        [HttpGet]
        [Route("exams/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var _context = GetContext();
            var model = _mapper.Map<ExamViewModel>(_context.Exams.Where(s => s.id == id).FirstOrDefault());
            if (model != null)
            {
                model.months = MonthHelper.GetMonths();
                model.stds = GetStandards();
                model.ExamList = GetExamname();
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(ExamViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.Exams.Where(s => s.isactive == true && s.id != model.id
                    && s.academicyear == GetAcademicYear() && s.examname.ToLower() == model.examname.ToLower()
                    && s.std == model.std && s.month.ToLower() == model.month.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Exam with same name, month and standard already exists.";
                    model.months = MonthHelper.GetMonths();
                    model.stds = GetStandards();
                    return View(model);
                }
                model.grandtotal = true;
                model.academicyear = GetAcademicYear();
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.Exams.Update(_mapper.Map<ExamModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Exam record updated successfully";
                return RedirectToAction("all");
            }
            model.months = MonthHelper.GetMonths();
            model.stds = GetStandards();
            return View(model);
        }

        [HttpGet]
        [Route("exams/preview/{id}")]
        public IActionResult Preview(int id)
        {
            var _context = GetContext();
            var model = _mapper.Map<ExamViewModel>(_context.Exams.FirstOrDefault(s => s.id == id));
            if (model != null)
            {
                model.months = MonthHelper.GetMonths();
                model.stds = GetStandards();

                // Map std ID to Name from standards table
                var standardEntry = model.stds.FirstOrDefault(s => s.Value == model.std.ToString());
                if (standardEntry != null)
                    model.standard = standardEntry.Name;
            }
            return View(model);
        }

        [HttpPost]
        [Route("exams/delete")]
        public IActionResult Delete(int id)
        {
            var _context = GetContext();
            var exam = _context.Exams.FirstOrDefault(e => e.id == id);
            if (exam != null)
            {
                exam.isactive = false;   // soft delete
                exam.lastupdatedon = DateTime.Now;
                exam.lastupdatedby = GetUsername();

                _context.Exams.Update(exam);
                _context.SaveChanges();
                return Json("success");
            }
            return Json("error");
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
        private List<ValuePairModel> GetExamname()
        {
            var _context = GetContext();
            return _context.Examsmaster.Where(s => s.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.examname,
                Value = s.id.ToString(),
            }).OrderBy(a => a.Name).ToList();
        }

   
        [HttpGet]
        public IActionResult GetExamOrder(string examname)
        {
            var _context = GetContext();
            var exam = _context.Examsmaster.FirstOrDefault(e => e.examname.ToLower() == examname.ToLower());
            if (exam == null)
                return Json(new { examorder = "", examcode = "" });

            return Json(new { examorder = exam.examorder, examcode = exam.examcode });
        }


    }
}
