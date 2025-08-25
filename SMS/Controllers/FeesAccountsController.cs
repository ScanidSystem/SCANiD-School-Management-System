using AutoMapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMS.EF;
using SMS.Models.Database.Masters;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;

namespace SMS.Controllers
{
    public class FeesAccountsController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public FeesAccountsController(IConfiguration configuration, IMapper mapper)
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
            ViewBag.Masters = _context.FeesAccounts.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.accountname,
                Value = s.accountname,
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

            var searchModel = new FeesSearchModel
            {
                Account = (!string.IsNullOrEmpty(Request.Form["Account"])) ? Convert.ToString(Request.Form["Account"]).Trim() : string.Empty,
            };
            var entities = GetAccounts(searchModel);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(FeesAccountViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<FeesAccountViewModel> GetAccounts(FeesSearchModel searchModel)
        {
            var _context = GetContext();
            if (searchModel != null && !string.IsNullOrEmpty(searchModel.Account))
            {
                return _mapper.Map<List<FeesAccountViewModel>>(_context.FeesAccounts.Where(a => a.accountname == searchModel.Account && a.isactive == true).OrderBy(o => o.accountname).ToList());
            }
            else
            {
                return _mapper.Map<List<FeesAccountViewModel>>(_context.FeesAccounts.Where(m => m.isactive == true).OrderBy(o => o.accountname).ToList());
            }
        }

        [HttpPost]
        public IActionResult GetFeesAccounts()
        {
            var _context = GetContext();
            var accounts = _mapper.Map<List<FeesAccountViewModel>>(_context.FeesAccounts.Where(m => m.isactive == true).OrderBy(o => o.accountname).ToList());
            return Json(accounts);
        }

        [HttpPost]
        public IActionResult SetFeesAccount(string FeesAccount)
        {
            HttpContext.Session.SetString("Session_Fees_Account", FeesAccount);
            return Json("success");
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new FeesAccountViewModel() {});
        }

        [HttpPost]
        public IActionResult Create(FeesAccountViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.FeesAccounts.Where(s => s.isactive == true && s.accountname.ToLower() == model.accountname.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Account with same name already exists";
                    return View(model);
                }
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.FeesAccounts.Add(_mapper.Map<FeesAccountModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "New Account created successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

        [HttpGet]
        [Route("feesaccounts/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var _context = GetContext();
            var model = _mapper.Map<FeesAccountViewModel>(_context.FeesAccounts.Where(s => s.id == id).FirstOrDefault());
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(FeesAccountViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.FeesAccounts.Where(s => s.isactive == true && s.id != model.id && s.accountname.ToLower() == model.accountname.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Account with same name already exists";
                    return View(model);
                }
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.FeesAccounts.Update(_mapper.Map<FeesAccountModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Account record updated successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

    }
}
