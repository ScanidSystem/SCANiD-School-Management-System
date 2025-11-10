using AutoMapper;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.Office2016.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using SMS.DAL;
using SMS.EF;
using SMS.Filters;
using SMS.Helpers;
using SMS.Models.Database;
using SMS.Models.Database.Users;
using SMS.Models.ViewModels.Generic;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;
using SMS.Models.ViewModels.Staff;
using SMS.Models.ViewModels.Users;
using System.Data.Entity;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace SMS.Controllers
{
   [ServiceFilter(typeof(SMSExceptionFilter))]
    public class AccountController : Controller
    {
        readonly IMapper _mapper;
        readonly IWebHostEnvironment _hostingEnvironment;
        readonly SMSAppDBContext _appDBContext;
        private readonly IConfiguration _configuration;
       

        public AccountController(IMapper mapper, IWebHostEnvironment hostingEnvironment, SMSAppDBContext appDBContext, IConfiguration configuration)
        {
            // _context = context;
            _mapper = mapper;
            _hostingEnvironment = hostingEnvironment;
            _appDBContext = appDBContext;
            _configuration = configuration;
          
        }

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(UserLogin model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Normalize input
            var userId = model.UserId?.Trim().ToLower();

            // Find user (case-insensitive)
            var user = _appDBContext.Users
                .SingleOrDefault(u => u.UserId!=null &&u.UserId.ToLower() == userId && u.isactive);

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid username or password.");
                return View(model);
            }

            // Verify password
            var passwordHasher = new PasswordHasher<UserModel>();
            var verification = passwordHasher.VerifyHashedPassword(user, user.password ?? string.Empty, model.Password);

            if (verification == PasswordVerificationResult.Success)
            {
                var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, user.personname ?? string.Empty),
                        new Claim("UserId", user.UserId ?? string.Empty),
                        new Claim("LoginId", user.Id.ToString()),
                        new Claim("OrgId", user.OrgId.ToString()),
                        new Claim(ClaimTypes.GivenName,"2024-2025"),
                        new Claim(ClaimTypes.Locality, "SurajLocality")
                    };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                // Optional: make login persistent
                var authProps = new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(2)
                };

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProps);

                return RedirectToAction("Dashboard", "Home");
            }

            // Invalid password
            ModelState.AddModelError("", "Invalid username or password.");
            return View(model);
        }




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



        //[HttpPost]
        //public IActionResult Login(UserViewModel model)
        //{
        //    //     🔓 Bypass actual user check
        //    var staffRecord = _appDBContext.Staffs.FirstOrDefault();
        //    //get first user as dummy
        //    var user = _mapper.Map<StaffMasterViewModel>(staffRecord);

        //    //    If no user exists at all, just fail safely
        //    if (user == null)
        //    {
        //        ModelState.AddModelError("Login", "No users exist in database.");
        //        return View(model);
        //    }

        //    //    Skipping password check intentionally
        //    //     🚫 Do NOT use this in production!

        //    var claims = new List<Claim>
        //    {
        //        new Claim(ClaimTypes.Name, user.mobile ?? "admin"),
        //        new Claim(ClaimTypes.Email, string.IsNullOrEmpty(user.email) ? "" : user.email),
        //        new Claim(ClaimTypes.GroupSid, user.id.ToString()),
        //        new Claim(ClaimTypes.GivenName, model.academicyear ?? ""),
        //        new Claim(ClaimTypes.SerialNumber, user.fname ?? ""),
        //        new Claim(ClaimTypes.Locality, model.school ?? "")
        //    };

        //    var rights = _appDBContext.RoleAndRights
        //        .Where(a => a.roleid == user.roleid && a.isactive == true);

        //    foreach (var right in rights)
        //    {
        //        claims.Add(new Claim(ClaimTypes.Role, right.rightid.ToString()));
        //    }

        //    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        //    var authProperties = new AuthenticationProperties
        //    {
        //        AllowRefresh = false,
        //        ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(60),
        //        IsPersistent = false,
        //        IssuedUtc = DateTime.Now
        //    };

        //    var login = HttpContext.SignInAsync(
        //        CookieAuthenticationDefaults.AuthenticationScheme,
        //        new ClaimsPrincipal(claimsIdentity),
        //        authProperties
        //    );

        //    return RedirectToAction("dashboard", "home");
        //}


        [HttpPost]
        [Route("APILogin")]
        [AllowAnonymous]
        [HttpPost("api/login")]
        public IActionResult APILogin([FromBody] UserViewModel model)
        {
            if (model == null || string.IsNullOrEmpty(model.username) || string.IsNullOrEmpty(model.password))
            {
                return Unauthorized(new { message = "User ID and password are required." });
            }

            // Step 1: Find user with organization and role
            var userWithDetails = (from user in _appDBContext.Users
                                   join org in _appDBContext.organizationMaster
                                       on user.OrgId equals org.Id
                                   join role in _appDBContext.Roles
                                       on user.RoleId equals role.id
                                   where user.UserId == model.username
                                   select new
                                   {
                                       user,
                                       org,
                                       role
                                   }).FirstOrDefault();

         
            if (userWithDetails == null)
            {
                return Unauthorized(new { message = "Invalid username or password." });
            }

  
            if (userWithDetails.org.isactive == false || userWithDetails.user.isactive == false)
            {
                return Unauthorized(new { message = "User or organization is inactive. Contact admin." });
            }

          
            var token = GenerateAccessToken(userWithDetails.user.personname, userWithDetails.role.role);
            var refreshToken = GenerateRefreshToken(userWithDetails.user.Id);

         
            var response = new
            {
                userId = userWithDetails.user.UserId,
                userEmail = userWithDetails.user.emailid,
                contactNo = userWithDetails.user.contact,
                userName = userWithDetails.user.personname,
                userIsActive = userWithDetails.user.isactive,
                orgId = userWithDetails.org.Id,
                orgName = userWithDetails.org.Name,
                orgIsActive = userWithDetails.org.isactive,
                roleId = userWithDetails.role.id,
                roleType = userWithDetails.role.role,
                userKey = userWithDetails.user.Id
            };

           
            HttpContext.Session.SetInt32("OrganisationId", userWithDetails.org.Id);
            HttpContext.Session.SetInt32("UserId", userWithDetails.user.Id);
            HttpContext.Session.SetString("UserName", userWithDetails.user.personname);

            return Ok(new
            {
                result = response,
                token,
                refreshToken,
                message = "Login successful."
            });
        }




        //public IActionResult APILogin([FromBody] UserViewModel model)
        //{
        //    if (model == null || string.IsNullOrEmpty(model.username) || string.IsNullOrEmpty(model.password))
        //    {
        //        return Ok(new { StatusCodes.Status401Unauthorized, message = "User id and password is wrong" });
        //    }

        //    var result = (from user in _appDBContext.Users
        //                  join org in _appDBContext.organizationMaster
        //              on user.org_Id equals org.Id
        //                  join role in _appDBContext.Roles
        //                  on user.RoleId equals role.id
        //                  where user.username == model.username && user.password == model.password // Compare with hashed password
        //                  select new
        //                  {
        //                      userId = user.username,
        //                      UserEmailId = user.emailid,
        //                      usercontactNo = user.contact,
        //                      UserName = user.personname,
        //                      userisactive = user.isactive,
        //                      OrgId = org.Id,
        //                      OrganizationName = org.Name,
        //                      OrgIsActive = org.isactive,
        //                      RoleId = role.id,
        //                      RoleType = role.role,
        //                      userkey= user.usercode,


        //                  }).FirstOrDefault();
        //    var token= GenerateAccessToken(result.UserName, result.RoleType);
        //    var referesh = GenerateRefreshToken(result.userkey);

        //    if ((result.OrgIsActive) == false || result.userisactive == false || result.userisactive == null)
        //    {
        //        return Unauthorized(new
        //        {
        //            Message = "Contact the administrator"
        //        });
        //    }

        //    if (result == null)
        //    {
        //        return Ok(new { StatusCodes.Status401Unauthorized, message = "credentials are wrong" });
        //    }
        //    HttpContext.Session.SetInt32("OrganisationId", result.OrgId);
        //    HttpContext.Session.SetInt32("UserId", result.userkey);
        //    HttpContext.Session.SetString("UserName", result.UserName);


        //    return Ok(new { result,token, referesh, StatusCodes.Status200OK, message = "Login successfully" });
        //}


        public string GenerateAccessToken(string username,string Role)
        {
            var claims = new[]
            {
                new Claim (ClaimTypes. Name, username),
                new Claim (ClaimTypes. Role, Role),
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Key"]));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration["JWT:AccessTokenExpiryMinutes"]));

            var token = new JwtSecurityToken(
                issuer: _configuration["JWT: Issuer"],
                audience: _configuration["JWT: Audience"],
                claims: claims,
                expires: expires,
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);

        }

        public string GenerateRefreshToken(int userId)
        {
            
                var tokenId = Guid.NewGuid().ToString();

                var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

                // Set the expiry for the refresh token

                var expiryDays = Convert.ToInt32(5);

                var expiryDate = DateTime.UtcNow.AddDays(expiryDays);

                var token = new RefreshToken
                {
                    UserId = userId,
                    TokenId = tokenId,
                    RefreshUserToken = refreshToken,
                    Createon = DateTime.Now
                };

                _appDBContext.RefreshToken.Add(token);
                _appDBContext.SaveChanges();
                return refreshToken;
          
            
        }
        public IActionResult Forbidden()
        {
            return View();
        }

        [HttpPost]
        public IActionResult GetRefreshToken([FromBody] APIRefreshToken refere)
        {
            
            if (string.IsNullOrWhiteSpace(refere.oldtoken) || string.IsNullOrWhiteSpace(refere.oldrefreshtoken))
            {
               return Ok(new {StatusCodes.Status401Unauthorized,message= "401 Unauthorized - Missing token or refresh token" });
            }

            if (refere.oldtoken.Length < 32 || refere.oldrefreshtoken.Length > 256)
            {
                return Ok(new { StatusCodes.Status400BadRequest, message = "400 Bad Request - Invalid refresh token length" });
            }

            // Optional: Regex check (only alphanumeric)
            if (!Regex.IsMatch(refere.oldrefreshtoken, "^[a-zA-Z0-9]+$"))
            {
                return Ok(new { StatusCodes.Status400BadRequest, message = "400 Bad Request - Invalid refresh token format" });
            }

            // Token logic goes here
            var query = _appDBContext.RefreshToken.Where(x => x.TokenId == refere.oldtoken && x.RefreshUserToken == refere.oldrefreshtoken).Select(x => new
            {
                UserId = x.UserId,
            }).FirstOrDefault();

            if (query != null)
            {
                // Get the user by usercode
                var userdetail = _appDBContext.Users.FirstOrDefault(x => x.Id == query.UserId);


                if (userdetail == null)
                {
                    // Handle not found user
                    //return "401 Unauthorized";
                    return Ok(new { StatusCodes.Status401Unauthorized, message = "401 Unauthorized" });
                }
                if (userdetail.isactive == false)
                {
                    // Handle not found user
                    return Ok(new { StatusCodes.Status401Unauthorized, message = "401 Unauthorized" });
                }
                // Get the role using user's RoleId
                var userRole = _appDBContext.Roles.FirstOrDefault(role => role.id == userdetail.RoleId);
              //  bool? roleIsActive = string.IsNullOrEmpty(userRole.isactive)? (bool?)null: Convert.ToBoolean(userRole.isactive);
                if (userRole?.isactive == false)
                {
                    // Handle missing role
                    return Ok(new { StatusCodes.Status401Unauthorized, message = "401 Unauthorized" });
                }
                if (userRole == null)
                {
                    // Handle missing role
                    return Ok(new { StatusCodes.Status401Unauthorized, message = "401 Unauthorized" });
                }

                // Generate tokens
                //refere.newtoken =_tokenService.GenerateAccessRefreshToken(userdetail.username, userRole.role);
                //refere.newrefreshtoken = GenerateRefreshToken(userdetail.usercode);


            }
            return Ok(new {refere,StatusCodes.Status200OK, message="Successfully generat refresh token"});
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
