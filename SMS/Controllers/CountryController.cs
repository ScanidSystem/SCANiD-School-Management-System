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
            if (ModelState.IsValid)
            {
                model.createdby = GetUsername();
                model.isactive = true;
                model.createdon = DateTime.Now;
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
    }
}
