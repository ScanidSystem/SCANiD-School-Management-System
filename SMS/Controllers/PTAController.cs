using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SMS.Models.Database.Masters;
using SMS.Models.Database.Student;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;

namespace SMS.Controllers
{
    public class PTAController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public PTAController(IConfiguration configuration, IMapper mapper)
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
            ViewBag.Sections = _context.Sections.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.sectionname,
                Value = s.sectionname,
            }).OrderBy(a => a.Name).ToList();

            ViewBag.Stds = _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).OrderBy(a => a.Name).ToList();
            ViewBag.Divs = _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).OrderBy(a => a.Name).ToList();
            var parents = _context.Students.Where(s => s.isactive == true && s.academicyear == GetAcademicYear());
            ViewBag.Parents = parents.Select(s => new ValuePairModel
            {
                Name = s.fullname,
                Value = s.fullname,
            }).OrderBy(a => a.Name).ToList();
            ViewBag.Mobiles = parents.Select(s => new ValuePairModel
            {
                Name = s.mobile,
                Value = s.mobile,
            }).Distinct().OrderBy(a => a.Name).ToList();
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

            var searchModel = new PTASearchModel
            {
                parentname = (!string.IsNullOrEmpty(Request.Form["ParentName"])) ? Convert.ToString(Request.Form["ParentName"]).Trim() : string.Empty,
                mobile = (!string.IsNullOrEmpty(Request.Form["Mobile"])) ? Convert.ToString(Request.Form["Mobile"]).Trim() : string.Empty,
                section = (!string.IsNullOrEmpty(Request.Form["Section"])) ? Convert.ToString(Request.Form["Section"]).Trim() : string.Empty,
                std = (!string.IsNullOrEmpty(Request.Form["Std"])) ? Convert.ToString(Request.Form["Std"]).Trim() : string.Empty,
                div = (!string.IsNullOrEmpty(Request.Form["Div"])) ? Convert.ToString(Request.Form["Div"]).Trim() : string.Empty,
            };
            var entities = GetPTAMembers(searchModel);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(PTAMasterViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<PTAMasterViewModel> GetPTAMembers(PTASearchModel searchModel)
        {
            var _context = GetContext();
            if (!string.IsNullOrEmpty(searchModel.parentname) || !string.IsNullOrEmpty(searchModel.mobile)
                || !string.IsNullOrEmpty(searchModel.std) || !string.IsNullOrEmpty(searchModel.div))
            {
                return _mapper.Map<List<PTAMasterViewModel>>(_context.PTAMembers.Where
                    (a => a.isactive == true && a.academicyear == GetAcademicYear()
                    && (!string.IsNullOrEmpty(searchModel.parentname) ? a.childname == searchModel.parentname : a.childname == a.childname)
                    && (!string.IsNullOrEmpty(searchModel.mobile) ? a.mob == searchModel.mobile : a.mob == a.mob)
                    && (!string.IsNullOrEmpty(searchModel.section) ? a.section == searchModel.section : a.section == a.section)
                    && (!string.IsNullOrEmpty(searchModel.std) ? a.mob == searchModel.std : a.std == a.std)
                    && (!string.IsNullOrEmpty(searchModel.div) ? a.mob == searchModel.div : a.div == a.div))
                    .OrderBy(o => o.std).ToList());
            }
            else
            {
                return _mapper.Map<List<PTAMasterViewModel>>(_context.PTAMembers.Where(a => a.isactive == true && a.academicyear == GetAcademicYear()).OrderBy(o => o.std).ToList());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            var _context = GetContext();
            var model = new PTAMasterViewModel();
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
            var parents = _context.PTAMembers.Where(s => s.isactive && s.academicyear == GetAcademicYear());
            model.parents = parents.Select(s => new ValuePairModel
            {
                Name = s.parentname,
                Value = s.parentname,
            }).OrderBy(a => a.Name).ToList();
            model.mobiles = parents.Select(s => new ValuePairModel
            {
                Name = s.mob,
                Value = s.mob,
            }).OrderBy(a => a.Name).ToList();
            model.students = new List<ValuePairModel>();
            model.academicyear = GetAcademicYear();
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(PTAMasterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.PTAMembers.Add(_mapper.Map<PTAMasterModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "New PTA Member created successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

        [HttpGet]
        [Route("pta/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var _context = GetContext();
            var model = _mapper.Map<PTAMasterViewModel>(_context.PTAMembers.Where(s => s.id == id).FirstOrDefault());
            if (model != null)
            {
                ViewBag.section = new SelectList(Enumerable.Empty<dynamic>(), "Value", "Name");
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
                var parents = _context.PTAMembers.Where(s => s.isactive && s.academicyear == GetAcademicYear());
                model.parents = parents.Select(s => new ValuePairModel
                {
                    Name = s.parentname,
                    Value = s.parentname,
                }).OrderBy(a => a.Name).ToList();
                model.mobiles = parents.Select(s => new ValuePairModel
                {
                    Name = s.mob,
                    Value = s.mob,
                }).OrderBy(a => a.Name).ToList();
                var students = _context.Students.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                   && s.schoolsection == model.section && s.std == model.std && s.div == model.div);
                if (students.Any())
                {
                    model.students = students
                                    .Select(s => new ValuePairModel
                                    {
                                        Name = s.grno + " - " + s.fullname,
                                        Value = s.Id.ToString(),
                                    }).OrderBy(a => a.Name).ToList();

                    //model.studentid = students.Where(s => s.grno == model.grno && s.schoolsection == model.section && s.std == model.std
                    //                 && s.div == model.div).FirstOrDefault().Id;
                }
            }

            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(PTAMasterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.PTAMembers.Update(_mapper.Map<PTAMasterModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "PTA Member record updated successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

        public JsonResult GetStudent(string Section, string Standard, string Division)
        {
            if (!string.IsNullOrEmpty(Section) && !string.IsNullOrEmpty(Standard) && !string.IsNullOrEmpty(Division))
            {
                var _context = GetContext();
                var students = _context.Students.Where(s => s.isactive == true && s.academicyear == GetAcademicYear() 
                && s.std == Standard
                && s.div == Division)
                    .Select(s => new ValuePairModel
                    {
                        Name = s.grno + " - " + s.fullname,
                        Value = s.Id.ToString(),
                    }).OrderBy(a => a.Name).ToList();

                return Json(students);
            }
            else
            {
                return Json(new List<ValuePairModel>());
            }
        }

        public JsonResult GetStudentDetails(int Id)
        {
            if (Id > 0)
            {
                var _context = GetContext();
                var student = _context.Students.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                               && s.Id == Id).FirstOrDefault();
                if (student == null) return Json(new StudentModel());
                return Json(student);
            }
            else
            {
                return Json(new StudentModel());
            }
        }
    }
}
