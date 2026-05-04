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
    public class SubCastesController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public SubCastesController(IConfiguration configuration, IMapper mapper, SMSAppDBContext context)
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
            ViewBag.Masters = _context.SubCastes.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.subcaste,
                Value = s.subcaste,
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

            var searchModel = new SubCasteSearchModel
            {
                SubCaste = (!string.IsNullOrEmpty(Request.Form["SubCaste"])) ? Convert.ToString(Request.Form["SubCaste"]).Trim() : string.Empty,
            };
            var entities = GetSubCastes(searchModel);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(SubCasteViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<SubCasteViewModel> GetSubCastes(SubCasteSearchModel searchModel)
        {
           
            if (searchModel != null && !string.IsNullOrEmpty(searchModel.SubCaste))
            {
                return _mapper.Map<List<SubCasteViewModel>>(_context.SubCastes.Where(a => a.subcaste == searchModel.SubCaste && a.isactive == true).OrderBy(o => o.subcaste).ToList());
            }
            else
            {
                return _mapper.Map<List<SubCasteViewModel>>(_context.SubCastes.Where(m => m.isactive == true).OrderBy(o => o.subcaste).ToList());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new SubCasteViewModel());
        }

        [HttpPost]
        public IActionResult Create(SubCasteViewModel model)
        {
            if (ModelState.IsValid)
            {
               
                if (_context.SubCastes.Where(s => s.isactive == true && s.subcaste.ToLower() == model.subcaste.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Sub Caste entry with same name already exists";
                    return View(model);
                }
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.SubCastes.Add(_mapper.Map<SubCasteModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Sub Caste entry created successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

        [HttpGet]
        [Route("subcastes/edit/{id}")]
        public IActionResult Edit(int id)
        {
           
            var model = _mapper.Map<SubCasteViewModel>(_context.SubCastes.Where(s => s.id == id).FirstOrDefault());
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(SubCasteViewModel model)
        {
            if (ModelState.IsValid)
            {
               
                if (_context.SubCastes.Where(s => s.isactive == true && s.id != model.id && s.subcaste.ToLower() == model.subcaste.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Sub Caste entry with same name already exists";
                    return View(model);
                }
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.SubCastes.Update(_mapper.Map<SubCasteModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Sub Caste record updated successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }
    }
}
