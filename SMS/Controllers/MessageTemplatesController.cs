using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Semantics;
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
    public class MessageTemplatesController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;
        private readonly SMSAppDBContext _context;

        public MessageTemplatesController(IConfiguration configuration, IMapper mapper,SMSAppDBContext context)
        {
            _configuration = configuration;
            _mapper = mapper;
            _context=context;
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

        private List<MessageTemplateViewModel> GetSetings()
        {
            return _mapper.Map<List<MessageTemplateViewModel>>(_context.MessageTemplates.Where(m => m.isactive == true).OrderByDescending(o => o.lastupdatedon).ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new MessageTemplateViewModel { SmsTypes = GetSMSTypes() });
        }

        [HttpPost]
        public IActionResult Create(MessageTemplateViewModel model)
        {
            if (ModelState.IsValid)
            {
                 
                if (model.isinsms == true)
                {
                    model.insms = "true";
                }
                else
                {
                    model.insms = "false";
                }
                if (model.isoutsms == true)
                {
                    model.outsms = "true";
                }
                else
                {
                    model.outsms = "false";
                }
                if (model.isgenerasms == true)
                {
                    model.general = "true";
                }
                else
                {
                    model.general = "false";
                }
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.MessageTemplates.Add(_mapper.Map<MessageTemplateModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Message Template entry created successfully";
                return RedirectToAction("all");
            }
            model.SmsTypes = GetSMSTypes();
            return View(model);
        }

        [HttpGet]
        [Route("messagetemplates/edit/{id}")]
        public IActionResult Edit(int id)
        {
             
            var model = _mapper.Map<MessageTemplateViewModel>(_context.MessageTemplates.Where(s => s.id == id).FirstOrDefault());
            if (model != null)
            {
                model.SmsTypes = GetSMSTypes();
                if (model.insms == "true")
                {
                    model.isinsms = true;
                }
                else
                {
                    model.isinsms = false;
                }
                if (model.outsms == "true")
                {
                    model.isoutsms = true;
                }
                else
                {
                    model.isoutsms = false;
                }
                if (model.general == "true")
                {
                    model.isgenerasms = true;
                }
                else
                {
                    model.isgenerasms = false;
                }
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(MessageTemplateViewModel model)
        {
            ModelState.Remove("outsms");
            ModelState.Remove("insms");
            ModelState.Remove("general");
            if (ModelState.IsValid)
            {
                 
                if (model.isinsms == true)
                {
                    model.insms = "true";
                }
                else
                {
                    model.insms = "false";
                }
                if (model.isoutsms == true)
                {
                    model.outsms = "true";
                }
                else
                {
                    model.outsms = "false";
                }
                if (model.isgenerasms == true)
                {
                    model.general = "true";
                }
                else
                {
                    model.general = "false";
                }
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.MessageTemplates.Update(_mapper.Map<MessageTemplateModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Message Template record updated successfully";
                return RedirectToAction("all");
            }
            model.SmsTypes = GetSMSTypes();
            return View(model);
        }


        private List<ValuePairModel> GetSMSTypes()
        {
            return new List<ValuePairModel>
            {
                new ValuePairModel{ Name = SMS_Type_Lookup.Student, Value = SMS_Type_Lookup.Student },
                new ValuePairModel{ Name = SMS_Type_Lookup.Other, Value = SMS_Type_Lookup.Other },
            };
        }
    }
}
