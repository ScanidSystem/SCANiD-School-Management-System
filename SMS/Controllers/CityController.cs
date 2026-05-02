using AspNetCoreGeneratedDocument;
using AutoMapper;
using DocumentFormat.OpenXml.Office2010.CustomUI;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SMS.EF;
using SMS.Models.Database.Masters;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Masters;

namespace SMS.Controllers
{
    public class CityController : BaseController
    {
        private readonly SMSAppDBContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        public CityController(SMSAppDBContext context,IMapper mapper,IConfiguration configuration) 
        {
            this._context = context;
            this._mapper= mapper;
            this._configuration= configuration;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.country = new SelectList(_context.countries.Where(x => x.isactive == true).ToList(), "Id", "CountryName");
            ViewBag.State = new SelectList(_context.States.Where(x => x.isactive == true), "id", "state");
            return View(new CityViewModel());
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Create(CityViewModel model)
        {
            if (ModelState.IsValid)
            {
                model.OrgId = _context.CurrentOrg();
                _context.cityModels.Add(_mapper.Map<CityModel>(model));
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Edit(int Id)
        {
            if (Id < 0)
            {
                ModelState.AddModelError("Id", "Id not found");
            }
            if (Id > 0)
            {
                var model = _mapper.Map<CityViewModel>(_context.cityModels.Where(s => s.Id == Id && s.isactive == true).FirstOrDefault());
                ViewBag.country = new SelectList(_context.countries.Where(x => x.isactive == true).ToList(), "Id", "CountryName", model.CountryId);
                ViewBag.State = new SelectList(_context.States.Where(x => x.isactive == true), "id", "state");
                return View(model);
            }
            return View(new CityViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Edit(CityViewModel model)
        {
            if (ModelState.IsValid)
            {
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = null;
                _context.cityModels.Update(_mapper.Map<CityModel>(model));
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        public IActionResult Delete(int Id)
        {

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

            //var searchModel = (!string.IsNullOrEmpty(Request.Form["AcademicYear"])) ? Convert.ToString(Request.Form["AcademicYear"]).Trim() : string.Empty;
           
            var entities = GetCityList();

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(CityViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<CityViewModel> GetCityList()
        {
            var  query=    (from city in _context.cityModels.Where(x => x.isactive == true).ToList()
                            join st in _context.States.Where(x => x.isactive == true).ToList()
                                on city.StateId equals st.id
                                join cntry in _context.countries.Where(x => x.isactive == true).ToList()
                                on city.CountryId equals cntry.Id select new CityViewModel
                                {
                                    Id = city.Id,
                                    AuditKey=city.AuditKey,
                                    CountryId = city.CountryId,
                                    StateId=city.StateId,
                                    CityName= city.CityName,
                                    CountryName= cntry.CountryName,
                                    StateName=st.state,
                                    createdby=city.createdby,
                                    isactive=city.isactive,
                                    createdon=city.createdon,
                                    lastupdatedby=city.lastupdatedby,
                                    lastupdatedon=city.lastupdatedon,
                                }
                            ).ToList();
            return query;
        }
    }
}