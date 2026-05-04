using AutoMapper;
using Microsoft.AspNetCore.Mvc;
<<<<<<< HEAD
using Microsoft.Extensions.Configuration;
=======
using Microsoft.AspNetCore.Mvc.Rendering;
>>>>>>> 54f603a8ba0f036f147877ed838b31cdefe783f8
using SMS.EF;
using SMS.Models.Database.Masters;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Masters;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SMS.Controllers
{
    public class OrganizationMasterController : BaseController
    {
        private readonly SMSAppDBContext _context;
        private readonly IMapper _mapper;
        readonly IConfiguration _configuration;
        public OrganizationMasterController(IMapper mapper, IConfiguration configuration,SMSAppDBContext context)
        {
            _context = context;
            this._mapper = mapper;
            _configuration = configuration;
        }


        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.country = new SelectList(_context.countries.Where(x => x.isactive == true).ToList(), "Id", "CountryName");
            ViewBag.State = new SelectList(_context.States.Where(x => x.isactive == true), "id", "state");
            ViewBag.city = new SelectList(Enumerable.Empty<dynamic>(), "Id", "Name");
            return View(new OrganizationViewModel());
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Create(OrganizationViewModel model)
        {
            if (ModelState.IsValid)
            {
                
               var nextId = (_context.organizationMaster.Max(x => (int?)x.Id) ?? 0) + 1; // get the number of existing records
                model.Code = model.Code +string.Format("D5")+ nextId; // appending the count+1 to ensure uniqueness
                _context.organizationMaster.Add(_mapper.Map<OrganizationMasterModel>(model));
               await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));

            }
            ViewBag.country = new SelectList(_context.countries.Where(x => x.isactive == true).ToList(), "Id", "CountryName");
            ViewBag.State = new SelectList(_context.States.Where(x => x.isactive == true), "id", "state");
            ViewBag.city = new SelectList(Enumerable.Empty<dynamic>(), "Id", "Name");
            return View();
        }


        public IActionResult Read(string draw, string start, int length)
        {
          
            //Sort Column Name
           var sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
            // Sort Column Direction ( asc ,desc)  
            var sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
            // Search Value from (Search box)  
            var searchValue = Request.Form["search[value]"].FirstOrDefault();

            int skip = start != null ? Convert.ToInt32(start) : 0;
            int recordsTotal = 0;

            var searchModel = new OrganizationSearchViewModel
            {
                NameSearch = (!string.IsNullOrEmpty(Request.Form["Name"])) ? Convert.ToString(Request.Form["Name"]).Trim() : string.Empty,
            };
            var entities = GetOrganizationViewModels(searchModel);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(OrganizationViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

          
            return Json(new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = data });
           
        }
        
        private List<OrganizationViewModel> GetOrganizationViewModels(OrganizationSearchViewModel searchModel)
        {
            
            if (searchModel != null && !string.IsNullOrEmpty(searchModel.NameSearch))
            {
                return _mapper.Map<List<OrganizationViewModel>>(_context.organizationMaster.Where(a => a.Name == searchModel.NameSearch && a.isactive == true).OrderByDescending(o => o.Id).ToList());
            }
            else
            {
              return _mapper.Map<List<OrganizationViewModel>>(_context.organizationMaster.Where(m => m.isactive == true).OrderByDescending(o => o.Id).ToList());
            }
        }


        [HttpGet]
        public IActionResult Edit(int Id)
        {
            if (Id > 0)
            {
                var query =_mapper.Map< OrganizationViewModel>(_context.organizationMaster.Where(x => x.isactive == true && x.Id == Id).FirstOrDefault());
                ViewBag.country = new SelectList(_context.countries.Where(x => x.isactive == true).ToList(), "Id", "CountryName",query?.CountryId);
                ViewBag.State = new SelectList(_context.States.Where(x => x.isactive == true), "id", "state");
                //ViewBag.city = new SelectList(Enumerable.Empty<dynamic>(), "Id", "Name", query?.CityId);
                ViewBag.city = new SelectList(_context.cityModels.Where(x => x.isactive == true), "Id", "CityName");
                return View(query);
            }
            ModelState.AddModelError("Not found", "Not Found");
            return View();
        }

        public async Task<IActionResult> Edit(OrganizationViewModel model)
        {
            if (ModelState.IsValid)
            {
                _context.organizationMaster.Update(_mapper.Map<OrganizationMasterModel>(model));
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.State = new SelectList(_context.States.Where(x => x.isactive == true), "id", "state");
            return View(model);
        }
    }
}
