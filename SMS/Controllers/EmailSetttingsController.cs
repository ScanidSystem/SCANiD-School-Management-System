using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SMS.EF;
using SMS.Models.Database.Notifications;
using SMS.Models.ViewModels.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace SMS.Controllers
{
    public class EmailSettingsController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public EmailSettingsController(IConfiguration configuration, IMapper mapper,SMSAppDBContext context)
        {
            _context = context;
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

            var entities = GetSetings();

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(SmsSettingsViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<EmailSettingsViewModel> GetSetings()
        {
            return _mapper.Map<List<EmailSettingsViewModel>>(_context.EmailSettings.Where(m => m.isactive == true).OrderBy(o => o.lastupdatedon).ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new EmailSettingsViewModel());
        }

        [HttpPost]
        public IActionResult Create(EmailSettingsViewModel model)
        {
            if (ModelState.IsValid)
            {
               
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.EmailSettings.Add(_mapper.Map<EmailSettingsModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Email Settings entry created successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

        [HttpGet]
        [Route("emailsettings/edit/{id}")]
        public IActionResult Edit(int id)
        {
           
            var model = _mapper.Map<EmailSettingsViewModel>(_context.EmailSettings.Where(s => s.id == id).FirstOrDefault());
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(EmailSettingsViewModel model)
        {
            if (ModelState.IsValid)
            {
               
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.EmailSettings.Update(_mapper.Map<EmailSettingsModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Email Settings record updated successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }
    }
}
