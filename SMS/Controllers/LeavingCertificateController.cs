using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SMS.DAL.Interfaces;
using SMS.DataTransfer.Models.DataSetXsds.Certificates;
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
    public class LeavingCertificateController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;
        readonly ICertificateDBService _dbService;
        readonly ICertificateReportService _reportService;

        public LeavingCertificateController(IConfiguration configuration, IMapper mapper, ICertificateDBService dbService,
            ICertificateReportService reportService)
        {
            _configuration = configuration;
            _mapper = mapper;
            _dbService = dbService;
            _reportService = reportService;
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
                    var bonafide = _context.LeavingCertificates.Where(b => b.academicyear == GetAcademicYear() && b.grno == student.grno &&
                                                       b.std == student.std && b.div == student.div).OrderByDescending(d => d.createdon).FirstOrDefault();
                    if (bonafide != null)
                    {
                        student.leavingcertificateid = bonafide.id;
                    }
                    else
                    {
                        student.leavingcertificateid = 0;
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

        [Route("leavingcertificate/print/{leavingcertificateid}")]
        public IActionResult Print(int leavingcertificateid)
        {
            if (leavingcertificateid > 0)
            {
                var dataTable = _dbService.GetLeavingCertificateDetails(leavingcertificateid);
                Console.WriteLine("Row count: " + dataTable?.Rows.Count);

                if (dataTable != null && dataTable.Rows.Count > 0)
                {
                    var _context = GetContext();
                    var reportname = "LeavingCertificate";
                    var customreport = _context.ReportSettings.Where(s => s.isactive == true && s.reporttype == ReportTypes_Lookup.LeavingCertificate).FirstOrDefault();
                    if (customreport != null)
                    {
                        reportname = customreport.report;
                    }
                    var report = _reportService.GetLeavingCertificateReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Certificates_LeavingCertificateReport, dataTable, reportname);
                    if (!string.IsNullOrEmpty(report))
                    {
                        report = _configuration.GetSection("ReportsApi").Value + report.Replace(@"\", "/");
                        return Json(new JsonResultModel { status = ResponseMessages.success, filename = report });
                    }
                }
                else
                {
                    return Json(new JsonResultModel { status = ResponseMessages.nodata });
                }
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
                    var dataTable = _dbService.GetLeavingCertificateDetails(Convert.ToInt16(bonafideid));
                    if (dataTable != null && dataTable.Rows.Count > 0)
                    {
                        dataTables.Add(dataTable);
                    }
                }
                if (dataTables.Count > 0)
                {
                    var _context = GetContext();
                    var reportname = "LeavingCertificate";
                    var customreport = _context.ReportSettings.Where(s => s.isactive == true && s.reporttype == ReportTypes_Lookup.LeavingCertificate).FirstOrDefault();
                    if (customreport != null)
                    {
                        reportname = customreport.report;
                    }
                    var report = _reportService.GetBulkLeavingCertificateReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Certificates_BulkLeavingCertificateReport, dataTables, reportname);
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
        [Route("leavingcertificate/details/{studentid}")]
        public IActionResult Details(int studentid)
        {
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            var _context = GetContext();
            var leavingCertificateViewModel = new LeavingCertificateViewModel();
            var studentmodel = _mapper.Map<StudentViewModel>(_context.Students.Where(s => s.Id == studentid).FirstOrDefault());
            if (studentmodel != null)
            {
                leavingCertificateViewModel.cardid = studentmodel.cardid;
                leavingCertificateViewModel.grno = studentmodel.grno;
                leavingCertificateViewModel.lname = studentmodel.lname;
                leavingCertificateViewModel.fname = studentmodel.fname;
                leavingCertificateViewModel.mname = studentmodel.mname;
                leavingCertificateViewModel.fullname = studentmodel.fullname;
                leavingCertificateViewModel.mothername = studentmodel.mothername;
                leavingCertificateViewModel.dob = studentmodel.dob;
                leavingCertificateViewModel.saralid = studentmodel.saralid;
                leavingCertificateViewModel.aadharcard = studentmodel.aadharcard;
                leavingCertificateViewModel.std = studentmodel.std;
                leavingCertificateViewModel.religion = studentmodel.religion;
                leavingCertificateViewModel.caste = studentmodel.caste;
                leavingCertificateViewModel.subcaste = studentmodel.subcaste;
                leavingCertificateViewModel.category = studentmodel.category;

                leavingCertificateViewModel.shiftname = studentmodel.shiftname;
                leavingCertificateViewModel.div = studentmodel.div;
                leavingCertificateViewModel.nationality = studentmodel.nationality;
                leavingCertificateViewModel.placeofbirth = studentmodel.placeofbirth;
                leavingCertificateViewModel.birthtaluka = studentmodel.birthtaluka;
                leavingCertificateViewModel.birthdistrict = studentmodel.birthdistrict;
                leavingCertificateViewModel.birthstate = studentmodel.birthstate;
                leavingCertificateViewModel.birthcountry = studentmodel.birthcountry;
                leavingCertificateViewModel.mothertongue = studentmodel.mothertongue;
                leavingCertificateViewModel.dobwords = studentmodel.dobwords;
                leavingCertificateViewModel.accountname = studentmodel.accountname;
                leavingCertificateViewModel.doa = studentmodel.doa;
                leavingCertificateViewModel.dateofleaving = studentmodel.dateofleaving;
                leavingCertificateViewModel.schoolsection = studentmodel.schoolsection;

                leavingCertificateViewModel.admissionstd = studentmodel.admissionstd;
                leavingCertificateViewModel.lastschool = studentmodel.lastschool;
                leavingCertificateViewModel.progress = studentmodel.progress;
                leavingCertificateViewModel.conduct = studentmodel.conduct;
                leavingCertificateViewModel.remark = studentmodel.remark;
                leavingCertificateViewModel.lcno = studentmodel.lcno;
                leavingCertificateViewModel.rollno = studentmodel.rollno;
                leavingCertificateViewModel.stdstudying = studentmodel.stdstudying;
                leavingCertificateViewModel.lcno = (_context.LeavingCertificates.Count() + 1).ToString();

                var leavingCertificateDetails = _context.LeavingCertificates.Where(a => a.academicyear == GetAcademicYear()
                                                && a.std == leavingCertificateViewModel.std && a.div == a.div && a.grno == a.grno).FirstOrDefault();

                if (leavingCertificateDetails != null)
                {
                    leavingCertificateViewModel.reasonforleaving = leavingCertificateDetails.reasonforleaving;
                    leavingCertificateViewModel.id = leavingCertificateDetails.id;
                }

                if (string.IsNullOrEmpty(leavingCertificateViewModel.dobwords))
                    leavingCertificateViewModel.dobwords = DOBHelper.DateToText(DateTime.Parse(studentmodel.dob), false, false);
            }
            return View(leavingCertificateViewModel);
        }

        [HttpPost]
        public IActionResult Details(LeavingCertificateViewModel model)
        {
            var _context = GetContext();
            model.lastupdatedby = GetUsername();
            model.lastupdatedon = DateTime.Now;
            model.isactive = true;
            model.academicyear = GetAcademicYear();
            if (model.id == 0)
            {
                model.createdby = GetUsername();
                model.createdon = DateTime.Now;
                _context.LeavingCertificates.Add(_mapper.Map<LeavingCertificateModel>(model));
            }
            else
            {
                _context.LeavingCertificates.Update(_mapper.Map<LeavingCertificateModel>(model));
            }

            var student = _context.Students.Where(s => s.academicyear == model.academicyear && s.std == model.std && s.div == model.div && s.grno == model.grno).FirstOrDefault();
            if (student != null)
            {
                student.lastschool = model.lastschool;
                student.progress = model.progress;
                student.dateofleaving = model.dateofleaving;
                student.reasonforleaving = model.reasonforleaving;
                student.lcno = model.lcno;
                student.leftstatus = "Yes";
                student.conduct = model.conduct;
                student.remark = model.remark;
                student.stdstudying = model.stdstudying;
                _context.Students.Update(student);
            }
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Leaving Certificate details has been saved successfully";
            return RedirectToAction("all");
        }

        [HttpPost]
        public IActionResult Bulk(string Students, string reasonforleaving, string dateofleaving)
        {
            if (!string.IsNullOrEmpty(Students))
            {
                var _context = GetContext();
                var leavingCertificates = _context.LeavingCertificates.Count();
                int count = leavingCertificates + 1;
                foreach (var student in Students.Split("|"))
                {
                    var studentmodel = _context.Students.Where(s => s.Id == Convert.ToInt16(student)).FirstOrDefault();

                    if (studentmodel != null)
                    {
                        var leavingCertificateViewModel = _context.LeavingCertificates.Where(s => s.std == studentmodel.std
                                                 && s.div == studentmodel.div && s.grno == studentmodel.grno &&
                                                 s.academicyear == GetAcademicYear()).FirstOrDefault();

                        if (leavingCertificateViewModel == null)
                        {
                            leavingCertificateViewModel = new LeavingCertificateModel();
                            leavingCertificateViewModel.cardid = studentmodel.cardid;
                            leavingCertificateViewModel.grno = studentmodel.grno;
                            leavingCertificateViewModel.lname = studentmodel.lname;
                            leavingCertificateViewModel.fname = studentmodel.fname;
                            leavingCertificateViewModel.mname = studentmodel.mname;
                            leavingCertificateViewModel.mothername = studentmodel.mothername;
                            leavingCertificateViewModel.fullname = studentmodel.fullname;
                            leavingCertificateViewModel.dob = studentmodel.dob;
                            leavingCertificateViewModel.saralid = studentmodel.saralid;
                            leavingCertificateViewModel.aadharcard = studentmodel.aadharcard;
                            leavingCertificateViewModel.std = studentmodel.std;
                            leavingCertificateViewModel.religion = studentmodel.religion;
                            leavingCertificateViewModel.caste = studentmodel.caste;
                            leavingCertificateViewModel.subcaste = studentmodel.subcaste;
                            leavingCertificateViewModel.category = studentmodel.category;

                            leavingCertificateViewModel.shiftname = studentmodel.shiftname;
                            leavingCertificateViewModel.div = studentmodel.div;
                            leavingCertificateViewModel.nationality = studentmodel.nationality;
                            leavingCertificateViewModel.placeofbirth = studentmodel.placeofbirth;
                            leavingCertificateViewModel.birthtaluka = studentmodel.birthtaluka;
                            leavingCertificateViewModel.birthdistrict = studentmodel.birthdistrict;
                            leavingCertificateViewModel.birthstate = studentmodel.birthstate;
                            leavingCertificateViewModel.birthcountry = studentmodel.birthcountry;
                            leavingCertificateViewModel.mothertongue = studentmodel.mothertongue;
                            leavingCertificateViewModel.dobwords = studentmodel.dobwords;
                            leavingCertificateViewModel.accountname = studentmodel.accountname;
                            leavingCertificateViewModel.doa = studentmodel.doa;
                            leavingCertificateViewModel.dateofleaving = studentmodel.dateofleaving;
                            leavingCertificateViewModel.schoolsection = studentmodel.schoolsection;

                            leavingCertificateViewModel.admissionstd = studentmodel.admissionstd;
                            leavingCertificateViewModel.lastschool = studentmodel.lastschool;
                            leavingCertificateViewModel.progress = studentmodel.progress;
                            leavingCertificateViewModel.conduct = studentmodel.conduct;
                            leavingCertificateViewModel.remark = studentmodel.remark;
                            leavingCertificateViewModel.lcno = studentmodel.lcno;
                            leavingCertificateViewModel.rollno = studentmodel.rollno;
                            leavingCertificateViewModel.stdstudying = studentmodel.stdstudying;

                            if (string.IsNullOrEmpty(leavingCertificateViewModel.dobwords))
                                leavingCertificateViewModel.dobwords = DOBHelper.DateToText(DateTime.Parse(studentmodel.dob), false, false);

                            leavingCertificateViewModel.createdby = GetUsername();
                            leavingCertificateViewModel.createdon = DateTime.Now;
                            leavingCertificateViewModel.lastupdatedby = GetUsername();
                            leavingCertificateViewModel.lastupdatedon = DateTime.Now;
                            leavingCertificateViewModel.isactive = true;
                            leavingCertificateViewModel.academicyear = GetAcademicYear();
                            leavingCertificateViewModel.lcno = count.ToString();
                            leavingCertificateViewModel.reasonforleaving = reasonforleaving;
                            leavingCertificateViewModel.dateofleaving = dateofleaving;
                            _context.LeavingCertificates.Add(_mapper.Map<LeavingCertificateModel>(leavingCertificateViewModel));
                            _context.SaveChanges();
                            count++;
                        }
                        else
                        {
                            leavingCertificateViewModel.lastupdatedby = GetUsername();
                            leavingCertificateViewModel.lastupdatedon = DateTime.Now;
                            leavingCertificateViewModel.isactive = true;
                            leavingCertificateViewModel.academicyear = GetAcademicYear();
                            leavingCertificateViewModel.reasonforleaving = reasonforleaving;
                            leavingCertificateViewModel.dateofleaving = dateofleaving;
                            _context.LeavingCertificates.Update(_mapper.Map<LeavingCertificateModel>(leavingCertificateViewModel));
                            _context.SaveChanges();
                        }
                        if (studentmodel != null)
                        {
                            studentmodel.dateofleaving = DateTime.Now.ToString(DateFormat_Lookup.IST);
                            studentmodel.reasonforleaving = reasonforleaving;
                            studentmodel.lcno = leavingCertificateViewModel.lcno;
                            studentmodel.leftstatus = "Yes";
                            _context.Students.Update(studentmodel);
                            _context.SaveChanges();
                        }
                    }
                }

                return Json(new JsonResultModel { status = ResponseMessages.success });
            }
            return Json(new JsonResultModel { status = ResponseMessages.nodata });
        }

        public IActionResult BulkData()
        {
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            var _context = GetContext();
            var model = new LeavingCertificateBulkDataModel();
            model.stds = _context.Standards.Where(s => s.isactive == true).Select(s =>
            new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).OrderBy(a => a.Name).Distinct().ToList();
            return View(model);
        }

        [HttpPost]
        public IActionResult BulkData(LeavingCertificateBulkDataModel model)
        {
            var _context = GetContext();
            if (ModelState.IsValid)
            {
                var students = _context.Students.Where(s => s.std == model.std && s.academicyear == GetAcademicYear());
                if (students.Any())
                {
                    foreach (var student in students)
                    {
                        if (!string.IsNullOrEmpty(model.progress))
                        {
                            student.progress = model.progress;
                        }
                        if (!string.IsNullOrEmpty(model.conduct))
                        {
                            student.conduct = model.conduct;
                        }
                        if (!string.IsNullOrEmpty(model.reasonofleaving))
                        {
                            student.reasonforleaving = model.reasonofleaving;
                        }
                        if (!string.IsNullOrEmpty(model.remark))
                        {
                            student.remark = model.remark;
                        }
                        if (!string.IsNullOrEmpty(model.stdofstudying))
                        {
                            student.stdstudying = model.stdofstudying;
                        }
                        if (model.dobupdate && !string.IsNullOrEmpty(student.dob))
                        {
                            student.dobwords = DOBHelper.DateToText(DateTime.Parse(student.dob), false, false);
                        }
                        _context.Update(student);
                    }
                    _context.SaveChanges();
                }

                var studentlcs = _context.LeavingCertificates.Where(s => s.std == model.std && s.academicyear == GetAcademicYear());
                if (studentlcs.Any())
                {
                    foreach (var student in studentlcs)
                    {
                        if (!string.IsNullOrEmpty(model.progress))
                        {
                            student.progress = model.progress;
                        }
                        if (!string.IsNullOrEmpty(model.conduct))
                        {
                            student.conduct = model.conduct;
                        }
                        if (!string.IsNullOrEmpty(model.reasonofleaving))
                        {
                            student.reasonforleaving = model.reasonofleaving;
                        }
                        if (!string.IsNullOrEmpty(model.remark))
                        {
                            student.remark = model.remark;
                        }
                        if (!string.IsNullOrEmpty(model.stdofstudying))
                        {
                            student.stdstudying = model.stdofstudying;
                        }
                        if (model.dobupdate && !string.IsNullOrEmpty(student.dob))
                        {
                            student.dobwords = DOBHelper.DateToText(DateTime.Parse(student.dob), false, false);
                        }
                        _context.Update(student);
                    }
                    _context.SaveChanges();
                }
                TempData["SuccessMessage"] = "Data is updated for all student and their leaving certificates (if leaving certificate is already generated) for Standard -" + model.std;
                return RedirectToAction("bulk");
            }
            model.stds = _context.Standards.Where(s => s.isactive == true).Select(s =>
            new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).OrderBy(a => a.Name).Distinct().ToList();
            return View();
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

        public IActionResult Report()
        {
            var _context = GetContext();
            var model = new LeavingCertificateReportModel();
            var students = _context.Students.Where(s => s.isactive == true && s.academicyear == GetAcademicYear());

            model.stds = students.Where(s => !string.IsNullOrEmpty(s.std)).Select(s =>
            new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).OrderBy(a => a.Name).Distinct().ToList();

            model.divs = students.Where(s => !string.IsNullOrEmpty(s.div)).Select(s =>
            new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).OrderBy(a => a.Name).Distinct().ToList();

            model.names = students.Where(s => !string.IsNullOrEmpty(s.fullname)).Select(s =>
            new ValuePairModel
            {
                Name = s.fullname,
                Value = s.fullname,
            }).OrderBy(a => a.Name).Distinct().ToList();

            model.saralids = students.Where(s => !string.IsNullOrEmpty(s.saralid)).Select(s =>
            new ValuePairModel
            {
                Name = s.saralid,
                Value = s.saralid,
            }).OrderBy(a => a.Name).Distinct().ToList();

            model.aadharcardnos = students.Where(s => !string.IsNullOrEmpty(s.aadharcard)).Select(s =>
            new ValuePairModel
            {
                Name = s.aadharcard,
                Value = s.aadharcard,
            }).OrderBy(a => a.Name).Distinct().ToList();

            model.grnos = students.Where(s => !string.IsNullOrEmpty(s.grno)).Select(s =>
            new ValuePairModel
            {
                Name = s.grno,
                Value = s.grno,
            }).OrderBy(a => a.Name).Distinct().ToList();

            model.cardids = students.Where(s => !string.IsNullOrEmpty(s.cardid)).Select(s =>
            new ValuePairModel
            {
                Name = s.cardid,
                Value = s.cardid,
            }).OrderBy(a => a.Name).Distinct().ToList();

            model.lcnos = _context.LeavingCertificates.Where(s => s.academicyear == GetAcademicYear() && !string.IsNullOrEmpty(s.lcno)).Select(s =>
            new ValuePairModel
            {
                Name = s.lcno,
                Value = s.lcno,
            }).OrderBy(a => a.Name).Distinct().ToList();

            return View(model);
        }

        [HttpPost]
        public JsonResult Report(LeavingCertificateReportModel model)
        {
            var report = GetLeavingCertificateReport(model);
            if (!string.IsNullOrEmpty(report))
            {
                if (report == Report_Messages.NoData)
                {
                    return Json(new JsonResultModel { status = ResponseMessages.nodata, filename = report });
                }
                report = _configuration.GetSection("ReportsApi").Value + report.Replace(@"\", "/");
                return Json(new JsonResultModel { status = ResponseMessages.success, filename = report });
            }
            return Json(new JsonResultModel { status = ResponseMessages.validation });
        }

        private string GetLeavingCertificateReport(LeavingCertificateReportModel model)
        {
            var dataTable = GetLeavingCertificates(model);
            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                var _context = GetContext();
                string schoolname = string.Empty;
                var schoolDetails = _context.Schools.FirstOrDefault();
                if (schoolDetails != null)
                {
                    schoolname = schoolDetails.schoolname;
                }
                return _reportService.GetLeavingCertificateGenerationReport(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Certificates_LeavingCertificateGenerationReport
                    , dataTable, schoolname, GetAcademicYear());
            }
            return Report_Messages.NoData;
        }

        private DataTable GetLeavingCertificates(LeavingCertificateReportModel model)
        {
            var _context = GetContext();
            var dataTable = GetDataTable();
            var records = _context.LeavingCertificates.Where(x => x.academicyear == GetAcademicYear() && x.isactive == true
                                                   && (!string.IsNullOrEmpty(model.std) ? x.std == model.std : x.std == x.std)
                                                   && (!string.IsNullOrEmpty(model.div) ? x.div == model.div : x.div == x.div)
                                                   && (!string.IsNullOrEmpty(model.name) ? x.fullname == model.name : x.fullname == x.fullname)
                                                   && (!string.IsNullOrEmpty(model.grno) ? x.grno == model.grno : x.grno == x.grno)
                                                   && (!string.IsNullOrEmpty(model.aadharcardno) ? x.aadharcard == model.aadharcardno : x.aadharcard == x.aadharcard)
                                                   && (!string.IsNullOrEmpty(model.saralid) ? x.saralid == model.saralid : x.saralid == x.saralid)
                                                   && (!string.IsNullOrEmpty(model.lcno) ? x.lcno == model.lcno : x.lcno == x.lcno)
                                                   ).OrderBy(s => s.std).ThenBy(s => s.div).ThenBy(s => s.rollno).ToList();
            if (records.Any())
            {
                if (!string.IsNullOrEmpty(model.fromdate) && !string.IsNullOrEmpty(model.todate))
                {
                    records = records.Where(r => r.createdon >= DateTime.Parse(model.fromdate)
                    && r.createdon <= DateTime.Parse(model.todate).AddDays(1)).ToList();
                }

                foreach (var record in records)
                {
                    var dtRow = dataTable.NewRow();
                    dtRow["std"] = record.std;
                    dtRow["div"] = record.div;
                    dtRow["studentname"] = record.fname + " " + record.mname + " " + record.lname;
                    dtRow["grno"] = record.grno;
                    dtRow["lcdate"] = record.dateofleaving;
                    dtRow["lcno"] = record.lcno;
                    dtRow["lcremark"] = record.remark;
                    dtRow["academicyear"] = record.academicyear;
                    dataTable.Rows.Add(dtRow);
                }
            }
            return dataTable;
        }

        private DataTable GetDataTable()
        {
            var dataTable = new DataTable();
            dataTable.Columns.Add(new DataColumn { ColumnName = "std", DataType = typeof(string) });
            dataTable.Columns.Add(new DataColumn { ColumnName = "div", DataType = typeof(string) });
            dataTable.Columns.Add(new DataColumn { ColumnName = "grno", DataType = typeof(string) });
            dataTable.Columns.Add(new DataColumn { ColumnName = "studentname", DataType = typeof(string) });
            dataTable.Columns.Add(new DataColumn { ColumnName = "lcdate", DataType = typeof(string) });
            dataTable.Columns.Add(new DataColumn { ColumnName = "lcno", DataType = typeof(string) });
            dataTable.Columns.Add(new DataColumn { ColumnName = "lcremark", DataType = typeof(string) });
            dataTable.Columns.Add(new DataColumn { ColumnName = "academicyear", DataType = typeof(string) });
            return dataTable;
        }
    }
}
