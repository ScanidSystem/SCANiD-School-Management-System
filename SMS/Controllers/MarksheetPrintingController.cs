using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SMS.DataTransfer.Models;
using SMS.DataTransfer.Models.DataSetXsds.Exams;
using SMS.Helpers;
using SMS.Models.Database.Exams;
using SMS.Models.Infrastucture;
using SMS.Models.Lookups;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Student;
using SMS.Services.Interfaces;
using System.Data;

namespace SMS.Controllers
{
    public class MarksheetPrintingController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;
        readonly IResultService _resultService;

        public MarksheetPrintingController(IConfiguration configuration, IMapper mapper, IResultService resultService)
        {
            _configuration = configuration;
            _mapper = mapper;
            _resultService = resultService;
        }

        public IActionResult All()
        {
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            ViewBag.Standards = GetStandards();
            ViewBag.Divisions = GetDivisions();
            ViewBag.Exams = new List<ValuePairModel>();
            return View();
        }

        [HttpPost]
        public IActionResult GetExams(int std)
        {
            var _context = GetContext();
            var exams = _context.Exams.Where(a => a.isactive == true && a.std == std && a.academicyear == GetAcademicYear()).Select(s => new ValuePairModel
            {
                Name = s.examname,
                Value = s.id.ToString(),
            }).OrderBy(a => a.Name).ToList();
            return Json(exams);
        }

