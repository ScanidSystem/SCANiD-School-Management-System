using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SMS.Models.Database.Bus;
using SMS.Models.ViewModels.Bus;
using SMS.Models.ViewModels.Helpers;

namespace SMS.Controllers
{
    public class BusStudentController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public BusStudentController(IConfiguration configuration, IMapper mapper)
        {
            _configuration = configuration;
            _mapper = mapper;
        }

        public IActionResult All()
        {
            var _context = GetContext();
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
            var _context = GetContext();
            if (!string.IsNullOrEmpty(busnumber) || !string.IsNullOrEmpty(busgroup) || !string.IsNullOrEmpty(section)
               || !string.IsNullOrEmpty(std) || !string.IsNullOrEmpty(div) || !string.IsNullOrEmpty(grno))
            {
                return _mapper.Map<List<BusStudentViewModel>>(
                       _context.BusStudents.Where(x => x.isactive == true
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
                return _mapper.Map<List<BusStudentViewModel>>(_context.BusStudents.Where(m => m.isactive == true).OrderBy(o => o.busnumber).ToList());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            var _context = GetContext();
            var model = new BusStudentViewModel();
            model.busnumbers = _context.BusNumbers.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.busnumber,
                Value = s.busnumber,
            }).OrderBy(a => a.Name).ToList();
            model.busgroups = _context.BusGroups.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.busgroupname,
                Value = s.busgroupname,
            }).OrderBy(a => a.Name).ToList();
            model.sections = _context.Sections.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.sectionname,
                Value = s.sectionname,
            }).OrderBy(a => a.Name).ToList();
            model.stds = _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).OrderBy(a => a.Name).ToList();
            model.divs = _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).OrderBy(a => a.Name).ToList();
            model.students = new List<ValuePairModel>();
            model.academicyear = GetAcademicYear();
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(BusStudentViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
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
            return View(model);
        }

        [HttpGet]
        [Route("busstudent/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var _context = GetContext();
            var model = _mapper.Map<BusStudentViewModel>(_context.BusStudents.Where(s => s.id == id).FirstOrDefault());
            if (model != null)
            {
                model.busnumbers = _context.BusNumbers.Where(a => a.isactive == true).Select(s => new ValuePairModel
                {
                    Name = s.busnumber,
                    Value = s.busnumber,
                }).OrderBy(a => a.Name).ToList();
                model.busgroups = _context.BusGroups.Where(a => a.isactive == true).Select(s => new ValuePairModel
                {
                    Name = s.busgroupname,
                    Value = s.busgroupname,
                }).OrderBy(a => a.Name).ToList();
                model.sections = _context.Sections.Where(a => a.isactive == true).Select(s => new ValuePairModel
                {
                    Name = s.sectionname,
                    Value = s.sectionname,
                }).OrderBy(a => a.Name).ToList();
                model.stds = _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
                {
                    Name = s.std,
                    Value = s.std,
                }).OrderBy(a => a.Name).ToList();
                model.divs = _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
                {
                    Name = s.div,
                    Value = s.div,
                }).OrderBy(a => a.Name).ToList();
                var students = _context.Students.Where(a => a.isactive == true && a.academicyear == GetAcademicYear()
                                 && a.schoolsection == model.section && a.std == model.std && a.div == model.div);
                model.students = students.Select(s => new ValuePairModel
                {
                    Name = s.grno + " - " + s.fullname,
                    Value = s.Id.ToString(),
                }).OrderBy(a => a.Name).ToList();
                model.studentid = students.Where(a => a.grno == model.grno && a.schoolsection == model.section
                                  && a.std == model.std && a.div == model.div).FirstOrDefault().Id;
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(BusStudentViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.BusStudents.Update(_mapper.Map<BusStudentModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Student added to Bus Group / Number successfully.";
                return RedirectToAction("all");
            }
            return View(model);
        }

        public IActionResult GetStudentByStandardAndDivision(string Section, string Standard, string Division)
        {
            var _context = GetContext();
            var names = _context.Students.Where(a => a.isactive == true && a.schoolsection == Section && a.std == Standard && a.div == Division && a.academicyear == GetAcademicYear()).Select(s => new ValuePairModel
            {
                Name = s.grno + " - " + s.fullname,
                Value = s.Id.ToString(),

            }).OrderBy(a => a.Name).ToList();
            return Json(names);
        }

        public IActionResult GetStudentDetails(int Id)
        {
            var _context = GetContext();
            var student = _context.Students.Where(a => a.isactive == true && a.Id == Id && a.academicyear == GetAcademicYear()).FirstOrDefault();
            return Json(student);
        }
    }
}
