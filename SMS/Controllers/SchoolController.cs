using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SMS.EF;
using SMS.Models.Database.Masters;
using SMS.Models.Database.StudentPromotion;
using SMS.Models.ViewModels.Exams;
using SMS.Models.ViewModels.Generic;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;
using SMS.Models.ViewModels.StudentPromotion;
using System.Collections.Generic;
using System.Security.Claims;

namespace SMS.Controllers
{
    public class SchoolController : BaseController
    {
        public readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public SchoolController(SMSAppDBContext dbContext,IConfiguration configuration, IMapper mapper)
        {
            _context = dbContext;
            _configuration = configuration;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult All()
        {
            ViewBag.id = _context.Schools.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.Id.ToString(),
                Value = s.Id.ToString()
            }).OrderBy(a => a.Name).ToList();

            ViewBag.SchoolName = _context.Schools.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.schoolname,
                Value = s.schoolname,
            }).OrderBy(a => a.Name).ToList();

            return View();
        }

        public IActionResult Read()
        {
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Request.Form["start"].FirstOrDefault();
            var length = Request.Form["length"].FirstOrDefault();

            int skip = start != null ? Convert.ToInt32(start) : 0;
            int pageSize = length != null ? Convert.ToInt32(length) : 10;

            var school = Request.Form["school"].FirstOrDefault();
            var sectionId = Request.Form["sectionId"].FirstOrDefault();

            var query = _context.Schools.AsQueryable();

            if (!string.IsNullOrEmpty(school))
            {
                query = query.Where(x => x.schoolname == school);
            }

            if (!string.IsNullOrEmpty(sectionId))
            {
                query = query.Where(x => x.Id.ToString() == sectionId);
            }

            int recordsTotal = _context.Schools.Count();
            int recordsFiltered = query.Count();

            var sortColumnIndex = Request.Form["order[0][column]"].FirstOrDefault();
            var sortDirection = Request.Form["order[0][dir]"].FirstOrDefault();

            var sortColumn = Request.Form[$"columns[{sortColumnIndex}][data]"].FirstOrDefault();

            if (!string.IsNullOrEmpty(sortColumn))
            {
                switch (sortColumn.ToLower())
                {
                    case "id":
                        query = (sortDirection == "asc") ? query.OrderBy(x => x.Id) : query.OrderByDescending(x => x.Id);
                        break;

                    case "schoolname":
                        query = (sortDirection == "asc") ? query.OrderBy(x => x.schoolname) : query.OrderByDescending(x => x.schoolname);
                        break;

                    case "address":
                        query = (sortDirection == "asc") ? query.OrderBy(x => x.address) : query.OrderByDescending(x => x.address);
                        break;

                    default:
                        query = query.OrderByDescending(x => x.Id);
                        break;
                }
            }
            else
            {
                query = query.OrderByDescending(x => x.Id);
            }

            var data = query
                .Skip(skip)
                .Take(pageSize)
                .ToList();

            return Json(new
            {
                draw = draw,
                recordsTotal = recordsTotal,
                recordsFiltered = recordsFiltered,
                data = data
            });
        }


        private List<SchoolMasterViewModel> GetSchools(SchoolMasterViewModel searchModel)
        {
            var query = _context.Schools
                .Where(x => x.isactive == true)
                .ToList();

            if (!string.IsNullOrEmpty(searchModel.schoolname))
            {
                query = query
                    .Where(x => x.schoolname == searchModel.schoolname)
                    .ToList();
            }

            return query.Select(x => new SchoolMasterViewModel
            {
                id = x.Id,
                schoolname = x.schoolname,
                address = x.address
            }).ToList();
        }

        public IActionResult Create()
        {
            var model = new SchoolMasterViewModel();
            model.states = _context.States.Where(s => s.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.state,
                Value = s.state,
            }).OrderBy(a => a.Name).ToList();

            return View(model);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            
            var model = _mapper.Map<SchoolMasterViewModel>(_context.Schools.Where(x=>x.Id==id).AsNoTracking().FirstOrDefault());
            if (model == null)
            {
                model = new SchoolMasterViewModel();
            }
            model.states = _context.States.Where(s => s.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.state,
                Value = s.state,
            }).OrderBy(a => a.Name).ToList();
            if (!string.IsNullOrEmpty(model.logopath))
                model.weblogopath = _configuration.GetSection("SchoolDocsWebPath").Value + GetSchoolName() + "//" + model.logopath;
            if (!string.IsNullOrEmpty(model.cardbackground))
                model.webcardbackgroundpath = _configuration.GetSection("SchoolDocsWebPath").Value + GetSchoolName() + "//" + model.cardbackground;
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            return View(model);
        }

        private string AddSchoolLogo(IFormFile studentImage)
        {
            if (studentImage == null || studentImage.Length == 0)
            {
                throw new ArgumentException("Invalid image file.");
            }

            var extension = Path.GetExtension(studentImage.FileName);
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };

            if (!allowedExtensions.Contains(extension.ToLower()))
            {
                throw new InvalidOperationException("Unsupported file type.");
            }

            var uniqueFileName = Guid.NewGuid().ToString() + extension;
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(),"wwwroot"+ _configuration["SchoolDocs"].ToString()+GetSchoolName() + "\\" );

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            var storePath = Path.Combine(folderPath, uniqueFileName);

            using (var fileStream = new FileStream(storePath, FileMode.Create))
            {
                studentImage.CopyTo(fileStream);
            }

            return uniqueFileName; // or return a relative path if needed
        }


        //[HttpGet]
        ////[Route("Examsmaster/preview/{id}")]
        //public IActionResult Preview(int id)
        //{

        //    var model = _mapper.Map<SchoolMasterViewModel>(_context.Schools.Where(s => s.Id == id).FirstOrDefault());
        //    return View("Preview", model);
        //}


        //private string AddSchoolLogo(IFormFile StudentImage)
        //{
        //    var studentimage = Guid.NewGuid().ToString();
        //    var FolderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot" + _configuration["SchoolDocs"].ToString() + GetSchoolName() + "\\");
        //    studentimage = studentimage + System.IO.Path.GetExtension(StudentImage.FileName);
        //    var storepath = Path.Combine(FolderPath, studentimage);
        //    using (Stream fileStream = new FileStream(storepath, FileMode.Create, FileAccess.Write))
        //    {
        //        StudentImage.CopyTo(fileStream);
        //    }
        //    return studentimage;
        //}

        [HttpPost]
        public IActionResult Details(SchoolMasterViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.id == 0)
                {
                    string logo = string.Empty;
                    if (model.SchooLogoImage != null && model.SchooLogoImage.Length > 0)
                    {
                        logo = AddSchoolLogo(model.SchooLogoImage);
                        model.logopath = (!string.IsNullOrEmpty(logo)) ? logo : string.Empty;
                    }

                    string idcardbackground = string.Empty;
                    if (model.IDCardBackgroundImage != null && model.IDCardBackgroundImage.Length > 0)
                    {
                        idcardbackground = AddSchoolLogo(model.IDCardBackgroundImage);
                        model.cardbackground = (!string.IsNullOrEmpty(idcardbackground)) ? idcardbackground : string.Empty;
                    }
                    _context.Schools.Add(_mapper.Map<SchoolMasterModel>(model));
                }
                else
                {
                    var schoolmaster = _context.Schools.Where(m => m.Id == model.id).FirstOrDefault();
                    if (schoolmaster != null)
                    {
                        schoolmaster.lastupdatedon = DateTime.Now;
                        schoolmaster.lastupdatedby = GetUsername();

                        string logo = string.Empty;
                        if (model.SchooLogoImage != null && model.SchooLogoImage.Length > 0)
                        {
                            logo = AddSchoolLogo(model.SchooLogoImage);
                            schoolmaster.logopath = (!string.IsNullOrEmpty(logo)) ? logo : string.Empty;
                        }
                        else
                        {
                            schoolmaster.logopath = model.logopath;
                        }

                        string idcardbackground = string.Empty;
                        if (model.IDCardBackgroundImage != null && model.IDCardBackgroundImage.Length > 0)
                        {
                            idcardbackground = AddSchoolLogo(model.IDCardBackgroundImage);
                            schoolmaster.cardbackground = (!string.IsNullOrEmpty(idcardbackground)) ? idcardbackground : string.Empty;
                        }
                        else
                        {
                            schoolmaster.cardbackground = model.cardbackground;
                        }
                     
                        schoolmaster.enableemail = model.enableemail;
                        schoolmaster.schoolname = model.schoolname;
                        schoolmaster.shortname = model.shortname;
                        schoolmaster.address = model.address;
                        schoolmaster.city = model.city;
                        schoolmaster.pin = model.pin;
                        schoolmaster.state = model.state;
                        schoolmaster.phone = model.phone;
                        schoolmaster.mobile = model.mobile;
                        schoolmaster.email = model.email;
                        schoolmaster.webaddress = model.webaddress;
                        schoolmaster.smslimit = model.smslimit;
                        schoolmaster.senderid = model.senderid;
                        schoolmaster.presentsms = model.presentsms;
                        schoolmaster.autobirthsms = model.autobirthsms;
                        schoolmaster.enablewhatsapp = model.enablewhatsapp;
                        schoolmaster.scanidcontact = model.scanidcontact;
                        schoolmaster.inchargecontact = model.inchargecontact;
                        _context.Schools.Update(_mapper.Map<SchoolMasterModel>(schoolmaster));
                    }
                }
                _context.SaveChanges();
                TempData["SuccessMessage"] = "School details saved successfully.";
                return RedirectToAction("All");
            }
            model.states = _context.States.Where(s => s.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.state,
                Value = s.state,
            }).OrderBy(a => a.Name).ToList();
            return View(model);
        }

        public JsonResult GetAppHeaders()
        {
            var model = new AppHeader();
            model.academicyear = (User != null && User.Claims != null && User.Claims.Count() > 0 && User.Claims.Where(i => i.Type == ClaimTypes.GivenName).FirstOrDefault() != null) ? User.Claims.Where(i => i.Type == ClaimTypes.GivenName).FirstOrDefault().Value : string.Empty;
            model.feeaccount = (HttpContext != null && HttpContext.Session != null && HttpContext.Session.Keys.Contains("Session_Fees_Account")) ? HttpContext.Session.GetString("Session_Fees_Account").ToString() : string.Empty;
            model.personname = (User != null && User.Claims != null && User.Claims.Count() > 0 && User.Claims.Where(i => i.Type == ClaimTypes.SerialNumber).FirstOrDefault() != null) ? User.Claims.Where(i => i.Type == ClaimTypes.SerialNumber).FirstOrDefault().Value : string.Empty;
            //var schoolDetails = GetContext().Schools.FirstOrDefault();
            var schoolDetails = _context.Schools.FirstOrDefault();
            if (schoolDetails != null)
            {
                model.school = schoolDetails.schoolname;
                if (!string.IsNullOrEmpty(schoolDetails.logopath))
                    model.schoologo = _configuration.GetSection("SchoolDocsWebPath").Value + GetSchoolName() + "//" + schoolDetails.logopath;
            }
            return Json(model);
        }

    }
}
