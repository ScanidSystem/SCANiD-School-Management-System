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
                CountryModel country = new CountryModel();
                country.CountryName = model.CountryName;
                country.CountryCode = model.CountryCode;
                country.createdby = GetUsername();
                country.isactive = true;
                country.createdon = DateTime.Now;
                _context.countries.Add(country);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var _context = GetContext();
            var query = _context.countries.Where(x=>x.Id==id).FirstOrDefault();
            //var query = _context.countries.Select(q => new
            //CountryViewModel
            //{
            //    Id = q.Id,
            //    CountryName = q.CountryName,
            //    CountryCode = q.CountryCode,
            //});.Where(x => x.Id == id).FirstOrDefault();


            return View(query);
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
