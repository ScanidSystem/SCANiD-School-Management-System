using AutoMapper;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Mvc;
using SMS.EF;
using SMS.Models.Database.Masters;
using SMS.Models.Database.Notifications;
using SMS.Models.Lookups;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;
using SMS.Models.ViewModels.Notifications;

namespace SMS.Controllers
{
    public class SMSSettingsController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public SMSSettingsController(IConfiguration configuration, IMapper mapper)
        {
            _configuration = configuration;
            _mapper = mapper;
        }

        public IActionResult All()
        {
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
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

            var entities = GetSetings();

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(SmsSettingsViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<SmsSettingsViewModel> GetSetings()
        {
            var _context = GetContext();
            return _mapper.Map<List<SmsSettingsViewModel>>(_context.SmsSettings.Where(m => m.isactive == true).OrderBy(o => o.lastupdatedon).ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            var model = new SmsSettingsViewModel();
            model.smsproviders = GetSMSProviders();
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(SmsSettingsViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (model.isactivesms)
                {
                    model.activesms = "True";
                }
                else
                {
                    model.activesms = "False";
                }
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.SmsSettings.Add(_mapper.Map<SmsSettingsModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "SMS Settings entry created successfully";
                return RedirectToAction("all");
            }
            model.smsproviders = GetSMSProviders();
            return View(model);
        }

        [HttpGet]
        [Route("smssettings/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var _context = GetContext();
            var model = _mapper.Map<SmsSettingsViewModel>(_context.SmsSettings.Where(s => s.id == id).FirstOrDefault());
            if (model != null)
            {
                model.smsproviders = GetSMSProviders();
                if (model.activesms == "True")
                {
                    model.isactivesms = true;
                }
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(SmsSettingsViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (model.isactivesms)
                {
                    model.activesms = "True";
                }
                else
                {
                    model.activesms = "False";
                }
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.SmsSettings.Update(_mapper.Map<SmsSettingsModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "SMS Settings record updated successfully";
                return RedirectToAction("all");
            }
            model.smsproviders = GetSMSProviders();
            return View(model);
        }

        private List<ValuePairModel> GetSMSProviders()
        {
            return new List<ValuePairModel>
            {
                new ValuePairModel{ Name = SMS_Provider_Lookup.NimbusBizSMS, Value = SMS_Provider_Lookup.NimbusBizSMS },
                new ValuePairModel{ Name = SMS_Provider_Lookup.SMSCountry, Value = SMS_Provider_Lookup.SMSCountry },
                new ValuePairModel{ Name = SMS_Provider_Lookup.PINNACLE, Value = SMS_Provider_Lookup.PINNACLE }
            };
        }
    }
}
