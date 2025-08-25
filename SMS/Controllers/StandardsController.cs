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
    public class StandardsController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public StandardsController(IConfiguration configuration, IMapper mapper)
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
            ViewBag.Masters = _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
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

            var searchModel = new StandardSearchModel
            {
                Standard = (!string.IsNullOrEmpty(Request.Form["Standard"])) ? Convert.ToString(Request.Form["Standard"]).Trim() : string.Empty,
            };
            var entities = GetStandards(searchModel);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(StandardViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<StandardViewModel> GetStandards(StandardSearchModel searchModel)
        {
            var _context = GetContext();
            if (searchModel != null && !string.IsNullOrEmpty(searchModel.Standard))
            {
                return _mapper.Map<List<StandardViewModel>>(_context.Standards.Where(a => a.std == searchModel.Standard && a.isactive == true).OrderBy(o => o.std).ToList());
            }
            else
            {
                return _mapper.Map<List<StandardViewModel>>(_context.Standards.Where(m => m.isactive == true).OrderBy(o => o.std).ToList());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new StandardViewModel());
        }

        [HttpPost]
        public IActionResult Create(StandardViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.Standards.Where(s => s.isactive == true && s.std.ToLower() == model.std.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Standard with same name already exists";
                    return View(model);
                }
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.Standards.Add(_mapper.Map<StandardModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "New Standard created successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

        [HttpGet]
        [Route("standards/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var _context = GetContext();
            var model = _mapper.Map<StandardViewModel>(_context.Standards.Where(s => s.id == id).FirstOrDefault());
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(StandardViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.Standards.Where(s => s.isactive == true && s.id != model.id && s.std.ToLower() == model.std.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Standard with same name already exists";
                    return View(model);
                }
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.Standards.Update(_mapper.Map<StandardModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Standard record updated successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }
    }
}
