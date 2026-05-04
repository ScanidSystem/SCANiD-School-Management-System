using AutoMapper;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using SMS.EF;
using SMS.Models.Database.Bus;
using SMS.Models.ViewModels.Bus;
using SMS.Models.ViewModels.Helpers;
using System.Collections.Immutable;

namespace SMS.Controllers
{
    public class BusStudentController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public BusStudentController(IConfiguration configuration, IMapper mapper,SMSAppDBContext context)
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
            ViewBag.BusNumbers = _context.BusNumbers.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.busnumber,
                Value = s.busnumber,
            }).OrderBy(a => a.Name).ToList();
            ViewBag.BusGroups = _context.BusGroups.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.busgroupname,
                Value = s.busgroupname,
            }).OrderBy(a => a.Name).ToList();
            ViewBag.Sections = _context.Sections.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.sectionname,
                Value = s.sectionname,
            }).OrderBy(a => a.Name).ToList();
            ViewBag.Standards = _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).OrderBy(a => a.Name).ToList();
            ViewBag.Divisions = _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).OrderBy(a => a.Name).ToList();
            ViewBag.GRS = _context.Students.Where(a => a.isactive == true && a.academicyear == GetAcademicYear()).Select(s => new ValuePairModel
            {
                Name = s.grno + " - " + s.fullname,
                Value = s.grno,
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

            var busnumber = (!string.IsNullOrEmpty(Request.Form["busnumber"])) ? Convert.ToString(Request.Form["busnumber"]).Trim() : string.Empty;
            var busgroup = (!string.IsNullOrEmpty(Request.Form["busgroup"])) ? Convert.ToString(Request.Form["busgroup"]).Trim() : string.Empty;
            var section = (!string.IsNullOrEmpty(Request.Form["section"])) ? Convert.ToString(Request.Form["section"]).Trim() : string.Empty;
            var std = (!string.IsNullOrEmpty(Request.Form["std"])) ? Convert.ToString(Request.Form["std"]).Trim() : string.Empty;
            var div = (!string.IsNullOrEmpty(Request.Form["div"])) ? Convert.ToString(Request.Form["div"]).Trim() : string.Empty;
            var grno = (!string.IsNullOrEmpty(Request.Form["grno"])) ? Convert.ToString(Request.Form["grno"]).Trim() : string.Empty;
            var entities = GetBusStudents(busnumber, busgroup, section, std, div, grno);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(BusStudentViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<BusStudentViewModel> GetBusStudents(string busnumber, string busgroup, string section,
                                                        string std, string div, string grno)
        {
        
            if (!string.IsNullOrEmpty(busnumber) || !string.IsNullOrEmpty(busgroup) || !string.IsNullOrEmpty(section)
               || !string.IsNullOrEmpty(std) || !string.IsNullOrEmpty(div) || !string.IsNullOrEmpty(grno))
            {
                return _mapper.Map<List<BusStudentViewModel>>(
                      GetBusList().Where(x => x.isactive == true
                       && x.academicyear == GetAcademicYear()
                       && (!string.IsNullOrEmpty(busnumber) ? x.busnumber == busnumber : x.busnumber == x.busnumber)
                       && (!string.IsNullOrEmpty(busgroup) ? x.busgroupname == busgroup : x.busgroupname == x.busgroupname)
                       && (!string.IsNullOrEmpty(section) ? x.section == busgroup : x.section == x.section)
                       && (!string.IsNullOrEmpty(std) ? x.std == std : x.std == x.std)
                       && (!string.IsNullOrEmpty(div) ? x.div == div : x.div == x.div)
                       && (!string.IsNullOrEmpty(grno) ? x.grno == grno : x.grno == x.grno)
                       ).OrderBy(o => o.busnumber).ToList());
            }
            else
            {
                // return _mapper.Map<List<BusStudentViewModel>>(_context.BusStudents.Where(m => m.isactive == true).OrderBy(o => o.busnumber).ToList());
               return GetBusList();
            }
        }

        public List<BusStudentViewModel> GetBusList()
        {
            var query = (from bsmst in _context.BusStudents.Where(x => x.isactive == true).ToList()
                         join sec in _context.Sections.Where(x => x.isactive == true).ToList() on bsmst.SectionId equals sec.id into secGroup
                         from sec in secGroup.DefaultIfEmpty()
                         join stds in _context.Standards.Where(x => x.isactive == true).ToList() on bsmst.StanderdId equals stds.id into stdGroup
                         from stds in stdGroup.DefaultIfEmpty()
                         join divs in _context.Divisions.Where(x => x.isactive == true).ToList() on bsmst.DivisionId equals divs.id into divsGroup
                         from divs in divsGroup.DefaultIfEmpty()
                         join busno in _context.BusNumbers.Where(x => x.isactive == true).ToList() on bsmst.BusNumberId equals busno.id into busnoGroup
                         from busno in busnoGroup.DefaultIfEmpty()
                         join busgrp in _context.BusGroups.Where(x => x.isactive == true).ToList() on bsmst.BusGroupId equals busgrp.id into busgrpGroup
                         from busgrp in busgrpGroup.DefaultIfEmpty()
                         select new BusStudentViewModel
                         {
                             id = bsmst.id,
                             studentname = bsmst.studentname,
                             address = bsmst.address,
                             mob = bsmst.mob,
                             StanderdId = bsmst.StanderdId ?? 0,
                             std = stds?.std,
                             DivisionId = bsmst.DivisionId ?? 0,
                             div = divs?.div,
                             SectionId = bsmst.SectionId ?? 0,
                             section = sec?.sectionname,
                             cardid = bsmst.cardid,
                             grno = bsmst.grno,
                             mobile2 = bsmst.mobile2,
                             rfid = bsmst.rfid,
                             BusNumberId = bsmst.BusNumberId ?? 0,
                             busnumber = busno?.busnumber,
                             BusGroupId = bsmst.BusGroupId ?? 0,
                             busgroupname = busgrp?.busgroupname,
                             academicyear = bsmst.academicyear,
                             isactive = bsmst.isactive,
                             createdby = bsmst.createdby,
                             createdon = bsmst.createdon ?? DateTime.MinValue,
                             lastupdatedby = bsmst.lastupdatedby,
                             lastupdatedon = bsmst.lastupdatedon
                         }).Where(x => x.isactive == true).ToList();

            return query;

        }

        [HttpGet]
        public IActionResult Create()
        {
            var model = new BusStudentViewModel();
            ViewBag.Busnumber = new SelectList(_context.BusNumbers.Where(a => a.isactive == true), "id", "busnumber");
            ViewBag.busgroups = new SelectList(_context.BusGroups.Where(a => a.isactive == true), "id", "busgroupname");
            ViewBag.Sections = new SelectList(_context.Sections.Where(a => a.isactive == true), "id", "sectionname");
            ViewBag.Standards = new SelectList(_context.Standards.Where(a => a.isactive == true), "id", "std");
            ViewBag.Divisions = new SelectList(_context.Divisions.Where(a => a.isactive == true), "id", "div");
            ViewBag.Student = new SelectList(_context.Students.Where(a => a.isactive == true), "Id", "fullname");

            model.students = new List<ValuePairModelId>();
            model.academicyear = GetAcademicYear();
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(BusStudentViewModel model)
        {
            if (ModelState.IsValid)
            {
             
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.BusStudents.Add(_mapper.Map<BusStudentModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Student added to Group / Number successfully.";
                return RedirectToAction("all");
            }
            ViewBag.Busnumber = new SelectList(_context.BusNumbers.Where(a => a.isactive == true), "id", "busnumber");
            ViewBag.busgroups = new SelectList(_context.BusGroups.Where(a => a.isactive == true), "id", "busgroupname");
            ViewBag.Sections = new SelectList(_context.Sections.Where(a => a.isactive == true), "id", "sectionname");
            ViewBag.Standards = new SelectList(_context.Standards.Where(a => a.isactive == true), "id", "std");
            ViewBag.Divisions = new SelectList(_context.Divisions.Where(a => a.isactive == true), "id", "div");
            ViewBag.Student = new SelectList(_context.Students.Where(a => a.isactive == true), "Id", "fullname");
            return View(model);
        }

        [HttpGet]
        [Route("busstudent/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var model = _mapper.Map<BusStudentViewModel>(_context.BusStudents.Where(s => s.id == id).FirstOrDefault());
            if (model != null)
            {
                ViewBag.Busnumber = new SelectList(_context.BusNumbers.Where(a => a.isactive == true), "id", "busnumber",model.BusNumberId);
                ViewBag.busgroups = new SelectList(_context.BusGroups.Where(a => a.isactive == true), "id", "busgroupname", model.BusGroupId);
                ViewBag.Sections = new SelectList(_context.Sections.Where(a => a.isactive == true), "id", "sectionname", model.SectionId);
                ViewBag.Standards = new SelectList(_context.Standards.Where(a => a.isactive == true), "id", "std", model.StanderdId);
                ViewBag.Divisions = new SelectList(_context.Divisions.Where(a => a.isactive == true), "id", "div", model.DivisionId);
                ViewBag.Student = new SelectList(_context.Students.Where(a => a.isactive == true), "Id", "fullname", model.studentname);
                var students = _context.Students.Where(a => a.isactive == true && a.academicyear == GetAcademicYear()
                                 && a.schoolsectionId == model.SectionId && a.StandardId == model.StanderdId && a.DivisionId == model.DivisionId);
                model.students = students.Select(s => new ValuePairModelId
                {
                    Name = s.grno + " - " + s.fullname,
                    Id = s.Id,
                }).OrderBy(a => a.Name).ToList();
                model.studentid = students.Where(a => a.grno == model.grno && a.schoolsectionId == model.SectionId
                                  && a.StandardId == model.StanderdId && a.DivisionId == model.DivisionId).FirstOrDefault().Id;
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(BusStudentViewModel model)
        {
            if (ModelState.IsValid)
            {
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.BusStudents.Update(_mapper.Map<BusStudentModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Student added to Bus Group / Number successfully.";
                return RedirectToAction("all");
            }
            return View(model);
        }

        public IActionResult GetStudentByStandardAndDivision(int Section, int Standard, int Division)
        {
            var names = _context.Students.Where(a => a.isactive == true && a.schoolsectionId == Section && a.StandardId == Standard && a.DivisionId == Division && a.academicyear == GetAcademicYear()).Select(s => new ValuePairModel
            {
                Name = s.grno + " - " + s.fullname,
                Value = s.Id.ToString(),

            }).OrderBy(a => a.Name).ToList();
            return Json(names);
        }

        public IActionResult GetStudentDetails(int Id)
        {
            var student = _context.Students.Where(a => a.isactive == true && a.Id == Id && a.academicyear == GetAcademicYear()).FirstOrDefault();
            return Json(student);
        }
    }
}
