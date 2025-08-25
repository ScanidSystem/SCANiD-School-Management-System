using AutoMapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Mvc;
using SMS.EF;
using SMS.Models.Database.Masters;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;

namespace SMS.Controllers
{
    public class HousesController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public HousesController(IConfiguration configuration, IMapper mapper)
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
            ViewBag.Masters = _context.Houses.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.house,
                Value = s.house,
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

            var searchModel = new HouseSearchModel
            {
                House = (!string.IsNullOrEmpty(Request.Form["House"])) ? Convert.ToString(Request.Form["House"]).Trim() : string.Empty,
            };
            var entities = GetHouses(searchModel);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(HouseViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<HouseViewModel> GetHouses(HouseSearchModel searchModel)
        {
            var _context = GetContext();
            if (searchModel != null && !string.IsNullOrEmpty(searchModel.House))
            {
                return _mapper.Map<List<HouseViewModel>>(_context.Houses.Where(a => a.house == searchModel.House && a.isactive == true).OrderBy(o => o.house).ToList());
            }
            else
            {
                return _mapper.Map<List<HouseViewModel>>(_context.Houses.Where(m => m.isactive == true).OrderBy(o => o.house).ToList());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new HouseViewModel());
        }

        [HttpPost]
        public IActionResult Create(HouseViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.Houses.Where(s => s.isactive == true && s.house.ToLower() == model.house.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "House with same name already exists";
                    return View(model);
                }
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.Houses.Add(_mapper.Map<HouseModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "New House created successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

        [HttpGet]
        [Route("houses/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var _context = GetContext();
            var model = _mapper.Map<HouseViewModel>(_context.Houses.Where(s => s.id == id).FirstOrDefault());
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(HouseViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.Houses.Where(s => s.isactive == true && s.id != model.id && s.house.ToLower() == model.house.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "House with same name already exists";
                    return View(model);
                }
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.Houses.Update(_mapper.Map<HouseModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "House record updated successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }
    }
}
