using AutoMapper;
using DocumentFormat.OpenXml.Office2010.CustomUI;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SMS.DAL.Interfaces;
using SMS.EF;
using SMS.Models.Database.Users;
using SMS.Models.Lookups;
using SMS.Models.ViewModels.Masters;
using SMS.Models.ViewModels.Student;
using SMS.Models.ViewModels.Users;
using System.Security.Claims;

namespace SMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MobileApiController : ControllerBase
    {
        private readonly ILogger<LoggerFactory> _logger;
        private readonly IMapper _mapper;
        readonly IConfiguration _configuration;
        readonly IFeesReportDBService _reportDBService;
        public readonly SMSAppDBContext _context;

        public MobileApiController(ILogger<LoggerFactory> logger, IConfiguration configuration, IFeesReportDBService reportDBService, SMSAppDBContext context,IMapper mapper)
        {
            _logger = logger;
            _configuration = configuration;
            _reportDBService = reportDBService;
            _context = context;
            _mapper = mapper;
        }

        [HttpGet("APIDashBoard")]
        public IActionResult APIDashBoard()
        {
            var dashBoard = new DashBoard();
            //var Students = _context.Students.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()).
            //                  Select(s => new StudentViewModel
            //                  { gender = s.gender });
            var Students = _context.Students.Where(x=>x.isactive==true && x.academicyear== "2024-2025").ToList();
            dashBoard.TotalStudent = Students.Count();
            dashBoard.TotalTeachers = _context.Staffs.Where(s => s.isactive == true).Count();
            var AbsentStudents = 0;
            var PresentStudents = 0;
            var Boys = 0;
            var Girls = 0;
            if (Students.Any())
            {
                Girls = Students.Where(s => s.gender == Gender_Code_Lookup.Female).Count();
                Boys = Students.Where(s => s.gender == Gender_Code_Lookup.Male).Count();
            }
            dashBoard.TotalGirl = Girls;
            dashBoard.TotalBoy = Boys;
            dashBoard.AbsentStudents = AbsentStudents;
            dashBoard.PresentStudents = PresentStudents;
            return Ok(new { Status = StatusCodes.Status200OK, Data = dashBoard });

        }


        [HttpPost]
        [Route("UserAPI")]
        [Authorize(Roles = "SuperAdmin")]
        public IActionResult UserAPI([FromBody] UserModel user)
        {
            if (ModelState.IsValid)
            {
               user.isactive = true;
                //user.createdby=""
                user.createdon = DateTime.Now;
                //user.lastupdatedby = "";
                user.lastupdatedon = DateTime.Now;  
                _context.Users.Add(user);
                _context.SaveChanges();
               return Ok(new {StatusCodes.Status200OK,message="User save successfully"});
            }
            return Ok(new { StatusCodes.Status401Unauthorized, message = "Only Admin have access", user });
        }

        




        //private string? GetAcademicYear()
        //{
        //    if (User.Identity.IsAuthenticated)
        //    {
        //        return User.Claims.Where(i => i.Type == ClaimTypes.GivenName).FirstOrDefault().Value;
        //    }
        //    return string.Empty;
        //}
    }
}
