using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SMS.EF;
using SMS.Models.Database.Masters;
using SMS.Models.Database.StudentPromotion;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;
using SMS.Models.ViewModels.StudentPromotion;

namespace SMS.Controllers
{
    public class DivisionMappingController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public DivisionMappingController(IConfiguration configuration, IMapper mapper)
        {
            _configuration = configuration;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult All()
        {
            var _context = GetContext();
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            ViewBag.Sections = _context.StandardDivisionMappings.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.shiftname,
                Value = s.shiftname,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Standards = _context.StandardDivisionMappings.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.Divisions = _context.StandardDivisionMappings.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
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

            var searchModel = new DivisionMappingSearchModel
            {
                Section = (!string.IsNullOrEmpty(Request.Form["Section"])) ? Convert.ToString(Request.Form["Section"]).Trim() : string.Empty,
                Standard = (!string.IsNullOrEmpty(Request.Form["Standard"])) ? Convert.ToString(Request.Form["Standard"]).Trim() : string.Empty,
                Division = (!string.IsNullOrEmpty(Request.Form["Division"])) ? Convert.ToString(Request.Form["Division"]).Trim() : string.Empty,
            };
            var entities = GetPromotedDivisions(searchModel);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(StandardDivisionMappingViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<StandardDivisionMappingViewModel> GetPromotedDivisions(DivisionMappingSearchModel searchModel)
        {
            var _context = GetContext();
            if (!string.IsNullOrEmpty(searchModel.Section) || !string.IsNullOrEmpty(searchModel.Standard) || !string.IsNullOrEmpty(searchModel.Division))
            {
                return _mapper.Map<List<StandardDivisionMappingViewModel>>(_context.StandardDivisionMappings.Where(x => (!string.IsNullOrWhiteSpace(searchModel.Section) ? x.shiftname == searchModel.Section : x.shiftname == x.shiftname)
                                                    && (!string.IsNullOrWhiteSpace(searchModel.Standard) ? x.std == searchModel.Standard : x.std == x.std)
                                                    && (!string.IsNullOrWhiteSpace(searchModel.Division) ? x.div == searchModel.Division : x.div == x.div)).ToList());
            }
            else
            {
                return _mapper.Map<List<StandardDivisionMappingViewModel>>(_context.StandardDivisionMappings.Where(m => m.isactive == true).OrderBy(o => o.shiftname).ToList());
            }
        }


        public IActionResult Create()
        {
            return View(getMasters(new StandardDivisionMappingViewModel()));
        }

        [HttpPost]
        public IActionResult Create(StandardDivisionMappingViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.StandardDivisionMappings.Where(s => s.shiftname.ToLower() == model.shiftname.ToLower() && s.std.ToLower() == model.std.ToLower()
                    && s.div == model.div).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Same section, standard and div mapping is already done.";
                    model = getMasters(model);
                    return View(model);
                }
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.StandardDivisionMappings.Add(_mapper.Map<StandardDivisionMappingModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "New mapping for Section, Standard and Division created successfully.";
                return RedirectToAction("all");
            }
            model = getMasters(model);
            return View(model);
        }

        [HttpGet]
        [Route("divisionmapping/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var _context = GetContext();
            var model = _mapper.Map<StandardDivisionMappingViewModel>(_context.StandardDivisionMappings.Where(s => s.id == id).FirstOrDefault());
            if (model != null)
                model = getMasters(model);
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(StandardDivisionMappingViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.StandardDivisionMappings.Where(s => s.id != model.id && s.shiftname.ToLower() == model.shiftname.ToLower()
                && s.std.ToLower() == model.std.ToLower() && s.div == model.div).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Same section, standard and div mapping is already done.";
                    model = getMasters(model);
                    return View(model);
                }
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.StandardDivisionMappings.Update(_mapper.Map<StandardDivisionMappingModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Mapping for Section, Standard and Division created successfully.";
                return RedirectToAction("all");
            }
            model = getMasters(model);
            return View(model);
        }

        private StandardDivisionMappingViewModel getMasters(StandardDivisionMappingViewModel model)
        {
            var _context = GetContext();
            model.sections = _context.Sections.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.sectionname,
                Value = s.sectionname,
            }).OrderBy(a => a.Name).ToList();
            model.standards = _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).OrderBy(a => a.Name).ToList();
            model.divisions = _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).OrderBy(a => a.Name).ToList();
            return model;
        }
    }
}
