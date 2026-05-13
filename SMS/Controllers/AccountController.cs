using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using AutoMapper;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.Office2016.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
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

            var userId = model.UserId?.Trim().ToLower();

            var user =  _appDBContext.Users
                .Where(u => u.UserId != null && u.UserId.ToLower() == userId && u.isactive).IgnoreQueryFilters().FirstOrDefault();
           
           
            
            if (user == null ||
                new PasswordHasher<UserModel>().VerifyHashedPassword(user, user.password ?? string.Empty, model.Password)
                != PasswordVerificationResult.Success)
            {
                ModelState.AddModelError(string.Empty, "The credentials you entered are not valid. Please try again.");
                return View(model);
            }

            var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.personname ?? string.Empty),
                    new Claim("UserId", user.UserId ?? string.Empty),
                    new Claim("LoginId", user.Id.ToString()),
                    new Claim("OrgId", user.OrgId.ToString()),  
                    new Claim(ClaimTypes.GivenName, user.Academicyear.ToString()),
                    new Claim(ClaimTypes.Locality, "SurajLocality")
                };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            var authProps = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(30),
                AllowRefresh = true,
            };
        
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProps);

            return RedirectToAction("Dashboard", "Home");
        }
        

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

            if (!Regex.IsMatch(refere.oldrefreshtoken, "^[a-zA-Z0-9]+$"))
            {
                return Ok(new { StatusCodes.Status400BadRequest, message = "400 Bad Request - Invalid refresh token format" });
            }

            var query = _appDBContext.RefreshToken.Where(x => x.TokenId == refere.oldtoken && x.RefreshUserToken == refere.oldrefreshtoken).Select(x => new
            {
                UserId = x.UserId,
            }).FirstOrDefault();

            if (query != null)
            {
                var userdetail = _appDBContext.Users.FirstOrDefault(x => x.Id == query.UserId);


                if (userdetail == null)
                {
                    return Ok(new { StatusCodes.Status401Unauthorized, message = "401 Unauthorized" });
                }
                if (userdetail.isactive == false)
                {
                    return Ok(new { StatusCodes.Status401Unauthorized, message = "401 Unauthorized" });
                }
                var userRole = _appDBContext.Roles.FirstOrDefault(role => role.id == userdetail.RoleId);
                if (userRole?.isactive == false)
                {
                    return Ok(new { StatusCodes.Status401Unauthorized, message = "401 Unauthorized" });
                }
                if (userRole == null)
                {
                    return Ok(new { StatusCodes.Status401Unauthorized, message = "401 Unauthorized" });
                }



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
            var rootPath = _hostingEnvironment.ContentRootPath;

            var fullPath = Path.Combine(rootPath, "data/schools.json");

            var jsonData = System.IO.File.ReadAllText(fullPath);

            if (string.IsNullOrWhiteSpace(jsonData)) return new List<SchoolSettingsViewModel>();

            var schools = JsonConvert.DeserializeObject<List<SchoolSettingsViewModel>>(jsonData);

            if (schools == null || schools.Count == 0) return new List<SchoolSettingsViewModel>();

            return schools;
        }

        private List<AcademicYearSettingsViewModel> GetAcademicYears()
        {
            var rootPath = _hostingEnvironment.ContentRootPath;

            var fullPath = Path.Combine(rootPath, "data/academicyears.json");

            var jsonData = System.IO.File.ReadAllText(fullPath);

            if (string.IsNullOrWhiteSpace(jsonData)) return new List<AcademicYearSettingsViewModel>();

            var schools = JsonConvert.DeserializeObject<List<AcademicYearSettingsViewModel>>(jsonData);

            if (schools == null || schools.Count == 0) return new List<AcademicYearSettingsViewModel>();

            return schools;
        }
    }
}
