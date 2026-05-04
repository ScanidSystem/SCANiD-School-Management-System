using AutoMapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SMS.EF;
using SMS.Models.Database.Masters;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;

namespace SMS.Controllers
{
    public class CastesController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public CastesController(IConfiguration configuration, IMapper mapper, SMSAppDBContext context)
        {
            _configuration = configuration;
            _mapper = mapper;
            _context = context;
        }

        public IActionResult All()
        {
           
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            ViewBag.Masters = _context.Castes.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.caste,
                Value = s.caste,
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

            var searchModel = new CasteSearchModel
            {
                Caste = (!string.IsNullOrEmpty(Request.Form["Caste"])) ? Convert.ToString(Request.Form["Caste"]).Trim() : string.Empty,
            };
            var entities = GetCastes(searchModel);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(CasteViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<CasteViewModel> GetCastes(CasteSearchModel searchModel)
        {
           
            if (searchModel != null && !string.IsNullOrEmpty(searchModel.Caste))
            {
                return _mapper.Map<List<CasteViewModel>>(_context.Castes.Where(a => a.caste == searchModel.Caste && a.isactive == true ).OrderBy(o => o.caste).ToList());
            }
            else
            {
                return _mapper.Map<List<CasteViewModel>>(_context.Castes.Where(m => m.isactive == true).OrderBy(o => o.caste).ToList());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CasteViewModel());
        }

        [HttpPost]
        public IActionResult Create(CasteViewModel model)
        {
            if (ModelState.IsValid)
            {
               
                if (_context.Castes.Where(s => s.isactive == true && s.caste.ToLower() == model.caste.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Caste entry with same name already exists";
                    return View(model);
                }
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.Castes.Add(_mapper.Map<CasteModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Caste entry created successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

        [HttpGet]
        [Route("castes/edit/{id}")]
        public IActionResult Edit(int id)
        {
           
            var model = _mapper.Map<CasteViewModel>(_context.Castes.Where(s => s.id == id).FirstOrDefault());
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(CasteViewModel model)
        {
            if (ModelState.IsValid)
            {
               
                if (_context.Castes.Where(s => s.isactive == true && s.id != model.id && s.caste.ToLower() == model.caste.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Caste entry with same name already exists";
                    return View(model);
                }
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.Castes.Update(_mapper.Map<CasteModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Caste record updated successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }
    }
}
