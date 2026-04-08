using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.IdentityModel.Tokens;
using SMS.EF;
using SMS.Models.Database.Masters;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Masters;
using System.Threading.Tasks;

namespace SMS.Controllers
{
    public class DriverMasterController : BaseController
    {

        private readonly SMSAppDBContext _context;
        readonly IMapper _mapper;
        readonly IWebHostEnvironment _hostingEnvironment;

        public DriverMasterController(SMSAppDBContext context,IMapper mapper,IWebHostEnvironment webHost)
        {
            _context= context;
            _mapper= mapper;
            _hostingEnvironment= webHost;
        }
        public IActionResult Index()
        {
            return View();
        }


        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.State = new SelectList(_context.States.Where(x => x.isactive == true), "id", "state");
         
            return View(new DriverMasterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DriverMasterViewModel model)
        {
            if (ModelState.IsValid)
            {
                _context.driverMasters.Add(_mapper.Map<DriverMasterModel>(model));
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.State = new SelectList(_context.States.Where(x => x.isactive == true), "id", "state");
            return View();
        }

        [HttpGet]
        public IActionResult Edit(int Id)
        {
            if(Id > 0)
            {
                var query =  _mapper.Map<DriverMasterViewModel>(_context.driverMasters.Where(x => x.Id ==Id).FirstOrDefault());
                ViewBag.State = new SelectList(_context.States.Where(x => x.isactive == true), "id", "state",query.StateId);
                return View(query);
            }
            ModelState.AddModelError("", "Id Not Found");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Edit(DriverMasterViewModel model)
        {
            if (ModelState.IsValid)
            {
                _context.driverMasters.Update(_mapper.Map<DriverMasterModel>(model));
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.State = new SelectList(_context.States.Where(x => x.isactive == true), "id", "state", model.StateId);
            return View(model);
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

            var searchModel = new DriverMasterSearchModel
            {
                DriverMaster = (!string.IsNullOrEmpty(Request.Form["DriverMaster"])) ? Convert.ToString(Request.Form["DriverMaster"]).Trim() : string.Empty,
            };
            var entities = GetDriverList(searchModel);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(AdmissionTypeViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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


        public List<DriverMasterViewModel> GetDriverList(DriverMasterSearchModel Search)
        {
            if(!string.IsNullOrEmpty(Search.DriverMaster))
            {
                return _mapper.Map<List<DriverMasterViewModel>>(_context.driverMasters.Where(x=>x.Name!=null && x.Name.Contains(Search.DriverMaster)).OrderByDescending(x => x.Id).ToList());
            }
            return _mapper.Map<List<DriverMasterViewModel>>(_context.driverMasters.Where(x=>x.isactive==true).OrderByDescending(x=>x.Id).ToList());
        }

    }
}