        private List<ValuePairModel> GetStandards()
        {
            var _context = GetContext();
            return _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.id.ToString(),
            }).OrderBy(a => a.Name).ToList();
        }

        private List<ValuePairModel> GetDivisions()
        {
            var _context = GetContext();
            return _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.id.ToString(),
            }).OrderBy(a => a.Name).ToList();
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


            var Standard = (!string.IsNullOrEmpty(Request.Form["Standard"])) ? Convert.ToString(Request.Form["Standard"]).Trim() : string.Empty;
            var Division = (!string.IsNullOrEmpty(Request.Form["Division"])) ? Convert.ToString(Request.Form["Division"]).Trim() : string.Empty;
            var Exam = (!string.IsNullOrEmpty(Request.Form["Exam"])) ? Convert.ToString(Request.Form["Exam"]).Trim() : string.Empty;
            if (string.IsNullOrEmpty(Exam))
                Exam = "0";
            if (string.IsNullOrEmpty(Standard))
                Standard = "0";
            if (string.IsNullOrEmpty(Division))
                Division = "0";
            var entities = GetStudents(Convert.ToInt16(Standard), Convert.ToInt16(Division), Convert.ToInt16(Exam));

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

        private List<StudentViewModel> GetStudents(int Standard, int Division, int Exam)
        {
            var _context = GetContext();
            if (Standard > 0 && Division > 0 && Exam > 0)
            {
                var std = GetStandards().Where(s => s.Value == Standard.ToString()).FirstOrDefault();
                var div = GetDivisions().Where(s => s.Value == Division.ToString()).FirstOrDefault();
                var records = _mapper.Map<List<StudentViewModel>>(_context.Students.Where(x => x.isactive == true
                                                                && x.std == std.Name && x.div == div.Name
                                                                && x.academicyear == GetAcademicYear())
                                                                .Select(s => new StudentViewModel
                                                                {
                                                                    rollno = s.rollno,
                                                                    grno = s.grno,
                                                                    fullname = s.fullname,
                                                                    Id = s.Id,
                                                                    number = Convert.ToInt16(s.rollno)
                                                                }).ToList());
                return records.OrderBy(s => s.number).ToList();
            }
            else
            {
                return new List<StudentViewModel>();
            }
        }

        [HttpPost]
        public JsonResult PrintMarksheet(int StudentId, int Standanrd, int Exam)
        {
            var _context = GetContext();
            var standard = _context.Standards.Where(s => s.id == Standanrd).FirstOrDefault();
            if (standard != null && standard.std == "V")
                return GetTermMarkSheetStdV(StudentId, Standanrd, Exam);
            else if (standard != null && standard.std == "VIII")
                return GetTermMarkSheetStdVIII(StudentId, Standanrd, Exam);
            else if (standard != null && standard.std == "IX")
                return GetTermMarkSheetStdIX(StudentId, Standanrd, Exam);
            else if (standard != null && (standard.std.Contains("XI") || standard.std.Contains("XII")))
                return GetFinalMarkSheetStdXI(StudentId, Standanrd);
            return GetTermMarkSheet(StudentId, Standanrd, Exam);
        }

        [HttpPost]
        public JsonResult PrintFinalMarksheet(int StudentId, int Standanrd)
        {
            var _context = GetContext();
            var standard = _context.Standards.Where(s => s.id == Standanrd).FirstOrDefault();
            if (standard != null && standard.std == "V")
                return GetFinalMarksheetStdV(StudentId, Standanrd);
            else if (standard != null && standard.std == "VIII")
                return GetFinalMarkSheetStdVIII(StudentId, Standanrd);
            else if (standard != null && standard.std == "IX")
                return GetFinalMarkSheetStdIX(StudentId, Standanrd);
            else if (standard != null && (standard.std.Contains("XI") || standard.std.Contains("XII")))
                return GetFinalMarkSheetStdXI(StudentId, Standanrd);
            return GetFinalMarksheet(StudentId, Standanrd);
        }

        private JsonResult GetTermMarkSheet(int StudentId, int Standanrd, int Exam)
        {
            if (StudentId > 0)
            {
                var model = new StudentReportCardViewModel();
                var _context = GetContext();
                var student = _context.Students.Where(s => s.Id == StudentId).FirstOrDefault();
                var exam = _context.Exams.Where(s => s.id == Exam && s.isactive == true
                                                && s.academicyear == GetAcademicYear()).FirstOrDefault();

                if (exam != null) model.examname = exam.examname;
                var subjects = new List<SubjectModel>();
                if (student != null)
                {
                    model.studentname = student.fullname;
                    model.grno = student.grno;
                    model.rollno = student.rollno;
                    model.std = student.std;
                    model.div = student.div;
                    model.saralid = student.saralid;
                    model.optionalsubject = student.subjects;
                    model.dob = student.dob;
                    model.caste = student.caste;
                    model.aadhar = student.aadharcard;

                    model.age = CalculateAge(Convert.ToDateTime(model.dob));

                    var examSubjects = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                        && s.std == Standanrd && s.examname == Exam).ToList();
                    if (examSubjects.Any())
                    {
                        foreach (var examSubject in examSubjects)
                        {
                            var subject = _context.Subjects.Where(s => s.isactive == true && s.id == examSubject.subject).FirstOrDefault();
                            if (subject != null && !subjects.Contains(subject))
                            {
                                subjects.Add(subject);
                            }
                        }
                    }
                    if (subjects != null && subjects.Count > 0)
                    {
                        foreach (SubjectModel subj in subjects)
                        {
                            var markentry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                                && s.student == student.Id && s.exam == Exam && s.examsubject == subj.id).FirstOrDefault();
                            if (subj.subject.Equals(ResultSubjectLookup.eng))
                            {
                                if (markentry != null)
                                {
                                    model.engname = subj.subject;
                                    model.engmrks = markentry.grade;
                                    model.eng = Convert.ToInt32(markentry.grandtotal);
                                }
                            }
                            if (subj.subject.Equals(ResultSubjectLookup.mar))
                            {
                                if (markentry != null)
                                {
                                    model.marathiname = subj.subject;
                                    model.marathimrks = markentry.grade;
                                    model.marathi = Convert.ToInt32(markentry.grandtotal);
                                }
                            }
                            if (subj.subject.Equals(ResultSubjectLookup.hindi))
                            {
                                if (markentry != null)
                                {
                                    model.hindiname = subj.subject;
                                    model.hindimrks = markentry.grade;
                                    model.hindi = Convert.ToInt32(markentry.grandtotal);
                                }
                            }
                            if (subj.subject.Equals(ResultSubjectLookup.maths))
                            {
                                if (markentry != null)
                                {
                                    model.mathsname = subj.subject;
                                    model.mathsmrks = markentry.grade;
                                    model.maths = Convert.ToInt32(markentry.grandtotal);
                                }
                            }
                            if (subj.subject.Equals(ResultSubjectLookup.sci))
                            {
                                if (markentry != null)
                                {
                                    model.sciencename = subj.subject;
                                    model.sciencemrks = markentry.grade;
                                    model.science = Convert.ToInt32(markentry.grandtotal);
                                }
                            }
                            if (subj.subject.Equals(ResultSubjectLookup.socstudy))
                            {
                                if (markentry != null)
                                {
                                    model.socstudyname = subj.subject;
                                    model.socstudymrks = markentry.grade;
                                    model.socstudy = Convert.ToInt32(markentry.grandtotal);
                                }
                            }
                            if (subj.subject.Equals(ResultSubjectLookup.art))
                            {
                                if (markentry != null)
                                {
                                    model.artname = subj.subject;
                                    model.artmrks = markentry.grade;
                                    model.art = Convert.ToInt32(markentry.grandtotal);
                                }
                            }
                            if (subj.subject.Equals(ResultSubjectLookup.we))
                            {
                                if (markentry != null)
                                {
                                    model.wename = subj.subject;
                                    model.wemrks = markentry.grade;
                                    model.we = Convert.ToInt32(markentry.grandtotal);
                                }
                            }
                            if (subj.subject.Equals(ResultSubjectLookup.pt))
                            {
                                if (markentry != null)
                                {
                                    model.ptname = subj.subject;
                                    model.ptmrks = markentry.grade;
                                    model.pt = Convert.ToInt32(markentry.grandtotal);
                                }
                            }
                        }
                    }

                    var total = model.eng + model.marathi + model.hindi + model.maths + model.science +
                                model.socstudy + model.art + model.we + model.pt;
                    model.percent = (Convert.ToDouble(total) * 100) / Convert.ToDouble(900);

                    var schoolUdi = _context.SchoolUdis.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.std == Standanrd).FirstOrDefault();
                    if (schoolUdi != null)
                    {
                        model.schoolname = schoolUdi.schoolname;
                        model.udise = schoolUdi.schooludise;
                    }
                    else
                    {
                        model.schoolname = string.Empty;
                        model.udise = string.Empty;
                    }
                    model.academicyear = GetAcademicYear();
                    model.studentds = new StudentDs();
                    model.studentds.Tables[0].Rows.Add(model.studentname, model.grno, model.std, model.div,
                    model.rollno, model.dob, model.age, model.caste, model.saralid, model.aadhar, model.academicyear,
                    model.udise, model.schoolname, model.examname);

                    var report = _resultService.GetResult(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Marksheet_ExamResult, model);
                    if (string.IsNullOrEmpty(report))
                    {
                        return Json(new JsonResultModel { status = ResponseMessages.error });
                    }
                    report = _configuration.GetSection("ReportsApi").Value + report.Replace(@"\", "/");
                    return Json(new JsonResultModel { status = ResponseMessages.success, filename = report });
                }
                return Json(new JsonResultModel { status = ResponseMessages.nodata, });
            }
            return Json(new JsonResultModel { status = ResponseMessages.nodata, });
        }

        private JsonResult GetFinalMarkSheetStdXI(int StudentId, int Standanrd)
        {
            if (StudentId > 0)
            {
                var model = new CollegeStudentReportViewModel();
                var _context = GetContext();
                var student = _context.Students.Where(s => s.Id == StudentId).FirstOrDefault();

                var subjects = new List<SubjectModel>();
                if (student != null)
                {
                    model.dsmarks = new Std9dataset();
                    model.studentname = student.fullname;
                    model.grno = student.grno;
                    model.rollno = student.rollno;
                    model.std = student.std;
                    model.div = student.div;
                    model.saralid = student.saralid;
                    model.dob = student.dob;
                    model.aadharcard = student.aadharcard;
                    model.optionalsubject = student.subjects;

                    var examSubjects = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                        && s.std == Standanrd).ToList();
                    if (examSubjects.Any())
                    {
                        foreach (var examSubject in examSubjects)
                        {
                            var subject = _context.Subjects.Where(s => s.isactive == true && s.id == examSubject.subject).FirstOrDefault();
                            if (subject != null && !subjects.Contains(subject))
                            {
                                subjects.Add(subject);
                            }
                        }
                    }

                    if (subjects != null && subjects.Count > 0)
                    {
                        foreach (SubjectModel subj in subjects)
                        {
                            model.subject = subj.subject;
                            if (subj.subject.Equals(ResultCollageSubjectLookup.evs) || subj.subject.Equals(ResultCollageSubjectLookup.pt))
                            {
                                var markEntry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                                && s.student == student.Id && s.examsubject == subj.id).FirstOrDefault();
                                if (markEntry != null)
                                {
                                    model.obtained = markEntry.grade;
                                }
                                else
                                {
                                    model.obtained = string.Empty;
                                }
                            }
                            else
                            {
                                var markEntry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                               && s.student == student.Id && s.examsubject == subj.id).FirstOrDefault();

                                if (markEntry != null)
                                {
                                    model.obtained = markEntry.average;
                                    if (string.IsNullOrEmpty(model.obtained))
                                    {
                                        var exam = string.Empty;
                                        var markEntries = _context.StudentMarksheets.Where(m => m.isactive == true && m.academicyear == GetAcademicYear()
                                                           && m.student == student.Id && m.examsubject == subj.id);
                                        if (markEntries.Any())
                                        {
                                            foreach (var mark in markEntries)
                                            {
                                                var examdetails = _context.Exams.Where(s => s.id == mark.exam).FirstOrDefault();
                                                if (examdetails != null) exam = examdetails.examname;
                                                if (exam == ResultCollageExamLookup.u1 || exam == ResultCollageExamLookup.u2 || exam == ResultCollageExamLookup.sem1)
                                                {
                                                    if (mark.formativetotal.ToLower().Equals("ab"))
                                                    {
                                                        model.obtained = "AB";
                                                    }
                                                }
                                                else if (exam == ResultCollageExamLookup.sem2)
                                                {
                                                    if (mark.formativetotal.ToLower().Equals("ab") && mark.summativetotal.ToLower().Equals("ab"))
                                                    {
                                                        model.obtained = "AB";
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    model.obtained = " ";
                                }
                            }

                            var sem2Exam = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                                            && e.std == Standanrd && e.examname == ResultCollageExamLookup.sem2).FirstOrDefault();
                            if (sem2Exam != null)
                            {
                                var examSubject = examSubjects.Where(s => s.subject == subj.id && s.std == Standanrd && s.examname == sem2Exam.id).FirstOrDefault();
                                if (examSubject != null)
                                {
                                    model.minmarks = examSubject.minmarks;
                                    model.maxmarks = examSubject.maxmarks;
                                }
                                else
                                {
                                    model.minmarks = string.Empty;
                                    model.maxmarks = string.Empty;
                                }
                            }
                            else
                            {
                                model.minmarks = string.Empty;
                                model.maxmarks = string.Empty;
                            }

                            if (model.subject.Equals(ResultCollageSubjectLookup.hindi) || model.subject.Equals(ResultCollageSubjectLookup.marathi)
                                || model.subject.Equals(ResultCollageSubjectLookup.it))
                            {
                                if (string.IsNullOrEmpty(model.obtained))
                                {
                                    model.obtained = "-";
                                }
                            }
                            if (model.subject.Equals(ResultCollageSubjectLookup.biology) || model.subject.Equals(ResultCollageSubjectLookup.geog)
                                || model.subject.Equals(ResultCollageSubjectLookup.math) || model.subject.Equals(ResultCollageSubjectLookup.sp))
                            {
                                if (string.IsNullOrEmpty(model.obtained))
                                {
                                    model.obtained = "-";
                                }
                            }
                            model.dsmarks.Tables[0].Rows.Add(model.studentname, model.std, model.div, model.grno, model.rollno,
                            model.subject, model.maxmarks, model.obtained, string.Empty, "", string.Empty, "", model.minmarks,
                            model.saralid, model.dob, model.aadharcard);

                            model.subject = "";
                            model.minmarks = "0";
                            model.maxmarks = "0";
                            model.obtained = "0";
                            model.remark = "";
                            model.average = "";
                            model.grade = "";
                        }
                    }

                    int totalmin = 0;
                    int totalmax = 0;
                    foreach (DataRow row in model.dsmarks.Tables[0].Rows)
                    {
                        if (row[6].ToString().All(char.IsDigit) && row[6].ToString().Length > 0)
                        {
                            totalmax = totalmax + Convert.ToInt32(row[6]);
                        }
                        if (row[7].ToString().All(char.IsDigit) && row[7].ToString().Length > 0)
                        {
                            model.totalobt = model.totalobt + Convert.ToInt32(row[7]);
                        }
                        if (row[12].ToString().All(char.IsDigit) && row[12].ToString().Length > 0)
                        {
                            totalmin = totalmin + Convert.ToInt32(row[12]);
                        }
                    }

                    var schoolUdi = _context.SchoolUdis.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.std == Standanrd).FirstOrDefault();
                    if (schoolUdi != null)
                    {
                        model.schoolname = schoolUdi.schoolname;
                        model.udise = schoolUdi.schooludise;
                    }
                    else
                    {
                        model.schoolname = string.Empty;
                        model.udise = string.Empty;
                    }

                    var studentstandard = _context.Standards.Where(s => s.id == Standanrd).FirstOrDefault();
                    if (studentstandard != null)
                    {
                        model.strength = _context.Students.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                        && s.std == studentstandard.std && s.div != "Z").Count().ToString();
                    }
                    else
                    {
                        model.strength = string.Empty;
                    }

                    model.outoftotalmax = "600";
                    model.outoftotalmin = "210";
                    model.academicyear = GetAcademicYear();
                    // model.totalobt = 0;
                    model.reopendt = "";
                    model.reopentime = "";

                    var report = _resultService.GetCollageFinalResult(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Marksheet_CollageFinalExamResult, model);
                    if (string.IsNullOrEmpty(report))
                    {
                        return Json(new JsonResultModel { status = ResponseMessages.error });
                    }
                    report = _configuration.GetSection("ReportsApi").Value + report.Replace(@"\", "/");
                    return Json(new JsonResultModel { status = ResponseMessages.success, filename = report });
                }
                return Json(new JsonResultModel { status = ResponseMessages.nodata, });
            }
            return Json(new JsonResultModel { status = ResponseMessages.nodata, });
        }

        private JsonResult GetFinalMarksheet(int StudentId, int Standanrd)
        {
            if (StudentId > 0)
            {
                var model = new StudentReportCardViewModel();
                var _context = GetContext();
                var student = _context.Students.Where(s => s.Id == StudentId).FirstOrDefault();
                //var exam = _context.Exams.Where(s => s.id == Exam && s.isactive == true
                //                                && s.academicyear == GetAcademicYear()).FirstOrDefault();

                var subjects = new List<SubjectModel>();
                if (student != null)
                {
                    model.studentname = student.fullname;
                    model.grno = student.grno;
                    model.rollno = student.rollno;
                    model.std = student.std;
                    model.div = student.div;
                    model.saralid = student.saralid;
                    model.optionalsubject = student.subjects;
                    model.dob = student.dob;
                    model.caste = student.caste;
                    model.aadhar = student.aadharcard;

                    model.age = CalculateAge(Convert.ToDateTime(model.dob));

                    var examSubjects = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                        && s.std == Standanrd).ToList();
                    if (examSubjects.Any())
                    {
                        foreach (var examSubject in examSubjects)
                        {
                            var subject = _context.Subjects.Where(s => s.isactive == true && s.id == examSubject.subject).FirstOrDefault();
                            if (subject != null && !subjects.Contains(subject))
                            {
                                subjects.Add(subject);
                            }
                        }
                    }

                    if (subjects != null && subjects.Count > 0)
                    {
                        foreach (SubjectModel subj in subjects)
                        {
                            var firstTermExam = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                                                && e.std == Standanrd && e.examname == ResultExamLookup.First_Term).FirstOrDefault();
                            if (firstTermExam != null)
                            {
                                var markentry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                                    && s.student == student.Id && s.exam == firstTermExam.id && s.examsubject == subj.id).FirstOrDefault();
                                if (subj.subject.Equals(ResultSubjectLookup.eng))
                                {
                                    if (markentry != null)
                                    {
                                        model.engname = subj.subject;
                                        model.engmrks = markentry.grade;
                                        model.eng = Convert.ToInt32(markentry.grandtotal);
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.mar))
                                {
                                    if (markentry != null)
                                    {
                                        model.marathiname = subj.subject;
                                        model.marathimrks = markentry.grade;
                                        model.marathi = Convert.ToInt32(markentry.grandtotal);
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.hindi))
                                {
                                    if (markentry != null)
                                    {
                                        model.hindiname = subj.subject;
                                        model.hindimrks = markentry.grade;
                                        model.hindi = Convert.ToInt32(markentry.grandtotal);
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.maths))
                                {
                                    if (markentry != null)
                                    {
                                        model.mathsname = subj.subject;
                                        model.mathsmrks = markentry.grade;
                                        model.maths = Convert.ToInt32(markentry.grandtotal);
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.sci))
                                {
                                    if (markentry != null)
                                    {
                                        model.sciencename = subj.subject;
                                        model.sciencemrks = markentry.grade;
                                        model.science = Convert.ToInt32(markentry.grandtotal);
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.socstudy))
                                {
                                    if (markentry != null)
                                    {
                                        model.socstudyname = subj.subject;
                                        model.socstudymrks = markentry.grade;
                                        model.socstudy = Convert.ToInt32(markentry.grandtotal);
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.art))
                                {
                                    if (markentry != null)
                                    {
                                        model.artname = subj.subject;
                                        model.artmrks = markentry.grade;
                                        model.art = Convert.ToInt32(markentry.grandtotal);
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.we))
                                {
                                    if (markentry != null)
                                    {
                                        model.wename = subj.subject;
                                        model.wemrks = markentry.grade;
                                        model.we = Convert.ToInt32(markentry.grandtotal);
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.pt))
                                {
                                    if (markentry != null)
                                    {
                                        model.ptname = subj.subject;
                                        model.ptmrks = markentry.grade;
                                        model.pt = Convert.ToInt32(markentry.grandtotal);
                                    }
                                }
                            }

                            var secondTermExam = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                                                && e.std == Standanrd && e.examname == ResultExamLookup.Second_Term).FirstOrDefault();
                            if (secondTermExam != null)
                            {
                                var markentry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                                    && s.student == student.Id && s.exam == secondTermExam.id && s.examsubject == subj.id).FirstOrDefault();
                                if (subj.subject.Equals(ResultSubjectLookup.eng))
                                {
                                    if (markentry != null)
                                    {
                                        model.engname = subj.subject;
                                        model.engmrks2 = markentry.grade;
                                        model.eng2 = Convert.ToInt32(markentry.grandtotal);
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.mar))
                                {
                                    if (markentry != null)
                                    {
                                        model.marathiname = subj.subject;
                                        model.marathimrks2 = markentry.grade;
                                        model.marathi2 = Convert.ToInt32(markentry.grandtotal);
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.hindi))
                                {
                                    if (markentry != null)
                                    {
                                        model.hindiname = subj.subject;
                                        model.hindimrks2 = markentry.grade;
                                        model.hindi2 = Convert.ToInt32(markentry.grandtotal);
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.maths))
                                {
                                    if (markentry != null)
                                    {
                                        model.mathsname = subj.subject;
                                        model.mathsmrks2 = markentry.grade;
                                        model.maths2 = Convert.ToInt32(markentry.grandtotal);
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.sci))
                                {
                                    if (markentry != null)
                                    {
                                        model.sciencename = subj.subject;
                                        model.sciencemrks2 = markentry.grade;
                                        model.science2 = Convert.ToInt32(markentry.grandtotal);
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.socstudy))
                                {
                                    if (markentry != null)
                                    {
                                        model.socstudyname = subj.subject;
                                        model.socstudymrks2 = markentry.grade;
                                        model.socstudy2 = Convert.ToInt32(markentry.grandtotal);
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.art))
                                {
                                    if (markentry != null)
                                    {
                                        model.artname = subj.subject;
                                        model.artmrks2 = markentry.grade;
                                        model.art2 = Convert.ToInt32(markentry.grandtotal);
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.we))
                                {
                                    if (markentry != null)
                                    {
                                        model.wename = subj.subject;
                                        model.wemrks2 = markentry.grade;
                                        model.we2 = Convert.ToInt32(markentry.grandtotal);
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.pt))
                                {
                                    if (markentry != null)
                                    {
                                        model.ptname = subj.subject;
                                        model.ptmrks2 = markentry.grade;
                                        model.pt2 = Convert.ToInt32(markentry.grandtotal);
                                    }
                                }
                            }
                        }
                    }

                    var total = model.eng + model.marathi + model.hindi + model.maths + model.science +
                                model.socstudy + model.art + model.we + model.pt;

                    total = model.eng2 + model.marathi2 + model.hindi2 + model.maths2 + model.science2 +
                                model.socstudy2 + model.art2 + model.we2 + model.pt2;

                    model.percent = (Convert.ToDouble(total) * 100) / Convert.ToDouble(examSubjects.Count * 100);

                    var schoolUdi = _context.SchoolUdis.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.std == Standanrd).FirstOrDefault();
                    if (schoolUdi != null)
                    {
                        model.schoolname = schoolUdi.schoolname;
                        model.udise = schoolUdi.schooludise;
                    }
                    else
                    {
                        model.schoolname = string.Empty;
                        model.udise = string.Empty;
                    }

                    var attendanceEntry = _context.MarksheetAttendances.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                          && s.std == Standanrd).FirstOrDefault();
                    if (attendanceEntry != null)
                    {
                        model.attendance = attendanceEntry.grandtotal;
                    }

                    var classTeacher = _context.TeacherDetails.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                          && s.std == student.std && s.div == student.div).FirstOrDefault();
                    if (classTeacher != null)
                    {
                        model.teachername = classTeacher.teachername;
                    }

                    var schoolStaff = _context.Staffs.Where(s => s.isactive == true
                                      && s.designation.ToLower() == Staff_Designation_Lookup.PRINCIPAL.ToLower()).FirstOrDefault();
                    if (schoolStaff != null)
                    {
                        model.principalname = schoolStaff.fname;
                    }

                    model.academicyear = GetAcademicYear();
                    model.studentds = new StudentDs();

                    if (string.IsNullOrEmpty(model.examname)) model.examname = string.Empty;

                    model.studentds.Tables[0].Rows.Add(model.studentname, model.grno, model.std, model.div,
                    model.rollno, model.dob, model.age, model.caste, model.saralid, model.aadhar, model.academicyear,
                    model.udise, model.schoolname, model.examname);

                    var report = _resultService.GetFinalResult(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Marksheet_FinalExamResult, model);
                    if (string.IsNullOrEmpty(report))
                    {
                        return Json(new JsonResultModel { status = ResponseMessages.error });
                    }
                    report = _configuration.GetSection("ReportsApi").Value + report.Replace(@"\", "/");
                    return Json(new JsonResultModel { status = ResponseMessages.success, filename = report });
                }
                return Json(new JsonResultModel { status = ResponseMessages.nodata, });
            }
            return Json(new JsonResultModel { status = ResponseMessages.nodata, });
        }

        private JsonResult GetTermMarkSheetStdIX(int StudentId, int Standanrd, int Exam)
        {
            if (StudentId > 0)
            {
                var model = new StudentReportCardViewModel();
                var _context = GetContext();
                var student = _context.Students.Where(s => s.Id == StudentId).FirstOrDefault();
                var exam = _context.Exams.Where(s => s.id == Exam && s.isactive == true
                                                && s.academicyear == GetAcademicYear()).FirstOrDefault();

                if (exam != null) model.examname = exam.examname;
                model.dsmarks = new Std9dataset();
                if (student != null)
                {
                    model.studentname = student.fullname;
                    model.grno = student.grno;
                    model.rollno = student.rollno;
                    model.std = student.std;
                    model.div = student.div;
                    model.saralid = student.saralid;
                    model.optionalsubject = student.subjects;
                    model.dob = student.dob;
                    model.caste = student.caste;
                    model.aadhar = student.aadharcard;

                    model.age = CalculateAge(Convert.ToDateTime(model.dob));

                    var examSubjects = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                        && s.std == Standanrd && s.examname == Exam).ToList();
                    var count = 0;
                    if (examSubjects.Any())
                    {
                        foreach (var examSubject in examSubjects)
                        {
                            count++;
                            var subject = _context.Subjects.Where(s => s.acamdeicyear == GetAcademicYear() && s.isactive == true
                                           && s.id == examSubject.subject).FirstOrDefault();
                            if (subject != null) model.subject = subject.subject;

                            var markentry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                               && s.student == student.Id && s.exam == Exam && s.examsubject == examSubject.subject).FirstOrDefault();

                            if (markentry != null)
                            {
                                model.Obtained = markentry.grandtotal;
                                model.minmarks = examSubject.minmarks;
                                model.maxmarks = examSubject.maxmarks;
                            }
                            else
                            {
                                model.Obtained = string.Empty;
                                model.minmarks = string.Empty;
                                model.maxmarks = string.Empty;
                            }

                            if (string.IsNullOrEmpty(model.grade)) model.grade = string.Empty;
                            if (string.IsNullOrEmpty(model.remark)) model.remark = string.Empty;
                            if (string.IsNullOrEmpty(model.average)) model.average = string.Empty;

                            model.dsmarks.Tables[0].Rows.Add(model.studentname, model.std, model.div, model.grno,
                            model.rollno, model.subject, model.maxmarks, model.Obtained, model.remark, model.average,
                            model.examname, model.grade, model.minmarks, model.saralid, model.dob, model.aadhar);

                            model.subject = "";
                            model.minmarks = "0";
                            model.maxmarks = "0";
                            model.Obtained = "0";
                            model.remark = "";
                            model.average = "";
                            model.grade = "";


                        }
                    }

                    if (model.dsmarks.Tables.Count > 0 && model.dsmarks.Tables[0].Rows.Count > 0)
                    {
                        var rows = model.dsmarks.Tables[0].AsEnumerable().Where(r => r.Field<string>("Subject") == ResultSubjectLookup.hindi.ToString() && r.Field<string>("Obtained") == "-");
                        foreach (var row in rows.ToList())
                        {
                            row[6] = "-";
                            row[7] = "-";
                            row[12] = "-";
                        }
                        var rows2 = model.dsmarks.Tables[0].AsEnumerable().Where(r => r.Field<string>("Subject") == ResultSubjectLookup.sanskrit.ToString() && r.Field<string>("Obtained") == "-");
                        foreach (var row in rows2.ToList())
                        {
                            row[6] = "-";
                            row[7] = "-";
                            row[12] = "-";
                        }

                        Boolean va = false;
                        foreach (DataRow row in model.dsmarks.Tables[0].Rows)
                        {
                            va = row[6].ToString().All(char.IsDigit);

                            if (va)
                            {
                                model.totalmax = model.totalmax + Convert.ToInt32(row[6]);
                            }

                            va = row[7].ToString().All(char.IsDigit);
                            if (va)
                            {
                                model.totalobt = model.totalobt + Convert.ToInt32(row[7]);
                            }

                            va = row[12].ToString().All(char.IsDigit);
                            if (va)
                            {
                                model.totalmin = model.totalmin + Convert.ToInt32(row[12]);
                            }

                        }
                    }

                    var schoolUdi = _context.SchoolUdis.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.std == Standanrd).FirstOrDefault();
                    if (schoolUdi != null)
                    {
                        model.schoolname = schoolUdi.schoolname;
                        model.udise = schoolUdi.schooludise;
                    }
                    else
                    {
                        model.schoolname = string.Empty;
                        model.udise = string.Empty;
                    }
                    model.academicyear = GetAcademicYear();

                    var report = _resultService.GetResult(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Marksheet_Std9ExamResult, model);
                    if (string.IsNullOrEmpty(report))
                    {
                        return Json(new JsonResultModel { status = ResponseMessages.error });
                    }
                    report = _configuration.GetSection("ReportsApi").Value + report.Replace(@"\", "/");
                    return Json(new JsonResultModel { status = ResponseMessages.success, filename = report });
                }
                return Json(new JsonResultModel { status = ResponseMessages.nodata, });
            }
            return Json(new JsonResultModel { status = ResponseMessages.nodata, });
        }

        private JsonResult GetTermMarkSheetStdVIII(int StudentId, int Standanrd, int Exam)
        {
            if (StudentId > 0)
            {
                var model = new StudentReportCardViewModel();
                var _context = GetContext();
                var student = _context.Students.Where(s => s.Id == StudentId).FirstOrDefault();
                var exam = _context.Exams.Where(s => s.id == Exam && s.isactive == true
                                                && s.academicyear == GetAcademicYear()).FirstOrDefault();

                if (exam != null) model.examname = exam.examname;
                var subjects = new List<SubjectModel>();
                if (student != null)
                {
                    model.studentname = student.fullname;
                    model.grno = student.grno;
                    model.rollno = student.rollno;
                    model.std = student.std;
                    model.div = student.div;
                    model.saralid = student.saralid;
                    model.optionalsubject = student.subjects;
                    model.dob = student.dob;
                    model.caste = student.caste;
                    model.aadhar = student.aadharcard;

                    model.age = CalculateAge(Convert.ToDateTime(model.dob));

                    var examSubjects = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                        && s.std == Standanrd && s.examname == Exam).ToList();
                    if (examSubjects.Any())
                    {
                        foreach (var examSubject in examSubjects)
                        {
                            var subject = _context.Subjects.Where(s => s.isactive == true && s.id == examSubject.subject).FirstOrDefault();
                            if (subject != null && !subjects.Contains(subject))
                            {
                                subjects.Add(subject);
                            }
                        }
                    }
                    if (subjects != null && subjects.Count > 0)
                    {
                        foreach (SubjectModel subj in subjects)
                        {
                            var markentry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                                && s.student == student.Id && s.exam == Exam && s.examsubject == subj.id).FirstOrDefault();
                            if (subj.subject.Equals(ResultSubjectLookup.eng))
                            {
                                if (markentry != null)
                                {
                                    model.engname = subj.subject;
                                    model.engmrks = markentry.grandtotal;
                                    model.eng = Convert.ToInt32(markentry.grandtotal);
                                }
                            }
                            if (subj.subject.Equals(ResultSubjectLookup.mar))
                            {
                                if (markentry != null)
                                {
                                    model.marathiname = subj.subject;
                                    model.marathimrks = markentry.grandtotal;
                                    model.marathi = Convert.ToInt32(markentry.grandtotal);
                                }
                            }
                            if (subj.subject.Equals(ResultSubjectLookup.hindi))
                            {
                                if (markentry != null)
                                {
                                    model.hindiname = subj.subject;
                                    model.hindimrks = markentry.grandtotal;
                                    model.hindi = Convert.ToInt32(markentry.grandtotal);
                                }
                            }
                            if (subj.subject.Equals(ResultSubjectLookup.sanskrit))
                            {
                                if (markentry != null)
                                {
                                    model.hindiname = subj.subject;
                                    model.hindimrks = markentry.grandtotal;
                                    model.hindi = Convert.ToInt32(markentry.grandtotal);
                                }
                            }
                            if (subj.subject.Equals(ResultSubjectLookup.maths))
                            {
                                if (markentry != null)
                                {
                                    model.mathsname = subj.subject;
                                    model.mathsmrks = markentry.grandtotal;
                                    model.maths = Convert.ToInt32(markentry.grandtotal);
                                }
                            }
                            if (subj.subject.Equals(ResultSubjectLookup.sci))
                            {
                                if (markentry != null)
                                {
                                    model.sciencename = subj.subject;
                                    model.sciencemrks = markentry.grandtotal;
                                    model.science = Convert.ToInt32(markentry.grandtotal);
                                }
                            }
                            if (subj.subject.Equals(ResultSubjectLookup.socstudy))
                            {
                                if (markentry != null)
                                {
                                    model.sciencename = subj.subject;
                                    model.socstudymrks = markentry.grandtotal;
                                    model.socstudy = Convert.ToInt32(markentry.grandtotal);
                                }
                            }
                            if (subj.subject.Equals(ResultSubjectLookup.art))
                            {
                                if (markentry != null)
                                {
                                    model.artname = subj.subject;
                                    model.artmrks = markentry.grandtotal;
                                    model.art = Convert.ToInt32(markentry.grandtotal);
                                }
                            }
                            if (subj.subject.Equals(ResultSubjectLookup.we))
                            {
                                if (markentry != null)
                                {
                                    model.wename = subj.subject;
                                    model.wemrks = markentry.grandtotal;
                                    model.we = Convert.ToInt32(markentry.grandtotal);
                                }
                            }
                            if (subj.subject.Equals(ResultSubjectLookup.pt))
                            {
                                if (markentry != null)
                                {
                                    model.ptname = subj.subject;
                                    model.ptmrks = markentry.grandtotal;
                                    model.pt = Convert.ToInt32(markentry.grandtotal);
                                }
                            }
                        }
                    }

                    var total = model.eng + model.marathi + model.hindi + model.maths + model.science + model.socstudy
                                + model.art + model.we + model.pt;

                    model.percent = (Convert.ToDouble(total) * 100) / Convert.ToDouble(900);

                    var schoolUdi = _context.SchoolUdis.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.std == Standanrd).FirstOrDefault();
                    if (schoolUdi != null)
                    {
                        model.schoolname = schoolUdi.schoolname;
                        model.udise = schoolUdi.schooludise;
                    }
                    else
                    {
                        model.schoolname = string.Empty;
                        model.udise = string.Empty;
                    }
                    model.academicyear = GetAcademicYear();
                    model.studentds = new StudentDs();
                    model.studentds.Tables[0].Rows.Add(model.studentname, model.grno, model.std, model.div,
                    model.rollno, model.dob, model.age, model.caste, model.saralid, model.aadhar, model.academicyear,
                    model.udise, model.schoolname, model.examname);

                    var report = _resultService.GetResult(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Marksheet_Std8ExamResult, model);
                    if (string.IsNullOrEmpty(report))
                    {
                        return Json(new JsonResultModel { status = ResponseMessages.error });
                    }
                    report = _configuration.GetSection("ReportsApi").Value + report.Replace(@"\", "/");
                    return Json(new JsonResultModel { status = ResponseMessages.success, filename = report });
                }
                return Json(new JsonResultModel { status = ResponseMessages.nodata, });
            }
            return Json(new JsonResultModel { status = ResponseMessages.nodata, });
        }

        private JsonResult GetFinalMarkSheetStdIX(int StudentId, int Standanrd)
        {
            if (StudentId > 0)
            {
                var model = new StudentReportCardViewModel();
                model.maxmarks = "0";
                model.sem1obt = "0";
                model.sem2obt = "0";
                model.minmarks = "0";
                model.average = "0";
                model.dsfinalmarks = new FinalExamdataset();

                var _context = GetContext();
                var student = _context.Students.Where(s => s.Id == StudentId).FirstOrDefault();

                if (student != null)
                {
                    model.studentname = student.fullname;
                    model.grno = student.grno;
                    model.rollno = student.rollno;
                    model.std = student.std;
                    model.div = student.div;
                    model.saralid = student.saralid;
                    model.optionalsubject = student.subjects;
                    model.dob = student.dob;
                    model.caste = student.caste;
                    model.aadhar = student.aadharcard;

                    model.age = CalculateAge(Convert.ToDateTime(model.dob));

                    var exams = _context.Exams.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                && s.std == Standanrd).ToList();

                    var examSubjects = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                        && s.std == Standanrd).ToList();

                    var subjects = new List<SubjectModel>();
                    if (examSubjects.Any())
                    {
                        foreach (var examSubject in examSubjects)
                        {
                            var subject = _context.Subjects.Where(s => s.id == examSubject.subject).FirstOrDefault();
                            if (subject != null && !subjects.Contains(subject))
                                subjects.Add(subject);
                        }

                    }

                    if (subjects.Any())
                    {
                        foreach (var subject in subjects)
                        {
                            foreach (var exam in exams)
                            {
                                model.subject = subject.subject;
                                var examSubject = examSubjects.Where(e => e.examname == exam.id).FirstOrDefault();
                                var markentry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                                    && s.student == student.Id && s.exam == exam.id && s.examsubject == subject.id).FirstOrDefault();

                                if (exam.examname.Equals(ResultExamLookup.SemesterI))
                                {
                                    model.sem1obt = markentry.grandtotal;
                                    model.maxmarks = examSubject.maxmarks;
                                    model.minmarks = examSubject.minmarks;
                                }
                                else if (exam.examname.Equals(ResultExamLookup.SemesterII))
                                {
                                    model.sem2obt = markentry.grandtotal;
                                }
                            }

                            double avg = 0;
                            try
                            {
                                int total = 0;
                                if (model.sem1obt.Length > 0 && model.sem1obt.All(char.IsDigit))
                                    total = total + Convert.ToInt32(model.sem1obt);
                                if (model.sem2obt.Length > 0 && model.sem2obt.All(char.IsDigit))
                                    total = total + Convert.ToInt32(model.sem2obt);

                                if (model.sem1obt.Equals("Ab") && model.sem2obt.Equals("Ab"))
                                {
                                    model.average = "";
                                }
                                else
                                {
                                    avg = (Convert.ToDouble(total)) / 2;
                                    model.average = avg.ToString("0");
                                }
                                if (model.sem1obt.Length == 1 && !model.sem1obt.All(char.IsDigit) &&
                                    model.sem2obt.Length == 1 && !model.sem2obt.All(char.IsDigit))
                                {
                                    model.average = StringHelper.checkAlphabetPrecedence(model.sem1obt, model.sem2obt);
                                }
                            }
                            catch (Exception ex)
                            {
                                model.average = "-";
                            }
                            model.dsfinalmarks.Tables[0].Rows.Add(model.studentname, model.std, model.div,
                            model.grno, model.rollno, model.subject, model.maxmarks, model.sem1obt, model.sem2obt,
                            model.minmarks, model.average, model.saralid, model.dob, model.aadhar);
                            model.subject = "";
                            model.maxmarks = "0";
                            model.sem1obt = "0";
                            model.sem2obt = "0";
                            model.minmarks = "0";
                            model.average = "0";
                        }
                    }

                    var rows = model.dsfinalmarks.Tables[0].AsEnumerable().Where(r => r.Field<string>("Subject") == ResultSubjectLookup.hindi.ToString() && r.Field<string>("sem1obt") == "-" && r.Field<string>("sem2obt") == "-");
                    foreach (var row in rows.ToList())
                    {
                        row[6] = "-";
                        row[7] = "-";
                        row[8] = "-";
                        row[9] = "-";
                        row[10] = "-";
                    }

                    var rows2 = model.dsfinalmarks.Tables[0].AsEnumerable().Where(r => r.Field<string>("Subject") == ResultSubjectLookup.sanskrit.ToString() && r.Field<string>("sem1obt") == "-" && r.Field<string>("sem2obt") == "-");
                    foreach (var row in rows2.ToList())
                    {
                        row[6] = "-";
                        row[7] = "-";
                        row[8] = "-";
                        row[9] = "-";
                        row[10] = "-";
                    }

                    model.totalmax = 0;
                    model.totalsem1 = 0;
                    model.totalsem2 = 0;
                    model.totalavg = 0;

                    if (model.dsfinalmarks != null && model.dsfinalmarks.Tables.Count > 0 && model.dsfinalmarks.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow row in model.dsfinalmarks.Tables[0].Rows)
                        {
                            if (row[6].ToString().Length > 0 && row[6].ToString().All(char.IsDigit))
                            {
                                model.totalmax = model.totalmax + Convert.ToInt32(row[6]);
                            }
                            if (row[7].ToString().Length > 0 && row[7].ToString().All(char.IsDigit))
                            {
                                model.totalsem1 = model.totalsem1 + Convert.ToInt32(row[7]);
                            }
                            if (row[8].ToString().Length > 0 && row[8].ToString().All(char.IsDigit))
                            {
                                model.totalsem2 = model.totalsem2 + Convert.ToInt32(row[8]);
                            }
                            if (row[10].ToString().Length > 0 && row[10].ToString().All(char.IsDigit))
                            {
                                model.totalavg = model.totalavg + Convert.ToInt32(row[10]);
                            }
                        }
                    }

                    var schoolUdi = _context.SchoolUdis.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.std == Standanrd).FirstOrDefault();
                    if (schoolUdi != null)
                    {
                        model.schoolname = schoolUdi.schoolname;
                        model.udise = schoolUdi.schooludise;
                    }
                    else
                    {
                        model.schoolname = string.Empty;
                        model.udise = string.Empty;
                    }

                    var attendanceEntry = _context.MarksheetAttendances.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                          && s.std == Standanrd).FirstOrDefault();
                    if (attendanceEntry != null)
                    {
                        model.attendance = attendanceEntry.grandtotal;
                    }

                    var classTeacher = _context.TeacherDetails.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                          && s.std == student.std && s.div == student.div).FirstOrDefault();
                    if (classTeacher != null)
                    {
                        model.teachername = classTeacher.teachername;
                    }

                    var schoolStaff = _context.Staffs.Where(s => s.isactive == true
                                      && s.designation.ToLower() == Staff_Designation_Lookup.PRINCIPAL.ToLower()).FirstOrDefault();
                    if (schoolStaff != null)
                    {
                        model.principalname = schoolStaff.fname;
                    }

                    model.academicyear = GetAcademicYear();
                    model.studentds = new StudentDs();

                    if (string.IsNullOrEmpty(model.examname)) model.examname = ResultExamLookup.Second_Term;

                    var report = _resultService.GetFinalResult(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Marksheet_Sdt9FinalExamResult, model);
                    if (string.IsNullOrEmpty(report))
                    {
                        return Json(new JsonResultModel { status = ResponseMessages.error });
                    }
                    report = _configuration.GetSection("ReportsApi").Value + report.Replace(@"\", "/");
                    return Json(new JsonResultModel { status = ResponseMessages.success, filename = report });
                }

                return Json(new JsonResultModel { status = ResponseMessages.nodata, });
            }
            return Json(new JsonResultModel { status = ResponseMessages.nodata, });
        }

        private JsonResult GetFinalMarkSheetStdVIII(int StudentId, int Standanrd)
        {
            if (StudentId > 0)
            {
                var model = new StudentReportCardViewModel() { finalremark = ResultRemarkLookup.Pass };
                var _context = GetContext();
                var student = _context.Students.Where(s => s.Id == StudentId).FirstOrDefault();

                var subjects = new List<SubjectModel>();
                if (student != null)
                {
                    model.studentname = student.fullname;
                    model.grno = student.grno;
                    model.rollno = student.rollno;
                    model.std = student.std;
                    model.div = student.div;
                    model.saralid = student.saralid;
                    model.optionalsubject = student.subjects;
                    model.dob = student.dob;
                    model.caste = student.caste;
                    model.aadhar = student.aadharcard;

                    model.age = CalculateAge(Convert.ToDateTime(model.dob));

                    var examSubjects = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                        && s.std == Standanrd).ToList();
                    if (examSubjects.Any())
                    {
                        foreach (var examSubject in examSubjects)
                        {
                            var subject = _context.Subjects.Where(s => s.isactive == true && s.id == examSubject.subject).FirstOrDefault();
                            if (subject != null && !subjects.Contains(subject))
                            {
                                subjects.Add(subject);
                            }
                        }
                    }

                    // int totalgracemrks = 0, totalobt = 0;
                    if (subjects != null && subjects.Count > 0)
                    {
                        foreach (SubjectModel subj in subjects)
                        {
                            var secondTermExam = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                                                && e.std == Standanrd && e.examname == ResultExamLookup.Regular).FirstOrDefault();
                            if (secondTermExam != null)
                            {
                                var markentry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                                    && s.student == student.Id && s.exam == secondTermExam.id && s.examsubject == subj.id).FirstOrDefault();

                                var graceMarkEntry = _context.GraceMarks.Where(a => a.isactive == true && a.academicyear == GetAcademicYear()
                                                   && a.student == student.Id && a.examname == secondTermExam.id && a.subjectname == subj.id).FirstOrDefault();


                                if (subj.subject.Equals(ResultSubjectLookup.eng))
                                {
                                    if (markentry != null)
                                    {
                                        model.engname = subj.subject;
                                        model.engmrks2 = markentry.grade;
                                        model.eng2 = Convert.ToInt32(markentry.grandtotal);
                                    }
                                    if (graceMarkEntry != null)
                                    {
                                        model.eng_gracemrk = graceMarkEntry.gracemrk;
                                    }
                                    else
                                    {
                                        model.eng_gracemrk = "0";
                                    }
                                    model.total_eng2 = model.eng2 + Convert.ToInt32(model.eng_gracemrk);
                                    model.totalgracemrks = model.totalgracemrks + Convert.ToInt32(model.eng_gracemrk);
                                    model.totalobt = model.totalobt + model.eng2;
                                    if (model.total_eng2 < 21)
                                    {
                                        model.eng_remrk = ResultRemarkLookup.Fail;
                                        model.finalremark = ResultRemarkLookup.ReExam;
                                    }
                                    else
                                    {
                                        model.eng_remrk = ResultRemarkLookup.Pass;
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.mar))
                                {
                                    if (markentry != null)
                                    {
                                        model.marathiname = subj.subject;
                                        model.marathimrks2 = markentry.grade;
                                        model.marathi2 = Convert.ToInt32(markentry.grandtotal);
                                    }
                                    if (graceMarkEntry != null)
                                    {
                                        model.marathi_gracemrk = graceMarkEntry.gracemrk;
                                    }
                                    else
                                    {
                                        model.marathi_gracemrk = "0";
                                    }
                                    model.total_marathi2 = model.marathi2 + Convert.ToInt32(model.marathi_gracemrk);
                                    model.totalgracemrks = model.totalgracemrks + Convert.ToInt32(model.marathi_gracemrk);
                                    model.totalobt = model.totalobt + model.marathi2;
                                    if (model.total_marathi2 < 21)
                                    {
                                        model.marathi_remrk = ResultRemarkLookup.Fail;
                                        model.finalremark = ResultRemarkLookup.ReExam;
                                    }
                                    else
                                    {
                                        model.marathi_remrk = ResultRemarkLookup.Pass;
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.hindi))
                                {
                                    if (markentry != null)
                                    {
                                        model.hindiname = subj.subject;
                                        model.hindimrks2 = markentry.grade;
                                        model.hindi2 = Convert.ToInt32(markentry.grandtotal);
                                    }
                                    if (graceMarkEntry != null)
                                    {
                                        model.hindi_gracemrk = graceMarkEntry.gracemrk;
                                    }
                                    else
                                    {
                                        model.hindi_gracemrk = "0";
                                    }
                                    model.total_hindi2 = model.hindi2 + Convert.ToInt32(model.hindi_gracemrk);
                                    model.totalgracemrks = model.totalgracemrks + Convert.ToInt32(model.hindi_gracemrk);
                                    model.totalobt = model.totalobt + model.hindi2;
                                    if (model.total_hindi2 < 21)
                                    {
                                        model.hindi_remrk = ResultRemarkLookup.Fail;
                                        model.finalremark = ResultRemarkLookup.ReExam;
                                    }
                                    else
                                    {
                                        model.hindi_remrk = ResultRemarkLookup.Pass;
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.sanskrit))
                                {
                                    if (markentry != null)
                                    {
                                        model.hindiname = subj.subject;
                                        model.hindimrks2 = markentry.grade;
                                        model.hindi2 = Convert.ToInt32(markentry.grandtotal);
                                    }
                                    if (graceMarkEntry != null)
                                    {
                                        model.hindi_gracemrk = graceMarkEntry.gracemrk;
                                    }
                                    else
                                    {
                                        model.hindi_gracemrk = "0";
                                    }
                                    model.total_hindi2 = model.hindi2 + Convert.ToInt32(model.hindi_gracemrk);
                                    model.totalgracemrks = model.totalgracemrks + Convert.ToInt32(model.hindi_gracemrk);
                                    model.totalobt = model.totalobt + model.hindi2;
                                    if (model.total_hindi2 < 21)
                                    {
                                        model.hindi_remrk = ResultRemarkLookup.Fail;
                                        model.finalremark = ResultRemarkLookup.ReExam;
                                    }
                                    else
                                    {
                                        model.hindi_remrk = ResultRemarkLookup.Pass;
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.maths))
                                {
                                    if (markentry != null)
                                    {
                                        model.mathsname = subj.subject;
                                        model.mathsmrks2 = markentry.grade;
                                        model.maths2 = Convert.ToInt32(markentry.grandtotal);
                                    }
                                    if (graceMarkEntry != null)
                                    {
                                        model.maths_gracemrk = graceMarkEntry.gracemrk;
                                    }
                                    else
                                    {
                                        model.maths_gracemrk = "0";
                                    }
                                    model.total_maths2 = model.maths2 + Convert.ToInt32(model.maths_gracemrk);
                                    model.totalgracemrks = model.totalgracemrks + Convert.ToInt32(model.maths_gracemrk);
                                    model.totalobt = model.totalobt + model.maths2;
                                    if (model.total_maths2 < 21)
                                    {
                                        model.maths_remrk = ResultRemarkLookup.Fail;
                                        model.finalremark = ResultRemarkLookup.ReExam;
                                    }
                                    else
                                    {
                                        model.maths_remrk = ResultRemarkLookup.Pass;
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.sci))
                                {
                                    if (markentry != null)
                                    {
                                        model.sciencename = subj.subject;
                                        model.sciencemrks2 = markentry.grade;
                                        model.science2 = Convert.ToInt32(markentry.grandtotal);
                                    }
                                    if (graceMarkEntry != null)
                                    {
                                        model.science_gracemrk = graceMarkEntry.gracemrk;
                                    }
                                    else
                                    {
                                        model.science_gracemrk = "0";
                                    }
                                    model.total_science2 = model.science2 + Convert.ToInt32(model.science_gracemrk);
                                    model.totalgracemrks = model.totalgracemrks + Convert.ToInt32(model.science_gracemrk);
                                    model.totalobt = model.totalobt + model.science2;
                                    if (model.total_science2 < 21)
                                    {
                                        model.science_remrk = ResultRemarkLookup.Fail;
                                        model.finalremark = ResultRemarkLookup.ReExam;
                                    }
                                    else
                                    {
                                        model.science_remrk = ResultRemarkLookup.Pass;
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.socstudy))
                                {
                                    if (markentry != null)
                                    {
                                        model.socstudyname = subj.subject;
                                        model.socstudymrks2 = markentry.grade;
                                        model.socstudy2 = Convert.ToInt32(markentry.grandtotal);
                                    }
                                    if (graceMarkEntry != null)
                                    {
                                        model.socstudy_gracemrk = graceMarkEntry.gracemrk;
                                    }
                                    else
                                    {
                                        model.socstudy_gracemrk = "0";
                                    }
                                    model.total_socstudy2 = model.socstudy2 + Convert.ToInt32(model.socstudy_gracemrk);
                                    model.totalgracemrks = model.totalgracemrks + Convert.ToInt32(model.socstudy_gracemrk);
                                    model.totalobt = model.totalobt + model.socstudy2;
                                    if (model.socstudy2 < 21)
                                    {
                                        model.socstudy_remrk = ResultRemarkLookup.Fail;
                                        model.finalremark = ResultRemarkLookup.ReExam;
                                    }
                                    else
                                    {
                                        model.socstudy_remrk = ResultRemarkLookup.Pass;
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.art))
                                {
                                    if (markentry != null)
                                    {
                                        model.artname = subj.subject;
                                        model.artmrks2 = markentry.grade;
                                        model.art2 = Convert.ToInt32(markentry.grandtotal);
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.we))
                                {
                                    if (markentry != null)
                                    {
                                        model.wename = subj.subject;
                                        model.wemrks2 = markentry.grade;
                                        model.we2 = Convert.ToInt32(markentry.grandtotal);
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.pt))
                                {
                                    if (markentry != null)
                                    {
                                        model.ptname = subj.subject;
                                        model.ptmrks2 = markentry.grade;
                                        model.pt2 = Convert.ToInt32(markentry.grandtotal);
                                    }
                                }
                            }
                        }
                    }

                    model.total = model.eng2 + model.marathi2 + model.hindi2 + model.maths2 + model.science2 + model.socstudy2;

                    model.percent = (Convert.ToDouble(model.total + model.totalgracemrks) * 100) / 360;

                    var schoolUdi = _context.SchoolUdis.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.std == Standanrd).FirstOrDefault();
                    if (schoolUdi != null)
                    {
                        model.schoolname = schoolUdi.schoolname;
                        model.udise = schoolUdi.schooludise;
                    }
                    else
                    {
                        model.schoolname = string.Empty;
                        model.udise = string.Empty;
                    }

                    var attendanceEntry = _context.MarksheetAttendances.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                          && s.std == Standanrd).FirstOrDefault();
                    if (attendanceEntry != null)
                    {
                        model.attendance = attendanceEntry.grandtotal;
                    }

                    var classTeacher = _context.TeacherDetails.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                          && s.std == student.std && s.div == student.div).FirstOrDefault();
                    if (classTeacher != null)
                    {
                        model.teachername = classTeacher.teachername;
                    }

                    var schoolStaff = _context.Staffs.Where(s => s.isactive == true
                                      && s.designation.ToLower() == Staff_Designation_Lookup.PRINCIPAL.ToLower()).FirstOrDefault();
                    if (schoolStaff != null)
                    {
                        model.principalname = schoolStaff.fname;
                    }

                    model.academicyear = GetAcademicYear();
                    model.studentds = new StudentDs();

                    if (string.IsNullOrEmpty(model.examname)) model.examname = ResultExamLookup.Second_Term;

                    model.studentds.Tables[0].Rows.Add(model.studentname, model.grno, model.std, model.div,
                    model.rollno, model.dob, model.age, model.caste, model.saralid, model.aadhar, model.academicyear,
                    model.udise, model.schoolname, model.examname);

                    var report = _resultService.GetFinalResultVIII(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Marksheet_Sdt8FinalExamResult, model);
                    if (report.status == false || string.IsNullOrEmpty(report.message))
                    {
                        return Json(new JsonResultModel { status = ResponseMessages.error });
                    }
                    var file = _configuration.GetSection("ReportsApi").Value + report.message.Replace(@"\", "/");
                    return Json(new JsonResultModel { status = ResponseMessages.success, filename = file });
                }
                return Json(new JsonResultModel { status = ResponseMessages.nodata, });
            }
            return Json(new JsonResultModel { status = ResponseMessages.nodata, });
        }

        private JsonResult GetTermMarkSheetStdV(int StudentId, int Standanrd, int Exam)
        {
            if (StudentId > 0)
            {
                var model = new StudentReportCardViewModel();
                var _context = GetContext();
                var student = _context.Students.Where(s => s.Id == StudentId).FirstOrDefault();
                var exam = _context.Exams.Where(s => s.id == Exam && s.isactive == true
                                                && s.academicyear == GetAcademicYear()).FirstOrDefault();

                if (exam != null) model.examname = exam.examname;
                var subjects = new List<SubjectModel>();
                if (student != null)
                {
                    model.studentname = student.fullname;
                    model.grno = student.grno;
                    model.rollno = student.rollno;
                    model.std = student.std;
                    model.div = student.div;
                    model.saralid = student.saralid;
                    model.optionalsubject = student.subjects;
                    model.dob = student.dob;
                    model.caste = student.caste;
                    model.aadhar = student.aadharcard;

                    model.age = CalculateAge(Convert.ToDateTime(model.dob));

                    var examSubjects = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                        && s.std == Standanrd && s.examname == Exam).ToList();
                    if (examSubjects.Any())
                    {
                        foreach (var examSubject in examSubjects)
                        {
                            var subject = _context.Subjects.Where(s => s.isactive == true && s.id == examSubject.subject).FirstOrDefault();
                            if (subject != null && !subjects.Contains(subject))
                            {
                                subjects.Add(subject);
                            }
                        }
                    }
                    if (subjects != null && subjects.Count > 0)
                    {
                        foreach (SubjectModel subj in subjects)
                        {
                            var markentry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                                && s.student == student.Id && s.exam == Exam && s.examsubject == subj.id).FirstOrDefault();
                            if (subj.subject.Equals(ResultSubjectLookup.eng))
                            {
                                if (markentry != null)
                                {
                                    model.engname = subj.subject;
                                    model.engmrks = markentry.grade;
                                    model.eng = Convert.ToInt32(markentry.grandtotal);
                                }
                            }
                            if (subj.subject.Equals(ResultSubjectLookup.mar))
                            {
                                if (markentry != null)
                                {
                                    model.marathiname = subj.subject;
                                    model.marathimrks = markentry.grade;
                                    model.marathi = Convert.ToInt32(markentry.grandtotal);
                                }
                            }
                            if (subj.subject.Equals(ResultSubjectLookup.hindi))
                            {
                                if (markentry != null)
                                {
                                    model.hindiname = subj.subject;
                                    model.hindimrks = markentry.grade;
                                    model.hindi = Convert.ToInt32(markentry.grandtotal);
                                }
                            }
                            if (subj.subject.Equals(ResultSubjectLookup.maths))
                            {
                                if (markentry != null)
                                {
                                    model.mathsname = subj.subject;
                                    model.mathsmrks = markentry.grade;
                                    model.maths = Convert.ToInt32(markentry.grandtotal);
                                }
                            }
                            if (subj.subject.Equals(ResultSubjectLookup.evs))
                            {
                                if (markentry != null)
                                {
                                    model.sciencename = subj.subject;
                                    model.sciencemrks = markentry.grade;
                                    model.science = Convert.ToInt32(markentry.grandtotal);
                                }
                            }
                            if (subj.subject.Equals(ResultSubjectLookup.art))
                            {
                                if (markentry != null)
                                {
                                    model.artname = subj.subject;
                                    model.artmrks = markentry.grade;
                                    model.art = Convert.ToInt32(markentry.grandtotal);
                                }
                            }
                            if (subj.subject.Equals(ResultSubjectLookup.we))
                            {
                                if (markentry != null)
                                {
                                    model.wename = subj.subject;
                                    model.wemrks = markentry.grade;
                                    model.we = Convert.ToInt32(markentry.grandtotal);
                                }
                            }
                            if (subj.subject.Equals(ResultSubjectLookup.pt))
                            {
                                if (markentry != null)
                                {
                                    model.ptname = subj.subject;
                                    model.ptmrks = markentry.grade;
                                    model.pt = Convert.ToInt32(markentry.grandtotal);
                                }
                            }
                        }
                        model.ptname = "";
                        model.ptmrks = "";
                        model.pt = 0;
                    }

                    var total = model.eng + model.marathi + model.hindi + model.maths + model.science +
                                model.socstudy + model.art + model.we + model.pt;

                    model.percent = (Convert.ToDouble(total) * 100) / Convert.ToDouble(800);

                    var schoolUdi = _context.SchoolUdis.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.std == Standanrd).FirstOrDefault();
                    if (schoolUdi != null)
                    {
                        model.schoolname = schoolUdi.schoolname;
                        model.udise = schoolUdi.schooludise;
                    }
                    else
                    {
                        model.schoolname = string.Empty;
                        model.udise = string.Empty;
                    }
                    model.academicyear = GetAcademicYear();
                    model.studentds = new StudentDs();
                    model.studentds.Tables[0].Rows.Add(model.studentname, model.grno, model.std, model.div,
                    model.rollno, model.dob, model.age, model.caste, model.saralid, model.aadhar, model.academicyear,
                    model.udise, model.schoolname, model.examname);

                    var report = _resultService.GetResult(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Marksheet_Std5ExamResult, model);
                    if (string.IsNullOrEmpty(report))
                    {
                        return Json(new JsonResultModel { status = ResponseMessages.error });
                    }
                    report = _configuration.GetSection("ReportsApi").Value + report.Replace(@"\", "/");
                    return Json(new JsonResultModel { status = ResponseMessages.success, filename = report });
                }
                return Json(new JsonResultModel { status = ResponseMessages.nodata, });
            }
            return Json(new JsonResultModel { status = ResponseMessages.nodata, });
        }

        private JsonResult GetFinalMarksheetStdV(int StudentId, int Standanrd)
        {
            if (StudentId > 0)
            {
                var model = new StudentReportCardViewModel() { finalremark = ResultRemarkLookup.Pass };
                var _context = GetContext();
                var student = _context.Students.Where(s => s.Id == StudentId).FirstOrDefault();

                var subjects = new List<SubjectModel>();
                if (student != null)
                {
                    model.studentname = student.fullname;
                    model.grno = student.grno;
                    model.rollno = student.rollno;
                    model.std = student.std;
                    model.div = student.div;
                    model.saralid = student.saralid;
                    model.optionalsubject = student.subjects;
                    model.dob = student.dob;
                    model.caste = student.caste;
                    model.aadhar = student.aadharcard;

                    model.age = CalculateAge(Convert.ToDateTime(model.dob));

                    var examSubjects = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                        && s.std == Standanrd).ToList();
                    if (examSubjects.Any())
                    {
                        foreach (var examSubject in examSubjects)
                        {
                            var subject = _context.Subjects.Where(s => s.isactive == true && s.id == examSubject.subject).FirstOrDefault();
                            if (subject != null && !subjects.Contains(subject))
                            {
                                subjects.Add(subject);
                            }
                        }
                    }

                    // int totalgracemrks = 0, totalobt = 0;
                    if (subjects != null && subjects.Count > 0)
                    {
                        foreach (SubjectModel subj in subjects)
                        {
                            var secondTermExam = _context.Exams.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()
                                                && e.std == Standanrd && e.examname == ResultExamLookup.Second_Term).FirstOrDefault();
                            if (secondTermExam != null)
                            {
                                var markentry = _context.StudentMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                                    && s.student == student.Id && s.exam == secondTermExam.id && s.examsubject == subj.id).FirstOrDefault();

                                var graceMarkEntry = _context.GraceMarks.Where(a => a.isactive == true && a.academicyear == GetAcademicYear()
                                                   && a.student == student.Id && a.examname == secondTermExam.id && a.subjectname == subj.id).FirstOrDefault();


                                if (subj.subject.Equals(ResultSubjectLookup.eng))
                                {
                                    if (markentry != null)
                                    {
                                        model.engname = subj.subject;
                                        model.engmrks2 = markentry.grade;
                                        model.eng2 = Convert.ToInt32(markentry.grandtotal);
                                    }
                                    if (graceMarkEntry != null)
                                    {
                                        model.eng_gracemrk = graceMarkEntry.gracemrk;
                                    }
                                    else
                                    {
                                        model.eng_gracemrk = "0";
                                    }
                                    model.total_eng2 = model.eng2 + Convert.ToInt32(model.eng_gracemrk);
                                    model.totalgracemrks = model.totalgracemrks + Convert.ToInt32(model.eng_gracemrk);
                                    model.totalobt = model.totalobt + model.eng2;
                                    if (model.total_eng2 < 18)
                                    {
                                        model.eng_remrk = ResultRemarkLookup.Fail;
                                        model.finalremark = ResultRemarkLookup.ReExam;
                                    }
                                    else
                                    {
                                        model.eng_remrk = ResultRemarkLookup.Pass;
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.mar))
                                {
                                    if (markentry != null)
                                    {
                                        model.marathiname = subj.subject;
                                        model.marathimrks2 = markentry.grade;
                                        model.marathi2 = Convert.ToInt32(markentry.grandtotal);
                                    }
                                    if (graceMarkEntry != null)
                                    {
                                        model.marathi_gracemrk = graceMarkEntry.gracemrk;
                                    }
                                    else
                                    {
                                        model.marathi_gracemrk = "0";
                                    }
                                    model.total_marathi2 = model.marathi2 + Convert.ToInt32(model.marathi_gracemrk);
                                    model.totalgracemrks = model.totalgracemrks + Convert.ToInt32(model.marathi_gracemrk);
                                    model.totalobt = model.totalobt + model.marathi2;
                                    if (model.total_marathi2 < 18)
                                    {
                                        model.marathi_remrk = ResultRemarkLookup.Fail;
                                        model.finalremark = ResultRemarkLookup.ReExam;
                                    }
                                    else
                                    {
                                        model.marathi_remrk = ResultRemarkLookup.Pass;
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.hindi))
                                {
                                    if (markentry != null)
                                    {
                                        model.hindiname = subj.subject;
                                        model.hindimrks2 = markentry.grade;
                                        model.hindi2 = Convert.ToInt32(markentry.grandtotal);
                                    }
                                    if (graceMarkEntry != null)
                                    {
                                        model.hindi_gracemrk = graceMarkEntry.gracemrk;
                                    }
                                    else
                                    {
                                        model.hindi_gracemrk = "0";
                                    }
                                    model.total_hindi2 = model.hindi2 + Convert.ToInt32(model.hindi_gracemrk);
                                    model.totalgracemrks = model.totalgracemrks + Convert.ToInt32(model.hindi_gracemrk);
                                    model.totalobt = model.totalobt + model.hindi2;
                                    if (model.total_hindi2 < 18)
                                    {
                                        model.hindi_remrk = ResultRemarkLookup.Fail;
                                        model.finalremark = ResultRemarkLookup.ReExam;
                                    }
                                    else
                                    {
                                        model.hindi_remrk = ResultRemarkLookup.Pass;
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.maths))
                                {
                                    if (markentry != null)
                                    {
                                        model.mathsname = subj.subject;
                                        model.mathsmrks2 = markentry.grade;
                                        model.maths2 = Convert.ToInt32(markentry.grandtotal);
                                    }
                                    if (graceMarkEntry != null)
                                    {
                                        model.maths_gracemrk = graceMarkEntry.gracemrk;
                                    }
                                    else
                                    {
                                        model.maths_gracemrk = "0";
                                    }
                                    model.total_maths2 = model.maths2 + Convert.ToInt32(model.maths_gracemrk);
                                    model.totalgracemrks = model.totalgracemrks + Convert.ToInt32(model.maths_gracemrk);
                                    model.totalobt = model.totalobt + model.maths2;
                                    if (model.total_maths2 < 18)
                                    {
                                        model.maths_remrk = ResultRemarkLookup.Fail;
                                        model.finalremark = ResultRemarkLookup.ReExam;
                                    }
                                    else
                                    {
                                        model.maths_remrk = ResultRemarkLookup.Pass;
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.evs))
                                {
                                    if (markentry != null)
                                    {
                                        model.evsname = subj.subject;
                                        model.evsmrks2 = markentry.grade;
                                        model.evs2 = Convert.ToInt32(markentry.grandtotal);
                                    }
                                    if (graceMarkEntry != null)
                                    {
                                        model.evs_gracemrk = graceMarkEntry.gracemrk;
                                    }
                                    else
                                    {
                                        model.evs_gracemrk = "0";
                                    }
                                    model.total_evs2 = model.evs2 + Convert.ToInt32(model.evs_gracemrk);
                                    model.totalgracemrks = model.totalgracemrks + Convert.ToInt32(model.evs_gracemrk);
                                    model.totalobt = model.totalobt + model.evs2;
                                    if (model.total_evs2 < 18)
                                    {
                                        model.evs_remrk = ResultRemarkLookup.Fail;
                                        model.finalremark = ResultRemarkLookup.ReExam;
                                    }
                                    else
                                    {
                                        model.evs_remrk = ResultRemarkLookup.Pass;
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.art))
                                {
                                    if (markentry != null)
                                    {
                                        model.artname = subj.subject;
                                        model.artmrks2 = markentry.grade;
                                        model.art2 = Convert.ToInt32(markentry.grandtotal);
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.we))
                                {
                                    if (markentry != null)
                                    {
                                        model.wename = subj.subject;
                                        model.wemrks2 = markentry.grade;
                                        model.we2 = Convert.ToInt32(markentry.grandtotal);
                                    }
                                }
                                if (subj.subject.Equals(ResultSubjectLookup.pt))
                                {
                                    if (markentry != null)
                                    {
                                        model.ptname = subj.subject;
                                        model.ptmrks2 = markentry.grade;
                                        model.pt2 = Convert.ToInt32(markentry.grandtotal);
                                    }
                                }
                            }
                        }
                    }

                    model.total = model.eng2 + model.marathi2 + model.hindi2 + model.maths2 + model.evs2;

                    model.percent = (Convert.ToDouble(model.total + model.totalgracemrks) * 100) / 250;

                    var schoolUdi = _context.SchoolUdis.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.std == Standanrd).FirstOrDefault();
                    if (schoolUdi != null)
                    {
                        model.schoolname = schoolUdi.schoolname;
                        model.udise = schoolUdi.schooludise;
                    }
                    else
                    {
                        model.schoolname = string.Empty;
                        model.udise = string.Empty;
                    }

                    var attendanceEntry = _context.MarksheetAttendances.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                          && s.std == Standanrd).FirstOrDefault();
                    if (attendanceEntry != null)
                    {
                        model.attendance = attendanceEntry.grandtotal;
                    }

                    var classTeacher = _context.TeacherDetails.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                          && s.std == student.std && s.div == student.div).FirstOrDefault();
                    if (classTeacher != null)
                    {
                        model.teachername = classTeacher.teachername;
                    }

                    var schoolStaff = _context.Staffs.Where(s => s.isactive == true
                                      && s.designation.ToLower() == Staff_Designation_Lookup.PRINCIPAL.ToLower()).FirstOrDefault();
                    if (schoolStaff != null)
                    {
                        model.principalname = schoolStaff.fname;
                    }

                    model.academicyear = GetAcademicYear();
                    model.studentds = new StudentDs();

                    if (string.IsNullOrEmpty(model.examname)) model.examname = ResultExamLookup.Second_Term;

                    model.studentds.Tables[0].Rows.Add(model.studentname, model.grno, model.std, model.div,
                    model.rollno, model.dob, model.age, model.caste, model.saralid, model.aadhar, model.academicyear,
                    model.udise, model.schoolname, model.examname);

                    var report = _resultService.GetFinalResult(_configuration.GetSection("ReportsApi").Value + ApiLookup.Report_Marksheet_Sdt5FinalExamResult, model);
                    if (string.IsNullOrEmpty(report))
                    {
                        return Json(new JsonResultModel { status = ResponseMessages.error });
                    }
                    report = _configuration.GetSection("ReportsApi").Value + report.Replace(@"\", "/");
                    return Json(new JsonResultModel { status = ResponseMessages.success, filename = report });
                }
                return Json(new JsonResultModel { status = ResponseMessages.nodata, });
            }
            return Json(new JsonResultModel { status = ResponseMessages.nodata, });
        }

        private string CalculateAge(DateTime dateOfBirth)
        {
            int age = 0;
            age = DateTime.Now.Year - dateOfBirth.Year;
            if (DateTime.Now.DayOfYear < dateOfBirth.DayOfYear)
                age = age - 1;

            return age.ToString();
        }

    }
}
