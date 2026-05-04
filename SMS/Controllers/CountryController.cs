using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SMS.EF;
using SMS.Helpers;
using SMS.Models.Database.Masters;
using SMS.Models.ViewModels.Masters;
using System.Data.Entity;
using System.Threading.Tasks;

namespace SMS.Controllers
{
    public class CountryController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;
  
        public CountryController(IConfiguration configuration, IMapper mapper, SMSAppDBContext context)
        {
            _configuration = configuration;
            _mapper = mapper;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CountryViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CountryViewModel model)
        {
            if ( _context.countries.Where(s => s.isactive == true && s.CountryCode == model.CountryCode).FirstOrDefault() != null)
            {
                    ViewBag.ErrorMessage = "Country entry with same name already exists";
                    return View(model);
            }
            
            if (ModelState.IsValid)
            {
                _context.countries.Add(_mapper.Map<CountryModel>(model));
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (id > 0)
            {
                var query = _context.countries.Where(x => x.Id == id && x.isactive == true).FirstOrDefault();
                return View(_mapper.Map<CountryViewModel>(query));
            }
            return View(new CountryViewModel());
        }

        [HttpPost]
        public IActionResult Edit(CountryViewModel model)
        {
            
            if (ModelState.IsValid)
            {
                if (model != null)
                {
                    model.lastupdatedby = HttpContext.Session.GetString("UserName");
                    model.lastupdatedon = DateTime.Now;
                    _context.countries.Update(_mapper.Map<CountryModel>(model));
                    _context.SaveChanges();
                }
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpPost]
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

            string q = (!string.IsNullOrEmpty(Request.Form["Country"])) ? Convert.ToString(Request.Form["Country"]).Trim() : string.Empty;
        
            var entities = GeCountry(q);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(AcademicYearViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<CountryViewModel> GeCountry(string q)
        {
            if (q != null && !string.IsNullOrEmpty(q))
            {
                return _mapper.Map<List<CountryViewModel>>(_context.countries.Where(x => x.isactive == true && (string.IsNullOrEmpty(q) || (x.CountryName != null && x.CountryName.Contains(q)))));
            }
            else
            {
                return _mapper.Map<List<CountryViewModel>>(_context.countries.Where(x => x.isactive == true).ToList());
            }
        }
    }
}
