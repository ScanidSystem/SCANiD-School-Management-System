using AutoMapper;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;
using SMS.EF;
using System.Linq;

namespace SMS.Controllers
{
    public class ValidateController : Controller
    {
        private readonly SMSAppDBContext _context;
        private readonly IMapper _mapper;

        public ValidateController(SMSAppDBContext context,IMapper mapper) 
        {
            _context = context;
            _mapper = mapper;
        } 
        public IActionResult Index()
        {
            return View();
        }
        [AcceptVerbs("GET", "POST")]
        public IActionResult CheckUserId(string UserId)
        {
            if (_context.Users.Any(u=>u.UserId==UserId))
            {
                return Json($"User ID '{UserId}' is already taken.");
            }
            return Json(true);
        }
    }
}
