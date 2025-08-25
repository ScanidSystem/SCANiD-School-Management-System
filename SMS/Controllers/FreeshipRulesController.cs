using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SMS.EF;
using SMS.Models.Database.Fees;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Fees;
using SMS.Models.ViewModels.Helpers;

namespace SMS.Controllers
{
    public class FreeshipRulesController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public FreeshipRulesController(IConfiguration configuration, IMapper mapper)
        {
            _configuration = configuration;
            _mapper = mapper;
        }

        public IActionResult All()
        {
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            ViewBag.Rules = GetRulesMasters();
            ViewBag.Accounts = GetAccountsMasters();
            ViewBag.Headers = GetHeadersMasters(string.Empty, string.Empty);
            ViewBag.Categories = GetCategoriesMasters(string.Empty);
            if (string.IsNullOrEmpty(GetFeesAccount()))
                ViewBag.FeesAccountValidation = "You have not selected fees account, please select to continue using this feaure.";
            return View();
        }
        private List<ValuePairModel> GetCategoriesMasters(string Account)
        {
            var _context = GetContext();
            if (!string.IsNullOrEmpty(Account))
            {
                return _context.FeeCategories.Where(s => s.isactive == true && s.accountname == Account).Select(s =>
              new ValuePairModel
              {
                  Name = s.feecategory,
                  Value = s.feecategory,
              }).OrderBy(a => a.Value).Distinct().ToList();
            }
            else
            {
                return _context.FeeCategories.Where(s => s.isactive == true).Select(s =>
                new ValuePairModel
                {
                    Name = s.feecategory,
                    Value = s.feecategory,
                }).OrderBy(a => a.Value).Distinct().ToList();
            }
        }

        private List<ValuePairModel> GetHeadersMasters(string Account, string Category)
        {
            var _context = GetContext();
            if (!string.IsNullOrEmpty(Account) && !string.IsNullOrEmpty(Category))
            {
                return _context.FeesHeaders.Where(s => s.isactive == true && s.accountname == Account && s.feecategory == Category).Select(s =>
                new ValuePairModel
                {
                    Name = s.fee_header,
                    Value = s.fee_header,
                }).OrderBy(a => a.Value).Distinct().ToList();
            }
            else
            {
                return _context.FeesHeaders.Where(s => s.isactive == true).Select(s =>
                new ValuePairModel
                {
                    Name = s.fee_header,
                    Value = s.fee_header,
                }).OrderBy(a => a.Value).Distinct().ToList();
            }
        }

        private List<ValuePairModel> GetAccountsMasters()
        {
            var _context = GetContext();
            return _context.FeesAccounts.Where(s => s.isactive == true && s.accountname == GetFeesAccount()).Select(s =>
            new ValuePairModel
            {
                Name = s.accountname,
                Value = s.accountname,
            }).OrderBy(a => a.Value).Distinct().ToList();
        }

        private List<ValuePairModel> GetRulesMasters()
        {
            var _context = GetContext();
            return _context.FreeshipTypes.Where(s => s.isactive == true).Select(s =>
            new ValuePairModel
            {
                Name = s.freeshiptype,
                Value = s.freeshiptype,
            }).OrderBy(a => a.Value).Distinct().ToList();
        }

        public JsonResult getcategoriesbyaccount(string Account)
        {
            return Json(GetCategoriesMasters(Account));
        }

