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
    public class FeesAccountsHeadersController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public FeesAccountsHeadersController(IConfiguration configuration, IMapper mapper)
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
            ViewBag.FeesAccounts = _context.FeesAccounts.Where(a => a.isactive == true && a.accountname == GetFeesAccount()).Select(s => new ValuePairModel
            {
                Name = s.accountname,
                Value = s.accountname,
            }).OrderBy(a => a.Name).ToList();
            var AccountHeaders = new List<ValuePairModel>();
            var categories = _context.FeesAccountHeaders.Where(a => a.isactive == true).ToList();
            if (categories.Any())
            {
                foreach (var category in categories)
                {
                    var exists = AccountHeaders.Where(a => a.Name == category.feeheader).FirstOrDefault();
                    if (exists == null)
                        AccountHeaders.Add(new ValuePairModel { Name = category.feeheader, Value = category.feeheader });
                }
            }
            ViewBag.Headers = AccountHeaders.OrderBy(b => b.Name);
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

            var searchModel = new FeesAccountHeaderSearchModel
            {
                AccountName = (!string.IsNullOrEmpty(Request.Form["AccountName"])) ? Convert.ToString(Request.Form["AccountName"]).Trim() : string.Empty,
                Header = (!string.IsNullOrEmpty(Request.Form["Header"])) ? Convert.ToString(Request.Form["Header"]).Trim() : string.Empty,
            };
            var entities = GetFeesAccontsHeaders(searchModel);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(FeesAccountHeaderViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<FeesAccountHeaderViewModel> GetFeesAccontsHeaders(FeesAccountHeaderSearchModel searchModel)
        {
            var _context = GetContext();
            if (!string.IsNullOrEmpty(searchModel.AccountName) || !string.IsNullOrEmpty(searchModel.Header))
            {
                return _mapper.Map<List<FeesAccountHeaderViewModel>>(_context.FeesAccountHeaders.Where(a => a.isactive == true
                                                              && (!string.IsNullOrWhiteSpace(searchModel.AccountName) ? a.accountname == searchModel.AccountName : a.accountname == a.accountname)
                                                              && (!string.IsNullOrWhiteSpace(searchModel.Header) ? a.feeheader == searchModel.Header : a.feeheader == a.feeheader)
                                                              ).OrderBy(o => o.accountname).ToList());
            }
            else
            {
                return _mapper.Map<List<FeesAccountHeaderViewModel>>(_context.FeesAccountHeaders.Where(m => m.isactive == true).OrderBy(o => o.accountname).ToList());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            var _context = GetContext();
            var model = new FeesAccountHeaderViewModel();
            model.FeesAccounts = _context.FeesAccounts.Where(a => a.isactive == true && a.accountname == GetFeesAccount()).Select(s => new ValuePairModel
            {
                Name = s.accountname,
                Value = s.accountname,
            }).OrderBy(a => a.Name).ToList();
            var AccountHeaders = new List<ValuePairModel>();
            var categories = _context.FeesAccountHeaders.Where(a => a.isactive == true).ToList();
            if (categories.Any())
            {
                foreach (var category in categories)
                {
                    var exists = AccountHeaders.Where(a => a.Name == category.feeheader).FirstOrDefault();
                    if (exists == null)
                        AccountHeaders.Add(new ValuePairModel { Name = category.feeheader, Value = category.feeheader });
                }
            }
            model.Headers = AccountHeaders.OrderBy(b => b.Name).ToList();
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(FeesAccountHeaderViewModel model)
        {
            var _context = GetContext();
            var AccountHeaders = new List<ValuePairModel>();
            var categories = _context.FeesAccountHeaders.Where(a => a.isactive == true).ToList();
            if (ModelState.IsValid)
            {
                if (_context.FeesAccountHeaders.Where(s => s.accountname.ToLower() == model.accountname.ToLower()
                                              && s.feeheader.ToLower() == model.feeheader.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Fees Header with same account and header already exists";
                    model.FeesAccounts = _context.FeesAccounts.Where(a => a.isactive == true).Select(s => new ValuePairModel
                    {
                        Name = s.accountname,
                        Value = s.accountname,
                    }).OrderBy(a => a.Name).ToList();
                    
                    if (categories.Any())
                    {
                        foreach (var category in categories)
                        {
                            var exists = AccountHeaders.Where(a => a.Name == category.feeheader).FirstOrDefault();
                            if (exists == null)
                                AccountHeaders.Add(new ValuePairModel { Name = category.feeheader, Value = category.feeheader });
                        }
                    }
                    model.Headers = AccountHeaders.OrderBy(b => b.Name).ToList();
                    return View(model);
                }
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.FeesAccountHeaders.Add(_mapper.Map<FeesAccountHeaderModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "New Fees Accounts Header created successfully";
                return RedirectToAction("all");
            }
            model.FeesAccounts = _context.FeesAccounts.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.accountname,
                Value = s.accountname,
            }).OrderBy(a => a.Name).ToList();
            if (categories.Any())
            {
                foreach (var category in categories)
                {
                    var exists = AccountHeaders.Where(a => a.Name == category.feeheader).FirstOrDefault();
                    if (exists == null)
                        AccountHeaders.Add(new ValuePairModel { Name = category.feeheader, Value = category.feeheader });
                }
            }
            model.Headers = AccountHeaders.OrderBy(b => b.Name).ToList();
            return View(model);
        }

        [HttpGet]
        [Route("feesaccountsheaders/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var _context = GetContext();
            var model = _mapper.Map<FeesAccountHeaderViewModel>(_context.FeesAccountHeaders.Where(s => s.id == id).FirstOrDefault());
            model.FeesAccounts = _context.FeesAccounts.Where(a => a.isactive == true && a.accountname == GetFeesAccount()).Select(s => new ValuePairModel
            {
                Name = s.accountname,
                Value = s.accountname,
            }).OrderBy(a => a.Name).ToList();
            var AccountHeaders = new List<ValuePairModel>();
            var categories = _context.FeesAccountHeaders.Where(a => a.isactive == true).ToList();
            if (categories.Any())
            {
                foreach (var category in categories)
                {
                    var exists = AccountHeaders.Where(a => a.Name == category.feeheader).FirstOrDefault();
                    if (exists == null)
                        AccountHeaders.Add(new ValuePairModel { Name = category.feeheader, Value = category.feeheader });
                }
            }
            model.Headers = AccountHeaders.OrderBy(b => b.Name).ToList();
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(FeesAccountHeaderViewModel model)
        {
            var _context = GetContext();
            if (ModelState.IsValid)
            {
                if (_context.FeesAccountHeaders.Where(s => s.id != model.id && s.accountname.ToLower() == model.accountname.ToLower() 
                                              && s.feeheader.ToLower() == model.feeheader.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Fees Account Header with same account, category and header already exists";
                    var AccountHeaders1 = new List<ValuePairModel>();
                    var categories1 = _context.FeesAccountHeaders.Where(a => a.isactive == true).ToList();
                    model.FeesAccounts = _context.FeesAccounts.Where(a => a.isactive == true).Select(s => new ValuePairModel
                    {
                        Name = s.accountname,
                        Value = s.accountname,
                    }).OrderBy(a => a.Name).ToList();
                    if (categories1.Any())
                    {
                        foreach (var category in categories1)
                        {
                            var exists = AccountHeaders1.Where(a => a.Name == category.feeheader).FirstOrDefault();
                            if (exists == null)
                                AccountHeaders1.Add(new ValuePairModel { Name = category.feeheader, Value = category.feeheader });
                        }
                    }
                    model.Headers = AccountHeaders1.OrderBy(b => b.Name).ToList();
                    return View(model);
                }
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.FeesAccountHeaders.Update(_mapper.Map<FeesAccountHeaderModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Fees Account Header record updated successfully";
                return RedirectToAction("all");
            }
            var AccountHeaders = new List<ValuePairModel>();
            var categories = _context.FeesAccountHeaders.Where(a => a.isactive == true).ToList();
            model.FeesAccounts = _context.FeesAccounts.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.accountname,
                Value = s.accountname,
            }).OrderBy(a => a.Name).ToList();
            if (categories.Any())
            {
                foreach (var category in categories)
                {
                    var exists = AccountHeaders.Where(a => a.Name == category.feeheader).FirstOrDefault();
                    if (exists == null)
                        AccountHeaders.Add(new ValuePairModel { Name = category.feeheader, Value = category.feeheader });
                }
            }
            model.Headers = AccountHeaders.OrderBy(b => b.Name).ToList();
            return View(model);
        }

    }
}
