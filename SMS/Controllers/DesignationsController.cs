using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SMS.EF;
using SMS.Models.Database.Masters;
using SMS.Models.Database.Staff;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;
using SMS.Models.ViewModels.Staff;

namespace SMS.Controllers
{
    public class DesignationsController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public DesignationsController(IConfiguration configuration, IMapper mapper)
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

            var entities = GetDesignations();

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(DesignationViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<DesignationViewModel> GetDesignations()
        {
            var _context = GetContext();
            return _mapper.Map<List<DesignationViewModel>>(_context.Designations.Where(m => m.isactive == true).OrderBy(o => o.desig).ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new DesignationViewModel());
        }

        [HttpPost]
        public IActionResult Create(DesignationViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.Designations.Where(s => s.isactive == true && s.desig.ToLower() == model.desig.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Designation entry with same name already exists";
                    return View(model);
                }
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.Designations.Add(_mapper.Map<DesignationModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Designation entry created successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

        [HttpGet]
        [Route("designations/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var _context = GetContext();
            var model = _mapper.Map<DesignationViewModel>(_context.Designations.Where(s => s.id == id).FirstOrDefault());
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(DesignationViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.Designations.Where(s => s.isactive == true && s.id != model.id && s.desig.ToLower() == model.desig.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Designation entry with same name already exists";
                    return View(model);
                }
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.Designations.Update(_mapper.Map<DesignationModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Designation record updated successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }
    }
}
