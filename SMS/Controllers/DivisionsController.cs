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
    public class DivisionsController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public DivisionsController(IConfiguration configuration, IMapper mapper)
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
            ViewBag.Masters = _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).OrderBy(a => a.Name).ToList();
            return View();
        }

        [HttpPost]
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

            var searchModel = new DivisionSearchModel
            {
                Division = (!string.IsNullOrEmpty(Request.Form["Division"])) ? Convert.ToString(Request.Form["Division"]).Trim() : string.Empty,
            };
            var entities = GetDivisions(searchModel);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(DivisionViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<DivisionViewModel> GetDivisions(DivisionSearchModel searchModel)
        {
            var _context = GetContext();
            if (searchModel != null && !string.IsNullOrEmpty(searchModel.Division))
            {
                return _mapper.Map<List<DivisionViewModel>>(_context.Divisions.Where(a => a.div == searchModel.Division && a.isactive == true).OrderBy(o => o.div).ToList());
            }
            else
            {
                return _mapper.Map<List<DivisionViewModel>>(_context.Divisions.Where(m => m.isactive == true).OrderBy(o => o.div).ToList());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new DivisionViewModel());
        }

        [HttpPost]
        public IActionResult Create(DivisionViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.Divisions.Where(s => s.isactive == true && s.div.ToLower() == model.div.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Standard with same name already exists";
                    return View(model);
                }
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.Divisions.Add(_mapper.Map<DivisionModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "New Division created successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

        [HttpGet]
        [Route("divisions/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var _context = GetContext();
            var model = _mapper.Map<DivisionViewModel>(_context.Divisions.Where(s => s.id == id).FirstOrDefault());
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(DivisionViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.Divisions.Where(s => s.isactive == true && s.id != model.id && s.div.ToLower() == model.div.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Division with same name already exists";
                    return View(model);
                }
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.Divisions.Update(_mapper.Map<DivisionModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Division record updated successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }
    }
}
