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
    public class CategoriesController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public CategoriesController(IConfiguration configuration, IMapper mapper, SMSAppDBContext context)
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
            ViewBag.Masters = _context.Categories.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.category,
                Value = s.category,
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

            var searchModel = new CategoriesSearchModel
            {
                Category = (!string.IsNullOrEmpty(Request.Form["Category"])) ? Convert.ToString(Request.Form["Category"]).Trim() : string.Empty,
            };
            var entities = GetCategories(searchModel);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(CategoryViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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
            recordsTotal = entities.Count;
            //Paging   
            var data = entities.Skip(skip).Take(length).ToList();

            //Returning Json Data  
            return Json(new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = data });
        }

        private List<CategoryViewModel> GetCategories(CategoriesSearchModel searchModel)
        {
             
            if (searchModel != null && !string.IsNullOrEmpty(searchModel.Category))
            {
                return _mapper.Map<List<CategoryViewModel>>(_context.Categories.Where(a => a.category == searchModel.Category && a.isactive == true).OrderBy(o => o.category).ToList());
            }
            else
            {
                return _mapper.Map<List<CategoryViewModel>>(_context.Categories.Where(m => m.isactive == true).OrderBy(o => o.category).ToList());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CategoryViewModel());
        }

        [HttpPost]
        public IActionResult Create(CategoryViewModel model)
        {
            if (ModelState.IsValid)
            {
                 
                if (_context.Categories.Where(s => s.isactive == true && s.category.ToLower() == model.category.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Category entry with same name already exists";
                    return View(model);
                }
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.Categories.Add(_mapper.Map<CategoryModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Category entry created successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

        [HttpGet]
        [Route("categories/edit/{id}")]
        public IActionResult Edit(int id)
        {
             
            var model = _mapper.Map<CategoryViewModel>(_context.Categories.Where(s => s.id == id).FirstOrDefault());
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(CategoryViewModel model)
        {
            if (ModelState.IsValid)
            {
                 
                if (_context.Categories.Where(s => s.isactive == true && s.id != model.id && s.category.ToLower() == model.category.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Category entry with same name already exists";
                    return View(model);
                }
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.Categories.Update(_mapper.Map<CategoryModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Category record updated successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }
    }
}
