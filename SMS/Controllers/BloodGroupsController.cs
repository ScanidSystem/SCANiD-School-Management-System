using AutoMapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SMS.EF;
using SMS.Models.Database.Masters;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;

namespace SMS.Controllers
{
    public class BloodGroupsController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public BloodGroupsController(IConfiguration configuration, IMapper mapper, SMSAppDBContext context)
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

            ViewBag.Masters = _context.BloodGroups.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.bloodgrp,
                Value = s.bloodgrp,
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

            var searchModel = new BloodGroupSearchModel
            {
                BloodGroup = (!string.IsNullOrEmpty(Request.Form["BloodGroup"])) ? Convert.ToString(Request.Form["BloodGroup"]).Trim() : string.Empty,
            };
            var entities = GetBloodGroups(searchModel);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(BloodGroupViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<BloodGroupViewModel> GetBloodGroups(BloodGroupSearchModel searchModel)
        {
            
            if (searchModel != null && !string.IsNullOrEmpty(searchModel.BloodGroup))
            {
                return _mapper.Map<List<BloodGroupViewModel>>(_context.BloodGroups.Where(a => a.bloodgrp == searchModel.BloodGroup && a.isactive == true ).OrderBy(o => o.bloodgrp).ToList());
            }
            else
            {
                return _mapper.Map<List<BloodGroupViewModel>>(_context.BloodGroups.Where(m => m.isactive == true).OrderBy(o => o.bloodgrp).ToList());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new BloodGroupViewModel());
        }

        [HttpPost]
        public IActionResult Create(BloodGroupViewModel model)
        {
            if (ModelState.IsValid)
            {
                
                if (_context.BloodGroups.Where(s => s.isactive == true && s.bloodgrp.ToLower() == model.bloodgrp.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Bloodgroup entry with same name already exists";
                    return View(model);
                }
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.BloodGroups.Add(_mapper.Map<BloodGroupModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "New Bloodgroup entry created successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

        [HttpGet]
        [Route("bloodgroups/edit/{id}")]
        public IActionResult Edit(int id)
        {
            
            var model = _mapper.Map<BloodGroupViewModel>(_context.BloodGroups.Where(s => s.id == id).FirstOrDefault());
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(BloodGroupViewModel model)
        {
            if (ModelState.IsValid)
            {
                
                if (_context.BloodGroups.Where(s => s.isactive == true && s.id != model.id && s.bloodgrp.ToLower() == model.bloodgrp.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Bloodgroup entry with same name already exists";
                    return View(model);
                }
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.BloodGroups.Update(_mapper.Map<BloodGroupModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Bloodgroup record updated successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }
    }
}
