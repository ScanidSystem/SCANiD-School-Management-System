using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SMS.DAL;
using SMS.DAL.Interfaces;
using SMS.EF;
using SMS.Models.Database.Student;
using SMS.Models.Infrastucture;
using SMS.Models.Lookups;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Attendance;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;
using SMS.Models.ViewModels.Student;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection.Emit;

namespace SMS.Controllers
{
    public class AttendanceController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;
        readonly IWebHostEnvironment _hostingEnvironment; 
        readonly IAttendanceDBService _attendanceDBService;

       
        public AttendanceController(IConfiguration configuration, IWebHostEnvironment hostingEnvironment, IAttendanceDBService attendanceDBService, IMapper mapper, SMSAppDBContext context)
        {
            _configuration = configuration;
            _mapper = mapper;
            _hostingEnvironment = hostingEnvironment;
            _attendanceDBService = attendanceDBService;
            _context = context;
        }

        public IActionResult Import()
        {
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            return View();
        }

        [HttpPost]
        public IActionResult Import(ImportAttendanceViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = MarkCardAttendance(model.FromDate, model.ToDate);
                TempData["SuccessMessage"] = result.filename;
                return RedirectToAction("Import");
            }
            return View(model);
        }

        private JsonResultModel MarkCardAttendance(DateTime p_date, DateTime p_todate)
        {
           
            string result = string.Empty;
            string path = "";
            string _deviceid = "-1";
            string filename = "";
            var isbiometric = Convert.ToInt16(_configuration.GetSection("isbiometric").Value);
            var serverconfigentry = _context.ServerConfigs.FirstOrDefault();
            if (serverconfigentry != null)
            {
                path = serverconfigentry.iodatapath??string.Empty;
            }
            for (DateTime dateTime = p_date; dateTime <= p_todate; dateTime += TimeSpan.FromDays(1))
            {
                filename = dateTime.ToString("ddMMyy");
                string date = "Data" + filename;
                string filepath = path + "\\" + date + ".txt";
                string[] lines = new String[] { };
                if (System.IO.File.Exists(filepath))
                {
                    lines = System.IO.File.ReadAllLines(filepath);
                    int count = lines.Length;
                    _attendanceDBService.ClearTempAttendance();

                    foreach (var line in lines)
                    {
                        if (line.IndexOfAny("?*<>!&$".ToCharArray()) == -1)
                        {
                            string[] arrtext = new String[6];
                            string[] arrtext2 = new String[6];
                            int isStudent = 3;
                            arrtext = line.Split(',');
                            _deviceid = arrtext[3];
                            int rfidcount = 0;
                            int rfidcount2 = 0;
                            String section = "", grno = "";
                            String staffsection = "", empcode = "";

                            //Check for RFID if present in studentmaster
                           _attendanceDBService.GetStudentRfIdDetails(arrtext[0], GetAcademicYear(), ref rfidcount, ref section, ref grno, ref isStudent);

                            if (isbiometric == 0)
                            {
                                //Check for RFID if present in staffmaster
                                _attendanceDBService.GetStaffRfIdDetails(arrtext[0], GetAcademicYear(), ref rfidcount2, ref staffsection, ref empcode, ref isStudent);
                            }

                            if (rfidcount >= 1)
                            {
                                //check for cardid ,date and intime present in attendanceentry table
                                int count2 = _attendanceDBService.GetAttendanceEntryCounts(arrtext[0], arrtext[1], arrtext[2]);
                                if (count2 == 0)
                                {
                                    int carddate = 0;
                                    _attendanceDBService.GetAttendanceStatus(arrtext[0], Convert.ToDateTime(arrtext[1]).ToString("yyyy/MM/dd"), ref carddate);
                                    if (carddate > 0)
                                    {
                                        string AttendanceStatus = "";
                                        _attendanceDBService.GetAttendanceStatusWithIntime(arrtext[0], Convert.ToDateTime(arrtext[1]).ToString("yyyy/MM/dd"), ref AttendanceStatus);

                                        if (AttendanceStatus == AttendanceStatuses_Lookup.Present)
                                        {
                                            int ispresent = 1;
                                            string attstatus = AttendanceStatuses_Lookup.Present;
                                            var studentEntry = _context.Students.Where(s => s.cardid == arrtext[0] && s.academicyear == GetAcademicYear()).FirstOrDefault();
                                            if (studentEntry != null)
                                            {
                                                arrtext2[0] = studentEntry.fullname ?? string.Empty;
                                                arrtext2[1] = studentEntry.std ?? string.Empty;
                                                arrtext2[2] = studentEntry.DivisionId.ToString() ??"";
                                                arrtext2[3] = studentEntry.gender ?? string.Empty;
                                                arrtext2[4] = studentEntry.std + "-" + studentEntry.DivisionId;
                                                arrtext2[5] = studentEntry.shiftname ?? string.Empty;
                                            }

                                            _attendanceDBService.AddEntryToTempAttendanceTable(arrtext[0], dateTime.ToString("yyyy/MM/dd"),
                                                Convert.ToDateTime(arrtext[2]).ToString("HH:mm"), ispresent, isStudent, attstatus, arrtext2[1], arrtext2[2],
                                                arrtext2[4], arrtext2[3], arrtext2[0], arrtext2[5], grno, _deviceid, studentEntry.Id, GetUsername());

                                            // updategrid(arrtext[0], arrtext2[4], arrtext2[0], Convert.ToDateTime(arrtext[2]).ToString("HH:mm"), attstatus);
                                        }
                                        else if (AttendanceStatus == AttendanceStatuses_Lookup.Absent)
                                        {
                                            int ispresent2;
                                            String attstatus2;
                                            int pcount = _attendanceDBService.GetShiftCounts(section, arrtext[2]);
                                            if (pcount > 0)
                                            {
                                                ispresent2 = 1;
                                                attstatus2 = AttendanceStatuses_Lookup.Present;
                                                _attendanceDBService.UpdateAttendancePresentStatus(arrtext[1], arrtext[0]);
                                            }
                                            else
                                            {
                                                ispresent2 = 0;
                                                attstatus2 = AttendanceStatuses_Lookup.Absent;
                                            }

                                            var studentEntry = _context.Students.Where(s => s.cardid == arrtext[0] && s.academicyear == GetAcademicYear()).FirstOrDefault();
                                            if (studentEntry != null)
                                            {
                                                arrtext2[0] = studentEntry.fullname ?? string.Empty;
                                                arrtext2[1] = studentEntry.std ?? string.Empty;
                                                arrtext2[2] = studentEntry.DivisionId.ToString() ?? string.Empty;
                                                arrtext2[3] = studentEntry.gender ?? string.Empty;
                                                arrtext2[4] = studentEntry.std + "-" + studentEntry.div;
                                                arrtext2[5] = studentEntry.shiftname ?? string.Empty;
                                            }
                                            _attendanceDBService.AddEntryToTempAttendanceTable(arrtext[0], dateTime.ToString("yyyy/MM/dd"),
                                                Convert.ToDateTime(arrtext[2]).ToString("HH:mm"), ispresent2, isStudent, attstatus2, arrtext2[1], arrtext2[2], arrtext2[4], arrtext2[3], arrtext2[0], arrtext2[5], grno, _deviceid, studentEntry.Id, GetUsername());
                                            // updategrid(arrtext[0], arrtext2[4], arrtext2[0], Convert.ToDateTime(arrtext[2]).ToString("HH:mm"), attstatus2);
                                        }

                                    }
                                    else if (carddate == 0)
                                    {
                                        //Between spantime and graceintime mark present
                                        int pcount = _attendanceDBService.GetShiftCounts(section, arrtext[2]);
                                        if (pcount > 0)
                                        {
                                            int ispresent = 1;
                                            string attstatus = AttendanceStatuses_Lookup.Present;
                                            var studentEntry = _context.Students.Where(s => s.cardid == arrtext[0] && s.academicyear == GetAcademicYear()).FirstOrDefault();
                                            if (studentEntry != null)
                                            {
                                                arrtext2[0] = studentEntry.fullname??"";
                                                arrtext2[1] = studentEntry.std;
                                                arrtext2[2] = studentEntry.DivisionId.ToString()??"";
                                                arrtext2[3] = studentEntry.gender??"";
                                                arrtext2[4] = studentEntry.std + "-" + studentEntry.DivisionId;
                                                arrtext2[5] = studentEntry.shiftname??"";
                                            }
                                            _attendanceDBService.AddEntryToTempAttendanceTable(arrtext[0], dateTime.ToString("yyyy/MM/dd"),
                                                Convert.ToDateTime(arrtext[2]).ToString("HH:mm"), ispresent, isStudent, attstatus, arrtext2[1], arrtext2[2], arrtext2[4], arrtext2[3], arrtext2[0], arrtext2[5], grno, _deviceid, studentEntry.Id, GetUsername());
                                            // updategrid(arrtext[0], arrtext2[4], arrtext2[0], Convert.ToDateTime(arrtext[2]).ToString("HH:mm"), attstatus);
                                        }

                                        int acount = 0;
                                        acount = _attendanceDBService.GetShiftCountsByGraceTime(section, arrtext[2]);

                                        if (acount > 0)
                                        {
                                            int ispresent2 = 0;
                                            string attstatus2 = AttendanceStatuses_Lookup.Absent;
                                            var studentEntry = _context.Students.Where(s => s.cardid == arrtext[0] && s.academicyear == GetAcademicYear()).FirstOrDefault();
                                            if (studentEntry != null)
                                            {
                                                arrtext2[0] = studentEntry.fullname??"";
                                                arrtext2[1] = studentEntry.std;
                                                arrtext2[2] = studentEntry.DivisionId.ToString()??"";
                                                arrtext2[3] = studentEntry.gender??"";
                                                arrtext2[4] = studentEntry.std + "-" + studentEntry.DivisionId;
                                                arrtext2[5] = studentEntry.shiftname ?? "";
                                            }
                                            _attendanceDBService.AddEntryToTempAttendanceTable(arrtext[0], dateTime.ToString("yyyy/MM/dd"),
                                               Convert.ToDateTime(arrtext[2]).ToString("HH:mm"), ispresent2, isStudent, attstatus2, arrtext2[1], arrtext2[2], arrtext2[4], arrtext2[3], arrtext2[0], arrtext2[5], grno, _deviceid, studentEntry.Id, GetUsername());
                                            // updategrid(arrtext[0], arrtext2[4], arrtext2[0], Convert.ToDateTime(arrtext[2]).ToString("HH:mm"), attstatus2);
                                        }

                                        //After Endtime mark absent
                                        int endcount = _attendanceDBService.GetShiftCountByEndTime(section, arrtext[2]);
                                        if (endcount > 0)
                                        {
                                            int ispresent3 = 0;
                                            String attstatus3 = AttendanceStatuses_Lookup.Absent;
                                            var studentEntry = _context.Students.Where(s => s.cardid == arrtext[0] && s.academicyear == GetAcademicYear()).FirstOrDefault();
                                            if (studentEntry != null)
                                            {
                                                arrtext2[0] = studentEntry.fullname??"";
                                                arrtext2[1] = studentEntry.std;
                                                arrtext2[2] = studentEntry.DivisionId.ToString()??"";
                                                arrtext2[3] = studentEntry.gender??"";
                                                arrtext2[4] = studentEntry.std + "-" + studentEntry.DivisionId;
                                                arrtext2[5] = studentEntry.shiftname ?? "";
                                            }

                                            //updategrid(arrtext[0], arrtext2[4], arrtext2[0], Convert.ToDateTime(arrtext[2]).ToString("HH:mm"), attstatus3);
                                            _attendanceDBService.AddEntryToTempAttendanceTable(arrtext[0], dateTime.ToString("yyyy/MM/dd"),
                                               Convert.ToDateTime(arrtext[2]).ToString("HH:mm"), ispresent3, isStudent, attstatus3, arrtext2[1], arrtext2[2], arrtext2[4], arrtext2[3], arrtext2[0], arrtext2[5], grno, _deviceid, studentEntry.Id, GetUsername());
                                        }

                                        //After Endtime mark absent
                                        //Before spanintime mark present
                                        int spancount = _attendanceDBService.GetShiftCountBySpanTime(section, arrtext[2]);
                                        if (spancount > 0)
                                        {
                                            int ispresent4 = 1;
                                            string attstatus4 = AttendanceStatuses_Lookup.Present;
                                            var studentEntry = _context.Students.Where(s => s.cardid == arrtext[0] && s.academicyear == GetAcademicYear()).FirstOrDefault();
                                            if (studentEntry != null)
                                            {
                                                arrtext2[0] = studentEntry.fullname??"";
                                                arrtext2[1] = studentEntry.std;
                                                arrtext2[2] = studentEntry.DivisionId.ToString()??"";
                                                arrtext2[3] = studentEntry.gender??"";
                                                arrtext2[4] = studentEntry.std + "-" + studentEntry.DivisionId;
                                                arrtext2[5] = studentEntry.shiftname ?? "";
                                            }

                                            //updategrid(arrtext[0], arrtext2[4], arrtext2[0], Convert.ToDateTime(arrtext[2]).ToString("HH:mm"), attstatus4);
                                            _attendanceDBService.AddEntryToTempAttendanceTable(arrtext[0], dateTime.ToString("yyyy/MM/dd"),
                                               Convert.ToDateTime(arrtext[2]).ToString("HH:mm"), ispresent4, isStudent, attstatus4, arrtext2[1], arrtext2[2], arrtext2[4], arrtext2[3], arrtext2[0], arrtext2[5], grno, _deviceid, studentEntry.Id, GetUsername());
                                        }
                                    }
                                }
                            }
                            if (isbiometric == 0)
                            {
                                //for staff
                                if (rfidcount2 >= 1)
                                {
                                    int count2 = _attendanceDBService.GetAttendanceEntryCounts(arrtext[0], arrtext[1], arrtext[2]);

                                    if (count2 == 0)
                                    {
                                        //if carid already present for the date with attstatus either P or A check what is the status
                                        int carddate = _attendanceDBService.GetAttendanceEntryCountsByCardAndDate(arrtext[0], arrtext[1]);

                                        if (carddate > 0)
                                        {
                                            string att = _attendanceDBService.GetMinInTimeByCardAndDate(arrtext[0], arrtext[1]);

                                            if (att == AttendanceStatuses_Lookup.Present)
                                            {
                                                int ispresent = 1;
                                                string attstatus = AttendanceStatuses_Lookup.Present;
                                                var staff = _context.Staffs.Where(s => s.cardid == arrtext[0]).FirstOrDefault();
                                                if (staff != null)
                                                {
                                                    arrtext2[0] = staff.fname ?? "";
                                                    arrtext2[1] = staff.std;
                                                    arrtext2[2] = staff.div;
                                                    arrtext2[3] = staff.gender;
                                                    arrtext2[4] = staff.std + "-" + staff.div;
                                                    arrtext2[5] = staff.shiftname;
                                                }
                                                _attendanceDBService.AddStaffEntryToTempAttendanceTable(arrtext[0], dateTime.ToString("yyyy/MM/dd"),
                                               Convert.ToDateTime(arrtext[2]).ToString("HH:mm"), ispresent,
                                                    isStudent, attstatus, arrtext2[1], arrtext2[2], arrtext2[4], arrtext2[3], arrtext2[0], arrtext2[5],
                                                    empcode, _deviceid, staff.id, GetUsername());
                                                // updategrid(arrtext[0], arrtext2[4], arrtext2[0], Convert.ToDateTime(arrtext[2]).ToString("HH:mm"), attstatus);
                                            }
                                            else if (att == AttendanceStatuses_Lookup.Absent)
                                            {
                                                int ispresent2;
                                                String attstatus2;
                                                int pcount = _attendanceDBService.GetShiftCounts(staffsection, arrtext[2]);
                                                if (pcount > 0)
                                                {
                                                    ispresent2 = 1;
                                                    attstatus2 = AttendanceStatuses_Lookup.Present;
                                                    _attendanceDBService.UpdateStaffAttendancePresentStatus(arrtext[1], arrtext[0]);
                                                }
                                                else
                                                {
                                                    ispresent2 = 0;
                                                    attstatus2 = AttendanceStatuses_Lookup.Absent;
                                                }
                                                var staff = _context.Staffs.Where(s => s.cardid == arrtext[0]).FirstOrDefault();
                                                if (staff != null)
                                                {
                                                    arrtext2[0] = staff.fname;
                                                    arrtext2[1] = staff.std;
                                                    arrtext2[2] = staff.div;
                                                    arrtext2[3] = staff.gender;
                                                    arrtext2[4] = staff.std + "-" + staff.div;
                                                    arrtext2[5] = staff.shiftname;
                                                }
                                                _attendanceDBService.AddStaffEntryToTempAttendanceTable(arrtext[0], dateTime.ToString("yyyy/MM/dd"),
                                               Convert.ToDateTime(arrtext[2]).ToString("HH:mm"), ispresent2,
                                                    isStudent, attstatus2, arrtext2[1], arrtext2[2], arrtext2[4], arrtext2[3], arrtext2[0], arrtext2[5],
                                                    empcode, _deviceid, staff.id, GetUsername());
                                                // updategrid(arrtext[0], arrtext2[4], arrtext2[0], Convert.ToDateTime(arrtext[2]).ToString("HH:mm"), attstatus2);
                                            }

                                        }
                                        else if (carddate == 0)
                                        {
                                            //Between spantime and graceintime mark present
                                            int pcount = _attendanceDBService.GetShiftCountsBySpanAndGraceTime(staffsection, arrtext[2]);
                                            if (pcount > 0)
                                            {
                                                int ispresent = 1;
                                                string attstatus = AttendanceStatuses_Lookup.Present;
                                                var staff = _context.Staffs.Where(s => s.cardid == arrtext[0]).FirstOrDefault();
                                                if (staff != null)
                                                {
                                                    arrtext2[0] = staff.fname ?? string.Empty;
                                                    arrtext2[1] = staff.std ?? string.Empty;
                                                    arrtext2[2] = staff.div ?? string.Empty;
                                                    arrtext2[3] = staff.gender ?? string.Empty;
                                                    arrtext2[4] = staff.std + "-" + staff.div;
                                                    arrtext2[5] = staff.shiftname ?? string.Empty;
                                                }
                                                _attendanceDBService.AddStaffEntryToTempAttendanceTable(arrtext[0], dateTime.ToString("yyyy/MM/dd"),
                                               Convert.ToDateTime(arrtext[2]).ToString("HH:mm"), ispresent,
                                                    isStudent, attstatus, arrtext2[1], arrtext2[2], arrtext2[4], arrtext2[3], arrtext2[0], arrtext2[5],
                                                    empcode, _deviceid, staff.id, GetUsername());
                                                // updategrid(arrtext[0], arrtext2[4], arrtext2[0], Convert.ToDateTime(arrtext[2]).ToString("HH:mm"), attstatus);
                                            }

                                            //Between spantime and graceintime
                                            //Between Graceintime and endtime  mark present
                                            int acount = _attendanceDBService.GetShiftCountsByGraceAndEndTime(staffsection, arrtext[2]);
                                            if (acount > 0)
                                            {
                                                int ispresent2 = 1;
                                                string attstatus2 = AttendanceStatuses_Lookup.Present;
                                                var staff = _context.Staffs.Where(s => s.cardid == arrtext[0]).FirstOrDefault();
                                                if (staff != null)
                                                {
                                                    arrtext2[0] = staff.fname ?? string.Empty;
                                                    arrtext2[1] = staff.std ?? string.Empty;
                                                    arrtext2[2] = staff.div ?? string.Empty;
                                                    arrtext2[3] = staff.gender ?? string.Empty;
                                                    arrtext2[4] = staff.std + "-" + staff.div;
                                                    arrtext2[5] = staff.shiftname ?? string.Empty;
                                                }

                                                _attendanceDBService.AddStaffEntryToTempAttendanceTable(arrtext[0], dateTime.ToString("yyyy/MM/dd"),
                                               Convert.ToDateTime(arrtext[2]).ToString("HH:mm"), ispresent2,
                                                    isStudent, attstatus2, arrtext2[1], arrtext2[2], arrtext2[4], arrtext2[3], arrtext2[0], arrtext2[5],
                                                    empcode, _deviceid, staff.id, GetUsername());
                                                // updategrid(arrtext[0], arrtext2[4], arrtext2[0], Convert.ToDateTime(arrtext[2]).ToString("HH:mm"), attstatus2);
                                            }

                                            //Between Graceintime and endtime
                                            //After Endtime mark absent
                                            int endcount = _attendanceDBService.GetShiftCountByEndTime(staffsection, arrtext[2]);

                                            if (endcount > 0)
                                            {
                                                int ispresent3 = 0;
                                                String attstatus3 = AttendanceStatuses_Lookup.Absent;
                                                var staff = _context.Staffs.Where(s => s.cardid == arrtext[0]).FirstOrDefault();
                                                if (staff != null)
                                                {
                                                    arrtext2[0] = staff.fname??string.Empty;
                                                    arrtext2[1] = staff.std ?? string.Empty;
                                                    arrtext2[2] = staff.div ?? string.Empty;
                                                    arrtext2[3] = staff.gender ?? string.Empty;
                                                    arrtext2[4] = staff.std + "-" + staff.div;
                                                    arrtext2[5] = staff.shiftname ?? string.Empty;
                                                }

                                                _attendanceDBService.AddStaffEntryToTempAttendanceTable(arrtext[0], dateTime.ToString("yyyy/MM/dd"),
                                               Convert.ToDateTime(arrtext[2]).ToString("HH:mm"), ispresent3,
                                                    isStudent, attstatus3, arrtext2[1], arrtext2[2], arrtext2[4], arrtext2[3], arrtext2[0], arrtext2[5],
                                                    empcode, _deviceid, staff.id, GetUsername());
                                                // updategrid(arrtext[0], arrtext2[4], arrtext2[0], Convert.ToDateTime(arrtext[2]).ToString("HH:mm"), attstatus3);
                                            }

                                            //After Endtime mark absent
                                            //Before spanintime mark present
                                            int spancount = _attendanceDBService.GetShiftCountBySpanTime(staffsection, arrtext[2]);
                                            if (spancount > 0)
                                            {
                                                int ispresent4 = 1;
                                                string attstatus4 = AttendanceStatuses_Lookup.Present;
                                                var staff = _context.Staffs.Where(s => s.cardid == arrtext[0]).FirstOrDefault();
                                                if (staff != null)
                                                {
                                                    arrtext2[0] = staff.fname ?? string.Empty;
                                                    arrtext2[1] = staff.std ?? string.Empty;
                                                    arrtext2[2] = staff.div ?? string.Empty;
                                                    arrtext2[3] = staff.gender ?? string.Empty;
                                                    arrtext2[4] = staff.std + "-" + staff.div;
                                                    arrtext2[5] = staff.shiftname ?? string.Empty;
                                                }
                                                _attendanceDBService.AddStaffEntryToTempAttendanceTable(arrtext[0], dateTime.ToString("yyyy/MM/dd"),
                                               Convert.ToDateTime(arrtext[2]).ToString("HH:mm"), ispresent4,
                                                    isStudent, attstatus4, arrtext2[1], arrtext2[2], arrtext2[4], arrtext2[3], arrtext2[0], arrtext2[5],
                                                    empcode, _deviceid, staff.id, GetUsername());
                                                // updategrid(arrtext[0], arrtext2[4], arrtext2[0], Convert.ToDateTime(arrtext[2]).ToString("HH:mm"), attstatus4);
                                            }
                                        }

                                    }
                                }
                            }
                        }
                    }
                    _deviceid = "-1";
                    MarkStudentAbsent(Convert.ToDateTime(dateTime).ToString("yyyy/MM/dd"), _deviceid);
                    _attendanceDBService.MoveStudentAttendanceEntriesFromTempToTable(Convert.ToDateTime(dateTime).ToString("yyyy/MM/dd"));
                    if (isbiometric == 0)
                    {
                        MarkStaffAbsent(Convert.ToDateTime(dateTime).ToString("yyyy/MM/dd"), _deviceid);
                        _attendanceDBService.MoveStaffAttendanceEntriesFromTempToTable(Convert.ToDateTime(dateTime).ToString("yyyy/MM/dd"));
                    }
                    if (string.IsNullOrEmpty(result))
                        result = dateTime.ToString(_configuration.GetSection("DateFormt").Value) + " uploaded success";
                    else
                        result = result + ", " + dateTime.ToString(_configuration.GetSection("DateFormt").Value) + " uploaded success";
                }
                else
                {
                    if (string.IsNullOrEmpty(result))
                        result = dateTime.ToString(_configuration.GetSection("DateFormt").Value).ToString() + " does not exit in iodata folder please download to create the file";
                    else
                        result = result + ", " + dateTime.ToString(_configuration.GetSection("DateFormt").Value).ToString() + " does not exit in iodata folder please download to create the file";
                }
            }
            return new JsonResultModel { status = ResponseMessages.success, filename = result };
        }

        private void MarkStaffAbsent(string date, string _deviceid)
        {
           
            //var count = 0;
            var staffs = _context.Staffs.Where(s => s.isactive == true);
            if (staffs.Any())
            {
                foreach (var staff in staffs)
                {
                    String name = staff.fname??string.Empty;
                    if (!string.IsNullOrEmpty(staff.cardid))
                    {
                        //count = count = _attendanceDBService.CheckIfStaffIsPresent(staff.cardid, date);
                        //if (count == 0)
                        //{
                        //    _attendanceDBService.AddStaffEntryToTempAttendanceTable(staff.cardid, Convert.ToDateTime(date).ToString("yyyy/MM/dd"), "00:00", 0,
                        //                            0, AttendanceStatuses_Lookup.Absent, "NONE", "NONE", "NONE-NONE", staff.gender, staff.fname, staff.shiftname,
                        //                            staff.empcode, _deviceid, staff.id, GetUsername());
                        //}
                    }
                }
            }
        }

        private void MarkStudentAbsent(string date, string _deviceid)
        {
           
           // int count = 0;
            var students = _context.Students.Where(s => !string.IsNullOrEmpty(s.cardid) && s.academicyear == GetAcademicYear());
            if (students.Any())
            {
                foreach (var student in students)
                {
                    //String name = student.fullname;
                    //if (!string.IsNullOrEmpty(student.cardid))
                    //{
                    //    count = _attendanceDBService.CheckIfStudentIsPresent(student.cardid, date);
                    //    if (count == 0)
                    //    {
                    //        _attendanceDBService.AddEntryToTempAttendanceTable(student.cardid, Convert.ToDateTime(date).ToString("yyyy/MM/dd"),
                    //                                "00:00", 0, 1, AttendanceStatuses_Lookup.Absent, student.std, student.div,
                    //                               student.std + "-" + student.div, student.gender, student.fullname, student.shiftname,
                    //                               student.grno, _deviceid, student.Id, GetUsername());
                    //    }
                    //}
                }
            }
        }

        [HttpGet]
        public IActionResult Student()
        
 
        {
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
                Class = (!string.IsNullOrEmpty(Request.Form["Class"])) ? Convert.ToString(Request.Form["Class"]).Trim() : string.Empty,
                Division = (!string.IsNullOrEmpty(Request.Form["Division"])) ? Convert.ToString(Request.Form["Division"]).Trim() : string.Empty,
                StudentName = (!string.IsNullOrEmpty(Request.Form["StudentName"])) ? Convert.ToString(Request.Form["StudentName"]).Trim() : string.Empty,
                AttendanceDate = (!string.IsNullOrEmpty(Request.Form["AttendanceDate"])) ? Convert.ToString(Request.Form["AttendanceDate"]).Trim() : string.Empty,
                SearchShift = (!string.IsNullOrEmpty(Request.Form["SearchShift"])) ? Convert.ToString(Request.Form["SearchShift"]).Trim() : string.Empty,
                Filter = (!string.IsNullOrEmpty(Request.Form["Filter"])) ? Convert.ToString(Request.Form["Filter"]).Trim() : string.Empty,
            };

            var entities = GetStudents(searchModel);
            if (entities != null && entities.Count > 0)
            {
                entities.ForEach(e => e.photopath = _configuration.GetSection("StudentsPhotoPath").Value + GetSchoolName() + "//" + e.photopath);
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

        private List<StudentViewModel> GetStudents(StudentSearchModel searchModel)
        {
           
            var students = new List<StudentViewModel>();
            if (!string.IsNullOrEmpty(searchModel.GrNo) || !string.IsNullOrEmpty(searchModel.Class) || !string.IsNullOrEmpty(searchModel.Division)
                || !string.IsNullOrEmpty(searchModel.StudentName) || !string.IsNullOrEmpty(searchModel.SearchShift))
            {
                students = _mapper.Map<List<StudentViewModel>>(_context.Students.Where(x => x.academicyear == GetAcademicYear() && (!string.IsNullOrWhiteSpace(searchModel.GrNo) ? x.grno == searchModel.GrNo : x.grno == x.grno)
                && (!string.IsNullOrWhiteSpace(searchModel.SearchShift) ? x.shiftname == searchModel.SearchShift : x.shiftname == x.shiftname)
                && (!string.IsNullOrWhiteSpace(searchModel.Class) ? x.std == searchModel.Class : x.std == x.std)
                                                    && (!string.IsNullOrWhiteSpace(searchModel.Division) ? x.div == searchModel.Division : x.div == x.div)
                                                    && (!string.IsNullOrWhiteSpace(searchModel.StudentName) ? x.fullname == searchModel.StudentName : x.fullname == x.fullname)
                                                    ).OrderBy(s => s.std).ThenBy(s => s.div).ToList());

            }
            else
            {
             
                 students = _mapper.Map<List<StudentViewModel>>(_context.Students.Where(x => x.academicyear == GetAcademicYear()).OrderBy(s => s.std).ToList());
                if (students !=null)
                {
                    foreach (var data in students)
                    {
                        data.shiftname = _context.Shifts.Where(x => x.id == data.ShiftId).Select(d => d.shiftname).FirstOrDefault();
                        data.div = _context.Divisions.Where(x => x.id == data.DivisionId).Select(d => d.div).FirstOrDefault();
                        data.std = _context.Standards.Where(x => x.id == data.StandardId).Select(d => d.std).FirstOrDefault();

                    }
                }
                
               


                //students = new List<StudentViewModel>();
            }
            if (students.Any())
            {
                if (string.IsNullOrEmpty(searchModel.AttendanceDate))
                {
                    searchModel.AttendanceDate = DateTime.Now.ToString("yyyy/MM/dd");
                }
                else
                {
                    // Parse the existing date string to DateTime first
                    DateTime parsedDate;
                    bool success = DateTime.TryParse(searchModel.AttendanceDate, out parsedDate);
                    if (success)
                    {
                        searchModel.AttendanceDate = parsedDate.ToString("yyyy/MM/dd");
                    }
                    else
                    {
                        // Handle invalid date format if needed (optional)
                        // For example, set to today or throw an error
                        searchModel.AttendanceDate = DateTime.Now.ToString("yyyy/MM/dd");
                    }
                }
                foreach (var student in students)
                {
                    var attendanceEntry = _context.AttendanceEntries.Where(a => a.studentid == student.Id && a.date1 == searchModel.AttendanceDate).FirstOrDefault();
                    if (attendanceEntry != null && attendanceEntry.att_status == AttendanceStatuses_Lookup.Present)
                    {
                        student.ispresent = "Yes";
                        student.intime = attendanceEntry.intime;
                        student.outtime = attendanceEntry.outtime;
                    }
                    else
                    {
                        student.ispresent = "No";
                    }
                }
            }
            if (searchModel.Filter == AttendanceStatuses_Lookup.Present)
            {
                return students.Where(s => s.ispresent == "Yes").ToList();
            }
            else if (searchModel.Filter == AttendanceStatuses_Lookup.Absent)
            {
                return students.Where(s => s.ispresent == "No").ToList();
            }

            return students;
        }

        public List<StudentViewModel> GetStudent()
        {
            var academicyear = GetAcademicYear();
            var allStudents = _attendanceDBService.GetStudents(academicyear).ToList();
            return allStudents;
        }


        private StudentSearchModel getSearchMasters(StudentSearchModel model)
        {
           
            var students = _context.Students.Where(s => s.academicyear == GetAcademicYear() && s.isactive == true);
            model.Shifts = _context.Shifts.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.shiftname ?? string.Empty,
                Value = s.shiftname ?? string.Empty,
            }).Distinct().OrderBy(a => a.Name).ToList();

            model.Classes = _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std ?? string.Empty,
                Value = s.std ?? string.Empty,
            }).Distinct().OrderBy(a => a.Name).ToList();

            model.Divisions =_context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div ?? string.Empty,
                Value = s.div ?? string.Empty,
            }).Distinct().OrderBy(a => a.Name).ToList();

            model.GrNos = students.Where(s => !string.IsNullOrEmpty(s.grno)).Select(s =>
            new ValuePairModel
            {
                Name = s.grno ?? string.Empty,
                Value = s.grno ?? string.Empty,
            }).OrderBy(a => a.Name).Distinct().ToList();

            model.FullNames = students.Where(s => !string.IsNullOrEmpty(s.fullname)).Select(s =>
            new ValuePairModel
            {
                Name = s.fullname ?? string.Empty,
                Value = s.fullname ?? string.Empty,
            }).OrderBy(a => a.Name).Distinct().ToList();

            model.Filters = new List<ValuePairModel>
            {
                new ValuePairModel{ Value = "P", Name = "Present" },
                new ValuePairModel{ Value = "A", Name = "Absent" },
            };
            return model;
        }

        public IActionResult GetShiftDetails(string Shift)
        {
            if (!string.IsNullOrEmpty(Shift))
            {
               
                return Json(_context.Shifts.Where(s => s.shiftname == Shift && s.isactive == true).FirstOrDefault());
            }
            return Json(ResponseMessages.error);
        }

        [HttpPost]
        public IActionResult UpdateAttendance(string? Students, string AttendanceDate, string InTime, string OutTime, string Reason)
        {
            if (!string.IsNullOrEmpty(Students) && !string.IsNullOrEmpty(InTime)
                && !string.IsNullOrEmpty(OutTime) && !string.IsNullOrEmpty(Reason) && !string.IsNullOrEmpty(AttendanceDate))
            {
                // for changing date format
                DateTime parsedDate = DateTime.ParseExact(AttendanceDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                string formattedDate = parsedDate.ToString("yyyy/MM/dd");

                foreach (var student in Students.Split(","))
                {
                    if (!string.IsNullOrEmpty(student))
                    {
                        var id = Convert.ToInt16(student);
                        if (id > 0)
                        {
                            var studentdetails = _context.Students.Where(s => s.Id == id).FirstOrDefault();
                            if (studentdetails != null)
                            {
                                var existingAttendanceEntry = _context.AttendanceEntries.Where(e => e.ismanualattendance == true
                                                             && e.date1 == formattedDate && e.studentid == id).FirstOrDefault();

                                if (existingAttendanceEntry != null)
                                {
                                    _context.AttendanceEntries.Remove(existingAttendanceEntry);
                                }
                                // If marking manual attendance then remove rfid attendance of that particular student
                                var existingEntries = _context.AttendanceEntries.Where(e => e.date1 == formattedDate && e.studentid == id).ToList();

                                foreach (var entry in existingEntries)
                                {
                                    _context.AttendanceEntries.Remove(entry);
                                }

                                _context.AttendanceEntries.Add(new Models.Database.Attendance.AttendanceEntryModel
                                {
                                    cardid = studentdetails.cardid,
                                    // date1 = AttendanceDate,
                                    date1 = formattedDate,
                                    intime = InTime,
                                    outtime = OutTime,
                                    ispresent = true,
                                    isstudent = true,
                                    std = studentdetails.std,
                                    div = studentdetails.div,
                                    gender = studentdetails.gender,
                                    stuname = studentdetails.fullname,
                                    shiftname = studentdetails.shiftname,
                                    createdon = DateTime.Now,
                                    createdby = GetUsername(),
                                    reason = Reason,
                                    studentid = studentdetails.Id,
                                    ismanualattendance = true,
                                    att_status = AttendanceStatuses_Lookup.Present,
                                    stddiv = studentdetails.std + "-" + studentdetails.div,
                                    devid = string.Empty,
                                    verifytype = string.Empty,
                                    att_cardid = string.Empty,
                                    cardtype = string.Empty,
                                });
                            }
                        }
                    }
                }
                _context.SaveChanges();
                return Json(ResponseMessages.success);
            }
            return Json(ResponseMessages.error);
        }
    }
}
