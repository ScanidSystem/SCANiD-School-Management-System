using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SMS.EF;
using SMS.Models.Database.Notifications;
using SMS.Models.Lookups;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Notifications;
using Microsoft.Extensions.Configuration;
using System.Linq;
using System;
using System.Collections.Generic;

namespace SMS.Controllers
{
    public class WhatsappSettingsController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;
        private readonly SMSAppDBContext _context;
        public WhatsappSettingsController(IConfiguration configuration, IMapper mapper,SMSAppDBContext context)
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

            var entities = GetSetings();

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(WhatsappSettingViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<WhatsappSettingViewModel> GetSetings()
        {
            
            return _mapper.Map<List<WhatsappSettingViewModel>>(_context.WhatsappSettings.Where(m => m.isactive == true).OrderBy(o => o.lastupdatedon).ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            var model = new WhatsappSettingViewModel();
            model.whatsappproviders = GetWhatsappProviders();
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(WhatsappSettingViewModel model)
        {
            if (ModelState.IsValid)
            {
                
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.WhatsappSettings.Add(_mapper.Map<WhatsappSettingModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Whatsapp Settings entry created successfully";
                return RedirectToAction("all");
            }
            model.whatsappproviders = GetWhatsappProviders();
            return View(model);
        }

        [HttpGet]
        [Route("whatsappsettings/edit/{id}")]
        public IActionResult Edit(int id)
        {
            
            var model = _mapper.Map<WhatsappSettingViewModel>(_context.WhatsappSettings.Where(s => s.id == id).FirstOrDefault());
            if (model != null)
            {
                model.whatsappproviders = GetWhatsappProviders();
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(WhatsappSettingViewModel model)
        {
            if (ModelState.IsValid)
            {
                
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.WhatsappSettings.Update(_mapper.Map<WhatsappSettingModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Whatsapp Settings record updated successfully";
                return RedirectToAction("all");
            }
            model.whatsappproviders = GetWhatsappProviders();
            return View(model);
        }

        private List<ValuePairModel> GetWhatsappProviders()
        {
            return new List<ValuePairModel>
            {
                new ValuePairModel{ Name = Whatsapp_Provider_Lookup.Telebu, Value = Whatsapp_Provider_Lookup.Telebu },
            };
        }
    }
}
