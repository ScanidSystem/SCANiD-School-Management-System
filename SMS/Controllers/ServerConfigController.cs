using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SMS.DAL.Interfaces;
using SMS.EF;
using SMS.Models.Database.Attendance;
using SMS.Models.Database.Masters;
using SMS.Models.ViewModels.Attendance;
using SMS.Models.ViewModels.Masters;

namespace SMS.Controllers
{
    public class ServerConfigController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;
        readonly IWebHostEnvironment _hostingEnvironment;
        readonly IAttendanceDBService _attendanceDBService;

        public ServerConfigController(IConfiguration configuration, IMapper mapper,
            IWebHostEnvironment hostingEnvironment, IAttendanceDBService attendanceDBService)
        {
            _configuration = configuration;
            _mapper = mapper;
            _hostingEnvironment = hostingEnvironment;
            _attendanceDBService = attendanceDBService;
        }

        public IActionResult Details()
        {
            var _context = GetContext();
            var model = _mapper.Map<ServerConfigViewModel>(_context.ServerConfigs.FirstOrDefault());
            if (model == null) { model = new ServerConfigViewModel(); }
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Details(ServerConfigViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (model.id == 0)
                {
                    model.createdby = GetUsername();
                    model.createdon = DateTime.Now;
                    model.updatedon = DateTime.Now;
                    model.updatedby = GetUsername();
                    _context.ServerConfigs.Add(_mapper.Map<ServerConfigModel>(model));
                    _context.SaveChanges();
                }
                else
                {
                    model.updatedon = DateTime.Now;
                    model.updatedby = GetUsername();
                    _context.ServerConfigs.Update(_mapper.Map<ServerConfigModel>(model));
                    _context.SaveChanges();
                }
                TempData["SuccessMessage"] = "Server Configurations saved successfully";
                return RedirectToAction("details");
            }
            return View(model);
        }
    }
}
