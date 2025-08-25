using AutoMapper;
using DocumentFormat.OpenXml.Drawing;
using Microsoft.AspNetCore.Mvc;
using SMS.DAL.Interfaces;
using SMS.Models.Database.Bus;
using SMS.Models.Database.Masters;
using SMS.Models.Database.Staff;
using SMS.Models.Database.Student;
using SMS.Models.Lookups;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;
using SMS.Models.ViewModels.Notifications;
using SMS.Models.ViewModels.Student;
using SMS.Notification;

namespace SMS.Controllers
{
    public class NotificationController : BaseController
    {
        readonly INotificationService _notificationService;
        readonly IStudentNotificationService _notificationDBService;
        readonly IMapper _mapper;
        public NotificationController(IStudentNotificationService notificationDBService, INotificationService notificationService, IMapper mapper)
        {
            _notificationDBService = notificationDBService;
            _notificationService = notificationService;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult Individual()
        {
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            if (TempData["ErrorMessage"] != null)
            {
                ViewBag.ErrorMessage = TempData["ErrorMessage"].ToString();
            }
            var _context = GetContext();
            var model = new IndividualNotificationViewModel();
            model.stds = _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).OrderBy(a => a.Name).ToList();
            model.divs = _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).OrderBy(a => a.Name).ToList();
            model.names = new List<ValuePairModel>();
            model.messagetemplates = _context.MessageTemplates.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.smstext,
                Value = s.dlttempid.ToString(),
            }).OrderBy(a => a.Name).ToList();
            return View(model);
        }

        [HttpPost]
        public IActionResult Individual(IndividualNotificationViewModel model)
        {
            if (!string.IsNullOrEmpty(model.mobile)) model.mobile = model.mobile.Trim();
            if (!string.IsNullOrEmpty(model.alternatemobile)) model.alternatemobile = model.alternatemobile.Trim();
            if (!string.IsNullOrEmpty(model.email)) model.email = model.email.Trim();
            var result = _notificationService.StudentNotification(GetSchoolName(), model.name, model.mobile, model.alternatemobile, model.email, model.messagetemplate, model.message, GetUsername(), GetAcademicYear());
            if (result.status == ResponseMessages.success)
            {
                TempData["SuccessMessage"] = result.message;
            }
            else
            {
                TempData["ErrorMessage"] = result.message;
            }
            return RedirectToAction("individual");
        }

        [HttpGet]
        public IActionResult Staff()
        {
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            if (TempData["ErrorMessage"] != null)
            {
                ViewBag.ErrorMessage = TempData["ErrorMessage"].ToString();
            }
            var _context = GetContext();
            var model = new StaffNotificationViewModel();
            model.shifs = _context.Shifts.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.shiftname,
                Value = s.shiftname,
            }).OrderBy(a => a.Name).ToList();
            model.messagetemplates = _context.MessageTemplates.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.smstext,
                Value = s.dlttempid.ToString(),
            }).OrderBy(a => a.Name).ToList();
            return View(model);
        }

        [HttpPost]
        public IActionResult Staff(StaffNotificationViewModel model)
        {
            var _context = GetContext();
            var teachers = new List<StaffMasterModel>();
            if (model.shift == "ALL")
            {
                teachers = _context.Staffs.Where(s => s.isactive == true).ToList();
            }
            else
            {
                teachers = _context.Staffs.Where(s => s.isactive == true && s.shiftname == model.shift).ToList();
            }
            if (teachers.Any())
            {
                foreach (var teacher in teachers)
                {
                    _notificationService.StudentNotification(GetSchoolName(), teacher.id, teacher.mobile, teacher.contact2, teacher.email,
                        model.messagetemplate, model.message, GetUsername(), GetAcademicYear(), Notification_Log_Type.Staff);
                }
                TempData["SuccessMessage"] = "Notification(s) sent successfully to all staff for the selected shift.";
                return RedirectToAction("Staff");
            }
            else
            {
                TempData["ErrorMessage"] = "No staff(s) found for selected shift to send notification(s).";
                return RedirectToAction("Staff");
            }
        }

        [HttpGet]
        public IActionResult PTA()
        {
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            if (TempData["ErrorMessage"] != null)
            {
                ViewBag.ErrorMessage = TempData["ErrorMessage"].ToString();
            }
            var model = new PTANotificationViewModel();
            var _context = GetContext();
            model.shifts = _context.Sections.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.sectionname,
                Value = s.sectionname,
            }).OrderBy(a => a.Name).ToList();
            model.messagetemplates = _context.MessageTemplates.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.smstext,
                Value = s.dlttempid.ToString(),
            }).OrderBy(a => a.Name).ToList();
            return View(model);
        }

        [HttpPost]
        public IActionResult PTA(PTANotificationViewModel model)
        {
            var _context = GetContext();
            var ptaMembers = new List<PTAMasterModel>();
            if (model.section == "ALL")
            {
                ptaMembers = _context.PTAMembers.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()).ToList();
            }
            else
            {
                ptaMembers = _context.PTAMembers.Where(s => s.isactive == true && s.section == model.section && s.academicyear == GetAcademicYear()).ToList();
            }
            if (ptaMembers.Any())
            {
                foreach (var member in ptaMembers)
                {
                    _notificationService.StudentNotification(GetSchoolName(), member.id, member.mob, member.offno, string.Empty,
                                        model.messagetemplate, model.message, GetUsername(), GetAcademicYear(), Notification_Log_Type.PTAMember);
                }
                TempData["SuccessMessage"] = "Notification(s) sent successfully to all registered PTA Members for the selected section.";
                return RedirectToAction("PTA");
            }
            else
            {
                TempData["ErrorMessage"] = "No PTA member(s) found for selected section to send notification(s).";
                return RedirectToAction("PTA");
            }
        }

        [HttpGet]
        public IActionResult StudentGroup()
        {
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            if (TempData["ErrorMessage"] != null)
            {
                ViewBag.ErrorMessage = TempData["ErrorMessage"].ToString();
            }
            var _context = GetContext();
            var model = new StudentGroupNotificationViewModel();
            model.shifts = _context.Shifts.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.shiftname,
                Value = s.shiftname,
            }).OrderBy(a => a.Name).ToList();
            model.stds = _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).OrderBy(a => a.Name).ToList();
            model.divs = _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).OrderBy(a => a.Name).ToList();
            model.messagetemplates = _context.MessageTemplates.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.smstext,
                Value = s.dlttempid.ToString(),
            }).OrderBy(a => a.Name).ToList();
            return View(model);
        }

        [HttpPost]
        public IActionResult StudentGroup(StudentGroupNotificationViewModel model)
        {
            var _context = GetContext();
            var students = _context.Students.Where(a => a.isactive == true && a.academicyear == GetAcademicYear()
                            && a.shiftname == model.shift && a.std == model.std && a.div == model.div);
            if (students.Any())
            {
                foreach (var student in students)
                {
                    _notificationService.StudentNotification(GetSchoolName(), student.Id, student.mobile,
                        student.contact2, student.email, model.messagetemplate, model.message, GetUsername(), GetAcademicYear());
                }
                TempData["SuccessMessage"] = "Notification sent successfully to students who belongs to selected shift, standard and division.";
            }
            else
            {
                TempData["ErrorMessage"] = "No students found for selected shift, standard and division combination.";
            }
            return RedirectToAction("StudentGroup");
        }

        [HttpGet]
        public IActionResult StudentClasswise()
        {
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            if (TempData["ErrorMessage"] != null)
            {
                ViewBag.ErrorMessage = TempData["ErrorMessage"].ToString();
            }

            var model = new StudentClassWiseNotificationModel();
            var _context = GetContext();
            model.stds = _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).OrderBy(a => a.Name).ToList();
            model.divs = _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).OrderBy(a => a.Name).ToList();
            model.messagetemplates = _context.MessageTemplates.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.smstext,
                Value = s.dlttempid.ToString(),
            }).OrderBy(a => a.Name).ToList();
            return View(model);
        }

        [HttpPost]
        public IActionResult StudentClasswise(StudentClassWiseNotificationModel model)
        {
            if (!string.IsNullOrEmpty(model.students))
            {
                var _context = GetContext();
                foreach (var studentid in model.students.Split('|'))
                {
                    if (!string.IsNullOrEmpty(studentid) && Convert.ToInt16(studentid) > 0)
                    {
                        var id = Convert.ToInt16(studentid);
                        var student = _context.Students.Where(a => a.isactive == true && a.academicyear == GetAcademicYear()
                            && a.Id == id && a.std == model.std && a.div == model.div).FirstOrDefault();
                        if (student != null)
                        {
                            _notificationService.StudentNotification(GetSchoolName(), id, student.mobile, student.contact2,
                                student.email, model.messagetemplate, model.message, GetUsername(), GetAcademicYear());
                        }
                    }
                }
                TempData["SuccessMessage"] = "Notification sent successfully to selected student(s).";
            }
            else
            {
                TempData["ErrorMessage"] = "Please select standard, division and student(s) to send notification(s).";
            }
            return RedirectToAction("StudentClasswise");
        }

        [HttpGet]
        public IActionResult AbsentismGroup()
        {
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            if (TempData["ErrorMessage"] != null)
            {
                ViewBag.ErrorMessage = TempData["ErrorMessage"].ToString();
            }
            var model = new StudentClassWiseNotificationModel();
            var _context = GetContext();
            model.stds = _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).OrderBy(a => a.Name).ToList();
            model.divs = _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).OrderBy(a => a.Name).ToList();
            return View(model);
        }

        [HttpPost]
        public IActionResult AbsentismGroup(StudentClassWiseNotificationModel model)
        {
            if (!string.IsNullOrEmpty(model.students))
            {
                var _context = GetContext();
                var absentmessage = "Your Child Name: ****** STD: ****** DIV: ****** is absent today.Principal,******";
                var messageTemplate = _context.MessageTemplates.Where(m => m.isactive == true && m.smstext.Contains(absentmessage)).FirstOrDefault();
                if (messageTemplate == null)
                {
                    TempData["ErrorMessage"] = "No message template is defined for absent message, please contact administrator.";
                    return RedirectToAction("absentismgroup");
                }
                foreach (var studentid in model.students.Split('|'))
                {
                    if (!string.IsNullOrEmpty(studentid) && Convert.ToInt16(studentid) > 0)
                    {
                        var id = Convert.ToInt16(studentid);
                        var student = _context.Students.Where(a => a.isactive == true && a.academicyear == GetAcademicYear()
                            && a.Id == id && a.std == model.std && a.div == model.div).FirstOrDefault();
                        if (student != null)
                        {
                            var message = "Your Child Name: " + checkApostrophee(student.fullname) + " STD: " + student.std + " DIV: " + student.div + " is absent today.--" + GetSchoolName() + ",SCANiD";
                            _notificationService.StudentNotification(GetSchoolName(), id, student.mobile, student.contact2,
                                student.email, messageTemplate.dlttempid, message, GetUsername(), GetAcademicYear());
                        }
                    }
                }
                TempData["SuccessMessage"] = "Absentism notification sent successfully to selected student(s).";
            }
            else
            {
                TempData["ErrorMessage"] = "Please select standard, division and student(s) to send notification(s).";
            }
            return RedirectToAction("absentismgroup");
        }

        [HttpGet]
        public IActionResult StudentAbsentism()
        {
            var model = new StudentGroupAbsentViewModel();
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            if (TempData["ErrorMessage"] != null)
            {
                ViewBag.ErrorMessage = TempData["ErrorMessage"].ToString();
            }
            var _context = GetContext();
            model.shifts = _context.Shifts.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.shiftname,
                Value = s.shiftname,
            }).OrderBy(a => a.Name).ToList();
            model.stds = _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).OrderBy(a => a.Name).ToList();
            model.divs = _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).OrderBy(a => a.Name).ToList();
            return View(model);
        }

        [HttpPost]
        public IActionResult StudentAbsentism(StudentGroupAbsentViewModel model)
        {
            var students = _notificationDBService.GetAbsentStudent(model.shift, model.std, model.div, DateTime.Now, GetAcademicYear());
            if (students.Any())
            {
                var _context = GetContext();
                var absentmessage = "Your Child Name: ****** STD: ****** DIV: ****** is absent today.Principal,******";
                var messageTemplate = _context.MessageTemplates.Where(m => m.isactive == true && m.smstext.Contains(absentmessage)).FirstOrDefault();
                if (messageTemplate == null)
                {
                    TempData["ErrorMessage"] = "No message template is defined for absent message, please contact administrator.";
                    return RedirectToAction("studentabsentism");
                }

                foreach (var student in students)
                {
                    var message = "Your Child Name: " + checkApostrophee(student.fullname) + " STD: " + student.std + " DIV: " + student.div + " is absent today.--" + GetSchoolName() + ",SCANiD";
                    _notificationService.StudentNotification(GetSchoolName(), student.Id, student.mobile, student.contact2, student.email,
                        messageTemplate.dlttempid, message, GetUsername(), GetAcademicYear());
                }
                TempData["SuccessMessage"] = "Student Absentism sms sent successfully to all absent Student in Selected Shift, Standard and Division.";
            }
            else
            {
                TempData["ErrorMessage"] = "No absent student found in Selected Shift, Standard and Division.";
            }
            return RedirectToAction("studentabsentism");
        }

        [HttpGet]
        public IActionResult BusNotification()
        {
            var model = new BusNotificationViewModel();
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            if (TempData["ErrorMessage"] != null)
            {
                ViewBag.ErrorMessage = TempData["ErrorMessage"].ToString();
            }
            var _context = GetContext();
            model.busgroups = _context.BusGroups.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.busgroupname,
                Value = s.busgroupname,
            }).OrderBy(a => a.Name).ToList();
            model.sections = _context.Sections.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.sectionname,
                Value = s.sectionname,
            }).OrderBy(a => a.Name).ToList();
            model.messagetemplates = _context.MessageTemplates.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.smstext,
                Value = s.dlttempid.ToString(),
            }).OrderBy(a => a.Name).ToList();
            return View(model);
        }

        [HttpPost]
        public IActionResult BusNotification(BusNotificationViewModel model)
        {
            var _context = GetContext();
            var busStudents = new List<BusStudentModel>();
            if (model.section == "ALL")
            {
                busStudents = _context.BusStudents.Where(a => a.isactive == true && a.busgroupname == model.busgroup).ToList();
            }
            else
            {
                busStudents = _context.BusStudents.Where(a => a.isactive == true && a.section == model.section && a.busgroupname == model.busgroup).ToList();
            }
            if (busStudents.Any())
            {
                foreach (var student in busStudents)
                {
                    _notificationService.StudentNotification(GetSchoolName(), student.id, student.mob, student.mobile2,
                        string.Empty, model.messagetemplate, model.message, GetUsername(), GetAcademicYear(), Notification_Log_Type.BusStudent);
                }
                TempData["SuccessMessage"] = "Notification(s) sent successfully to all the students in Bus Group.";
            }
            else
            {
                TempData["ErrorMessage"] = model.section + " (section) and " + model.busgroup + " (bus group) does not have any students for sending notification(s).";
            }
            return RedirectToAction("busnotification");
        }

        [HttpGet]
        public IActionResult StudentPresentism()
        {
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            if (TempData["ErrorMessage"] != null)
            {
                ViewBag.ErrorMessage = TempData["ErrorMessage"].ToString();
            }
            var model = new StudentGroupPresentViewModel();
            var _context = GetContext();
            model.shifts = _context.Shifts.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.shiftname,
                Value = s.shiftname,
            }).OrderBy(a => a.Name).ToList();
            return View(model);
        }

        [HttpPost]
        public IActionResult StudentPresentism(StudentGroupPresentViewModel model)
        {
            var _context = GetContext();
            var shiftDetails = _context.Shifts.Where(s => s.isactive == true && s.shiftname == model.shift).FirstOrDefault();
            if (shiftDetails != null)
            {
                var reachedSchoolMessage = "Dear Parents Your Child Name: ****** STD: ****** DIV: ***** has reached school at *****.Principal";
                var leftSchoolMessage = "Dear Parents Your Child Name: ****** STD: ***** DIV: ***** has left the school at ***** .Principal";

                var reachedMessageTemplate = _context.MessageTemplates.Where(a => a.isactive && a.smstext.Contains(reachedSchoolMessage)).FirstOrDefault();
                var leftMessageTemplate = _context.MessageTemplates.Where(a => a.isactive && a.smstext.Contains(leftSchoolMessage)).FirstOrDefault();
                if (reachedMessageTemplate == null || leftMessageTemplate == null)
                {
                    TempData["ErrorMessage"] = "No message template is defined for present message, please contact administrator..";
                    return RedirectToAction("studentpresentism");
                }
                var inpunch = false;
                var outpunch = false;
                int punchtype = 0;
                if (model.punch)
                {
                    punchtype = 1;
                    inpunch = true;
                }
                else
                {
                    punchtype = 2;
                    outpunch = true;
                }
                var endtime2 = Convert.ToDateTime(shiftDetails.endtime).AddHours(1).ToString("HH:mm");
                var students = _notificationDBService.GetPresentStudent(shiftDetails.shiftname, shiftDetails.spanintime, shiftDetails.graceintime,
                    shiftDetails.endtime, endtime2, inpunch, outpunch, DateTime.Now, GetAcademicYear());
                if (students.Any())
                {
                    foreach (var student in students)
                    {
                        var message = string.Empty;
                        if (inpunch == true && outpunch == false)
                        {
                            message = "Dear Parents,Your Child Name: " + student.fullname + " STD: " + student.std + " DIV: " + student.div + " has reached school at " + student.intime + ".--Principal, SCANiD, " + GetSchoolName() + "";
                        }
                        else if (outpunch == true && inpunch == false)
                        {
                            message = "Dear Parents,Your Child Name: " + student.fullname + " STD: " + student.std + " DIV: " + student.div + " has left the school at " + student.intime + ".--Principal, SCANiD, " + GetSchoolName() + "";
                        }
                        var dltmessagetemplateid = string.Empty;
                        if (inpunch == true && outpunch == false)
                        {
                            dltmessagetemplateid = reachedMessageTemplate.dlttempid;
                        }
                        else if (outpunch == true && inpunch == false)
                        {
                            dltmessagetemplateid = leftMessageTemplate.dlttempid;
                        }
                        _notificationService.StudentNotification(GetSchoolName(), student.Id, student.mobile, student.contact2, student.email,
                            dltmessagetemplateid, message, GetUsername(), GetAcademicYear(), Notification_Log_Type.Student, punchtype);
                    }
                    TempData["SuccessMessage"] = "Student Presentism notification(s) sent successfully to all student(s) in selected shift.";
                    return RedirectToAction("studentpresentism");
                }
                else
                {
                    TempData["ErrorMessage"] = "No present student(s) found in selected shift.";
                    return RedirectToAction("studentpresentism");
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Shift Details not found.";
                return RedirectToAction("studentpresentism");
            }
        }

        public IActionResult GetStudentByStandardAndDivision(string Standard, string Division)
        {
            var _context = GetContext();
            var names = _context.Students.Where(a => a.isactive == true && a.std == Standard && a.div == Division && a.academicyear == GetAcademicYear()).Select(s => new ValuePairModel
            {
                Name = s.grno + " - " + s.fullname,
                Value = s.Id.ToString(),

            }).OrderBy(a => a.Name).ToList();
            return Json(names);
        }

        public IActionResult GetStudentDetails(int Id)
        {
            var _context = GetContext();
            var student = _context.Students.Where(a => a.isactive == true && a.Id == Id && a.academicyear == GetAcademicYear()).FirstOrDefault();
            return Json(student);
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

            var entities = GetStudents(Standard, Division);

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

        private List<StudentViewModel> GetStudents(string Standard, string Division)
        {
            if (!string.IsNullOrEmpty(Standard) && !string.IsNullOrEmpty(Division))
            {
                var _context = GetContext();
                return _mapper.Map<List<StudentViewModel>>(_context.Students.Where(a => a.isactive == true
                       && a.std == Standard && a.div == Division && a.academicyear == GetAcademicYear())
                       .OrderBy(a => a.grno).ToList());
            }
            else
            {
                return new List<StudentViewModel>();
            }
        }

        private string checkApostrophee(string textname)
        {
            string text = "";
            char[] arrtext = textname.ToCharArray();
            for (int i = 0; i < arrtext.Length; i++)
            {
                if (arrtext[i].Equals('\''))
                {
                    text += "''";
                }
                else
                {
                    text += arrtext[i];
                }
            }
            return text;
        }

    }
}
