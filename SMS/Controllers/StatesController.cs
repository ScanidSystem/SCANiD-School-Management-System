using AutoMapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SMS.EF;
using SMS.Models.Database.Masters;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;

namespace SMS.Controllers
{
    public class StatesController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IMapper _mapper;

        public StatesController(IMapper mapper, SMSAppDBContext context)
        {
            this._context = context;
            this._mapper = mapper;

        }

        public IActionResult All()
        {

            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            ViewBag.Masters = _context.States.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.state,
                Value = s.state,
            }).OrderBy(a => a.Name).ToList();
            return View();
        }

        public IActionResult Read(string draw, string start, int length)
        {
            var sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
            var sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
            var searchValue = Request.Form["search[value]"].FirstOrDefault();

            int skip = start != null ? Convert.ToInt32(start) : 0;
            int recordsTotal = 0;

            var searchModel = new StateSearchModel
            {
                State = (!string.IsNullOrEmpty(Request.Form["State"])) ? Convert.ToString(Request.Form["State"]).Trim() : string.Empty,
            };
            var entities = GetStates(searchModel);

            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(StateViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
                    | System.Reflection.BindingFlags.Public);
                if (sortValue != null)
                {
                    if (sortColumnDirection == "asc")
                        entities = entities.OrderBy(c => sortValue.GetValue(c, null)).ToList();
                    else
                        entities = entities.OrderByDescending(c => sortValue.GetValue(c, null)).ToList();
                }
            }

            recordsTotal = entities.Count();
            var data = entities.Skip(skip).Take(length).ToList();

            return Json(new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = data });
        }

        private List<StateViewModel> GetStates(StateSearchModel searchModel)
        {

            if (searchModel != null && !string.IsNullOrEmpty(searchModel.State))
            {
                var query = from std in _context.States.Where(x => x.isactive == true && x.state == searchModel.State)
                            join countrys in _context.countries.Where(x => x.isactive == true)
                            on std.CountryId equals countrys.Id into countryJoin
                            from country in countryJoin.DefaultIfEmpty()
                            select new StateViewModel
                            {
                                id = std.id,
                                AuditKey = std.AuditKey,
                                countryid = (int)std.CountryId,
                                CountryName = country != null ? country.CountryName : string.Empty,
                                state = std.state,
                                createdby = std.createdby,
                                createdon = std.createdon,
                                description = std.description,
                                isactive = std.isactive,
                                lastupdatedby = std.lastupdatedby,
                                lastupdatedon = std.lastupdatedon,
                            };

                 return query.OrderBy(o => o.state).ToList();
            }
            else
            {
                var query = (from std in _context.States.Where(x => x.isactive == true).ToList()
                             join countrys in _context.countries.Where(x => x.isactive == true).ToList()
                             on std.CountryId equals countrys.Id
                             select new
                             StateViewModel
                             {
                                id=std.id,
                                AuditKey=std.AuditKey,
                                countryid= countrys.Id,
                                CountryName= countrys.CountryName??string.Empty,
                                state=std.state,
                                createdby=std.createdby,
                                createdon=std.createdon,
                                description=std.description,
                                isactive=std.isactive,
                                lastupdatedby=std.lastupdatedby,
                                lastupdatedon=std.lastupdatedon,

                               
                             }).ToList();
                return query;
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.countries = new SelectList(_context.countries.Where(c => c.isactive == true), "Id", "CountryName");
            return View(new StateViewModel());
        }

        [HttpPost]
        public IActionResult Create(StateViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (_context.States.Where(s => s.isactive == true && s.state.ToLower() == model.state.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "State entry with same name already exists";
                    return View(model);
                }
                _context.States.Add(_mapper.Map<StateModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "State entry created successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

        [HttpGet]
        [Route("states/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var model = _mapper.Map<StateViewModel>(_context.States.Where(s => s.id == id).FirstOrDefault());
            ViewBag.countries = new SelectList(_context.countries.Where(c => c.isactive == true), "Id", "CountryName",model.countryid);
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(StateViewModel model)
        {
            if (ModelState.IsValid)
            {
               
                if (_context.States.Where(s => s.isactive == true && s.id != model.id && s.state.ToLower() == model.state.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "State entry with same name already exists";
                    return View(model);
                }
                model.lastupdatedon = DateTime.Now;
                _context.States.Update(_mapper.Map<StateModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "State record updated successfully";
                return RedirectToAction("all");
            }
            ViewBag.countries = new SelectList(_context.countries.Where(c => c.isactive == true), "Id", "CountryName", model.countryid);
            return View(model);
        }
    }
}
