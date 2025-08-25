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
    public class PromoteStandardController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public PromoteStandardController(IConfiguration configuration, IMapper mapper)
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
            ViewBag.Standards = _context.PromotedStandards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.PromotedStandards = _context.PromotedStandards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.promotedstd,
                Value = s.promotedstd,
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

            var searchModel = new PromotedStandardSearchModel
            {
                Standard = (!string.IsNullOrEmpty(Request.Form["Standard"])) ? Convert.ToString(Request.Form["Standard"]).Trim() : string.Empty,
                PromotedStandard = (!string.IsNullOrEmpty(Request.Form["PromotedStandard"])) ? Convert.ToString(Request.Form["PromotedStandard"]).Trim() : string.Empty,
            };
            var entities = GetPromotedStandards(searchModel);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(PromotedStandardViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<PromotedStandardViewModel> GetPromotedStandards(PromotedStandardSearchModel searchModel)
        {
            var _context = GetContext();
            if (!string.IsNullOrEmpty(searchModel.Standard) || !string.IsNullOrEmpty(searchModel.PromotedStandard))
            {
                return _mapper.Map<List<PromotedStandardViewModel>>(_context.PromotedStandards.Where(x => (!string.IsNullOrWhiteSpace(searchModel.Standard) ? x.std == searchModel.Standard : x.std == x.std)
                                                    && (!string.IsNullOrWhiteSpace(searchModel.PromotedStandard) ? x.promotedstd == searchModel.PromotedStandard : x.promotedstd == x.promotedstd)).ToList());
            }
            else
            {
                return _mapper.Map<List<PromotedStandardViewModel>>(_context.PromotedStandards.Where(m => m.isactive == true).OrderBy(o => o.std).ToList());
            }
        }


        public IActionResult Create()
        {
            return View(new PromotedStandardViewModel { standards = getStadnadards() });
        }

        [HttpPost]
        public IActionResult Create(PromotedStandardViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.PromotedStandards.Where(s => s.std.ToLower() == model.std.ToLower() && s.promotedstd == model.promotedstd).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Same standard and promoted standard mapping is already done.";
                    model.standards = getStadnadards();
                    return View(model);
                }
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.PromotedStandards.Add(_mapper.Map<PromotedStandardModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "New mapping for Standard and Promoted Standard created successfully";
                return RedirectToAction("all");
            }
            model.standards = getStadnadards();
            return View(model);
        }

        [HttpGet]
        [Route("promotestandard/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var _context = GetContext();
            var model = _mapper.Map<PromotedStandardViewModel>(_context.PromotedStandards.Where(s => s.id == id).FirstOrDefault());
            model.standards = getStadnadards();
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(PromotedStandardViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.PromotedStandards.Where(s => s.id != model.id && s.std.ToLower() == model.std.ToLower() && s.promotedstd == model.promotedstd).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Same standard and promoted standard mapping is already done.";
                    model.standards = getStadnadards();
                    return View(model);
                }
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.PromotedStandards.Update(_mapper.Map<PromotedStandardModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Mapping for Standard and Promoted Standard updated successfully";
                return RedirectToAction("all");
            }
            model.standards = getStadnadards();
            return View(model);
        }

        private List<ValuePairModel> getStadnadards()
        {
            var _context = GetContext();
            return _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).OrderBy(a => a.Name).ToList();
        }
    }
}