        public JsonResult getheadersbyaccountandcategory(string Account, string Category)
        {
            return Json(GetHeadersMasters(Account, Category));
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

            var searchModel = new FreeshipRuleSearchModel
            {
                Account = (!string.IsNullOrEmpty(Request.Form["Account"])) ? Convert.ToString(Request.Form["Account"]).Trim() : string.Empty,
                Header = (!string.IsNullOrEmpty(Request.Form["Header"])) ? Convert.ToString(Request.Form["Header"]).Trim() : string.Empty,
                Freeship = (!string.IsNullOrEmpty(Request.Form["Freeship"])) ? Convert.ToString(Request.Form["Freeship"]).Trim() : string.Empty,
                Category = (!string.IsNullOrEmpty(Request.Form["Category"])) ? Convert.ToString(Request.Form["Category"]).Trim() : string.Empty,
            };
            var entities = GetFreeshipRules(searchModel);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(FreeshipRuleViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<FreeshipRuleViewModel> GetFreeshipRules(FreeshipRuleSearchModel searchModel)
        {
            var _context = GetContext();
            if (!string.IsNullOrEmpty(searchModel.Account) || !string.IsNullOrEmpty(searchModel.Header) || !string.IsNullOrEmpty(searchModel.Freeship))
            {
                return _mapper.Map<List<FreeshipRuleViewModel>>(_context.FreeshipRules.Where(a => a.isactive == true
                                                             && (!string.IsNullOrWhiteSpace(searchModel.Account) ? a.accountname == searchModel.Account : a.accountname == a.accountname)
                                                             && (!string.IsNullOrWhiteSpace(searchModel.Header) ? a.feeheadername == searchModel.Header : a.feeheadername == a.feeheadername)
                                                              && (!string.IsNullOrWhiteSpace(searchModel.Category) ? a.feecategory == searchModel.Category : a.feecategory == a.feecategory)
                                                             && (!string.IsNullOrWhiteSpace(searchModel.Freeship) ? a.rulename == searchModel.Freeship : a.rulename == a.rulename)
                                                             ).OrderBy(o => o.accountname).ToList());
            }
            else
            {
                return _mapper.Map<List<FreeshipRuleViewModel>>(_context.FreeshipRules.Where(m => m.isactive == true).OrderBy(o => o.accountname).ToList());
            }
        }

        [HttpGet]
        public IActionResult Index()
        {
            var model = new FreeshipRuleViewModel() { FreeshipRules = GetRulesMasters(), FeesAccounts = GetAccountsMasters(), FeesCategories = new List<ValuePairModel>(), FeesHeaders = new List<ValuePairModel>() };
            return View(model);
        }

        public IActionResult AddRules(List<FreeshipRuleScreenViewModel> Rules)
        {
            if (Rules != null)
            {
                var _context = GetContext();
                if (Rules.Any())
                {
                    foreach (var rule in Rules)
                    {
                        var ruleentry = new FreeshipRuleViewModel
                        {
                            isactive = true,
                            createdon = DateTime.Now,
                            lastupdatedon = DateTime.Now,
                            createdby = GetUsername(),
                            lastupdatedby = GetUsername(),
                            accountname = rule.account,
                            feecategory  =rule.category,
                            feeheadername = rule.header,
                            percent = rule.percent,
                            rulename = rule.rule,
                        };
                        _context.FreeshipRules.Add(_mapper.Map<FreeshipRuleModel>(ruleentry));
                    }
                }
                _context.SaveChanges();
                return Json("success");
            }
            return Json("validation");
        }

        public IActionResult ReadAddedHeaders(string draw, string start, int length)
        {
            // Sort Column Name  
            var sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
            // Sort Column Direction ( asc ,desc)  
            var sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
            // Search Value from (Search box)  
            var searchValue = Request.Form["search[value]"].FirstOrDefault();

            int skip = start != null ? Convert.ToInt32(start) : 0;
            int recordsTotal = 0;

            var Data = (!string.IsNullOrEmpty(Request.Form["Data"])) ? Convert.ToString(Request.Form["Data"]).Trim() : string.Empty;
            var FeesAccount = (!string.IsNullOrEmpty(Request.Form["FeesAccount"])) ? Convert.ToString(Request.Form["FeesAccount"]).Trim() : string.Empty;
            var FeesCategory = (!string.IsNullOrEmpty(Request.Form["FeesCategory"])) ? Convert.ToString(Request.Form["FeesCategory"]).Trim() : string.Empty;
            var Rule = (!string.IsNullOrEmpty(Request.Form["Rule"])) ? Convert.ToString(Request.Form["Rule"]).Trim() : string.Empty;
            var entities = GetAddedHeaders(Rule, FeesAccount, FeesCategory, Data);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(FreeshipRuleScreenViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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
            var data = entities.Skip(skip).Take(length).OrderByDescending(b => b.color).ToList();

            //Returning Json Data  
            return Json(new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = data });
        }

        private List<FreeshipRuleScreenViewModel> GetAddedHeaders(string Rule, string FeesAccount, string FeesCategory, string Data)
        {
            var _context = GetContext();
            var ruleslist = new List<FreeshipRuleScreenViewModel>();
            if (!string.IsNullOrEmpty(FeesAccount) && !string.IsNullOrEmpty(FeesCategory) && !string.IsNullOrEmpty(Rule))
            {
                var rules = _context.FreeshipRules.Where(a => a.isactive == true && a.accountname == FeesAccount && a.feecategory == FeesCategory && a.rulename == Rule).ToList();
                if (rules.Any())
                {
                    foreach (var rule in rules)
                    {
                        ruleslist.Add(new FreeshipRuleScreenViewModel
                        {
                            account = rule.accountname,
                            category = rule.feecategory,
                            header = rule.feeheadername,
                            percent = rule.percent,
                            rule = rule.rulename,
                        });
                    }
                }
            }
            if (!string.IsNullOrEmpty(Data))
            {
                var newrules = JsonConvert.DeserializeObject<List<FreeshipRuleScreenViewModel>>(Data);
                if (newrules.Any())
                {
                    foreach (var rule in newrules)
                    {
                        ruleslist.Add(new FreeshipRuleScreenViewModel
                        {
                            account = rule.account,
                            category = rule.category,
                            header = rule.header,
                            percent = rule.percent,
                            color = "gray",
                            rule = rule.rule,
                        });
                    }
                }
            }
            return ruleslist;
        }
    }
}
