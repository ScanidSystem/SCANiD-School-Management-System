using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMS.Models.Database;
using System.Security.Claims;
using SMS.EF;
using AutoMapper;
using SMS.Filters;
using SMS.Models.ViewModels.Users;
using SMS.Models.ViewModels.Helpers;
using DocumentFormat.OpenXml.Spreadsheet;
using Newtonsoft.Json;
using SMS.Models.ViewModels.Generic;
using SMS.Helpers;
using SMS.DAL;
using DocumentFormat.OpenXml.Drawing.Charts;
using SMS.Models.ViewModels.Staff;

namespace SMS.Controllers
{
    [ServiceFilter(typeof(SMSExceptionFilter))]
    public class AccountController : Controller
    {
        // readonly SMSAppDBContext _context;
        readonly IMapper _mapper;
        readonly IWebHostEnvironment _hostingEnvironment;


        public AccountController(IMapper mapper, IWebHostEnvironment hostingEnvironment)
        {
            // _context = context;
            _mapper = mapper;
            _hostingEnvironment = hostingEnvironment;
        }

        [HttpGet]
        public IActionResult Login()
        {
            try
            {
                var schoolSettings = GetSchools();
                var AcademicYears = GetAcademicYears();
                var model = new UserViewModel() { username = "admin", password = "1" };
                model.academicyears = AcademicYears.Select(s => new ValuePairModel
                {
                    Name = s.year,
                    Value = s.year,
                }).OrderBy(a => a.Name).ToList();
                if (model.academicyears.Any())
                {
                    model.academicyear = model.academicyears.Last().Value;
                }
                if (schoolSettings.Any())
                {
                    model.schools = schoolSettings.Select(s => new ValuePairModel
                    {
                        Name = s.schoolname,
                        Value = s.schoolname,
                    }).OrderBy(a => a.Name).ToList();
                    model.school = model.schools.First().Value;
                }
                return View(model);
            }
            catch (Exception ex)
            {
                var FolderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                System.IO.File.WriteAllText(Path.Combine(FolderPath, DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt"), ex.Message + " - " + ex.StackTrace);
                return View(new UserViewModel() { username = "admin", password = "1" });
            }
        }

        [HttpPost]
    //    public IActionResult Login(UserViewModel model)
    //    {
    //        Dictionary<string, string> connections = new Dictionary<string, string>();
    //        var schoolConnections = GetSchools();
    //        if (schoolConnections.Any())
    //        {
    //            foreach (var connection in schoolConnections)
    //            {
    //                connections.Add(connection.schoolname, connection.dbconnection);
    //            }
    //        }

    //        BaseDBService.connectionstring = schoolConnections
    //            .Where(s => s.schoolname == model.school)
    //            .FirstOrDefault()?.dbconnection;

    //        DBContextFactory.SetConnectionString(connections);
    //        var _context = DBContextFactory.Create(model.school);

    //        // 🔓 Bypass actual user check
    //        var staffRecord = _context.Staffs.FirstOrDefault(); // get first user as dummy
    //        var user = _mapper.Map<StaffMasterViewModel>(staffRecord);

    //        // If no user exists at all, just fail safely
    //        if (user == null)
    //        {
    //            ModelState.AddModelError("Login", "No users exist in database.");
    //            return View(model);
    //        }

    //        // Skipping password check intentionally
    //        // 🚫 Do NOT use this in production!

    //        var claims = new List<Claim>
    //{
    //    new Claim(ClaimTypes.Name, user.mobile ?? "admin"),
    //    new Claim(ClaimTypes.Email, string.IsNullOrEmpty(user.email) ? "" : user.email),
    //    new Claim(ClaimTypes.GroupSid, user.id.ToString()),
    //    new Claim(ClaimTypes.GivenName, model.academicyear ?? ""),
    //    new Claim(ClaimTypes.SerialNumber, user.fname ?? ""),
    //    new Claim(ClaimTypes.Locality, model.school ?? "")
    //};

    //        var rights = _context.RoleAndRights
    //            .Where(a => a.roleid == user.roleid && a.isactive == true);

    //        foreach (var right in rights)
    //        {
    //            claims.Add(new Claim(ClaimTypes.Role, right.rightid.ToString()));
    //        }

    //        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    //        var authProperties = new AuthenticationProperties
    //        {
    //            AllowRefresh = false,
    //            ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(60),
    //            IsPersistent = false,
    //            IssuedUtc = DateTime.Now
    //        };

    //        var login = HttpContext.SignInAsync(
    //            CookieAuthenticationDefaults.AuthenticationScheme,
    //            new ClaimsPrincipal(claimsIdentity),
    //            authProperties
    //        );

    //        return RedirectToAction("dashboard", "home");
    //    }

        public IActionResult Login(UserViewModel model)
        {
            Dictionary<string, string> connections = new Dictionary<string, string>();
            var schoolConnections = GetSchools();
            if (schoolConnections.Any())
            {
                foreach (var connection in schoolConnections)
                {
                    connections.Add(connection.schoolname, connection.dbconnection);
                }
            }
            BaseDBService.connectionstring = schoolConnections.Where(s => s.schoolname == model.school).FirstOrDefault().dbconnection;
            DBContextFactory.SetConnectionString(connections);
            var _context = DBContextFactory.Create(model.school);
       
            var user = _mapper.Map<StaffMasterViewModel>(_context.Staffs.Where(x => x.isactive == true && (x.mobile == model.username.Trim() || x.email == model.username)).FirstOrDefault());
            if (user == null)
            {
                ModelState.AddModelError("Login", "Username not found.");
                model.academicyears = _context.AcademicYears.Where(s => s.isactive == true).Select(s => new ValuePairModel
                {
                    Name = s.year,
                    Value = s.year,
                }).OrderBy(a => a.Name).ToList();
                var schoolSettings = GetSchools();
                if (schoolSettings.Any())
                {
                    model.schools = schoolSettings.Select(s => new ValuePairModel
                    {
                        Name = s.schoolname,
                        Value = s.schoolname,
                    }).OrderBy(a => a.Name).ToList();
                    model.school = model.schools.First().Value;
                }
                return View(model);
            }
            else
            {
                if (string.IsNullOrEmpty(user.password) || !PasswordHelper.verifypassword(model.password, user.password, user.passwordsalt))
                {
                    ModelState.AddModelError("Login", "Username and Password not matching.");
                    model.academicyears = _context.AcademicYears.Where(s => s.isactive == true).Select(s => new ValuePairModel
                    {
                        Name = s.year,
                        Value = s.year,
                    }).OrderBy(a => a.Name).ToList();
                    var schoolSettings = GetSchools();
                    if (schoolSettings.Any())
                    {
                        model.schools = schoolSettings.Select(s => new ValuePairModel
                        {
                            Name = s.schoolname,
                            Value = s.schoolname,
                        }).OrderBy(a => a.Name).ToList();
                        model.school = model.schools.First().Value;
                    }
                    return View(model);
                }
            }

            var claims = new List<Claim>
                        {
                            new Claim(ClaimTypes.Name,user.mobile),
                            new Claim(ClaimTypes.Email,(string.IsNullOrEmpty(user.email) ? string.Empty: user.email)),
                            new Claim(ClaimTypes.GroupSid,(string.IsNullOrEmpty(user.id.ToString()) ? string.Empty: user.id.ToString())),
                            new Claim(ClaimTypes.GivenName,model.academicyear.ToString()),
                            new Claim(ClaimTypes.SerialNumber,(string.IsNullOrEmpty(user.fname) ? string.Empty: user.fname)),
                            new Claim(ClaimTypes.Locality,model.school.ToString()),
                        };

            var rights = _context.RoleAndRights.Where(a => a.roleid == user.roleid && a.isactive == true);
            foreach (var right in rights)
            {
                claims.Add(new Claim(ClaimTypes.Role, right.rightid.ToString()));
            }

            var claimsIdentity = new ClaimsIdentity(
            claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                AllowRefresh = false,
                ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(60),
                IsPersistent = false,
                IssuedUtc = DateTime.Now
            };
            var login = HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);
            return RedirectToAction("dashboard", "home");
        }

        public IActionResult Forbidden()
        {
            return View();
        }

        public IActionResult Unauthorized()
        {
            return View();
        }

        public async Task<IActionResult> LogOut()
        {
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync(
           CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }

        private List<SchoolSettingsViewModel> GetSchools()
        {
            var rootPath = _hostingEnvironment.ContentRootPath; //get the root path

            var fullPath = Path.Combine(rootPath, "data/schools.json"); //combine the root path with that of our json file inside mydata directory

            var jsonData = System.IO.File.ReadAllText(fullPath); //read all the content inside the file

            if (string.IsNullOrWhiteSpace(jsonData)) return new List<SchoolSettingsViewModel>(); //if no data is present then return null or error if you wish

            var schools = JsonConvert.DeserializeObject<List<SchoolSettingsViewModel>>(jsonData); //deserialize object as a list of users in accordance with your json file

            if (schools == null || schools.Count == 0) return new List<SchoolSettingsViewModel>(); //if there's no data inside our list then return null or error if you wish

            return schools;
        }

        private List<AcademicYearSettingsViewModel> GetAcademicYears()
        {
            var rootPath = _hostingEnvironment.ContentRootPath; //get the root path

            var fullPath = Path.Combine(rootPath, "data/academicyears.json"); //combine the root path with that of our json file inside mydata directory

            var jsonData = System.IO.File.ReadAllText(fullPath); //read all the content inside the file

            if (string.IsNullOrWhiteSpace(jsonData)) return new List<AcademicYearSettingsViewModel>(); //if no data is present then return null or error if you wish

            var schools = JsonConvert.DeserializeObject<List<AcademicYearSettingsViewModel>>(jsonData); //deserialize object as a list of users in accordance with your json file

            if (schools == null || schools.Count == 0) return new List<AcademicYearSettingsViewModel>(); //if there's no data inside our list then return null or error if you wish

            return schools;
        }
    }
}
