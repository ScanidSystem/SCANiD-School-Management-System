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
    public class FreeshipTypesController : BaseController
    {
        private readonly SMSAppDBContext _context;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;

        public FreeshipTypesController(IConfiguration configuration, IMapper mapper, SMSAppDBContext context)
        {
            this._configuration = configuration;
            this._mapper = mapper;
            this._context = context;
        }

        public IActionResult All()
        {
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            ViewBag.Masters = _context.FreeshipTypes.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.freeshiptype,
                Value = s.freeshiptype,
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

            var searchModel = new FreeshipTypeSearchModel
            {
                FreeshipType = (!string.IsNullOrEmpty(Request.Form["FreeshipType"])) ? Convert.ToString(Request.Form["FreeshipType"]).Trim() : string.Empty,
            };
            var entities = GetFreeshipTypes(searchModel);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(FreeshipTypeViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<FreeshipTypeViewModel> GetFreeshipTypes(FreeshipTypeSearchModel searchModel)
        {
            
            if (searchModel != null && !string.IsNullOrEmpty(searchModel.FreeshipType))
            {
                return _mapper.Map<List<FreeshipTypeViewModel>>(_context.FreeshipTypes.Where(a => a.freeshiptype == searchModel.FreeshipType && a.isactive == true).OrderBy(o => o.freeshiptype).ToList());
            }
            else
            {
                return _mapper.Map<List<FreeshipTypeViewModel>>(_context.FreeshipTypes.Where(m => m.isactive == true).OrderBy(o => o.freeshiptype).ToList());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new FreeshipTypeViewModel());
        }

        [HttpPost]
        public IActionResult Create(FreeshipTypeViewModel model)
        {
            if (ModelState.IsValid)
            {
                
                if (_context.FreeshipTypes.Where(s => s.isactive == true && s.freeshiptype.ToLower() == model.freeshiptype.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Freeship Type entry with same name already exists";
                    return View(model);
                }
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.FreeshipTypes.Add(_mapper.Map<FreeshipTypeModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Freeship Type entry created successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

        [HttpGet]
        [Route("freeshiptypes/edit/{id}")]
        public IActionResult Edit(int id)
        {
            
            var model = _mapper.Map<FreeshipTypeViewModel>(_context.FreeshipTypes.Where(s => s.id == id).FirstOrDefault());
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(FreeshipTypeViewModel model)
        {
            if (ModelState.IsValid)
            {
                
                if (_context.FreeshipTypes.Where(s => s.isactive == true && s.id != model.id && s.freeshiptype.ToLower() == model.freeshiptype.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Freeship Type entry with same name already exists";
                    return View(model);
                }
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.FreeshipTypes.Update(_mapper.Map<FreeshipTypeModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Freeship Type record updated successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }
    }
}
