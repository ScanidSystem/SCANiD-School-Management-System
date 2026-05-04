using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SMS.DAL.Interfaces;
using SMS.EF;
using SMS.Models.Database.Attendance;
using SMS.Models.Database.Masters;
using SMS.Models.ViewModels.Attendance;
using SMS.Models.ViewModels.Masters;
using Microsoft.Extensions.Configuration;
using System.Linq;
using System;

namespace SMS.Controllers
{
    public class ServerConfigController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;
        readonly IWebHostEnvironment _hostingEnvironment;
        readonly IAttendanceDBService _attendanceDBService;
        readonly SMSAppDBContext _context;

        public ServerConfigController(IConfiguration configuration, IMapper mapper,
            IWebHostEnvironment hostingEnvironment, IAttendanceDBService attendanceDBService, SMSAppDBContext context)
        {
            _configuration = configuration;
            _mapper = mapper;
            _hostingEnvironment = hostingEnvironment;
            _attendanceDBService = attendanceDBService;
            _context = context;
        }

        public IActionResult Details()
        {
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
