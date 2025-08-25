using AutoMapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SMS.EF;
using SMS.Models.Database.Masters;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;

namespace SMS.Controllers
{
    public class StandardFeesController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public StandardFeesController(SMSAppDBContext context, IConfiguration configuration, IMapper mapper)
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
            ViewBag.Masters = GetFeesAccounts();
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

            var searchModel = new FeesSearchModel
            {
                Account = (!string.IsNullOrEmpty(Request.Form["Account"])) ? Convert.ToString(Request.Form["Account"]).Trim() : string.Empty,
            };
            var entities = GetAccounts(searchModel);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(FeesStandardViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<FeesStandardViewModel> GetAccounts(FeesSearchModel searchModel)
        {
            var _context = GetContext();
            if (searchModel != null && !string.IsNullOrEmpty(searchModel.Account))
            {
                return _mapper.Map<List<FeesStandardViewModel>>(_context.FeesStandards.Where(a => a.accountname == searchModel.Account && a.isactive == true).OrderBy(o => o.accountname).ToList());
            }
            else
            {
                return _mapper.Map<List<FeesStandardViewModel>>(_context.FeesStandards.Where(m => m.isactive == true).OrderBy(o => o.accountname).ToList());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new FeesStandardViewModel() { standards = GetStandards(), feesaccounts = GetFeesAccounts() });
        }

        [HttpPost]
        public IActionResult Create(FeesStandardViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.FeesStandards.Where(s => s.isactive == true && s.accountname.ToLower() == model.accountname.ToLower() && s.std == model.std).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Standard Fees with same account and standard already exists";
                    model.standards = GetStandards();
                    model.feesaccounts = GetFeesAccounts();
                    return View(model);
                }
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.FeesStandards.Add(_mapper.Map<FeesStandardModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "New Standard Fees created successfully";
                return RedirectToAction("all");
            }
            model.standards = GetStandards();
            model.feesaccounts = GetFeesAccounts();
            return View(model);
        }

        [HttpGet]
        [Route("standardfees/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var _context = GetContext();
            var model = _mapper.Map<FeesStandardViewModel>(_context.FeesStandards.Where(s => s.id == id).FirstOrDefault());
            model.standards = GetStandards();
            model.feesaccounts = GetFeesAccounts();
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(FeesStandardViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.FeesStandards.Where(s => s.isactive == true && s.id != model.id && s.accountname.ToLower() == model.accountname.ToLower() && s.std == model.std).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Standard Fees with same account and standard already exists";
                    model.standards = GetStandards();
                    model.feesaccounts = GetFeesAccounts();
                    return View(model);
                }
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.FeesStandards.Update(_mapper.Map<FeesStandardModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Standard Fees record updated successfully";
                return RedirectToAction("all");
            }
            model.standards = GetStandards();
            model.feesaccounts = GetFeesAccounts();
            return View(model);
        }

        private List<ValuePairModel> GetStandards()
        {
            var _context = GetContext();
            return _context.Standards.Where(s => s.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).OrderBy(a => a.Name).ToList();
        }

        private List<ValuePairModel> GetFeesAccounts()
        {
            var _context = GetContext();
            return _context.FeesAccounts.Where(s => s.isactive == true && s.accountname == GetFeesAccount()).Select(s => new ValuePairModel
            {
                Name = s.accountname,
                Value = s.accountname,
            }).OrderBy(a => a.Name).ToList();
        }
    }
}
