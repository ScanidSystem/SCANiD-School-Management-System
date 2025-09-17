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
            // Sort Column Name  
            var sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
            // Sort Column Direction ( asc ,desc)  
            var sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
            // Search Value from (Search box)  
            var searchValue = Request.Form["search[value]"].FirstOrDefault();

            int skip = start != null ? Convert.ToInt32(start) : 0;
            int recordsTotal = 0;

            var searchModel = new StateSearchModel
            {
                State = (!string.IsNullOrEmpty(Request.Form["State"])) ? Convert.ToString(Request.Form["State"]).Trim() : string.Empty,
            };
            var entities = GetStates(searchModel);

            //Sorting  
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

            //total number of rows count 
            recordsTotal = entities.Count();
            //Paging   
            var data = entities.Skip(skip).Take(length).ToList();

            //Returning Json Data  
            return Json(new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = data });
        }

        private List<StateViewModel> GetStates(StateSearchModel searchModel)
        {

            if (searchModel != null && !string.IsNullOrEmpty(searchModel.State))
            {
                return _mapper.Map<List<StateViewModel>>(_context.States.Where(a => a.state == searchModel.State && a.isactive == true).OrderBy(o => o.state).ToList());
            }
            else
            {
                var state = _context.States.Where(x => x.isactive == true).ToList();
                var country = _context.countries.Where(x => x.isactive == true).ToList();
                var query = (from std in state
                             join countrys in country
                             on std.CountryId equals countrys.Id
                             select new
                             StateViewModel
                             {
                                 id=std.id,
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
               // return _mapper.Map<List<StateViewModel>>(_context.States.Where(m => m.isactive == true).OrderBy(o => o.state).ToList());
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
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                //model.createdby = GetUsername();
                //model.lastupdatedby = GetUsername();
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
                //model.lastupdatedby = GetUsername();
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
