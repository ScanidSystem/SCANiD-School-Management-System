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
    public class SectionsController : BaseController
    {
        public readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public SectionsController(IConfiguration configuration, IMapper mapper, SMSAppDBContext context)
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
            ViewBag.Masters = _context.Sections.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.sectionname,
                Value = s.sectionname,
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

            var searchModel = new SectionSearchModel
            {
                Section = (!string.IsNullOrEmpty(Request.Form["Section"])) ? Convert.ToString(Request.Form["Section"]).Trim() : string.Empty,
            };
            var entities = GetSections(searchModel);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(SectionViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<SectionViewModel> GetSections(SectionSearchModel searchModel)
        {
            if (searchModel != null && !string.IsNullOrEmpty(searchModel.Section))
            {
                return _mapper.Map<List<SectionViewModel>>(_context.Sections.Where(a => a.sectionname == searchModel.Section && a.isactive == true).OrderBy(o => o.sectionname).ToList());
            }
            else
            {
                return _mapper.Map<List<SectionViewModel>>(_context.Sections.Where(m => m.isactive == true).OrderBy(o => o.sectionname).ToList());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new SectionViewModel());
        }

        [HttpPost]
        public IActionResult Create(SectionViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (_context.Sections.Where(s => s.isactive == true && s.sectionname.ToLower() == model.sectionname.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Section with same name already exists";
                    return View(model);
                }
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.Sections.Add(_mapper.Map<SectionModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "New Section created successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

        [HttpGet]
        [Route("sections/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var model = _mapper.Map<SectionViewModel>(_context.Sections.Where(s => s.id == id).FirstOrDefault());
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(SectionViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (_context.Sections.Where(s => s.isactive == true && s.id != model.id && s.sectionname.ToLower() == model.sectionname.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Section with same name already exists";
                    return View(model);
                }
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.Sections.Update(_mapper.Map<SectionModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Section record updated successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

    }
}
