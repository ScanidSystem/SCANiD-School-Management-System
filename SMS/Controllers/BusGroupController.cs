using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SMS.EF;
using SMS.Models.Database.Bus;
using SMS.Models.Database.Masters;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Bus;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;
using System.Collections.Generic;
using System.Linq;

namespace SMS.Controllers
{
    public class BusGroupController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public BusGroupController(IConfiguration configuration, IMapper mapper,SMSAppDBContext context)
        {
            _configuration = configuration;
            _mapper = mapper;
            _context = context;
        }

        public IActionResult All()
        {
            
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            ViewBag.Masters = _context.BusGroups.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.busgroupname,
                Value = s.busgroupname,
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


            var busgroup = (!string.IsNullOrEmpty(Request.Form["Standard"])) ? Convert.ToString(Request.Form["Standard"]).Trim() : string.Empty;
            var entities = GetBusGroups(busgroup);
            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(BusGroupViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<BusGroupViewModel> GetBusGroups(string busgroup)
        {
           
            if (!string.IsNullOrEmpty(busgroup))
            {
                return _mapper.Map<List<BusGroupViewModel>>(_context.BusGroups.Where(a => a.busgroupname == busgroup && a.isactive == true).OrderBy(o => o.busgroupname).ToList());
            }
            else
            {
               return _context.BusGroups.Select(x =>
                new BusGroupViewModel
                {   
                    id=x.id,
                    busgroupname = x.busgroupname ,
                    description = x.description,
                    isactive = x.isactive,
                    
                }
                ).Where(x => x.isactive == true).ToList();
             
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new BusGroupViewModel());
        }

        [HttpPost]
        public IActionResult Create(BusGroupViewModel model)
        {
            if (ModelState.IsValid)
            {
              
                if (_context.BusGroups.Where(s => s.isactive == true && s.busgroupname.ToLower() == model.busgroupname.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Bus Group with same name already exists";
                    return View(model);
                }
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.createdby= GetUsername();
                _context.BusGroups.Add(_mapper.Map<BusGroupModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "New Bus Group created successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

        [HttpGet]
        [Route("busgroup/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var model= _mapper.Map<BusGroupViewModel>(_context.BusGroups.Where(x=>x.id==id).FirstOrDefault());
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(BusGroupViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (_context.BusGroups.Where(s => s.isactive == true && s.id != model.id && s.busgroupname.ToLower() == model.busgroupname.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Bus Group with same name already exists";
                    return View(model);
                }
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.BusGroups.Update(_mapper.Map<BusGroupModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Bus Group record updated successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }
    }
}
