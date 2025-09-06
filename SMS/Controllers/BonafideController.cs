using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SMS.DAL.Interfaces;
using SMS.DataTransfer.Models.DataSetXsds.Certificates;
using SMS.EF;
using SMS.Helpers;
using SMS.Models.Database.Certificates;
using SMS.Models.Database.Student;
using SMS.Models.Infrastucture;
using SMS.Models.Lookups;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Certificates;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Student;
using SMS.Services.Interfaces;
using System.Data;

namespace SMS.Controllers
{
    public class BonafideController : BaseController
    {
        public readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;
        readonly ICertificateDBService _dbService;
        readonly ICertificateReportService _reportService;

        public BonafideController(IConfiguration configuration, IMapper mapper, ICertificateDBService dbService,
            ICertificateReportService reportService,SMSAppDBContext context)
        {
            _configuration = configuration;
            _mapper = mapper;
            _dbService = dbService;
            _reportService = reportService;
            _context = context;
        }

        public IActionResult All()
        {
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            var model = getSearchMasters(new StudentSearchModel());
            return View(model);
        }

        [HttpGet]
        public IActionResult Bulk()
        {
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            var model = getSearchMasters(new StudentSearchModel());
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

            var searchModel = new StudentSearchModel
            {
                GrNo = (!string.IsNullOrEmpty(Request.Form["GrNo"])) ? Convert.ToString(Request.Form["GrNo"]).Trim() : string.Empty,
                RFID = (!string.IsNullOrEmpty(Request.Form["RFID"])) ? Convert.ToString(Request.Form["RFID"]).Trim() : string.Empty,
                Class = (!string.IsNullOrEmpty(Request.Form["Class"])) ? Convert.ToString(Request.Form["Class"]).Trim() : string.Empty,
                Division = (!string.IsNullOrEmpty(Request.Form["Division"])) ? Convert.ToString(Request.Form["Division"]).Trim() : string.Empty,
                FName = (!string.IsNullOrEmpty(Request.Form["FName"])) ? Convert.ToString(Request.Form["FName"]).Trim() : string.Empty,
                MName = (!string.IsNullOrEmpty(Request.Form["MName"])) ? Convert.ToString(Request.Form["MName"]).Trim() : string.Empty,
                LName = (!string.IsNullOrEmpty(Request.Form["LName"])) ? Convert.ToString(Request.Form["LName"]).Trim() : string.Empty,
            };

            var entities = GetStudents(searchModel);
            if (entities != null && entities.Count > 0)
            {
                var _context = GetContext();
                foreach (var student in entities)
                {
                    student.photopath = _configuration.GetSection("StudentsPhotoPath").Value + GetSchoolName() + "//" + student.photopath;
                    var bonafide = _context.Bonafides.Where(b => b.academicyear == GetAcademicYear() && b.grno == student.grno &&
                                                       b.std == student.std && b.div == student.div).OrderByDescending(d => d.createdon).FirstOrDefault();
                    //var bonafide = _context.Bonafides.Where(b =>  b.grno == student.grno &&
                    //                                   b.std == student.std && b.div == student.div).OrderByDescending(d => d.createdon).FirstOrDefault();

                    if (bonafide != null)
                    {
                        student.bonafideid = bonafide.id;
                    }
                    else
                    {
                        student.bonafideid = 0;
                    }
                }
            }

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(StudentViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        [Route("bonafide/print/{bonafideid}")]
        public IActionResult Print(int bonafideid)
        {
            if (bonafideid > 0)
            {
                var dataTable = _dbService.GetBonafideDetails(bonafideid);
                if (dataTable != null && dataTable.Rows.Count > 0)
                {
                    var report = _reportService.GetBonafideReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Certificates_BonafideReport, dataTable);
                    if (!string.IsNullOrEmpty(report))
                    {
                        report = _configuration.GetSection("ReportsApi").Value + report.Replace(@"\", "/");
                        return Json(new JsonResultModel { status = ResponseMessages.success, filename = report });
                    }
                }
                return Json(new JsonResultModel { status = ResponseMessages.nodata });
            }
            return Json(new JsonResultModel { status = ResponseMessages.validation });
        }

        [HttpPost]
        public IActionResult PrintBulk(string bonafideids)
        {
            if (!string.IsNullOrEmpty(bonafideids))
            {
                var dataTables = new List<DataTable>();
                foreach (var bonafideid in bonafideids.Split("|"))
                {
                    var dataTable = _dbService.GetBonafideDetails(Convert.ToInt16(bonafideid));
                    if (dataTable != null && dataTable.Rows.Count > 0)
                    {
                        dataTables.Add(dataTable);
                    }
                }
                if (dataTables.Count > 0)
                {
                    var report = _reportService.GetBulkBonafideReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Certificates_BulkBonafideReport, dataTables);
                    if (!string.IsNullOrEmpty(report))
                    {
                        report = _configuration.GetSection("ReportsApi").Value + report.Replace(@"\", "/");
                        return Json(new JsonResultModel { status = ResponseMessages.success, filename = report });
                    }
                    else
                    {
                        return Json(new JsonResultModel { status = ResponseMessages.validation });
                    }
                }
                return Json(new JsonResultModel { status = ResponseMessages.nodata });
            }
            return Json(new JsonResultModel { status = ResponseMessages.validation });
        }

        [HttpGet]
        [Route("bonafide/details/{studentid}")]
        public IActionResult Details(int studentid)
        {
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            var _context = GetContext();
            var bonafidemodel = new BonafideViewModel();
            var studentmodel = _mapper.Map<StudentViewModel>(_context.Students.Where(s => s.Id == studentid).FirstOrDefault());
            if (studentmodel != null)
            {
                bonafidemodel.cardid = studentmodel.cardid;
                bonafidemodel.grno = studentmodel.grno;
                bonafidemodel.lname = studentmodel.lname;
                bonafidemodel.fname = studentmodel.fname;
                bonafidemodel.mname = studentmodel.mname;
                bonafidemodel.mothername = studentmodel.mothername;
                bonafidemodel.dob = studentmodel.dob;
                bonafidemodel.saralid = studentmodel.saralid;
                bonafidemodel.aadharcard = studentmodel.aadharcard;
                bonafidemodel.std = studentmodel.std;
                bonafidemodel.religion = studentmodel.religion;
                bonafidemodel.caste = studentmodel.caste;
                bonafidemodel.subcaste = studentmodel.subcaste;
                bonafidemodel.shiftname = studentmodel.shiftname;
                bonafidemodel.div = studentmodel.div;
                bonafidemodel.nationality = studentmodel.nationality;
                bonafidemodel.placeofbirth = studentmodel.placeofbirth;
                bonafidemodel.dobwords = studentmodel.dobwords;
                bonafidemodel.accountname = studentmodel.accountname;
                bonafidemodel.doa = studentmodel.doa;
                bonafidemodel.schoolsection = studentmodel.schoolsection;
                bonafidemodel.fullname= studentmodel.fullname;
                
                if (string.IsNullOrEmpty(bonafidemodel.dobwords))
                    bonafidemodel.dobwords = DOBHelper.DateToText(DateTime.Parse(studentmodel.dob), false, false);

                var lcmodel = _context.LeavingCertificates.Where(l => l.academicyear == GetAcademicYear()
                              && l.std == studentmodel.std && l.div == studentmodel.div && l.grno == studentmodel.grno).FirstOrDefault();
                if (lcmodel != null)
                    bonafidemodel.remark = lcmodel.remark;

                var bonafides = _context.Bonafides.Count();
                bonafidemodel.serialno = (bonafides + 1).ToString();
            }
            return View(bonafidemodel);
        }

        [HttpPost]
        public IActionResult Details(BonafideViewModel model)
        {
            var _context = GetContext();
            model.lastupdatedby = GetUsername();
            model.lastupdatedon = DateTime.Now;
            model.isactive = true;
            model.academicyear = GetAcademicYear();
            if (model.id == 0)
            {
                model.issuedate = DateTime.Now.ToString(_configuration.GetSection("DateFormt").Value);
                model.createdby = GetUsername();
                model.createdon = DateTime.Now;
                _context.Bonafides.Add(_mapper.Map<BonafideModel>(model));
            }
            else
            {
                _context.Bonafides.Update(_mapper.Map<BonafideModel>(model));
            }
            _context.SaveChanges();
            TempData["SuccessMessage"] = "All details has been saved successfully";
            return RedirectToAction("all");
        }

        [HttpPost]
        public IActionResult Bulk(string Students)
        {
            if (!string.IsNullOrEmpty(Students))
            {
                var _context = GetContext();
                var bonafides = _context.Bonafides.Count();
                int count = bonafides + 1;
                foreach (var student in Students.Split("|"))
                {
                    var studentmodel = _context.Students.Where(s => s.Id == Convert.ToInt16(student)).FirstOrDefault();
                    var bonafidemodel = new BonafideModel();
                    bonafidemodel.cardid = studentmodel.cardid;
                    bonafidemodel.grno = studentmodel.grno;
                    bonafidemodel.lname = studentmodel.lname;
                    bonafidemodel.fname = studentmodel.fname;
                    bonafidemodel.mname = studentmodel.mname;
                    bonafidemodel.mothername = studentmodel.mothername;
                    bonafidemodel.dob = studentmodel.dob;
                    bonafidemodel.saralid = studentmodel.saralid;
                    bonafidemodel.aadharcard = studentmodel.aadharcard;
                    bonafidemodel.std = studentmodel.std;
                    bonafidemodel.religion = studentmodel.religion;
                    bonafidemodel.caste = studentmodel.caste;
                    bonafidemodel.subcaste = studentmodel.subcaste;
                    bonafidemodel.shiftname = studentmodel.shiftname;
                    bonafidemodel.div = studentmodel.div;
                    bonafidemodel.nationality = studentmodel.nationality;
                    bonafidemodel.placeofbirth = studentmodel.placeofbirth;
                    bonafidemodel.dobwords = studentmodel.dobwords;
                    bonafidemodel.accountname = studentmodel.accountname;
                    bonafidemodel.doa = studentmodel.doa;
                    bonafidemodel.schoolsection = studentmodel.schoolsection;
                    if (string.IsNullOrEmpty(bonafidemodel.dobwords))
                        bonafidemodel.dobwords = DOBHelper.DateToText(DateTime.Parse(studentmodel.dob), false, false);

                    var lcmodel = _context.LeavingCertificates.Where(l => l.academicyear == GetAcademicYear()
                                  && l.std == studentmodel.std && l.div == studentmodel.div && l.grno == studentmodel.grno).FirstOrDefault();
                    if (lcmodel != null)
                        bonafidemodel.remark = lcmodel.remark;

                    bonafidemodel.serialno = count.ToString();
                    bonafidemodel.lastupdatedby = GetUsername();
                    bonafidemodel.lastupdatedon = DateTime.Now;
                    bonafidemodel.isactive = true;
                    bonafidemodel.academicyear = GetAcademicYear();
                    bonafidemodel.issuedate = DateTime.Now.ToString(_configuration.GetSection("DateFormt").Value);
                    bonafidemodel.createdby = GetUsername();
                    bonafidemodel.createdon = DateTime.Now;
                    _context.Bonafides.Add(_mapper.Map<BonafideModel>(bonafidemodel));
                    count++;
                }
                _context.SaveChanges();
                return Json(new JsonResultModel { status = ResponseMessages.success });
            }
            return Json(new JsonResultModel { status = ResponseMessages.nodata });
        }

        private List<StudentViewModel> GetStudents(StudentSearchModel searchModel)
        {
            var _context = GetContext();
            if (!string.IsNullOrEmpty(searchModel.GrNo) || !string.IsNullOrEmpty(searchModel.RFID) || !string.IsNullOrEmpty(searchModel.Class) || !string.IsNullOrEmpty(searchModel.Division)
                || !string.IsNullOrEmpty(searchModel.LName) || !string.IsNullOrEmpty(searchModel.MName) || !string.IsNullOrEmpty(searchModel.FName))
            {
                return _mapper.Map<List<StudentViewModel>>(_context.Students.Where(x => x.academicyear == GetAcademicYear() && x.isactive == true && (!string.IsNullOrEmpty(searchModel.GrNo) ? x.grno == searchModel.GrNo : x.grno == x.grno)
                                                    && (!string.IsNullOrEmpty(searchModel.Class) ? x.std == searchModel.Class : x.std == x.std)
                                                    && (!string.IsNullOrEmpty(searchModel.RFID) ? x.cardid == searchModel.RFID : x.cardid == x.cardid)
                                                    && (!string.IsNullOrEmpty(searchModel.Division) ? x.div == searchModel.Division : x.div == x.div)
                                                    && (!string.IsNullOrEmpty(searchModel.FName) ? x.fname == searchModel.FName : x.fname == x.fname)
                                                    && (!string.IsNullOrEmpty(searchModel.MName) ? x.mname == searchModel.MName : x.mname == x.mname)
                                                    && (!string.IsNullOrEmpty(searchModel.LName) ? x.lname == searchModel.LName : x.lname == x.lname)
                                                    ).OrderBy(s => s.std).ThenBy(s => s.div).ThenBy(s => s.rollno).ToList());
            }
            else
            {
                //  return _mapper.Map<List<StudentViewModel>>(_context.Students.Where(x => x.academicyear == GetAcademicYear() && x.isactive == true).OrderBy(s => s.std).ToList());
                return new List<StudentViewModel>();
            }
        }

        private StudentSearchModel getSearchMasters(StudentSearchModel model)
        {
            var _context = GetContext();
            var students = _context.Students.Where(s => s.academicyear == GetAcademicYear() && s.isactive == true);

            model.RFIDs = students.Where(s => !string.IsNullOrEmpty(s.cardid)).Select(s =>
            new ValuePairModel
            {
                Name = s.cardid,
                Value = s.cardid,
            }).OrderBy(a => a.Name).Distinct().ToList();

            model.GrNos = students.Where(s => !string.IsNullOrEmpty(s.grno)).Select(s =>
            new ValuePairModel
            {
                Name = s.grno,
                Value = s.grno,
            }).OrderBy(a => a.Name).Distinct().ToList();

            model.FNames = students.Where(s => !string.IsNullOrEmpty(s.fname)).Select(s =>
           new ValuePairModel
           {
               Name = s.fname,
               Value = s.fname,
           }).OrderBy(a => a.Name).Distinct().ToList();


            model.MNames = students.Where(s => !string.IsNullOrEmpty(s.mname)).Select(s =>
           new ValuePairModel
           {
               Name = s.mname,
               Value = s.mname,
           }).OrderBy(a => a.Name).Distinct().ToList();

            model.LNames = students.Where(s => !string.IsNullOrEmpty(s.lname)).Select(s =>
           new ValuePairModel
           {
               Name = s.lname,
               Value = s.lname,
           }).OrderBy(a => a.Name).Distinct().ToList();

            model.Classes = _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).OrderBy(a => a.Name).ToList();

            model.Divisions = _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).OrderBy(a => a.Name).ToList();

            return model;
        }

    }
}
