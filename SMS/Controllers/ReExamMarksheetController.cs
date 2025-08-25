using AutoMapper;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Mvc;
using SMS.EF;
using SMS.Models.Database.Exams;
using SMS.Models.Database.Student;
using SMS.Models.Infrastucture;
using SMS.Models.Lookups;
using SMS.Models.ViewModels.Attendance;
using SMS.Models.ViewModels.Exams;
using SMS.Models.ViewModels.Generic;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Student;
using System.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SMS.Controllers
{
    public class ReExamMarksheetController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public ReExamMarksheetController(IConfiguration configuration, IMapper mapper)
        {
            _configuration = configuration;
            _mapper = mapper;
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
            ViewBag.Subjects = new List<ValuePairModel>();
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

            var Standard = (!string.IsNullOrEmpty(Request.Form["Standard"])) ? Convert.ToString(Request.Form["Standard"]).Trim() : string.Empty;
            var Division = (!string.IsNullOrEmpty(Request.Form["Division"])) ? Convert.ToString(Request.Form["Division"]).Trim() : string.Empty;
            var Exam = (!string.IsNullOrEmpty(Request.Form["Exam"])) ? Convert.ToString(Request.Form["Exam"]).Trim() : string.Empty;
            var Subject = (!string.IsNullOrEmpty(Request.Form["Subject"])) ? Convert.ToString(Request.Form["Subject"]).Trim() : string.Empty;
            if (string.IsNullOrEmpty(Exam))
                Exam = "0";
            if (string.IsNullOrEmpty(Subject))
                Subject = "0";
            if (string.IsNullOrEmpty(Standard))
                Standard = "0";
            if (string.IsNullOrEmpty(Division))
                Division = "0";
            var entities = GetMarkSheets(Convert.ToInt16(Standard), Convert.ToInt16(Division), Convert.ToInt16(Exam), Convert.ToInt16(Subject));

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(MarksheetViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<MarksheetViewModel> GetMarkSheets(int Standard, int Division, int Exam, int Subejct)
        {
            var _context = GetContext();
            if (Standard > 0 && Division > 0 && Exam > 0 && Subejct > 0)
            {
                var std = GetStandards().Where(s => s.Value == Standard.ToString()).FirstOrDefault();
                var div = GetDivisions().Where(s => s.Value == Division.ToString()).FirstOrDefault();
                var studentMarks = new List<MarksheetViewModel>();
                var students = _mapper.Map<List<StudentViewModel>>(_context.Students.Where(x => x.isactive == true
                                                                && x.std == std.Name && x.div == div.Name
                                                                && x.academicyear == GetAcademicYear()).ToList());

                foreach (var student in students)
                {
                    var studentmarkEntry = _context.StudentReexamMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                            && s.student == student.Id && s.exam == Exam && s.examsubject == Subejct).FirstOrDefault();
                    var marksheet = new MarksheetViewModel
                    {
                        rollno = student.rollno,
                        grno = student.grno,
                        studentname = student.fullname,
                        studentid = student.Id,
                        number = Convert.ToInt16(student.rollno),
                    };

                    if (studentmarkEntry != null)
                    {
                        marksheet.writeen = (string.IsNullOrEmpty(studentmarkEntry.writeen)) ? string.Empty : studentmarkEntry.writeen;
                        marksheet.oral = (string.IsNullOrEmpty(studentmarkEntry.oral)) ? string.Empty : studentmarkEntry.oral;
                        marksheet.practical = (string.IsNullOrEmpty(studentmarkEntry.practical)) ? string.Empty : studentmarkEntry.practical;
                        marksheet.project = (string.IsNullOrEmpty(studentmarkEntry.project)) ? string.Empty : studentmarkEntry.project;
                        marksheet.dailyobservation = (string.IsNullOrEmpty(studentmarkEntry.dailyobservation)) ? string.Empty : studentmarkEntry.dailyobservation;
                        marksheet.activity = (string.IsNullOrEmpty(studentmarkEntry.activity)) ? string.Empty : studentmarkEntry.activity;
                        marksheet.selfstudy = (string.IsNullOrEmpty(studentmarkEntry.selfstudy)) ? string.Empty : studentmarkEntry.selfstudy;
                        marksheet.summativewriteen = (string.IsNullOrEmpty(studentmarkEntry.summativewriteen)) ? string.Empty : studentmarkEntry.summativewriteen;
                        marksheet.summativeoral = (string.IsNullOrEmpty(studentmarkEntry.summativeoral)) ? string.Empty : studentmarkEntry.summativeoral;
                        marksheet.other = (string.IsNullOrEmpty(studentmarkEntry.other)) ? string.Empty : studentmarkEntry.other;
                        marksheet.unittest = (string.IsNullOrEmpty(studentmarkEntry.unittest)) ? string.Empty : studentmarkEntry.unittest;
                        marksheet.formativetotal = (string.IsNullOrEmpty(studentmarkEntry.formativetotal)) ? string.Empty : studentmarkEntry.formativetotal;
                        marksheet.summativetotal = (string.IsNullOrEmpty(studentmarkEntry.summativetotal)) ? string.Empty : studentmarkEntry.summativetotal;
                        marksheet.grandtotal = (string.IsNullOrEmpty(studentmarkEntry.grandtotal)) ? string.Empty : studentmarkEntry.grandtotal;
                        marksheet.grade = (string.IsNullOrEmpty(studentmarkEntry.grade)) ? string.Empty : studentmarkEntry.grade;
                        marksheet.average = (string.IsNullOrEmpty(studentmarkEntry.average)) ? string.Empty : studentmarkEntry.average;
                    }
                    else
                    {
                        marksheet.writeen = string.Empty;
                        marksheet.oral = string.Empty;
                        marksheet.practical = string.Empty;
                        marksheet.project = string.Empty;
                        marksheet.dailyobservation = string.Empty;
                        marksheet.activity = string.Empty;
                        marksheet.selfstudy = string.Empty;
                        marksheet.summativewriteen = string.Empty;
                        marksheet.summativeoral = string.Empty;
                        marksheet.other = string.Empty;
                        marksheet.unittest = string.Empty;
                        marksheet.formativetotal = string.Empty;
                        marksheet.summativetotal = string.Empty;
                        marksheet.grandtotal = string.Empty;
                        marksheet.grade = string.Empty;
                        marksheet.average = string.Empty;
                    }
                    studentMarks.Add(marksheet);
                }
                return studentMarks.OrderBy(o => o.number).ToList();
            }
            else
            {
                return new List<MarksheetViewModel>();
            }
        }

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

        public IActionResult GetSubjects(int exam, int standard)
        {
            var _context = GetContext();
            var subjects = new List<ValuePairModel>();
            var examSubjects = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                               && s.examname == exam && s.std == standard).OrderBy(s => s.srno);
            if (examSubjects.Any())
            {
                foreach (var examSubject in examSubjects)
                {
                    var subject = _context.Subjects.Where(s => s.isactive == true && s.acamdeicyear == GetAcademicYear()
                                  && s.id == examSubject.subject).FirstOrDefault();
                    if (subject != null)
                    {
                        subjects.Add(new ValuePairModel { Name = subject.subject, Value = subject.id.ToString() });
                    }
                }
            }
            return Json(subjects);
        }

        private List<ValuePairModel> GetStandards()
        {
            var _context = GetContext();
            return _context.Standards.Where(s => s.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.id.ToString(),
            }).OrderBy(a => a.Name).ToList();
        }

        private List<ValuePairModel> GetDivisions()
        {
            var _context = GetContext();
            return _context.Divisions.Where(s => s.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.id.ToString(),
            }).OrderBy(a => a.Name).ToList();
        }

        [Route("reexammarksheet/_marks/{ExamId}")]
        public IActionResult _Marks(int ExamId)
        {
            var model = new MarksheetDisplayViewModel();
            if (ExamId > 0)
            {
                var _context = GetContext();
                var exam = _context.Exams.Where(e => e.id == ExamId).FirstOrDefault();
                if (exam != null)
                {
                    model.columns = new List<int>();
                    model.dailyobservation = exam.dailyobservation;
                    if (!model.dailyobservation)
                    {
                        model.columns.Add(3);
                    }

                    model.oral = exam.oral;
                    if (!model.oral)
                    {
                        model.columns.Add(4);
                    }

                    model.practical = exam.practical;
                    if (!model.practical)
                    {
                        model.columns.Add(5);
                    }

                    model.activity = exam.activity;
                    if (!model.activity)
                    {
                        model.columns.Add(6);
                    }

                    model.project = exam.project;
                    if (!model.project)
                    {
                        model.columns.Add(7);
                    }

                    model.unittest = exam.unittest;
                    if (!model.unittest)
                    {
                        model.columns.Add(8);
                    }

                    model.selfstudy = exam.selfstudy;
                    if (!model.selfstudy)
                    {
                        model.columns.Add(9);
                    }

                    model.other = exam.other;
                    if (!model.other)
                    {
                        model.columns.Add(10);
                    }

                    model.formativetotal = exam.formativetotal;
                    if (!model.formativetotal)
                    {
                        model.columns.Add(11);
                    }

                    model.summativeoral = exam.summativeoral;
                    if (!model.summativeoral)
                    {
                        model.columns.Add(12);
                    }

                    model.summativewriteen = exam.summativewriteen;
                    if (!model.summativewriteen)
                    {
                        model.columns.Add(13);
                    }

                    model.summativetotal = exam.summativetotal;
                    if (!model.summativetotal)
                    {
                        model.columns.Add(14);
                    }

                    model.grandtotal = exam.grandtotal;
                    if (!model.grandtotal)
                    {
                        model.columns.Add(15);
                    }

                    model.grade = exam.grade;
                    if (!model.grade)
                    {
                        model.columns.Add(16);
                    }

                    model.average = exam.average;
                    if (!model.average)
                    {
                        model.columns.Add(17);
                    }
                }
            }
            return PartialView(model);
        }

        public JsonResult SaveMarks(List<MarksheetViewModel> StudentMarks, int ExamSubject, int Exam)
        {
            if (StudentMarks != null && StudentMarks.Count > 0 && ExamSubject > 0 && Exam > 0)
            {
                var _context = GetContext();
                foreach (MarksheetViewModel model in StudentMarks)
                {
                    var existingRecord = _context.StudentReexamMarksheets.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                         && s.student == model.studentid && s.exam == Exam && s.examsubject == ExamSubject).FirstOrDefault();

                    // var standardGrade = _context.StandardGrades.Where(s => s.standard == )

                    if (existingRecord == null)
                    {
                        var record = new StudentReexamMarksheetModel();
                        record.student = model.studentid;
                        record.exam = Exam;
                        record.examsubject = ExamSubject;
                        record.academicyear = GetAcademicYear();
                        record.isactive = true;
                        record.createdby = GetUsername();
                        record.createdon = DateTime.Now;
                        record.lastupdatedby = GetUsername();
                        record.lastupdatedon = DateTime.Now;

                        record.writeen = model.writeen;
                        record.oral = model.oral;
                        record.practical = model.practical;
                        record.project = model.project;
                        record.dailyobservation = model.dailyobservation;
                        record.activity = model.activity;
                        record.selfstudy = model.selfstudy;
                        record.summativewriteen = model.summativewriteen;
                        record.summativeoral = model.summativeoral;
                        record.other = model.other;
                        record.unittest = model.unittest;
                        record.formativetotal = model.formativetotal;
                        record.summativetotal = model.summativetotal;
                        record.grandtotal = model.grandtotal;
                        record.grade = model.grade;
                        record.average = model.average;

                        _context.StudentReexamMarksheets.Add(record);
                    }
                    else
                    {
                        existingRecord.writeen = model.writeen;
                        existingRecord.oral = model.oral;
                        existingRecord.practical = model.practical;
                        existingRecord.project = model.project;
                        existingRecord.dailyobservation = model.dailyobservation;
                        existingRecord.activity = model.activity;
                        existingRecord.selfstudy = model.selfstudy;
                        existingRecord.summativewriteen = model.summativewriteen;
                        existingRecord.summativeoral = model.summativeoral;
                        existingRecord.other = model.other;
                        existingRecord.unittest = model.unittest;
                        existingRecord.formativetotal = model.formativetotal;
                        existingRecord.summativetotal = model.summativetotal;
                        existingRecord.grandtotal = model.grandtotal;
                        existingRecord.grade = model.grade;
                        existingRecord.average = model.average;

                        existingRecord.lastupdatedby = GetUsername();
                        existingRecord.lastupdatedon = DateTime.Now;
                        _context.StudentReexamMarksheets.Update(existingRecord);
                    }
                }
                _context.SaveChanges();
                return Json(new JsonResultModel { status = ResponseMessages.success });
            }
            return Json(new JsonResultModel { status = ResponseMessages.validation });
        }

        public JsonResult GetGrade(int Standard, int Exam, int Subject, int Marks)
        {
            var _context = GetContext();

            var examSubject = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                && s.std == Standard && s.examname == Exam && s.subject == Subject).FirstOrDefault();

            if (examSubject == null || examSubject.grade == 0)
                return Json(new JsonResultModel { status = ResponseMessages.success, data = string.Empty });

            var standardgrade = _context.StandardGrades.Where(s => s.standard == Standard
                                    && s.minmarks <= Marks && s.maxmarks >= Marks
                                    && s.isactive == true && s.academicyear == GetAcademicYear()).FirstOrDefault();
            if (standardgrade != null)
            {
                var grade = _context.Grades.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                && s.id == standardgrade.grade).FirstOrDefault();
                if (grade != null)
                    return Json(new JsonResultModel { status = ResponseMessages.success, data = grade.grade });
                else
                    return Json(new JsonResultModel { status = ResponseMessages.nodata });
            }
            return Json(new JsonResultModel { status = ResponseMessages.validation });
        }


        [HttpGet]
        public IActionResult Export()
        {
            ViewBag.Standards = GetStandards();
            ViewBag.Divisions = GetDivisions();
            ViewBag.Exams = new List<ValuePairModel>();
            ViewBag.Subjects = new List<ValuePairModel>();
            return View();
        }

        public IActionResult DownloadExcel(string FileName)
        {
            return File(System.IO.File.ReadAllBytes(Path.Combine(_configuration.GetSection("ExportAttachments").Value, FileName)), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", FileName);
        }

        [HttpPost]
        public JsonResult Export(int Standard, int Div, int Exam, List<int> Subjects,
            bool Attendance, bool Remarks, bool Promotion)
        {
            if (Standard > 0 && Div > 0 && Exam > 0 && Subjects != null && Subjects.Count > 0)
            {
                var dataTables = new List<DataTable>();
                var marksTables = GetMarksTables(Standard, Div, Exam, Subjects, Attendance, Remarks, Promotion);
                if (marksTables.Any())
                {
                    foreach (var table in marksTables)
                    {
                        dataTables.Add(table);
                    }
                }
                var fileBytes = ExportToCSVFileOpenXML(dataTables);
                string filename = "Exam_Marks_" + Standard + "_" + Div + "_" + Exam + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";
                string path = Path.Combine(_configuration.GetSection("ExportAttachments").Value, filename);
                System.IO.File.WriteAllBytes(path, fileBytes);
                if (!string.IsNullOrEmpty(filename))
                    return Json(new JsonResultModel { status = ResponseMessages.success, filename = filename });
                else
                    return Json(new JsonResultModel { status = ResponseMessages.error });
            }
            return Json(new JsonResultModel { status = ResponseMessages.validation });
        }

        private List<DataTable> GetMarksTables(int Standard, int Div, int Exam, List<int> Subjects,
                                              bool Attendance, bool Remarks, bool Promotion)
        {
            var _context = GetContext();
            var tables = new List<DataTable>();
            var standard = _context.Standards.Where(s => s.isactive == true && s.id == Standard).FirstOrDefault();
            var division = _context.Divisions.Where(s => s.isactive == true && s.id == Div).FirstOrDefault();
            var exam = _context.Exams.Where(e => e.id == Exam && e.isactive == true
                                && e.academicyear == GetAcademicYear()).FirstOrDefault();
            var students = _context.Students.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                       && s.std == standard.std && s.div == division.div)
                                       .Select(s => new StudentViewModel
                                       {
                                           Id = s.Id,
                                           grno = s.grno,
                                           fullname = s.fullname,
                                           rollno = s.rollno,
                                           number = int.Parse(s.rollno),
                                       }).ToList();


            foreach (var subjectid in Subjects)
            {
                var subject = _context.Subjects.Where(s => s.id == subjectid && s.isactive == true &&
                            s.acamdeicyear == GetAcademicYear()).FirstOrDefault();
                if (subject != null)
                {
                    if (exam != null)
                    {
                        var marksheets = new List<MarksheetViewModel>();
                        if (students.Any())
                        {
                            foreach (var student in students.OrderBy(n => n.number))
                            {
                                var marksheetEntry = _context.StudentReexamMarksheets.Where(a => a.isactive == true && a.academicyear == GetAcademicYear()
                                                     && a.student == student.Id && a.exam == exam.id && a.examsubject == subject.id).FirstOrDefault();

                                if (marksheetEntry == null) marksheetEntry = new StudentReexamMarksheetModel();

                                marksheets.Add(new MarksheetViewModel
                                {
                                    rollno = student.rollno,
                                    studentname = student.fullname,
                                    grno = student.grno,
                                    dailyobservation = marksheetEntry.dailyobservation,
                                    oral = marksheetEntry.oral,
                                    practical = marksheetEntry.practical,
                                    activity = marksheetEntry.activity,
                                    project = marksheetEntry.project,
                                    unittest = marksheetEntry.unittest,
                                    selfstudy = marksheetEntry.selfstudy,
                                    other = marksheetEntry.other,
                                    formativetotal = marksheetEntry.formativetotal,
                                    summativeoral = marksheetEntry.summativeoral,
                                    summativewriteen = marksheetEntry.summativewriteen,
                                    summativetotal = marksheetEntry.summativetotal,
                                    grandtotal = marksheetEntry.grandtotal,
                                    grade = marksheetEntry.grade,
                                    std = standard.std,
                                    div = division.div,
                                    exam = exam.examname,
                                    subject = subject.subject,
                                    academicyear = GetAcademicYear(),
                                });
                            }
                        }
                        if (marksheets.Count > 0)
                        {
                            var table = ToDataTable(marksheets);

                            // remove columns
                            if (table.Columns.Contains("studentid"))
                                table.Columns.Remove("studentid");
                            if (table.Columns.Contains("writeen"))
                                table.Columns.Remove("writeen");

                            if (!exam.dailyobservation)
                            {
                                table.Columns.Remove("dailyobservation");
                            }
                            if (!exam.oral)
                            {
                                table.Columns.Remove("oral");
                            }
                            if (!exam.practical)
                            {
                                table.Columns.Remove("practical");
                            }
                            if (!exam.activity)
                            {
                                table.Columns.Remove("activity");
                            }
                            if (!exam.project)
                            {
                                table.Columns.Remove("project");
                            }
                            if (!exam.unittest)
                            {
                                table.Columns.Remove("unittest");
                            }
                            if (!exam.selfstudy)
                            {
                                table.Columns.Remove("selfstudy");
                            }
                            if (!exam.other)
                            {
                                table.Columns.Remove("other");
                            }
                            if (!exam.formativetotal)
                            {
                                table.Columns.Remove("formativetotal");
                            }
                            if (!exam.summativewriteen)
                            {
                                table.Columns.Remove("summativewriteen");
                            }
                            if (!exam.summativeoral)
                            {
                                table.Columns.Remove("summativeoral");
                            }
                            if (!exam.summativetotal)
                            {
                                table.Columns.Remove("summativetotal");
                            }
                            if (!exam.grandtotal)
                            {
                                table.Columns.Remove("grandtotal");
                            }
                            if (!exam.grade)
                            {
                                table.Columns.Remove("grade");
                            }
                            table.TableName = subject.subject;
                            tables.Add(table);
                        }
                    }
                }
            }

            var attendances = new List<AttendanceExportModel>();
            var remarks = new List<MarksheetRemarkExportModel>();
            var promotions = new List<MarksheetPromotionExoprtModel>();
            if (students.Any())
            {
                foreach (var student in students.OrderBy(n => n.number))
                {
                    if (Attendance)
                    {
                        var attendanceEntry = _context.MarksheetAttendances.Where(a => a.isactive == true && a.academicyear == GetAcademicYear()
                                              && a.student == student.Id && a.std == standard.id && a.div == division.id).FirstOrDefault();

                        if (attendanceEntry == null)
                        {
                            attendanceEntry = new MarksheetAttendanceModel
                            {
                                june = "0",
                                july = "0",
                                august = "0",
                                september = "0",
                                october = "0",
                                midtotal = "0",
                                november = "0",
                                december = "0",
                                january = "0",
                                february = "0",
                                march = "0",
                                april = "0",
                                may = "0",
                                endtotal = "0",
                                grandtotal = "0",
                            };
                        }

                        attendances.Add(new AttendanceExportModel
                        {
                            rollno = student.rollno,
                            studentname = student.fullname,
                            grno = student.grno,
                            June = attendanceEntry.june,
                            July = attendanceEntry.july,
                            August = attendanceEntry.august,
                            September = attendanceEntry.september,
                            October = attendanceEntry.october,
                            MidTotal = attendanceEntry.midtotal,
                            November = attendanceEntry.november,
                            December = attendanceEntry.december,
                            January = attendanceEntry.january,
                            February = attendanceEntry.february,
                            March = attendanceEntry.march,
                            April = attendanceEntry.april,
                            May = attendanceEntry.may,
                            EndTotal = attendanceEntry.endtotal,
                            GrandTotal = attendanceEntry.grandtotal,
                            std = standard.std,
                            div = division.div,
                            academicyear = GetAcademicYear(),
                        });
                    }
                    if (Remarks)
                    {
                        var existingEntry = _context.Remarks.Where(r => r.isactive == true && r.academicyear == GetAcademicYear()
                                            && r.student == student.Id && r.std == standard.id && r.div == division.id &&
                                            r.exam == exam.id).FirstOrDefault();
                        if (existingEntry == null)
                        {
                            existingEntry = new RemarkModel
                            {
                                specialprogress = string.Empty,
                                likingshobbies = string.Empty,
                                needimprovments = string.Empty,
                            };
                        }

                        remarks.Add(new MarksheetRemarkExportModel
                        {
                            rollno = student.rollno,
                            studentname = student.fullname,
                            grno = student.grno,
                            specialprogress = existingEntry.specialprogress,
                            likingshobbies = existingEntry.likingshobbies,
                            needimprovments = existingEntry.needimprovments,
                            std = standard.std,
                            div = division.div,
                            exam = exam.examname,
                            academicyear = GetAcademicYear(),
                        });
                    }
                    if (Promotion)
                    {
                        var existingEntry = _context.ExamPromotions.Where(r => r.isactive == true && r.academicyear == GetAcademicYear()
                                            && r.student == student.Id && r.std == standard.id && r.div == division.id &&
                                            r.exam == exam.id).FirstOrDefault();
                        var promotedstandard = string.Empty;
                        var promoteddiv = string.Empty;
                        if (existingEntry != null)
                        {
                            if (existingEntry.promotedstd > 0)
                            {
                                var p_standard = _context.Standards.Where(s => s.id == existingEntry.promotedstd).FirstOrDefault();
                                if (p_standard != null)
                                {
                                    promotedstandard = p_standard.std;
                                }
                            }
                            if (existingEntry.promoteddiv > 0)
                            {
                                var p_division = _context.Divisions.Where(s => s.id == existingEntry.promoteddiv).FirstOrDefault();
                                if (p_division != null)
                                {
                                    promoteddiv = p_division.div;
                                }
                            }
                        }

                        promotions.Add(new MarksheetPromotionExoprtModel
                        {
                            rollno = student.rollno,
                            studentname = student.fullname,
                            grno = student.grno,
                            std = standard.std,
                            div = division.div,
                            exam = exam.examname,
                            promoteddiv = promoteddiv,
                            promotedstd = promotedstandard,
                            academicyear = GetAcademicYear(),
                        });
                    }
                }
            }
            if (attendances.Count > 0)
            {
                var attendanceTable = ToDataTable(attendances);
                attendanceTable.TableName = "Attendance";
                tables.Add(attendanceTable);
            }
            if (remarks.Count > 0)
            {
                var remarksTable = ToDataTable(remarks);
                remarksTable.TableName = "Remarks";
                tables.Add(remarksTable);
            }
            if (promotions.Count > 0)
            {
                var promotionsTable = ToDataTable(promotions);
                promotionsTable.TableName = "Promotions";
                tables.Add(promotionsTable);
            }
            return tables;
        }

        public IActionResult Import()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Import(ExcelImportModel model)
        {
            string FileExtension = Path.GetExtension(model.Attachment.FileName);
            string fileName = "Exam_Marks_Import_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";
            string filePath = Path.Combine(_configuration.GetSection("ExportAttachments").Value, fileName);
            using (var fstream = new FileStream(filePath, FileMode.Create))
            {
                model.Attachment.CopyTo(fstream);
                fstream.Flush();
            }
            List<string> ErrorMessage = new List<string>();
            try
            {
                var _context = GetContext();
                var dataTables = ReadExcelFileSheets(filePath, out ErrorMessage);
                if (dataTables != null && dataTables.Count > 0)
                {
                    var remarksValidation = true;
                    var promotionValidation = true;
                    var attendanceValidation = true;
                    var subjectMarkValidation = true;
                    foreach (var dataTable in dataTables)
                    {
                        if (dataTable.TableName == "Attendance")
                        {
                            var Attendances = ConvertToList<AttendanceExportModel>(dataTable);
                            if (Attendances != null && Attendances.Count > 0)
                            {
                                attendanceValidation = ImportAttendance(Attendances, _context, ref ErrorMessage);
                            }
                            else
                            {
                                ErrorMessage.Add("Attendance Sheet does not have any data or some of the records are not valid.");
                            }
                        }
                        else if (dataTable.TableName == "Remarks")
                        {
                            var Remarks = ConvertToList<MarksheetRemarkExportModel>(dataTable);
                            if (Remarks != null && Remarks.Count > 0)
                            {
                                remarksValidation = ImportRemarks(Remarks, _context, ref ErrorMessage);
                            }
                            else
                            {
                                ErrorMessage.Add("Remarks Sheet does not have any data or some of the records are not valid.");
                            }
                        }
                        else if (dataTable.TableName == "Promotions")
                        {
                            var Promotions = ConvertToList<MarksheetPromotionExoprtModel>(dataTable);
                            if (Promotions != null && Promotions.Count > 0)
                            {
                                promotionValidation = ImportPromotions(Promotions, _context, ref ErrorMessage);
                            }
                            else
                            {
                                ErrorMessage.Add("Promotion Sheet does not have any data or some of the records are not valid.");
                            }
                        }
                        else
                        {
                            var SubjectMarks = ConvertToList<MarksheetViewModel>(dataTable);
                            if (SubjectMarks != null && SubjectMarks.Count > 0)
                            {
                                subjectMarkValidation = ImportSubjectMarks(SubjectMarks, _context, ref ErrorMessage);
                            }
                            else
                            {
                                ErrorMessage.Add("Subject Sheet(s) does not have any data or some of the records are not valid.");
                            }
                        }
                    }
                    if (ErrorMessage.Count == 0)
                    {
                        _context.SaveChanges();
                        TempData["SuccessMessage"] = "Student Marksheet data is imported successfully.";
                        return RedirectToAction("all");
                    }
                    else
                    {
                        ViewBag.Message = ErrorMessage;
                        return View();
                    }
                }
                else
                {
                    ErrorMessage.Add("Excel File does not have any Exam Subjects Marks, Attendance, Remarks or Promotion data.");
                    ViewBag.Message = ErrorMessage;
                    return View();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage.Add(ex.Message);
                ViewBag.Message = ErrorMessage;
            }
            return View();
        }

        private bool ImportAttendance(List<AttendanceExportModel> Attendaces, SMSAppDBContext _context, ref List<string> ErrorMessage)
        {
            foreach (var attendance in Attendaces)
            {
                var student = _context.Students.Where(s => s.isactive == true && s.academicyear == attendance.academicyear
                             && s.fullname == attendance.studentname && s.grno == attendance.grno
                             && s.std == attendance.std && s.div == attendance.div).FirstOrDefault();

                var standard = _context.Standards.Where(s => s.isactive == true && s.std == attendance.std).FirstOrDefault();
                var division = _context.Divisions.Where(s => s.isactive == true && s.div == attendance.div).FirstOrDefault();

                if (student != null && standard != null & division != null)
                {
                    var existingEntry = _context.MarksheetAttendances.Where(s => s.isactive == true && s.academicyear == attendance.academicyear
                                        && s.student == student.Id && s.std == standard.id && s.div == division.id).FirstOrDefault();

                    var midTotal = GetMarks(attendance.June) + GetMarks(attendance.July) + GetMarks(attendance.August)
                                   + GetMarks(attendance.September) + GetMarks(attendance.October);
                    var endTotal = GetMarks(attendance.November) + GetMarks(attendance.December) + GetMarks(attendance.January)
                                  + GetMarks(attendance.February) + GetMarks(attendance.March) + GetMarks(attendance.April)
                                   + GetMarks(attendance.May);
                    var grandTotal = midTotal + endTotal;

                    if (existingEntry != null)
                    {
                        existingEntry.june = attendance.June;
                        existingEntry.july = attendance.July;
                        existingEntry.august = attendance.August;
                        existingEntry.september = attendance.September;
                        existingEntry.october = attendance.October;
                        existingEntry.midtotal = midTotal.ToString();
                        existingEntry.november = attendance.November;
                        existingEntry.december = attendance.December;
                        existingEntry.january = attendance.January;
                        existingEntry.february = attendance.February;
                        existingEntry.march = attendance.March;
                        existingEntry.april = attendance.April;
                        existingEntry.may = attendance.May;
                        existingEntry.endtotal = endTotal.ToString();
                        existingEntry.grandtotal = grandTotal.ToString();
                        existingEntry.lastupdatedon = DateTime.Now;
                        existingEntry.lastupdatedby = GetUsername();
                    }
                    else
                    {
                        _context.MarksheetAttendances.Add(new MarksheetAttendanceModel
                        {
                            student = student.Id,
                            std = standard.id,
                            div = division.id,
                            june = attendance.June,
                            july = attendance.July,
                            august = attendance.August,
                            september = attendance.September,
                            october = attendance.October,
                            midtotal = midTotal.ToString(),
                            november = attendance.November,
                            december = attendance.December,
                            january = attendance.January,
                            february = attendance.February,
                            march = attendance.March,
                            april = attendance.April,
                            may = attendance.May,
                            endtotal = endTotal.ToString(),
                            grandtotal = grandTotal.ToString(),
                            academicyear = attendance.academicyear,
                            isactive = true,
                            createdon = DateTime.Now,
                            createdby = GetUsername(),
                            lastupdatedon = DateTime.Now,
                            lastupdatedby = GetUsername(),
                        });
                    }
                }
                else
                {
                    ErrorMessage.Add("Attendance Sheet - Student - " + attendance.studentname + " (" + attendance.grno + ")" + " - some of the columns data is not valid.");
                }
            }
            return true;
        }

        private bool ImportRemarks(List<MarksheetRemarkExportModel> Remarks, SMSAppDBContext _context, ref List<string> ErrorMessage)
        {
            foreach (var remark in Remarks)
            {
                var student = _context.Students.Where(s => s.isactive == true && s.academicyear == remark.academicyear
                             && s.fullname == remark.studentname && s.grno == remark.grno
                             && s.std == remark.std && s.div == remark.div).FirstOrDefault();

                var standard = _context.Standards.Where(s => s.isactive == true && s.std == remark.std).FirstOrDefault();
                var division = _context.Divisions.Where(s => s.isactive == true && s.div == remark.div).FirstOrDefault();
                var exam = _context.Exams.Where(e => e.isactive == true && e.academicyear == remark.academicyear
                           && e.std == standard.id && e.examname == remark.exam).FirstOrDefault();

                if (student != null && standard != null & division != null && exam != null)
                {
                    var existingEntry = _context.Remarks.Where(s => s.isactive == true && s.academicyear == remark.academicyear
                                        && s.student == student.Id && s.std == standard.id && s.div == division.id
                                        && s.exam == exam.id).FirstOrDefault();

                    if (existingEntry != null)
                    {
                        existingEntry.specialprogress = remark.specialprogress;
                        existingEntry.likingshobbies = remark.likingshobbies;
                        existingEntry.needimprovments = remark.needimprovments;
                        existingEntry.lastupdatedon = DateTime.Now;
                        existingEntry.lastupdatedby = GetUsername();
                    }
                    else
                    {
                        _context.Remarks.Add(new RemarkModel
                        {
                            student = student.Id,
                            std = standard.id,
                            div = division.id,
                            specialprogress = remark.specialprogress,
                            likingshobbies = remark.likingshobbies,
                            needimprovments = remark.needimprovments,
                            academicyear = remark.academicyear,
                            isactive = true,
                            createdon = DateTime.Now,
                            createdby = GetUsername(),
                            lastupdatedon = DateTime.Now,
                            lastupdatedby = GetUsername(),
                        });
                    }
                }
                else
                {
                    ErrorMessage.Add("Remark Sheet - Student - " + remark.studentname + " (" + remark.grno + ")" + " - some of the columns data is not valid.");
                }
            }
            return true;
        }

        private bool ImportPromotions(List<MarksheetPromotionExoprtModel> Promotions, SMSAppDBContext _context, ref List<string> ErrorMessage)
        {
            foreach (var promotion in Promotions)
            {
                var student = _context.Students.Where(s => s.isactive == true && s.academicyear == promotion.academicyear
                             && s.fullname == promotion.studentname && s.grno == promotion.grno
                             && s.std == promotion.std && s.div == promotion.div).FirstOrDefault();

                var standard = _context.Standards.Where(s => s.isactive == true && s.std == promotion.std).FirstOrDefault();
                var promotedstandard = _context.Standards.Where(s => s.isactive == true && s.std == promotion.promotedstd).FirstOrDefault();
                var division = _context.Divisions.Where(s => s.isactive == true && s.div == promotion.div).FirstOrDefault();
                var promoteddivision = _context.Divisions.Where(s => s.isactive == true && s.div == promotion.promoteddiv).FirstOrDefault();
                var exam = _context.Exams.Where(e => e.isactive == true && e.academicyear == promotion.academicyear
                           && e.std == standard.id && e.examname == promotion.exam).FirstOrDefault();

                if (student != null && standard != null & division != null && exam != null
                    && promotedstandard != null && promoteddivision != null)
                {
                    var existingEntry = _context.ExamPromotions.Where(s => s.isactive == true && s.academicyear == promotion.academicyear
                                        && s.student == student.Id && s.std == standard.id && s.div == division.id
                                        && s.exam == exam.id).FirstOrDefault();

                    if (existingEntry != null)
                    {
                        existingEntry.promotedstd = (promotedstandard == null) ? 0 : promotedstandard.id;
                        existingEntry.promoteddiv = (promoteddivision == null) ? 0 : promoteddivision.id;
                        existingEntry.lastupdatedon = DateTime.Now;
                        existingEntry.lastupdatedby = GetUsername();
                    }
                    else
                    {
                        _context.ExamPromotions.Add(new MarksheetPromotionModel
                        {
                            student = student.Id,
                            std = standard.id,
                            div = division.id,
                            exam = exam.id,
                            promotedstd = (promotedstandard == null) ? 0 : promotedstandard.id,
                            promoteddiv = (promoteddivision == null) ? 0 : promoteddivision.id,
                            academicyear = promotion.academicyear,
                            isactive = true,
                            createdon = DateTime.Now,
                            createdby = GetUsername(),
                            lastupdatedon = DateTime.Now,
                            lastupdatedby = GetUsername(),
                        });
                    }
                }
                else
                {
                    ErrorMessage.Add("Promotion Sheet - Student - " + promotion.studentname + " (" + promotion.grno + ")" + " - some of the columns data is not valid.");
                }
            }
            return true;
        }

        private bool ImportSubjectMarks(List<MarksheetViewModel> SubjectMarks, SMSAppDBContext _context, ref List<string> ErrorMessage)
        {
            foreach (var SubjectMark in SubjectMarks)
            {
                var student = _context.Students.Where(s => s.isactive == true && s.academicyear == SubjectMark.academicyear
                             && s.fullname == SubjectMark.studentname && s.grno == SubjectMark.grno
                             && s.std == SubjectMark.std && s.div == SubjectMark.div).FirstOrDefault();

                var standard = _context.Standards.Where(s => s.isactive == true && s.std == SubjectMark.std).FirstOrDefault();
                var division = _context.Divisions.Where(s => s.isactive == true && s.div == SubjectMark.div).FirstOrDefault();
                var exam = _context.Exams.Where(e => e.isactive == true && e.academicyear == SubjectMark.academicyear
                           && e.std == standard.id && e.examname == SubjectMark.exam).FirstOrDefault();
                var subject = _context.Subjects.Where(s => s.isactive == true && s.acamdeicyear == GetAcademicYear()
                              && s.subject == SubjectMark.subject).FirstOrDefault();

                if (student != null && standard != null & division != null && exam != null && subject != null)
                {
                    var existingEntry = _context.StudentReexamMarksheets.Where(s => s.isactive == true && s.academicyear == SubjectMark.academicyear
                                        && s.student == student.Id && s.exam == exam.id
                                        && s.examsubject == subject.id).FirstOrDefault();

                    var formataviTotal = GetMarks(SubjectMark.oral) + GetMarks(SubjectMark.practical) +
                                      GetMarks(SubjectMark.project) + GetMarks(SubjectMark.dailyobservation) +
                                      GetMarks(SubjectMark.activity) + GetMarks(SubjectMark.selfstudy) +
                                      GetMarks(SubjectMark.other) + GetMarks(SubjectMark.unittest);
                    var summarativeTotal = GetMarks(SubjectMark.summativewriteen) + GetMarks(SubjectMark.summativeoral);
                    var grandTotal = formataviTotal + summarativeTotal;
                    var grade = GetGradeByMarkss(_context, standard.id, grandTotal);

                    if (existingEntry != null)
                    {
                        existingEntry.average = SubjectMark.average;
                        existingEntry.oral = SubjectMark.oral;
                        existingEntry.practical = SubjectMark.practical;
                        existingEntry.project = SubjectMark.project;
                        existingEntry.dailyobservation = SubjectMark.dailyobservation;
                        existingEntry.activity = SubjectMark.activity;
                        existingEntry.selfstudy = SubjectMark.selfstudy;
                        existingEntry.other = SubjectMark.other;
                        existingEntry.unittest = SubjectMark.unittest;
                        existingEntry.summativewriteen = SubjectMark.summativewriteen;
                        existingEntry.summativeoral = SubjectMark.summativeoral;
                        existingEntry.formativetotal = formataviTotal.ToString();
                        existingEntry.summativetotal = summarativeTotal.ToString();
                        existingEntry.grandtotal = grandTotal.ToString();
                        existingEntry.grade = grade;
                        existingEntry.lastupdatedon = DateTime.Now;
                        existingEntry.lastupdatedby = GetUsername();
                    }
                    else
                    {
                        _context.StudentReexamMarksheets.Add(new StudentReexamMarksheetModel
                        {
                            student = student.Id,
                            examsubject = subject.id,
                            exam = exam.id,
                            oral = SubjectMark.oral,
                            practical = SubjectMark.practical,
                            project = SubjectMark.project,
                            dailyobservation = SubjectMark.dailyobservation,
                            activity = SubjectMark.activity,
                            selfstudy = SubjectMark.selfstudy,
                            summativewriteen = SubjectMark.summativewriteen,
                            summativeoral = SubjectMark.summativeoral,
                            other = SubjectMark.other,
                            unittest = SubjectMark.unittest,
                            formativetotal = formataviTotal.ToString(),
                            summativetotal = summarativeTotal.ToString(),
                            grandtotal = grandTotal.ToString(),
                            grade = grade,
                            average = SubjectMark.average,
                            academicyear = SubjectMark.academicyear,
                            isactive = true,
                            createdon = DateTime.Now,
                            createdby = GetUsername(),
                            lastupdatedon = DateTime.Now,
                            lastupdatedby = GetUsername(),
                        });
                    }
                }
                else
                {
                    ErrorMessage.Add("Subject Sheet - Student - " + SubjectMark.studentname + " (" + SubjectMark.grno + ")" + " - some of the columns data is not valid.");
                }
            }
            return true;
        }

        public int GetMarks(string marks)
        {
            var formatedmarks = 0;
            try
            {
                formatedmarks = Convert.ToInt16(marks);
            }
            catch (Exception ex)
            {
            }
            return formatedmarks;
        }

        private string GetGradeByMarkss(SMSAppDBContext _context, int Standard, int Marks)
        {
            var standardgrade = _context.StandardGrades.Where(s => s.standard == Standard
                                    && s.minmarks <= Marks && s.maxmarks >= Marks
                                    && s.isactive == true && s.academicyear == GetAcademicYear()).FirstOrDefault();
            if (standardgrade != null)
            {
                var grade = _context.Grades.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                && s.id == standardgrade.grade).FirstOrDefault();
                if (grade != null)
                    return grade.grade;
                else
                    return string.Empty;
            }
            return string.Empty;
        }

    }
}
