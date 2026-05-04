using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using SMS.EF;
using SMS.Models.Database.Exams;
using SMS.Models.Database.Masters;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Exams;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks.Dataflow;

namespace SMS.Controllers
{
    public class ClassTeachersController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public ClassTeachersController(IConfiguration configuration, IMapper mapper,SMSAppDBContext context)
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
            ViewBag.Standards = GetStandards();
            ViewBag.Divisions = GetDivisions();
            return View();
        }

        private List<ValuePairModel> GetStandards()
        {
            return _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).OrderBy(a => a.Name).ToList();
        }

        private List<ValuePairModel> GetDivisions()
        {
            return _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).OrderBy(a => a.Name).ToList();
        }

        private List<ValuePairModel> GetTeachers()
        {
           
            return _context.Staffs.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.fname + " - " + s.empcode,
                Value = s.fname??string.Empty,
            }).OrderBy(a => a.Name).ToList();
        }

        private List<ValuePairModel> GetDisignations()
        {
           
            return new List<ValuePairModel>
            {
                new ValuePairModel{ Name = "Class Teacher", Value = "Class Teacher" }
            };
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


            var Standard = (!string.IsNullOrEmpty(Request.Form["Standard"])) ? Convert.ToString(Request.Form["Standard"]).Trim() : string.Empty;
            var Division = (!string.IsNullOrEmpty(Request.Form["Division"])) ? Convert.ToString(Request.Form["Division"]).Trim() : string.Empty;
            var entities = GetTeachersDetails(Standard, Division);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(TeacherDetailViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<TeacherDetailViewModel> GetTeachersDetails(string Standard, string Division)
        {
            if (!string.IsNullOrEmpty(Standard) || !string.IsNullOrEmpty(Division))
            {
                return _mapper.Map<List<TeacherDetailViewModel>>(GetList().Where(x => x.isactive == true).ToList());
                                                                //&& (!string.IsNullOrEmpty(Standard) ? x.StanderdId == Standard : x.std == x.std)
                                                                //&& (!string.IsNullOrEmpty(Division) ? x.div == Division : x.div == x.div)
                                                                //&& x.academicyear == GetAcademicYear()).OrderBy(o => o.std).ToList());
            }
            else
            {
                return _mapper.Map<List<TeacherDetailViewModel>>(GetList().Where(m=> m.academicyear == GetAcademicYear()).OrderBy(o => o.id).ToList());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.TeacherId = new SelectList(_context.Staffs.Where(a => a.isactive == true), "id", "FullName");
            ViewBag.Standards = new SelectList(_context.Standards.Where(a => a.isactive == true), "id", "std");
            ViewBag.Divisions = new SelectList(_context.Divisions.Where(a => a.isactive == true), "id", "div");
            ViewBag.Designation= new SelectList(_context.Designations.Where(a => a.isactive == true), "id", "desig");
            return View(new TeacherDetailViewModel());
        }

        [HttpPost]
        public IActionResult Create(TeacherDetailViewModel model)
        {
            ModelState.Remove("teachername");
            if (ModelState.IsValid)
            {
                model.academicyear = GetAcademicYear();
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.createdby = GetUsername();
                _context.TeacherDetails.Add(_mapper.Map<TeacherDetailModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Class Teacher created successfully.";
                return RedirectToAction("all");
            }
            model.teachernames = GetTeachers();
            model.stds = GetStandards();
            model.divs = GetDivisions();
            model.designations = GetDisignations();
            return View(model);
        }

        [HttpGet]
        [Route("classteachers/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var model = _mapper.Map<TeacherDetailViewModel>(_context.TeacherDetails.Where(s => s.id == id).FirstOrDefault());
            ViewBag.TeacherId = new SelectList(_context.Staffs.Where(a => a.isactive == true), "id", "FullName",model.TeacherId);
            ViewBag.Standards = new SelectList(_context.Standards.Where(a => a.isactive == true), "id", "std",model.StanderdId);
            ViewBag.Divisions = new SelectList(_context.Divisions.Where(a => a.isactive == true), "id", "div",model.DivisionId);
            ViewBag.Designation = new SelectList(_context.Designations.Where(a => a.isactive == true), "id", "desig",model.DesignationId);
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(TeacherDetailViewModel model)
        {
            if (ModelState.IsValid)
            {
                model.academicyear = GetAcademicYear();
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.TeacherDetails.Update(_mapper.Map<TeacherDetailModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Class Teacher record updated successfully";
                return RedirectToAction("all");
            }
            ViewBag.TeacherId = new SelectList(_context.Staffs.Where(a => a.isactive == true), "id", "FullName", model.TeacherId);
            ViewBag.Standards = new SelectList(_context.Standards.Where(a => a.isactive == true), "id", "std", model.StanderdId);
            ViewBag.Divisions = new SelectList(_context.Divisions.Where(a => a.isactive == true), "id", "div", model.DivisionId);
            ViewBag.Designation = new SelectList(_context.Designations.Where(a => a.isactive == true), "id", "desig", model.DesignationId);
            return View(model);
        }

        public List<TeacherDetailViewModel> GetList()
        {
            var query = (from tech in _context.TeacherDetails
                         where tech.isactive == true

                         join divi in _context.Divisions.Where(x => x.isactive == true)
                         on tech.DivisionId equals divi.id into diviGroup
                         from divi in diviGroup.DefaultIfEmpty()

                         join stds in _context.Standards.Where(x => x.isactive == true)
                         on tech.StanderdId equals stds.id into stdsGroup
                         from stds in stdsGroup.DefaultIfEmpty()

                         join desig in _context.Designations.Where(x => x.isactive == true)
                         on tech.DesignationId equals desig.id into desigGroup
                         from desig in desigGroup.DefaultIfEmpty()

                         join stf in _context.Staffs.Where(x => x.isactive == true)
                         on tech.TeacherId equals stf.id into stfGroup
                         from stf in stfGroup.DefaultIfEmpty()

                         select new TeacherDetailViewModel
                         {
                             id = tech.id,
                             TeacherId = tech.id,
                             teachername = stf.FullName,
                             StanderdId = stds.id,
                             DivisionId = divi.id,
                             DesignationId = desig.id,
                             designation = desig.desig,
                             div = divi.div,
                             std = stds.std,
                             academicyear=tech.academicyear,
                             createdby=tech.createdby??"",
                             createdon= tech.createdon,
                             lastupdatedby=tech.lastupdatedby,
                             lastupdatedon=tech.lastupdatedon
                         }).ToList();
            return query;
        }
    }
}
