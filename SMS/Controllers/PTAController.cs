using AutoMapper;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SMS.EF;
using SMS.Models.Database.Masters;
using SMS.Models.Database.Student;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SMS.Controllers
{
    public class PTAController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IMapper _mapper;
        

        public PTAController( IMapper mapper,SMSAppDBContext context)
        {
            _context = context;
            _mapper = mapper;
        }

        public IActionResult All()
        {

           
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            ViewBag.Sections = _context.Sections.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.sectionname,
                Value = s.id.ToString(),
            }).OrderBy(a => a.Name).ToList();

            ViewBag.Stds = _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.id.ToString(),
            }).OrderBy(a => a.Name).ToList();
            ViewBag.Divs = _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.id.ToString(),
            }).OrderBy(a => a.Name).ToList();
            var parents = _context.Students.Where(s => s.isactive == true && s.academicyear == GetAcademicYear());
            ViewBag.Parents = parents.Select(s => new ValuePairModel
            {
                Name = s.fullname,
                Value = s.Id.ToString(),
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
                parentname = (!string.IsNullOrEmpty(Request.Form["parentname"])) ? Convert.ToString(Request.Form["ParentName"]).Trim() : string.Empty,
                mobile = (!string.IsNullOrEmpty(Request.Form["Mobile"])) ? Convert.ToString(Request.Form["Mobile"]).Trim() : string.Empty,
                section = !string.IsNullOrEmpty(Request.Form["Section"]) ? Convert.ToInt32(Request.Form["Section"]): 0,
                std = !string.IsNullOrEmpty(Request.Form["Std"])? Convert.ToInt32(Request.Form["Std"]) : 0,
                div = !string.IsNullOrEmpty(Request.Form["Div"])? Convert.ToInt32(Request.Form["Div"]) : 0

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
          
            if (!string.IsNullOrEmpty(searchModel.parentname) || !string.IsNullOrEmpty(searchModel.mobile)
                ||(searchModel.std!=0) || (searchModel.div)!=0)
            {

                var query = (

                    from pta in _context.PTAMembers

                    where pta.isactive == true
                          && pta.mob == searchModel.mobile
                          && pta.SectionId == searchModel.section
                          && pta.StdId == searchModel.std
                          && pta.DivId == searchModel.div

                    join section in _context.Sections
                        on pta.SectionId equals section.id into sectionjoin
                    from section in sectionjoin.DefaultIfEmpty()

                    join std in _context.Standards
                        on pta.StdId equals std.id into stdjoin
                    from std in stdjoin.DefaultIfEmpty()

                    join div in _context.Divisions
                        on pta.DivId equals div.id into divjoin
                    from div in divjoin.DefaultIfEmpty()

                    select new PTAMasterViewModel
                    {
                        id = pta.id,
                        parentname = pta.parentname,
                        mob = pta.mob,
                        section = section.sectionname,
                        std = std.std,
                        div = div.div,
                        isactive = pta.isactive
                    }).ToList();
                 
                
                return query;

               // var filterData = _mapper.Map<List<PTAMasterViewModel>>(_context.PTAMembers.Where(a => a.isactive == true && a.mob == searchModel.mobile && a.SectionId == searchModel.section && a.StdId == searchModel.std && a.DivId == searchModel.div).OrderBy(o => o.std).ToList());

               // //var filterData = _mapper.Map<List<PTAMasterViewModel>>(_context.PTAMembers.Where
               // //     (a => a.isactive == true && a.mob== searchModel.mobile && a.SectionId== searchModel.section && a.StdId== searchModel.std && a.DivId== searchModel.div).OrderBy(o => o.std).ToList());
               // foreach (var list in filterData)
               // {
               //     list.section =  _context.Sections
               //                 .Where(d => d.id == list.SectionId)
               //                 .Select(d => d.sectionname)
               //                 .FirstOrDefault();

               //     list.std = _context.Standards
               //                 .Where(d => d.id == list.StdId)
               //                 .Select(d => d.std)
               //                 .FirstOrDefault();

               //     list.div = _context.Divisions
               //                 .Where(d => d.id == list.DivId)
               //                 .Select(d => d.div)
               //                 .FirstOrDefault();
               // }

               //return filterData;

            }

            else
            {

                var query = (from pta in _context.PTAMembers

                                  join section in _context.Sections
                                      on pta.SectionId equals section.id into sectionjoin
                                  from section in sectionjoin.DefaultIfEmpty()

                                  join std in _context.Standards
                                      on pta.StdId equals std.id into stdjoin
                                  from std in stdjoin.DefaultIfEmpty()

                                  join div in _context.Divisions
                                      on pta.DivId equals div.id into divjoin
                                  from div in divjoin.DefaultIfEmpty()

                                  select new PTAMasterViewModel
                                  {
                                      id = pta.id,
                                      parentname = pta.parentname,
                                      mob = pta.mob,
                                      section = section.sectionname,
                                      std = std.std,
                                      div = div.div,
                                      isactive = pta.isactive
                                  })
                  .Where(x => x.isactive == true)
                  .ToList();
                return query;


                //var data = _mapper.Map<List<PTAMasterViewModel>>(_context.PTAMembers.Where(a => a.isactive == true && a.academicyear == GetAcademicYear()).OrderBy(o => o.std).ToList());


                //foreach (var list in data)
                //{
                //    list.section = _context.Sections
                //                .Where(d => d.id == list.SectionId)
                //                .Select(d => d.sectionname)
                //                .FirstOrDefault();

                //    list.std = _context.Standards
                //                .Where(d => d.id == list.StdId)
                //                .Select(d => d.std)
                //                .FirstOrDefault();

                //    list.div = _context.Divisions
                //                .Where(d => d.id == list.DivId)
                //                .Select(d => d.div)
                //                .FirstOrDefault();
                //}
                //return data;





            }
        }

        
        public async  Task<List<PTAMasterViewModel>> getptadata()
        {
            var query = await (from pta in _context.PTAMembers

                               join section in _context.Sections
                                   on pta.SectionId equals section.id into sectionjoin
                               from section in sectionjoin.DefaultIfEmpty()

                               join std in _context.Standards
                                   on pta.StdId equals std.id into stdjoin
                               from std in stdjoin.DefaultIfEmpty()

                               join div in _context.Divisions
                                   on pta.DivId equals div.id into divjoin
                               from div in divjoin.DefaultIfEmpty()

                               select new PTAMasterViewModel
                               {
                                   id = pta.id,
                                   parentname = pta.parentname,
                                   mob = pta.mob,
                                   section = section.sectionname,
                                   std = std.std,
                                   div = div.div,
                                   isactive = pta.isactive
                               })
                   .Where(x => x.isactive == true)
                   .ToListAsync();
            return query;


            //var query = await (from pta in _context.PTAMembers
            //                   join section in _context.Sections
            //                       on pta.SectionId equals section.id into sectionjoin
            //                   from section in sectionjoin.DefaultIfEmpty() 

            //                   join std in _context.Standards 
            //                     on pta.std equals std.id into stdjoin
            //                     from std in stdjoin.defaultifempty()

            //                     join div in _context.Divisions 
            //                     on pta.divid equals div.id into stddiv 
            //                        from div in stddiv.defaultifempty()

            //                   select new PTAMasterViewModel
            //                   {


            //                   }).where(x=>x.isactive==true)
            //            .tolistasync();




        }





        [HttpGet]
        public IActionResult Create()
        {
          

            var model = new PTAMasterViewModel();
            model.sections = _context.Sections.Where(a => a.isactive == true).Select(s => new ValuePairModel
            { 
                Name = s.sectionname,
                Value = s.id.ToString(),
                
            }).OrderBy(a => a.Name).ToList();
            model.stds = _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.id.ToString(),
            }).OrderBy(a => a.Name).ToList();
            model.divs = _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.id.ToString(),
            }).OrderBy(a => a.Name).ToList();

            var parents = _context.PTAMembers.Where(s => s.isactive && s.academicyear == GetAcademicYear());
            model.parents = parents.Select(s => new ValuePairModel
            {
                Name = s.parentname,
                Value = s.id.ToString(),
            }).OrderBy(a => a.Name).ToList();
            model.mobiles = parents.Select(s => new ValuePairModel
            {
                Name = s.mob,
                Value = s.id.ToString(),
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
                _context.PTAMembers.Update(_mapper.Map<PTAMasterModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "PTA Member record updated successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

        public JsonResult GetStudent(int Section, int Standard, int Division)
        {
            if ((Section) != null && Standard != null && Division != null)
            {

                var students = _context.Students.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                && s.StandardId == Standard
                && s.DivisionId == Division)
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
