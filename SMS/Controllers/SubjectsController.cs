using AutoMapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Mvc;
using SMS.Models.Database.Exams;
using SMS.Models.Database.Masters;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Exams;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;

namespace SMS.Controllers
{
    public class SubjectsController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public SubjectsController(IConfiguration configuration, IMapper mapper)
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
            ViewBag.Masters = _context.Subjects.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.subject,
                Value = s.subject,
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

            var subject = (!string.IsNullOrEmpty(Request.Form["subject"])) ? Convert.ToString(Request.Form["subject"]).Trim() : string.Empty;
            var entities = GetSubjects(subject);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(SubjectViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<SubjectViewModel> GetSubjects(string Subject)
        {
            var _context = GetContext();
            if (!string.IsNullOrEmpty(Subject))
            {
                return _mapper.Map<List<SubjectViewModel>>(_context.Subjects.Where(a => a.subject == Subject && a.isactive == true).OrderBy(o => o.subject).ToList());
            }
            else
            {
                return _mapper.Map<List<SubjectViewModel>>(_context.Subjects.Where(m => m.isactive == true).OrderBy(o => o.subject).ToList());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new SubjectViewModel());
        }

        [HttpPost]
        public IActionResult Create(SubjectViewModel model)
        {
            if (ModelState.IsValid)
            {
                model.subject = model.subject?.ToUpper();
                model.description = model.description?.ToUpper();
                var _context = GetContext();
                if (_context.Subjects.Where(s => s.isactive == true && s.acamdeicyear == GetAcademicYear() && s.subject.ToLower() == model.subject.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Subject with same name already exists";
                    return View(model);
                }
                model.acamdeicyear = GetAcademicYear();
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.Subjects.Add(_mapper.Map<SubjectModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "New Subject created successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

        [HttpGet]
        [Route("subjects/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var _context = GetContext();
            var model = _mapper.Map<SubjectViewModel>(_context.Subjects.Where(s => s.id == id).FirstOrDefault());
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(SubjectViewModel model)
        {
            if (ModelState.IsValid)
            {
                model.subject = model.subject?.ToUpper();
                model.description = model.description?.ToUpper();
                var _context = GetContext();
                if (_context.Subjects.Where(s => s.isactive == true && s.acamdeicyear == GetAcademicYear() && s.id != model.id && s.subject.ToLower() == model.subject.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Subject with same name already exists";
                    return View(model);
                }
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                model.acamdeicyear = GetAcademicYear();
                _context.Subjects.Update(_mapper.Map<SubjectModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Subject record updated successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

        [HttpGet]
        [Route("subjects/preview/{id}")]
        public IActionResult Preview(int id)
        {
            var _context = GetContext();
            var model = _mapper.Map<SubjectViewModel>(_context.Subjects.Where(s => s.id == id).FirstOrDefault());
            return View(model);
        }

        [HttpPost]
        public IActionResult Preview(SubjectViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.Subjects.Where(s => s.isactive == true && s.acamdeicyear == GetAcademicYear() && s.id != model.id && s.subject.ToLower() == model.subject.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Subject with same name already exists";
                    return View(model);
                }
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                model.acamdeicyear = GetAcademicYear();
                _context.Subjects.Update(_mapper.Map<SubjectModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Subject record updated successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }
        [HttpPost]
        [Route("subjects/delete")]
        public IActionResult Delete(int id) {
            var _context = GetContext(); // your DbContext
            var subject = _context.Subjects.FirstOrDefault(s => s.id == id);

            if (subject == null)
                return Json("error"); // subject not found

            // Soft delete
            subject.isactive = false;
            subject.lastupdatedon = DateTime.Now;
            subject.lastupdatedby = GetUsername(); // your helper to get current user

            _context.SaveChanges();

            return Json("success");
        }
    }
}
