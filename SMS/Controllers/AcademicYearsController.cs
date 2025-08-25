using AutoMapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Mvc;
using SMS.EF;
using SMS.Models.Database.Masters;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;

namespace SMS.Controllers
{
    public class AcademicYearsController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public AcademicYearsController(IConfiguration configuration, IMapper mapper)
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
            ViewBag.Masters = _context.AcademicYears.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.year,
                Value = s.year,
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

            var searchModel = new AcademicYearSearchModel
            {
                AcademicYear = (!string.IsNullOrEmpty(Request.Form["AcademicYear"])) ? Convert.ToString(Request.Form["AcademicYear"]).Trim() : string.Empty,
            };
            var entities = GetAcademicYears(searchModel);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(AcademicYearViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<AcademicYearViewModel> GetAcademicYears(AcademicYearSearchModel searchModel)
        {
            var _context = GetContext();
            if (searchModel != null && !string.IsNullOrEmpty(searchModel.AcademicYear))
            {
                return _mapper.Map<List<AcademicYearViewModel>>(_context.AcademicYears.Where(a => a.year == searchModel.AcademicYear && a.isactive == true).OrderBy(o => o.year).ToList());
            }
            else
            {
                return _mapper.Map<List<AcademicYearViewModel>>(_context.AcademicYears.Where(m => m.isactive == true).OrderBy(o => o.year).ToList());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new AcademicYearViewModel());
        }

        [HttpPost]
        public IActionResult Create(AcademicYearViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.AcademicYears.Where(s => s.isactive == true && s.year.ToLower() == model.year.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Academic Year entry with same name already exists";
                    return View(model);
                }
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.AcademicYears.Add(_mapper.Map<AcademicYearModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Academic Year entry created successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

        [HttpGet]
        [Route("academicyears/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var _context = GetContext();
            var model = _mapper.Map<AcademicYearViewModel>(_context.AcademicYears.Where(s => s.id == id).FirstOrDefault());
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(AcademicYearViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.AcademicYears.Where(s => s.isactive == true && s.id != model.id && s.year.ToLower() == model.year.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Academic Year entry with same name already exists";
                    return View(model);
                }
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.AcademicYears.Update(_mapper.Map<AcademicYearModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Academic Year record updated successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }
    }
}
