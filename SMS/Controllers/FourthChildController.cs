using AutoMapper;
using DocumentFormat.OpenXml.Office2019.Drawing.Model3D;
using DocumentFormat.OpenXml.Packaging;
using Microsoft.AspNetCore.Mvc;
using SMS.Models.Database.Fees;
using SMS.Models.Database.Student;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Fees;
using SMS.Models.ViewModels.Helpers;

namespace SMS.Controllers
{
    public class FourthChildController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public FourthChildController(IConfiguration configuration, IMapper mapper)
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
            ViewBag.Standards = _context.FeesStandards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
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


            var std = (!string.IsNullOrEmpty(Request.Form["std"])) ? Convert.ToString(Request.Form["std"]).Trim() : string.Empty;

            var entities = GetMasters(std);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(FourthChildModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<FourthChildModel> GetMasters(string std)
        {
            var _context = GetContext();
            if (!string.IsNullOrEmpty(std))
            {
                return _context.FourthChildMasters.Where(x => x.academicyear == GetAcademicYear() &&
                                               x.std == std).OrderBy(s => s.std).ToList();
            }
            else
            {
                return _context.FourthChildMasters.Where(x => x.academicyear == GetAcademicYear()).OrderBy(s => s.std).ToList();
            }
        }

        public IActionResult GetFeeHeaders(string std)
        {
            var _context = GetContext();
            var result = (from e1 in _context.FeesAccountHeaders
                          join e2 in _context.FeesStandards
                          on e1.accountname equals e2.accountname
                          where e2.std == std
                          select new ValuePairModel
                          {
                              Value = e1.feeheader,
                              Name = e1.feeheader
                          }).ToList();
            return Json(result);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var _context = GetContext();
            var model = new FourthChildViewModel();
            model.stds = _context.FeesStandards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).OrderBy(a => a.Name).ToList();
            model.particulars = new List<ValuePairModel>();
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(FourthChildViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.FourthChildMasters.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                && s.std.ToLower() == model.std.ToLower() && s.feeparticular == model.feeparticular).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Standard and Fee Header combination already exists";
                    model.stds = _context.FeesStandards.Where(a => a.isactive == true).Select(s => new ValuePairModel
                    {
                        Name = s.std,
                        Value = s.std,
                    }).OrderBy(a => a.Name).ToList();
                    model.particulars = new List<ValuePairModel>();
                    return View(model);
                }
                model.academicyear = GetAcademicYear();
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.FourthChildMasters.Add(_mapper.Map<FourthChildModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "New Fourth Child Master created successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

        [HttpGet]
        [Route("fourthchild/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var _context = GetContext();
            var model = _mapper.Map<FourthChildViewModel>(_context.FourthChildMasters.Where(a => a.id == id).FirstOrDefault());
            model.stds = _context.FeesStandards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).OrderBy(a => a.Name).ToList();
            model.particulars = (from e1 in _context.FeesAccountHeaders
                                 join e2 in _context.FeesStandards.Where(s => s.std == model.std)
                                 on e1.accountname equals e2.accountname
                                 select new ValuePairModel
                                 {
                                     Value = e1.feeheader,
                                     Name = e1.feeheader
                                 }).ToList();
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(FourthChildViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.FourthChildMasters.Where(s => s.isactive == true && s.id != model.id && s.academicyear == GetAcademicYear()
                                && s.std.ToLower() == model.std.ToLower() && s.feeparticular == model.feeparticular).FirstOrDefault() != null)
                {
                    model.stds = _context.FeesStandards.Where(a => a.isactive == true).Select(s => new ValuePairModel
                    {
                        Name = s.std,
                        Value = s.std,
                    }).OrderBy(a => a.Name).ToList();
                    model.particulars = new List<ValuePairModel>();
                    ViewBag.ErrorMessage = "Standard and Fee Header combination already exists";
                    return View(model);
                }
                model.academicyear = GetAcademicYear();
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.FourthChildMasters.Update(_mapper.Map<FourthChildModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Fourth Child Master record updated successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

    }
}
