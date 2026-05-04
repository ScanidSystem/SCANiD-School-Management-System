    using AspNetCoreGeneratedDocument;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SMS.DAL.Interfaces;
using SMS.EF;
using SMS.Models.Database.Audite;
using SMS.Models.ViewModels.Audit;

namespace SMS.Controllers
{
    public class AuditController : Controller
    {
        private readonly SMSAppDBContext _context;
        private readonly IMapper _mapper;
        private readonly IStaffDBService _staffDBService;
       

        public AuditController(IMapper mapper, SMSAppDBContext context,IStaffDBService staffDBService)
        {
            _mapper = mapper;
            _context = context;
            _staffDBService = staffDBService;
        }

        public IActionResult Index(string AuditKey)
        {
            if (string.IsNullOrEmpty(AuditKey))
            {
                return PartialView("_AuditLogPartial", new List<AuditLog>()); // or handle error
            }
            // var result=_staffDBService.AuditAsync(tbl, AuditKey);

            var result = _mapper.Map<List<AuditLogViewModel>>(_context.AuditLog.Where(x => x.AuditKey == AuditKey).ToList());

             //return PartialView("_AuditLogPartial", result);
            return Json(result);

            
        }
    }
}
