using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SMS.EF;
using SMS.Models.Database.Bus;
using SMS.Models.Lookups;
using SMS.Models.Reports;
using SMS.Models.ViewModels.Bus;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Reports;
using Microsoft.Extensions.Configuration;

namespace SMS.Controllers
{
    public class ReportSettingsController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;
        private readonly SMSAppDBContext _context;
        public ReportSettingsController(IConfiguration configuration, IMapper mapper,SMSAppDBContext context)
        {
            _configuration = configuration;
            _mapper = mapper;
            _context= context;
        }

        public IActionResult All()
        {
            
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            ViewBag.Masters = GetReportTypes();
            return View();
        }

        private List<ValuePairModel> GetReportTypes()
        {
            return new List<ValuePairModel>
            {
                new ValuePairModel{ Name = ReportTypes_Lookup.LeavingCertificate, Value = ReportTypes_Lookup.LeavingCertificate },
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


            var reporttype = (!string.IsNullOrEmpty(Request.Form["reporttype"])) ? Convert.ToString(Request.Form["reporttype"]).Trim() : string.Empty;
            var entities = GetReportSettings(reporttype);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(ReportSettingsViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<ReportSettingsViewModel> GetReportSettings(string reporttype)
        {
            
            if (!string.IsNullOrEmpty(reporttype))
            {
                return _mapper.Map<List<ReportSettingsViewModel>>(_context.ReportSettings.Where(a => a.reporttype == reporttype && a.isactive == true).OrderBy(o => o.reporttype).ToList());
            }
            else
            {
                return _mapper.Map<List<ReportSettingsViewModel>>(_context.ReportSettings.Where(m => m.isactive == true).OrderBy(o => o.reporttype).ToList());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new ReportSettingsViewModel() { reporttypes = GetReportTypes() });
        }

        [HttpPost]
        public IActionResult Create(ReportSettingsViewModel model)
        {
            if (ModelState.IsValid)
            {
                
                if (_context.ReportSettings.Where(s => s.isactive == true && s.reporttype.ToLower() == model.reporttype.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Report Settings already exists";
                    model.reporttypes = GetReportTypes();
                    return View(model);
                }
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.ReportSettings.Add(_mapper.Map<ReportSettingsModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "New Report Setting created successfully";
                return RedirectToAction("all");
            }
            model.reporttypes = GetReportTypes();
            return View(model);
        }

        [HttpGet]
        [Route("reportsettings/edit/{id}")]
        public IActionResult Edit(int id)
        {
            
            var model = _mapper.Map<ReportSettingsViewModel>(_context.ReportSettings.Where(s => s.id == id).FirstOrDefault());
            model.reporttypes = GetReportTypes();
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(ReportSettingsViewModel model)
        {
            if (ModelState.IsValid)
            {
                
                if (_context.ReportSettings.Where(s => s.isactive == true && s.id != model.id && s.reporttype.ToLower() == model.reporttype.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Report Setting already exists";
                    model.reporttypes = GetReportTypes();
                    return View(model);
                }
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.ReportSettings.Update(_mapper.Map<ReportSettingsModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Report Setting updated successfully";
                return RedirectToAction("all");
            }
            model.reporttypes = GetReportTypes();
            return View(model);
        }
    }
}
