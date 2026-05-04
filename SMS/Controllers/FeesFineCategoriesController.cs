using AutoMapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SMS.EF;
using SMS.Models.Database.Fees;
using SMS.Models.Database.Masters;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels;
using SMS.Models.ViewModels.Fees;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SMS.Controllers
{
    public class FeesFineCategoriesController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public FeesFineCategoriesController(IConfiguration configuration, IMapper mapper, SMSAppDBContext context)
        {
            this. _configuration = configuration;
            this._mapper = mapper;
            this._context = context;
        }

        public IActionResult All()
        {
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            ViewBag.FeesAccounts = _context.FeesAccounts.Where(a => a.isactive == true && a.accountname == GetFeesAccount()).Select(s => new ValuePairModel
            {
                Name = s.accountname,
                Value = s.accountname,
            }).OrderBy(a => a.Name).ToList();
            var FineAmounts = new List<ValuePairModel>();
            var amounts = _context.FineCategories.Where(a => a.isactive == true).ToList();
            if (amounts.Any())
            {
                foreach (var category in amounts)
                {
                    var exists = FineAmounts.Where(a => a.Name == category.fineamt).FirstOrDefault();
                    if (exists == null)
                        FineAmounts.Add(new ValuePairModel { Name = category.fineamt, Value = category.fineamt });
                }
            }
            ViewBag.FineAmounts = FineAmounts.OrderBy(b => b.Name);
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

            var searchModel = new FeesFineCategorySearchModel
            {
                AccountName = (!string.IsNullOrEmpty(Request.Form["AccountName"])) ? Convert.ToString(Request.Form["AccountName"]).Trim() : string.Empty,
                FineAmount = (!string.IsNullOrEmpty(Request.Form["FineAmount"])) ? Convert.ToString(Request.Form["FineAmount"]).Trim() : string.Empty,
            };
            var entities = GetFineCategories(searchModel);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(FineCategoryViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<FineCategoryViewModel> GetFineCategories(FeesFineCategorySearchModel searchModel)
        {
           
            if (!string.IsNullOrEmpty(searchModel.AccountName) || !string.IsNullOrEmpty(searchModel.FineAmount))
            {
                return _mapper.Map<List<FineCategoryViewModel>>(_context.FineCategories.Where(a => a.isactive == true
                                                              && (!string.IsNullOrWhiteSpace(searchModel.AccountName) ? a.accountname == searchModel.AccountName : a.accountname == a.accountname)
                                                              && (!string.IsNullOrWhiteSpace(searchModel.FineAmount) ? a.fineamt == searchModel.FineAmount : a.fineamt == a.fineamt)
                                                              ).OrderBy(o => o.accountname).ToList());
            }
            else
            {
                return _mapper.Map<List<FineCategoryViewModel>>(_context.FineCategories.Where(m => m.isactive == true).OrderBy(o => o.accountname).ToList());
            }
        }


        [HttpGet]
        public IActionResult Create()
        {
           
            var model = new FineCategoryViewModel();
            model.FeesAccounts = _context.FeesAccounts.Where(a => a.isactive == true && a.accountname == GetFeesAccount()).Select(s => new ValuePairModel
            {
                Name = s.accountname,
                Value = s.accountname,
            }).OrderBy(a => a.Name).ToList();
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(FineCategoryViewModel model)
        {
            if (ModelState.IsValid)
            {
               
                if (_context.FineCategories.Where(s => s.isactive == true && s.fineamt.ToLower() == model.fineamt.ToLower() && s.accountname.ToLower() == model.accountname.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Fine Category with same amount and account already exists";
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
                _context.FineCategories.Add(_mapper.Map<FineCategoryModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "New Fine Category created successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

        [HttpGet]
        [Route("feesfinecategories/edit/{id}")]
        public IActionResult Edit(int id)
        {
           
            var model = _mapper.Map<FineCategoryViewModel>(_context.FineCategories.Where(s => s.id == id).FirstOrDefault());
            model.FeesAccounts = _context.FeesAccounts.Where(a => a.isactive == true && a.accountname == GetFeesAccount()).Select(s => new ValuePairModel
            {
                Name = s.accountname,
                Value = s.accountname,
            }).OrderBy(a => a.Name).ToList();
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(FineCategoryViewModel model)
        {
            if (ModelState.IsValid)
            {
               
                if (_context.FineCategories.Where(s => s.isactive == true && s.id != model.id && s.accountname.ToLower() == model.accountname.ToLower() && s.fineamt.ToLower() == model.fineamt.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Fine Category with same amount and account already exists";
                    model.FeesAccounts = _context.FeesAccounts.Where(a => a.isactive == true).Select(s => new ValuePairModel
                    {
                        Name = s.accountname,
                        Value = s.accountname,
                    }).OrderBy(a => a.Name).ToList();
                    return View(model);
                }
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.FineCategories.Update(_mapper.Map<FineCategoryModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Fine Category record updated successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

    }
}
