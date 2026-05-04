using AutoMapper;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SMS.EF;
using SMS.Models.Database.Masters;
using SMS.Models.Database.Student;
using SMS.Models.Database.StudentPromotion;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Student;
using SMS.Models.ViewModels.StudentPromotion;

namespace SMS.Controllers
{
    public class PromoteStudentController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public PromoteStudentController(IConfiguration configuration, IMapper mapper, SMSAppDBContext context)
        {
            _configuration = configuration;
            _mapper = mapper;
            _context = context;
        }


        [Route("/promotestudent/promotion")]
        public IActionResult Promotion()
        {
            // var _context = GetContext();
            var standardDivMappings = _context.StandardDivisionMappings.Where(s => s.isactive == true).ToList();

            ViewBag.AcademicYears = _context.AcademicYears.Where(y => y.isactive == true).Select(s =>
            new ValuePairModel
            {
                Name = s.year,
                Value = s.year,
            }).OrderBy(a => a.Name).Distinct().ToList();

            ViewBag.Sections = standardDivMappings.Select(s =>
            new ValuePairModel
            {
                Name = s.shiftname,
                Value = s.shiftname,
            }).OrderBy(a => a.Name).DistinctBy(s => s.Name).ToList();

            ViewBag.Standards = new List<ValuePairModel>();
            ViewBag.Divisions = new List<ValuePairModel>();
            ViewBag.PromotedStandards = new List<ValuePairModel>();
            return View();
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

            var searchModel = new StudentPromotionSearchModel
            {
                AcademicYear = (!string.IsNullOrEmpty(Request.Form["AcademicYear"])) ? Convert.ToString(Request.Form["AcademicYear"]).Trim() : string.Empty,
                Section = (!string.IsNullOrEmpty(Request.Form["Section"])) ? Convert.ToString(Request.Form["Section"]).Trim() : string.Empty,
                Standard = (!string.IsNullOrEmpty(Request.Form["Standard"])) ? Convert.ToString(Request.Form["Standard"]).Trim() : string.Empty,
                Division = (!string.IsNullOrEmpty(Request.Form["Division"])) ? Convert.ToString(Request.Form["Division"]).Trim() : string.Empty,
                PromotedAcademicYear = (!string.IsNullOrEmpty(Request.Form["PromotedAcademicYear"])) ? Convert.ToString(Request.Form["PromotedAcademicYear"]).Trim() : string.Empty,
                PromotedSection = (!string.IsNullOrEmpty(Request.Form["PromotedSection"])) ? Convert.ToString(Request.Form["PromotedSection"]).Trim() : string.Empty,
                PromotedStd = (!string.IsNullOrEmpty(Request.Form["PromotedStd"])) ? Convert.ToString(Request.Form["PromotedStd"]).Trim() : string.Empty,
                GenerateGr = Convert.ToBoolean(Request.Form["GenerateGr"]),
            };

            var entities = GetStudents(searchModel);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(PromotionViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<PromotionViewModel> GetStudents(StudentPromotionSearchModel searchModel)
        {
            if (!string.IsNullOrEmpty(searchModel.AcademicYear) && !string.IsNullOrEmpty(searchModel.Section) && !string.IsNullOrEmpty(searchModel.Standard)
                && !string.IsNullOrEmpty(searchModel.Division))
            {
                
                var students = _context.Students.Where(x => x.academicyear == searchModel.AcademicYear
                                                        && x.schoolsection == searchModel.Section
                                                        && x.std == searchModel.Standard
                                                        && x.div == searchModel.Division
                                                        && (x.leftstatus == string.Empty || x.leftstatus == null)
                                                        && (x.ispromoted == string.Empty || x.ispromoted == null)
                                                        ).Select(s =>
                                                        new PromotionViewModel
                                                        {
                                                            rollno = s.rollno,
                                                            std = s.std??string.Empty,
                                                            div = s.div ?? string.Empty,
                                                            grno = s.grno ?? string.Empty,
                                                            studentname = s.fullname??string.Empty,
                                                            newstd = searchModel.PromotedStd,
                                                            newdiv = searchModel.Division,
                                                            promotedgrno = string.Empty,
                                                            academicyear = s.academicyear?? string.Empty,
                                                            studentid = s.Id,
                                                        })
                                                    .OrderBy(s => s.rollno).ToList();

                if (students.Any() && searchModel.GenerateGr)
                {
                    string Prefix = string.Empty;
                    var lastGr = GetLastGr(searchModel.PromotedSection, out Prefix);
                    var appsettings = _context.ApplicationSettings.FirstOrDefault();
                    foreach (var student in students)
                    {
                        if (appsettings != null && !string.IsNullOrEmpty(Prefix))
                        {
                            student.promotedgrno = Prefix + (lastGr + 1).ToString();
                        }
                        else
                        {
                            student.promotedgrno = (lastGr + 1).ToString();
                        }
                        lastGr++;
                    }
                }

                return students;
            }
            else
            {
                return new List<PromotionViewModel>();
            }
        }

        private Int32 GetLastGr(string Section, out string Prefix)
        {
            
            var recod = _context.Students.Where(s => s.schoolsection == Section).Max(x => x.grno);
            if (!string.IsNullOrEmpty(recod))
            {
                Prefix = new String(recod.Where(char.IsLetter).ToArray());
                return Convert.ToInt32(new String(recod.Where(char.IsDigit).ToArray()));
            }
            else
            {
                Prefix = string.Empty;
                return 0;
            }
        }


        public IActionResult CheckStandardMapping(string Standard, string PromotedStandard)
        {
            var check = _context.PromotedStandards.Where(s => s.std == Standard && s.promotedstd == PromotedStandard && s.isactive == true).FirstOrDefault();
            if (check == null)
            {
                return Json("error");
            }
            return Json("success");
        }

        public IActionResult GetStandardsBySection(string Section)
        {
            if (!string.IsNullOrEmpty(Section))
            {
                
                var Standards = _context.StandardDivisionMappings.Where(s => s.isactive == true && s.shiftname == Section).Select(s =>
                new ValuePairModel
                {
                    Name = s.std,
                    Value = s.std,
                }).ToList();
                if (Standards.Any()) return Json(Standards.DistinctBy(d => d.Name));
            }
            return Json(new List<ValuePairModel>());
        }

        public IActionResult GetDivisionByStandards(string Standard)
        {
            if (!string.IsNullOrEmpty(Standard))
            {
                
                var Divisions = _context.StandardDivisionMappings.Where(s => s.isactive == true && s.std == Standard).Select(s =>
               new ValuePairModel
               {
                   Name = s.div,
                   Value = s.div,
               }).ToList();
                if (Divisions.Any()) return Json(Divisions.DistinctBy(d => d.Name));
            }
            return Json(new List<ValuePairModel>());
        }

        public IActionResult GetStandardsByPromotedSection(string PromotedSection)
        {
            if (!string.IsNullOrEmpty(PromotedSection))
            {
                
                var Standards = _context.StandardDivisionMappings.Where(s => s.isactive == true && s.shiftname == PromotedSection).Select(s =>
                new ValuePairModel
                {
                    Name = s.std,
                    Value = s.std,
                }).ToList();
                if (Standards.Any()) return Json(Standards.DistinctBy(d => d.Name));
            }
            return Json(new List<ValuePairModel>());
        }

        [HttpPost]
        public IActionResult ProcessPromotion(StudentPromotionTableModel model)
        {
            
            if (model != null && !string.IsNullOrEmpty(model.academicyear) && !string.IsNullOrEmpty(model.section) && !string.IsNullOrEmpty(model.standard)
                && !string.IsNullOrEmpty(model.division) && !string.IsNullOrEmpty(model.promotedacademicyear) && !string.IsNullOrEmpty(model.promotedsection)
                && !string.IsNullOrEmpty(model.promotedstd) && !string.IsNullOrEmpty(model.students))
            {
                {
                    foreach (var studentid in model.students.Split(","))
                    {
                        if (!string.IsNullOrEmpty(studentid))
                        {
                            var id = Convert.ToInt16(studentid.Split("|")[0]);
                            var gr = studentid.Split("|")[1];
                            var promotedgr = studentid.Split("|")[2];
                            var studentdetails = _context.Students.Where(s => s.Id == id).FirstOrDefault();
                            if (studentdetails != null)
                            {
                                var topromote = true;
                                var entry = _context.Students.Where(s => s.schoolsection == model.promotedsection && s.grno == promotedgr
                                            && s.academicyear == model.promotedacademicyear && s.std == model.promotedstd).FirstOrDefault();
                                if (entry != null)
                                {
                                    topromote = false;
                                }
                                if (topromote)
                                {
                                    // account 
                                    var p_accountname = string.Empty;
                                    var feesAccount = _context.FeesStandard.Where(s => s.std == model.promotedstd).FirstOrDefault();
                                    if (feesAccount != null) p_accountname = feesAccount.accountname;

                                    // subject and admission type
                                    var c_admissiontype = studentdetails.admissiontype;
                                    var n_admissiontype = studentdetails.admissiontype;
                                    var c_subject = studentdetails.subjects;
                                    var n_subject = studentdetails.subjects;
                                    if (c_admissiontype == "newadmission")
                                    {
                                        n_admissiontype = "regular";
                                    }

                                    // student promotion entry
                                    StudentPromotionViewModel studentPromotion = new StudentPromotionViewModel
                                    {
                                        c_rollno = studentdetails.rollno,
                                        c_grno = studentdetails.grno,
                                        c_studentname = studentdetails.fullname,
                                        c_std = studentdetails.std,
                                        c_div = studentdetails.div,
                                        c_academicyear = studentdetails.academicyear,
                                        n_academicyear = model.promotedacademicyear,
                                        n_std = model.promotedstd,
                                        n_div = model.division,
                                        n_grno = promotedgr,
                                        n_studentname = studentdetails.fullname,
                                        c_section = model.section,
                                        n_section = model.promotedsection,
                                        c_admissiontype = c_admissiontype,
                                        n_admissiontype = n_admissiontype,
                                        c_subject = c_subject,
                                        n_subject = n_subject,
                                        createdby = GetUsername(),
                                        lastupdatedby = GetUsername(),
                                        createdon = DateTime.Now,
                                        lastupdatedon = DateTime.Now
                                    };
                                    _context.StudentPromotions.Add(_mapper.Map<StudentPromotionModel>(studentPromotion));
                                    _context.SaveChanges();

                                    // student master entry
                                    StudentViewModel studentViewModel = new StudentViewModel
                                    {
                                        studentid = studentdetails.studentid,
                                        fname = studentdetails.fname,
                                        mname = studentdetails.mname,
                                        lname = studentdetails.lname,
                                        std = model.promotedstd,
                                        div = model.division,
                                        rollno = "0",
                                        grno = (!string.IsNullOrEmpty(promotedgr)) ? promotedgr : gr,
                                        gender = studentdetails.gender,
                                        dob = studentdetails.dob,
                                        bloodgroup = studentdetails.bloodgroup,
                                        caste = studentdetails.caste,
                                        religion = studentdetails.religion,
                                        category = studentdetails.category,
                                        address = studentdetails.address,
                                        CityId = studentdetails.CityId,
                                        StateId = studentdetails.StateId,
                                        pin = studentdetails.pin,
                                        fathername = studentdetails.fathername,
                                        mothername = studentdetails.mothername,
                                        mobile = studentdetails.mobile,
                                        email = studentdetails.email,
                                        shiftname = studentdetails.shiftname,
                                        doa = studentdetails.doa,
                                        photopath = studentdetails.photopath,
                                        webphotopath = studentdetails.webphotopath,
                                        cardid = studentdetails.cardid,
                                        sms = Convert.ToBoolean(studentdetails.sms),
                                        whatsapp = Convert.ToBoolean(studentdetails.whatsapp),
                                        fullname = studentdetails.fullname,
                                        subcaste = studentdetails.subcaste,
                                        contact2 = studentdetails.contact2,
                                        photo = studentdetails.photo,
                                        saralid = studentdetails.saralid,
                                        aadharcard = studentdetails.aadharcard,
                                        bankname = studentdetails.bankname,
                                        bankacc = studentdetails.bankacc,
                                        cid = studentdetails.cid,
                                        fingerid = studentdetails.fingerid,
                                        freeshiptype = studentdetails.freeshiptype,
                                        status = studentdetails.status,
                                        admissiontype = n_admissiontype,
                                        subjects = studentdetails.subjects,
                                        placeofbirth = studentdetails.placeofbirth,
                                        birthtaluka = studentdetails.birthtaluka,
                                        birthdistrict = studentdetails.birthdistrict,
                                        BirthStateId = studentdetails.BirthStateId,
                                        BirthCountryId = studentdetails.BirthCountryId,
                                        mothertongue = studentdetails.mothertongue,
                                        nationality = studentdetails.nationality,
                                        lastschool = studentdetails.lastschool,
                                        dobwords = studentdetails.dobwords,
                                        admissionstd = studentdetails.admissionstd,
                                        accountname = p_accountname,
                                        iqld = studentdetails.iqld,
                                        schoolsection = studentdetails.schoolsection,
                                        academicyear = model.promotedacademicyear,
                                        stdstudying = studentdetails.stdstudying,
                                        house = studentdetails.HouseId.ToString(),
                                        feesinstallment = studentdetails.feesinstallment,
                                        isactive = studentdetails.isactive,
                                        createdby = GetUsername(),
                                        createdon = DateTime.Now,
                                        lastupdatedon = DateTime.Now,
                                        lastupdatedby = GetUsername(),
                                    };
                                    _context.Students.Add(_mapper.Map<StudentModel>(studentViewModel));
                                    _context.SaveChanges();

                                    // update existing entry
                                    studentdetails.lastupdatedby = GetUsername();
                                    studentdetails.lastupdatedon = DateTime.Now;
                                    studentdetails.ispromoted = "1";
                                    _context.Students.Update(studentdetails);
                                    _context.SaveChanges();
                                }
                            }
                        }
                    }
                }
                return Json("success");
            }
            else
            {
                return Json("error");
            }
        }
    }
}
