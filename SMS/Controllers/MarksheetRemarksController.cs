using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SMS.EF;
using SMS.Models.Infrastucture;
using SMS.Models.Lookups;
using SMS.Models.ViewModels.Exams;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Student;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SMS.Controllers
{
    public class MarksheetRemarksController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public MarksheetRemarksController(IConfiguration configuration, IMapper mapper,SMSAppDBContext context)
        {
            _configuration = configuration;
            _mapper = mapper;
            _context = context;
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

        public IActionResult GetExams(int std)
        {
             
            var exams = _context.Exams.Where(a => a.isactive == true && a.std == std && a.academicyear == GetAcademicYear()).Select(s => new ValuePairModel
            {
                Name = s.examname,
                Value = s.id.ToString(),
            }).OrderBy(a => a.Name).ToList();
            return Json(exams);
        }

        private List<ValuePairModel> GetStandards()
        {
             
            return _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.id.ToString(),
            }).OrderBy(a => a.Name).ToList();
        }

        private List<ValuePairModel> GetDivisions()
        {
             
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
            var entities = GetRemarks(Convert.ToInt16(Standard), Convert.ToInt16(Division), Convert.ToInt16(Exam));

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(RemarkViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<RemarkViewModel> GetRemarks(int Standard, int Division, int Exam)
        {
             
            if (Standard > 0 && Division > 0 && Exam > 0)
            {
                var std = GetStandards().Where(s => s.Value == Standard.ToString()).FirstOrDefault();
                var div = GetDivisions().Where(s => s.Value == Division.ToString()).FirstOrDefault();
                var remarks = new List<RemarkViewModel>();
                var students = _mapper.Map<List<StudentViewModel>>(_context.Students.Where(x => x.isactive == true
                                                                && x.std == std.Name && x.div == div.Name
                                                                && x.academicyear == GetAcademicYear())
                                                                .Select(s => new StudentViewModel
                                                                {
                                                                    rollno = s.rollno,
                                                                    grno = s.grno,
                                                                    fullname = s.fullname,
                                                                    Id = s.Id,
                                                                }).ToList());

                foreach (var student in students)
                {
                    var remarkEntry = _context.Remarks.Where(g => g.isactive == true && g.academicyear == GetAcademicYear()
                                        && g.std == Standard && g.div == Division && g.student == student.Id
                                        && g.exam == Exam).FirstOrDefault();
                    var remark = new RemarkViewModel
                    {
                        rollno = student.rollno,
                        grno = student.grno,
                        studentname = student.fullname,
                        student = student.Id,
                        number = Convert.ToInt16(student.rollno),
                    };
                    if (remarkEntry != null)
                    {
                        remark.specialprogress = (!string.IsNullOrEmpty(remarkEntry.specialprogress)) ? remarkEntry.specialprogress : string.Empty;
                        remark.likingshobbies = (!string.IsNullOrEmpty(remarkEntry.likingshobbies)) ? remarkEntry.likingshobbies : string.Empty;
                        remark.needimprovments = (!string.IsNullOrEmpty(remarkEntry.needimprovments)) ? remarkEntry.needimprovments : string.Empty;
                    }
                    else
                    {
                        remark.specialprogress = string.Empty;
                        remark.likingshobbies = string.Empty;
                        remark.needimprovments = string.Empty;
                    }
                    remarks.Add(remark);
                }
                return remarks.OrderBy(o => o.number).ToList();
            }
            else
            {
                return new List<RemarkViewModel>();
            }
        }

        public JsonResult SaveRemarks(List<RemarkViewModel> model)
        {
            if (model != null && model.Count > 0)
            {
                 
                foreach (var remark in model)
                {
                    var entry = _context.Remarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear() &&
                                s.std == remark.std && s.div == remark.div
                                && s.student == remark.student).FirstOrDefault();
                    if (entry == null)
                    {
                        _context.Remarks.Add(new Models.Database.Exams.RemarkModel
                        {
                            academicyear = GetAcademicYear(),
                            student = remark.student,
                            std = remark.std,
                            div = remark.div,
                            exam = remark.exam,
                            specialprogress = remark.specialprogress,
                            needimprovments = remark.needimprovments,
                            likingshobbies = remark.likingshobbies,
                            createdby = GetUsername(),
                            createdon = DateTime.Now,
                            isactive = true,
                            lastupdatedby = GetUsername(),
                            lastupdatedon = DateTime.Now,
                        });
                    }
                    else
                    {
                        entry.specialprogress = remark.specialprogress;
                        entry.needimprovments = remark.needimprovments;
                        entry.likingshobbies = remark.likingshobbies;
                        entry.lastupdatedby = GetUsername();
                        entry.lastupdatedon = DateTime.Now;
                        _context.Remarks.Update(entry);
                    }
                }
                _context.SaveChanges();
                return Json(new JsonResultModel { status = ResponseMessages.success, });
            }
            return Json(new JsonResultModel { status = ResponseMessages.nodata, });
        }
    }
}
