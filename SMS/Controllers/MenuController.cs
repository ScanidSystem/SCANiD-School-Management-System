using AutoMapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SMS.EF;
using SMS.Models.Database.Menu;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Masters;

namespace SMS.Controllers
{
    public class MenuController : BaseController
    {
        private readonly SMSAppDBContext _context;
        private readonly IMapper _mapper;

        public MenuController(SMSAppDBContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public IActionResult Index()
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

           
            var entities = GetMenulist();

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(MenuMasterViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<MenuMasterViewModel> GetMenulist()
        {
                return _mapper.Map<List<MenuMasterViewModel>>(_context.menuMaster.Where(m => m.isactive == true).OrderByDescending(x=>x.Id).ToList());
            
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.MenuId = new SelectList(_context.menuMaster.Where(x => x.isactive == true && x.ParentId==null), "Id", "Title");
            return View(new MenuMasterCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MenuMasterCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                MenuMasterModel menuMaster = new MenuMasterModel()
                {
                    Id = model.Id,
                    ParentId = model.ParentId,
                    Title = model.Title,
                    ControllerName = model.ControllerName,
                    ActionName = model.ActionName,
                    IconClass = model.IconClass,
                    DisplayOrder = model.DisplayOrder,

                };

                _context.menuMaster.Add(menuMaster);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Edit(int Id)
        {
            var query=_mapper.Map<MenuMasterViewModel>(_context.menuMaster.Where(x=>x.Equals(Id)).ToList()); 
            return View(query);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(MenuMasterViewModel model)
        {
            if (ModelState.IsValid)
            {
                _context.menuMaster.Update(_mapper.Map<MenuMasterModel>(model));
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View();
        }


    }
}
