using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SMS.EF;
using SMS.Helpers;
using SMS.Models.Database.Masters;
using SMS.Models.ViewModels.Masters;

namespace SMS.Controllers
{
    public class CountryController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;
  
        public CountryController(IConfiguration configuration, IMapper mapper)
        {
            _configuration = configuration;
            _mapper = mapper;
        }

        public IActionResult Index()
        {
            var _context = GetContext();
            var lst= _context.countries.Where(x=>x.isactive==true).ToList();
            return View(lst);
        }

        [HttpGet]
        public IActionResult Create()
        {
            //var _context = GetContext();
            return View(new CountryViewModel());
        }

        [HttpPost]
        public IActionResult Create(CountryViewModel model)
        {
            var _context = GetContext();
            if (ModelState.IsValid)
            {  
                model.isactive = true;
                model.createdby = HttpContext.Session.GetString("UserName");
                model.createdon = DateTime.Now;
                model.lastupdatedby = HttpContext.Session.GetString("UserName");
                model.lastupdatedon = DateTime.Now;
                _context.countries.Add(_mapper.Map<CountryModel>(model));
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var _context = GetContext();
            var data = _context.countries.FirstOrDefault(x => x.Id == id);
            return View(_mapper.Map<CountryViewModel>(data));
        }

        [HttpPost]
        public IActionResult Edit(CountryViewModel model)
        {
            var _context = GetContext();
            if (ModelState.IsValid)
            {
                var data = _context.countries.FirstOrDefault(x => x.Id == model.Id);
                if (data != null)
                {
                    data.CountryName = model.CountryName;
                    data.CountryCode = model.CountryCode;
                    data.lastupdatedby = HttpContext.Session.GetString("UserName");
                    data.lastupdatedon = DateTime.Now;
                    _context.SaveChanges();
                }
                return RedirectToAction("Index");
            }
            return View();
        }
    }
}
