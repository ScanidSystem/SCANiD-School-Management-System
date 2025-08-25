using AutoMapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Mvc;
using SMS.EF;
using SMS.Models.Database.Masters;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;

namespace SMS.Controllers
{
    public class ShiftsController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public ShiftsController(IConfiguration configuration, IMapper mapper)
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
            ViewBag.Masters = _context.Shifts.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.shiftname,
                Value = s.shiftname,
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

            var searchModel = new ShiftSearchModel
            {
                Shift = (!string.IsNullOrEmpty(Request.Form["Shift"])) ? Convert.ToString(Request.Form["Shift"]).Trim() : string.Empty,
            };
            var entities = GetShifts(searchModel);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(ShiftViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<ShiftViewModel> GetShifts(ShiftSearchModel searchModel)
        {
            var _context = GetContext();
            if (searchModel != null && !string.IsNullOrEmpty(searchModel.Shift))
            {
                return _mapper.Map<List<ShiftViewModel>>(_context.Shifts.Where(a => a.shiftname == searchModel.Shift && a.isactive == true).OrderBy(o => o.shiftname).ToList());
            }
            else
            {
                return _mapper.Map<List<ShiftViewModel>>(_context.Shifts.Where(m => m.isactive == true).OrderBy(o => o.shiftname).ToList());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            var model = getMasterData(new ShiftViewModel());
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(ShiftViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.Shifts.Where(s => s.isactive == true && s.shiftname.ToLower() == model.shiftname.ToLower()).FirstOrDefault() != null)
                {
                    model = getMasterData(model);
                    ViewBag.ErrorMessage = "Shift with same name already exists";
                    return View(model);
                }
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.Shifts.Add(_mapper.Map<ShiftModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "New Shift created successfully";
                return RedirectToAction("all");
            }
            model = getMasterData(model);
            return View(model);
        }

        [HttpGet]
        [Route("shifts/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var _context = GetContext();
            var model = _mapper.Map<ShiftViewModel>(_context.Shifts.Where(s => s.id == id).FirstOrDefault());
            if(model != null) { model = getMasterData(model); }
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(ShiftViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.Shifts.Where(s => s.isactive == true && s.id != model.id && s.shiftname.ToLower() == model.shiftname.ToLower()).FirstOrDefault() != null)
                {
                    model = getMasterData(model);
                    ViewBag.ErrorMessage = "Shift with same name already exists";
                    return View(model);
                }
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.Shifts.Update(_mapper.Map<ShiftModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Shift record updated successfully";
                return RedirectToAction("all");
            }
            model = getMasterData(model);
            return View(model);
        }

        private ShiftViewModel getMasterData(ShiftViewModel model)
        {
            model.outpunchs = new List<ValuePairModel>
                {
                    new ValuePairModel{ Name = "Yes", Value = "Yes" },
                    new ValuePairModel{ Name = "No", Value = "No" },
                };

            return model;
        }
    }
}
