using AutoMapper;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using SMS.DAL;
using SMS.DAL.Interfaces;
using SMS.EF;
using SMS.Models.Database.Fees;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Fees;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace SMS.Controllers
{
    public class FeesHeadsController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;
        readonly IStudentFeesDBService dBService;
        public FeesHeadsController(IConfiguration configuration, IMapper mapper, IStudentFeesDBService _dBService)
        {
            _configuration = configuration;
            _mapper = mapper;
            dBService = _dBService;
        }

        public IActionResult Index()
        {
            var _context = GetContext();
            var FeesAccounts = _context.FeesAccounts.Where(a => a.isactive == true && a.accountname == GetFeesAccount()).Select(s => new ValuePairModel
            {
                Name = s.accountname,
                Value = s.accountname,
            }).OrderBy(a => a.Name).ToList();

            if (FeesAccounts != null && FeesAccounts.Count > 0)
            {
                var FeeCategories = new List<ValuePairModel>();
                var categories = _context.FeeCategories.Where(a => a.isactive == true && a.accountname == FeesAccounts.FirstOrDefault().Name).ToList();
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
            }
            else
            {
                ViewBag.FeeCategories = new List<ValuePairModel>();
            }
            ViewBag.FeesAccounts = FeesAccounts;
            if (string.IsNullOrEmpty(GetFeesAccount()))
                ViewBag.FeesAccountValidation = "You have not selected fees account, please select to continue using this feaure.";
            return View();
        }

        public IActionResult ReadAccountHeaders(string draw, string start, int length)
        {
            // Sort Column Name  
            var sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
            // Sort Column Direction ( asc ,desc)  
            var sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
            // Search Value from (Search box)  
            var searchValue = Request.Form["search[value]"].FirstOrDefault();

            int skip = start != null ? Convert.ToInt32(start) : 0;
            int recordsTotal = 0;

            var AccountName = (!string.IsNullOrEmpty(Request.Form["AccountName"])) ? Convert.ToString(Request.Form["AccountName"]).Trim() : string.Empty;
            var FeeCategory = (!string.IsNullOrEmpty(Request.Form["FeeCategory"])) ? Convert.ToString(Request.Form["FeeCategory"]).Trim() : string.Empty;
            var entities = GetAccountHeaders(AccountName, FeeCategory);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(FeesHeaderViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<FeesHeaderViewModel> GetAccountHeaders(string AccountName, string FeeCategory)
        {
            if (!string.IsNullOrEmpty(AccountName))
            {
                var _context = GetContext();
                if (!string.IsNullOrEmpty(FeeCategory))
                {
                    return _mapper.Map<List<FeesHeaderViewModel>>(_context.FeesHeaders.Where(h => h.accountname == AccountName && h.feecategory == FeeCategory).ToList());
                }
                else
                {
                    return _mapper.Map<List<FeesHeaderViewModel>>(_context.FeesHeaders.Where(h => h.accountname == AccountName).ToList());
                }

            }
            else
            {
                return new List<FeesHeaderViewModel>();
            }
        }

        public IActionResult ReadMonths(string draw, string start, int length)
        {
            // Sort Column Name  
            var sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
            // Sort Column Direction ( asc ,desc)  
            var sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
            // Search Value from (Search box)  
            var searchValue = Request.Form["search[value]"].FirstOrDefault();

            int skip = start != null ? Convert.ToInt32(start) : 0;
            int recordsTotal = 0;

            var AccountName = (!string.IsNullOrEmpty(Request.Form["AccountName"])) ? Convert.ToString(Request.Form["AccountName"]).Trim() : string.Empty;
            var FeeCategory = (!string.IsNullOrEmpty(Request.Form["FeeCategory"])) ? Convert.ToString(Request.Form["FeeCategory"]).Trim() : string.Empty;
            var entities = GetMonths();

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(FeeMonthViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<FeeMonthViewModel> GetMonths()
        {
            var months = new List<FeeMonthViewModel>
            {
                new FeeMonthViewModel() { month = "January", duedate= DateTime.Now.ToString("yyyy/MM/dd"), tick = false, order = 1 },
                new FeeMonthViewModel() { month = "February", duedate = DateTime.Now.ToString("yyyy/MM/dd"), tick = false , order = 2},
                new FeeMonthViewModel() { month = "March", duedate = DateTime.Now.ToString("yyyy/MM/dd"), tick = false, order = 2 },
                new FeeMonthViewModel() { month = "April", duedate = DateTime.Now.ToString("yyyy/MM/dd"), tick = false , order = 4},
                new FeeMonthViewModel() { month = "May", duedate = DateTime.Now.ToString("yyyy/MM/dd"), tick = false , order = 5},
                   new FeeMonthViewModel() { month = "June", duedate= DateTime.Now.ToString("yyyy/MM/dd"), tick = false, order = 6 },
                new FeeMonthViewModel() { month = "July", duedate = DateTime.Now.ToString("yyyy/MM/dd"), tick = false, order = 7 },
                new FeeMonthViewModel() { month = "August", duedate = DateTime.Now.ToString("yyyy/MM/dd"), tick = false, order = 8 },
                new FeeMonthViewModel() { month = "September", duedate = DateTime.Now.ToString("yyyy/MM/dd"), tick = false, order = 9 },
                new FeeMonthViewModel() { month = "October", duedate = DateTime.Now.ToString("yyyy/MM/dd"), tick = false , order = 10},
                   new FeeMonthViewModel() { month = "November", duedate= DateTime.Now.ToString("yyyy/MM/dd"), tick = false, order = 11 },
                new FeeMonthViewModel() { month = "December", duedate = DateTime.Now.ToString("yyyy/MM/dd"), tick = false , order = 12},
            }.OrderBy(a => a.order).ToList();
            return months;
        }

        public IActionResult GetCategoriesByAccount(string Account)
        {
            if (!string.IsNullOrEmpty(Account))
            {
                var _context = GetContext();
                var Categories = _context.FeeCategories.Where(s => s.isactive == true && s.accountname == Account).Select(s =>
                new ValuePairModel
                {
                    Name = s.feecategory,
                    Value = s.feecategory,
                }).ToList();
                if (Categories.Any()) return Json(Categories.DistinctBy(d => d.Name));
            }
            return Json(new List<ValuePairModel>());
        }

        public IActionResult AddFeeHeaders(string Account, string Category, string Header, string Months)
        {
            if (!string.IsNullOrEmpty(Category) && !string.IsNullOrEmpty(Header) && !string.IsNullOrEmpty(Months))
            {
                var _context = GetContext();
                try
                {
                    var months = Months.Split(",");
                    if (months.Any())
                    {
                        foreach (var month in months)
                        {
                            var data = month.Split("|");
                            var fee_header = Header + "_" + data[0];
                            var FeeHeader = new FeesHeaderModel
                            {
                                createdby = GetUsername(),
                                createdon = DateTime.Now,
                                lastupdatedby = GetUsername(),
                                lastupdatedon = DateTime.Now,
                                accountname = Account,
                                feecategory = Category,
                                fee_header = fee_header,
                                month = data[0],
                                duedate = data[3],
                                tick = data[2],
                                isactive = true,
                            };
                            _context.FeesHeaders.Add(FeeHeader);
                            _context.SaveChanges();
                            // particularss 
                            AddFeeParticularColum(fee_header);
                            AddStudetFeeCoulmn(fee_header);
                        }
                        return Json("success");
                    }
                }
                catch (Exception ex)
                {
                    return Json("Error");
                }
            }
            return Json("Validation");
        }

        public IActionResult RemoveFeeHeader(string Header)
        {
            if (!string.IsNullOrEmpty(Header))
            {
                var _context = GetContext();
                var header = _context.FeesHeaders.Where(f => f.fee_header == Header).FirstOrDefault();
                if (header != null)
                {
                    header.isactive = false;
                    header.lastupdatedon = DateTime.Now;
                    header.lastupdatedby = GetUsername();
                    _context.Remove(header);
                    _context.SaveChanges();
                    // particulars
                    RemoveFeeParticularColum(Header);
                    RemoveStudetFeeCoulmn(Header);
                    return Json("success");
                }
                else
                {
                    return Json("notfound");
                }
            }
            return Json("Validation");
        }

        private void AddFeeParticularColum(string Header)
        {
            dBService.AddFeeParticularColum(Header);
        }

        private void AddStudetFeeCoulmn(string Header)
        {
            dBService.AddStudetFeeCoulmn(Header);
        }

        private void RemoveFeeParticularColum(string Header)
        {
            dBService.RemoveFeeParticularColum(Header);
        }

        private void RemoveStudetFeeCoulmn(string Header)
        {
            dBService.RemoveStudetFeeCoulmn(Header);
        }
    }
}
