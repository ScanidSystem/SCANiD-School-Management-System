using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SMS.EF;
using SMS.Models.Database.Users;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Users;

namespace SMS.Controllers
{
    public class UserDetailController : Controller
    {
        private readonly SMSAppDBContext _context;
        private readonly IMapper _mapper;

        public UserDetailController(SMSAppDBContext context, IMapper mapper)
        {
           this. _context = context;
           this._mapper = mapper;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Details(int Id)
        {

            if (Id == 0)
            {
                ModelState.AddModelError("Id", " Id Not Found");
            }
            var query= await _context.Users.FindAsync(Id);
            return View(query);

        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Role = new SelectList(_context.Roles.Where(x => x.isactive == true).ToList(), "id", "role");
            ViewBag.Organization = new SelectList(_context.organizationMaster.Where(x => x.isactive == true).ToList(), "Id", "Name");

            return View(new UserDetailViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserDetailViewModel model)
        {
            if (ModelState.IsValid)
            {
                string hashedPassword = HashPassword(model.Password??"");
                model.Password = hashedPassword; 

                var userEntity = _mapper.Map<UserModel>(model);
                _context.Users.Add(userEntity);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            }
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

            var searchModel = new UserDetailSeachModel
            {
                UserName = (!string.IsNullOrEmpty(Request.Form["UserName"])) ? Convert.ToString(Request.Form["Section"]).Trim() : string.Empty,
            };
            var entities = GetUserDetaillist(searchModel);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(UserDetailSeachModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<UserDetailViewModel> GetUserDetaillist(UserDetailSeachModel searchModel)
        {
            if (searchModel != null && !string.IsNullOrEmpty(searchModel.UserName))
            {
                return _mapper.Map<List<UserDetailViewModel>>(_context.Users.Where(a => a.personname == searchModel.UserName && a.isactive == true).OrderBy(o => o.personname).ToList());
            }
            else
            {
                var query = (from orgn in _context.organizationMaster
                             join usr in _context.Users
                                 on orgn.Id equals usr.OrgId
                             where orgn.isactive && usr.isactive
                             orderby usr.Id descending
                             select new UserDetailViewModel
                             {
                                 Id = usr.Id,
                                 UserId = usr.UserId,
                                 AuditKey = usr.AuditKey,
                                 Password = usr.password ?? string.Empty,
                                 personname = usr.personname,
                                 contact = usr.contact ?? string.Empty,
                                 emailid = usr.emailid ?? string.Empty,
                                 OrgId = usr.OrgId,
                                 RoleId = usr.RoleId ?? 0,
                                 createdon = usr.createdon,
                                 createdby = usr.createdby,
                                 lastupdatedon = usr.lastupdatedon,
                                 lastupdatedby = usr.lastupdatedby,
                                 OrgnizationName = orgn.Name
                             })
             .ToList();


                return _mapper.Map<List<UserDetailViewModel>>(query);

            }
        }





        public string HashPassword(string password)
        {
            var passwordHasher = new PasswordHasher<object>();
            string hashedPassword = passwordHasher.HashPassword("null", password);
            return hashedPassword;
        }

    }
}
