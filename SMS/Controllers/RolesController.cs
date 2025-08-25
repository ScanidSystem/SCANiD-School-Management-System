using AutoMapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Mvc;
using SMS.EF;
using SMS.Models.Database.Masters;
using SMS.Models.Database.RolesAndRights;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;
using SMS.Models.ViewModels.RolesAndRights;

namespace SMS.Controllers
{
    public class RolesController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public RolesController(IConfiguration configuration, IMapper mapper)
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
            ViewBag.Masters = _context.Roles.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.role,
                Value = s.role,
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

            var searchModel = new RoleRightSearchModel
            {
                role = (!string.IsNullOrEmpty(Request.Form["role"])) ? Convert.ToString(Request.Form["role"]).Trim() : string.Empty,
            };
            var entities = GetRoles(searchModel);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(RoleViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<RoleViewModel> GetRoles(RoleRightSearchModel searchModel)
        {
            var _context = GetContext();
            if (searchModel != null && !string.IsNullOrEmpty(searchModel.role))
            {
                return _mapper.Map<List<RoleViewModel>>(_context.Roles.Where(a => a.role == searchModel.role && a.isactive == true).OrderBy(o => o.role).ToList());
            }
            else
            {
                return _mapper.Map<List<RoleViewModel>>(_context.Roles.Where(m => m.isactive == true).OrderBy(o => o.role).ToList());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new RoleViewModel());
        }

        [HttpPost]
        public IActionResult Create(RoleViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.Roles.Where(s => s.isactive == true && s.role.ToLower() == model.role.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Role with same name already exists";
                    return View(model);
                }
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.Roles.Add(_mapper.Map<RoleModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "New Role created successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }

        [HttpGet]
        [Route("roles/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var _context = GetContext();
            var model = _mapper.Map<RoleViewModel>(_context.Roles.Where(s => s.id == id).FirstOrDefault());
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(RoleViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.Roles.Where(s => s.isactive == true && s.id != model.id && s.role.ToLower() == model.role.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Role with same name already exists";
                    return View(model);
                }
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.Roles.Update(_mapper.Map<RoleModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Role record updated successfully";
                return RedirectToAction("all");
            }
            return View(model);
        }
    }
}
