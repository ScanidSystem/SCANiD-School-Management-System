using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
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
            return View(new OrganizationViewModel());
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public IActionResult Create(OrganizationViewModel model)
        {
            if (ModelState.IsValid)
            {
                
               var nextId = (_context.organizationMaster.Max(x => (int?)x.Id) ?? 0) + 1; // get the number of existing records
                model.Code = model.Code +string.Format("D5")+ nextId; // appending the count+1 to ensure uniqueness
                model.isactive = true;
                model.createdby = GetUsername();
                model.createdon = DateTime.Now;
                _context.organizationMaster.Add(_mapper.Map<OrganizationMasterModel>(model));
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));

            }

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
                return _mapper.Map<List<OrganizationViewModel>>(_context.organizationMaster.Where(a => a.Name == searchModel.NameSearch && a.isactive == true).OrderByDescending(o => o.Name).ToList());
            }
            else
            {
              return _mapper.Map<List<OrganizationViewModel>>(_context.organizationMaster.Where(m => m.isactive == true).OrderByDescending(o => o.Name).ToList());
            }
        }

    }
}
