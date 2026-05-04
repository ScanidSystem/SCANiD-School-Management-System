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
using System;
using System.Collections.Generic;
using System.Linq;

namespace SMS.Controllers
{
    public class AdmissionTypesController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;
        readonly SMSAppDBContext _context;

        public AdmissionTypesController(IConfiguration configuration, IMapper mapper, SMSAppDBContext context)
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
            ViewBag.Masters = _context.AdmissionTypes.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.admissiontype,
                Value = s.admissiontype,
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

            var searchModel = new AdmissionTypeSearchModel
            {
                AdmissionType = (!string.IsNullOrEmpty(Request.Form["AdmissionType"])) ? Convert.ToString(Request.Form["AdmissionType"]).Trim() : string.Empty,
            };
            var entities = GetAdmissionTypes(searchModel);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(AdmissionTypeViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<AdmissionTypeViewModel> GetAdmissionTypes(AdmissionTypeSearchModel searchModel)
        {
            if (searchModel != null && !string.IsNullOrEmpty(searchModel.AdmissionType))
            {
                return _mapper.Map<List<AdmissionTypeViewModel>>(_context.AdmissionTypes.Where(a => a.admissiontype == searchModel.AdmissionType && a.isactive == true).OrderBy(o => o.admissiontype).ToList());
            }
            else
            {
                return _mapper.Map<List<AdmissionTypeViewModel>>(_context.AdmissionTypes.Where(m => m.isactive == true).OrderBy(o => o.admissiontype).ToList());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new AdmissionTypeViewModel());
        }

        [HttpPost]
        public IActionResult Create(AdmissionTypeViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (_context.AdmissionTypes.Where(s => s.isactive == true && s.admissiontype.ToLower() == model.admissiontype.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Admission Type entry with same name already exists";
                    return View(model);
                }
                //model.isactive = true;
                //model.createdon = DateTime.Now;
                //model.lastupdatedon = DateTime.Now;
                //model.createdby = GetUsername();
                //model.lastupdatedby = GetUsername();
                _context.AdmissionTypes.Add(_mapper.Map<AdmissionTypeModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Admission Type entry created successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

        [HttpGet]
        [Route("admissiontypes/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var model = _mapper.Map<AdmissionTypeViewModel>(_context.AdmissionTypes.Where(s => s.id == id).FirstOrDefault());
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(AdmissionTypeViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (_context.AdmissionTypes.Where(s => s.isactive == true && s.id != model.id && s.admissiontype.ToLower() == model.admissiontype.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Admission Type entry with same name already exists";
                    return View(model);
                }
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
               // _context.AdmissionTypes.Update(_mapper.Map<AdmissionTypeModel>(model));
                _context.Entry(_mapper.Map<AdmissionTypeModel>(model)).State=Microsoft.EntityFrameworkCore.EntityState.Modified;
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Admission Type record updated successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }
    }
}
