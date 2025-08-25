using AutoMapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Mvc;
using SMS.EF;
using SMS.Models.Database.Fees;
using SMS.Models.Database.Masters;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels;
using SMS.Models.ViewModels.Fees;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;

namespace SMS.Controllers
{
    public class FeesCategoriesController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public FeesCategoriesController(IConfiguration configuration, IMapper mapper)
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
            ViewBag.FeeAccounts = _context.FeesAccounts.Where(a => a.isactive == true && a.accountname == GetFeesAccount()).Select(s => new ValuePairModel
            {
                Name = s.accountname,
                Value = s.accountname,
            }).OrderBy(a => a.Name).ToList();

            var FeeCategories = new List<ValuePairModel>();
            var categories = _context.FeeCategories.Where(a => a.isactive == true && a.accountname == GetFeesAccount()).ToList();
            if (categories.Any())
            {
                foreach (var category in categories)
                {
                    var exists = FeeCategories.Where(a => a.Name == category.feecategory).FirstOrDefault();
                    if (exists == null)
                        FeeCategories.Add(new ValuePairModel { Name = category.feecategory, Value = category.feecategory });
                }
            }
            ViewBag.FeeCategories = FeeCategories.OrderBy(b => b.Name);
            if (string.IsNullOrEmpty(GetFeesAccount()))
                ViewBag.FeesAccountValidation = "You have not selected fees account, please select to continue using this feaure.";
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

            var searchModel = new FeesCategorySearchModel
            {
                AccountName = (!string.IsNullOrEmpty(Request.Form["AccountName"])) ? Convert.ToString(Request.Form["AccountName"]).Trim() : string.Empty,
                FeeCategory = (!string.IsNullOrEmpty(Request.Form["FeeCategory"])) ? Convert.ToString(Request.Form["FeeCategory"]).Trim() : string.Empty,
            };
            var entities = GetCategories(searchModel);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(FeeCategoryViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<FeeCategoryViewModel> GetCategories(FeesCategorySearchModel searchModel)
        {
            var _context = GetContext();
            if (!string.IsNullOrEmpty(searchModel.AccountName) || !string.IsNullOrEmpty(searchModel.FeeCategory))
            {
                return _mapper.Map<List<FeeCategoryViewModel>>(_context.FeeCategories.Where(a => a.isactive == true
                                                              && a.accountname == GetFeesAccount()
                                                              && (!string.IsNullOrWhiteSpace(searchModel.AccountName) ? a.accountname == searchModel.AccountName : a.accountname == a.accountname)
                                                              && (!string.IsNullOrWhiteSpace(searchModel.FeeCategory) ? a.feecategory == searchModel.FeeCategory : a.feecategory == a.feecategory)
                                                              ).OrderBy(o => o.accountname).ToList());
            }
            else
            {
                return _mapper.Map<List<FeeCategoryViewModel>>(_context.FeeCategories.Where(m => m.isactive == true && m.accountname == GetFeesAccount()).OrderBy(o => o.accountname).ToList());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            var _context = GetContext();
            var model = new FeeCategoryViewModel();
            model.FeesAccounts = _context.FeesAccounts.Where(a => a.isactive == true && a.accountname == GetFeesAccount()).Select(s => new ValuePairModel
            {
                Name = s.accountname,
                Value = s.accountname,
            }).OrderBy(a => a.Name).ToList();
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(FeeCategoryViewModel model)
        {
            var _context = GetContext();
            if (ModelState.IsValid)
            {
                if (_context.FeeCategories.Where(s => s.isactive == true && s.feecategory.ToLower() == model.feecategory.ToLower() && s.accountname.ToLower() == model.accountname.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Fee Category with same category name and accounts already exists";
                    model.FeesAccounts = _context.FeesAccounts.Where(a => a.isactive == true).Select(s => new ValuePairModel
                    {
                        Name = s.accountname,
                        Value = s.accountname,
                    }).OrderBy(a => a.Name).ToList();
                    return View(model);
                }
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.FeeCategories.Add(_mapper.Map<FeeCategoryModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "New Fee Category created successfully";
                return RedirectToAction("all");
            }
            model.FeesAccounts = _context.FeesAccounts.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.accountname,
                Value = s.accountname,
            }).OrderBy(a => a.Name).ToList();
            return View(model);
        }

        [HttpGet]
        [Route("feescategories/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var _context = GetContext();
            var model = _mapper.Map<FeeCategoryViewModel>(_context.FeeCategories.Where(s => s.id == id).FirstOrDefault());
            model.FeesAccounts = _context.FeesAccounts.Where(a => a.isactive == true && a.accountname == GetFeesAccount()).Select(s => new ValuePairModel
            {
                Name = s.accountname,
                Value = s.accountname,
            }).OrderBy(a => a.Name).ToList();
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(FeeCategoryViewModel model)
        {
            var _context = GetContext();
            if (ModelState.IsValid)
            {
                if (_context.FeeCategories.Where(s => s.isactive == true && s.id != model.id && s.accountname.ToLower() == model.accountname.ToLower() && s.feecategory.ToLower() == model.feecategory.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Fee Category with same category name and accounts already exists";
                    model.FeesAccounts = _context.FeesAccounts.Where(a => a.isactive == true).Select(s => new ValuePairModel
                    {
                        Name = s.accountname,
                        Value = s.accountname,
                    }).OrderBy(a => a.Name).ToList();
                    return View(model);
                }
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.FeeCategories.Update(_mapper.Map<FeeCategoryModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Fee Category record updated successfully";
                return RedirectToAction("all");
            }
            model.FeesAccounts = _context.FeesAccounts.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.accountname,
                Value = s.accountname,
            }).OrderBy(a => a.Name).ToList();
            return View(model);
        }

    }
}
