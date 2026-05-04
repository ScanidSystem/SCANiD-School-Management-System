using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SMS.EF;
using SMS.Models.Database.Bus;
using SMS.Models.ViewModels.Bus;
using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SMS.Controllers
{
    public class BusNumberController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public BusNumberController(IConfiguration configuration, IMapper mapper,SMSAppDBContext context)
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
            ViewBag.Masters = _context.BusNumbers.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.busnumber,
                Value = s.busnumber,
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

            var busnumber = (!string.IsNullOrEmpty(Request.Form["Standard"])) ? Convert.ToString(Request.Form["Standard"]).Trim() : string.Empty;
            var entities = GetBusNumbers(busnumber);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(BusNumberViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<BusNumberViewModel> GetBusNumbers(string busnumber)
        {
            if (!string.IsNullOrEmpty(busnumber))
            {
                return _mapper.Map<List<BusNumberViewModel>>(_context.BusNumbers.Where(a => a.busnumber == busnumber && a.isactive == true).OrderBy(o => o.busnumber).ToList());
            }
            else
            {
                return _mapper.Map<List<BusNumberViewModel>>(_context.BusNumbers.Where(m => m.isactive == true).OrderBy(o => o.busnumber).ToList());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new BusNumberViewModel());
        }

        [HttpPost]
        public IActionResult Create(BusNumberViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (_context.BusNumbers.Where(s => s.isactive == true && s.busnumber.ToLower() == model.busnumber.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Bus Number already exists";
                    return View(model);
                }
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.BusNumbers.Add(_mapper.Map<BusNumberModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "New Bus Number created successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

        [HttpGet]
        [Route("busnumber/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var model = _mapper.Map<BusNumberViewModel>(_context.BusNumbers.Where(s => s.id == id).FirstOrDefault());
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(BusNumberViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (_context.BusNumbers.Where(s => s.isactive == true && s.id != model.id && s.busnumber.ToLower() == model.busnumber.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Bus Number already exists";
                    return View(model);
                }
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.BusNumbers.Update(_mapper.Map<BusNumberModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Bus Number record updated successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }
    }
}
