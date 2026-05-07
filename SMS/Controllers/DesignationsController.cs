using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SMS.EF;
using SMS.Models.Database.Staff;
using SMS.Models.ViewModels.Masters;
using SMS.Models.ViewModels.Staff;

namespace SMS.Controllers
{
    public class DesignationsController : BaseController
    {
        private readonly SMSAppDBContext _context;
        private readonly IMapper _mapper;

        public DesignationsController(SMSAppDBContext context, IMapper mapper)
        {
            this._context = context;
            this._mapper = mapper;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View(new DesignationViewModel());
        }


        [HttpPost]
        public IActionResult Create(DesignationViewModel model)
        {
            if (ModelState.IsValid)
            {
                model.isactive = true;
                model.createdby = GetUsername();
                model.createdon = DateTime.Now;
                _context.Designations.Add(_mapper.Map<DesignationModel>(model));
                _context.SaveChanges();
                return RedirectToAction("Index");

            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Edit(int Id)
        {
            var model = _mapper.Map<DesignationViewModel>(_context.Designations.Where(x => x.id == Id).FirstOrDefault());
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(DesignationViewModel model)
        {
            if (ModelState.IsValid)
            {
                model.isactive = true;
                model.lastupdatedby = GetUsername();
                model.lastupdatedon = DateTime.Now;
                _context.Designations.Update(_mapper.Map<DesignationModel>(model));
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        public IActionResult Read(string draw, string start, int length)
        {

            var sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
            var sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
            var searchValue = Request.Form["search[value]"].FirstOrDefault();

            int skip = start != null ? Convert.ToInt32(start) : 0;
            int recordsTotal = 0;


            var q = (!string.IsNullOrEmpty(Request.Form["Name"])) ? Convert.ToString(Request.Form["Name"]).Trim() : string.Empty;
           
            var entities = Getdesignation(q);

            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(DesignationViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<DesignationViewModel> Getdesignation(string q)
        {

            if (q != null && !string.IsNullOrEmpty(q))
            {
                return _mapper.Map<List<DesignationViewModel>>(_context.Designations.Where(x => x.isactive == true && (string.IsNullOrEmpty(q) || (x.desig != null && x.desig.Contains(q)))));

            }
            else
            {
                return _mapper.Map<List<DesignationViewModel>>(_context.Designations.Where(m => m.isactive == true).OrderByDescending(o => o.desig).ToList());
            }
        }

    }
}
