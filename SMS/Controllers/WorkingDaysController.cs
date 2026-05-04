using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SMS.EF;
using SMS.Helpers;
using SMS.Models.Infrastucture;
using SMS.Models.Lookups;
using SMS.Models.ViewModels.Exams;
using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SMS.Controllers
{
    public class WorkingDaysController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public WorkingDaysController(IConfiguration configuration, IMapper mapper,SMSAppDBContext context)
        {
            this._context = context; 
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
            ViewBag.Months = MonthHelper.GetMonths();
            return View();
        }

        private List<ValuePairModel> GetStandards()
        {
            return _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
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
            var entities = GetWorkingDays(Standard);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(WorkingDayViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<WorkingDayViewModel> GetWorkingDays(string Standard)
        {
           
            if (!string.IsNullOrEmpty(Standard))
            {
                var workingDays = new List<WorkingDayViewModel>();
                var records = _mapper.Map<List<WorkingDayViewModel>>(_context.WorkingDays.Where(x => x.isactive == true
                                                                && (!string.IsNullOrEmpty(Standard) ? x.std == Standard : x.std == x.std)
                                                                && x.academicyear == GetAcademicYear()).OrderBy(o => o.std).ToList());

                var months = MonthHelper.GetMonths();
                foreach (var month in months)
                {
                    var days = string.Empty;
                    var workingDay = records.Where(s => s.month == month.Name).FirstOrDefault();
                    if (workingDay != null && Convert.ToInt16(workingDay.totaldays) > 0)
                    {
                        days = workingDay.totaldays;
                    }
                    else
                    {
                        days = "0";
                    }
                    workingDays.Add(new WorkingDayViewModel
                    {
                        std = Standard,
                        month = month.Name,
                        totaldays = days,
                    });
                }
                return workingDays;
            }
            else
            {
                var workingDays = new List<WorkingDayViewModel>();
                var standards = GetStandards();
                var records = _mapper.Map<List<WorkingDayViewModel>>(_context.WorkingDays.Where(m => m.isactive == true && m.academicyear == GetAcademicYear()).OrderBy(o => o.std).ToList());
                var months = MonthHelper.GetMonths();
                foreach (var standard in standards)
                {
                    foreach (var month in months)
                    {
                        var days = string.Empty;
                        var workingDay = records.Where(s => s.std == standard.Name && s.month == month.Name).FirstOrDefault();
                        if (workingDay != null && Convert.ToInt16(workingDay.totaldays) > 0)
                        {
                            days = workingDay.totaldays;
                        }
                        else
                        {
                            days = "0";
                        }
                        workingDays.Add(new WorkingDayViewModel
                        {
                            std = standard.Name,
                            month = month.Name,
                            totaldays = days,
                        });
                    }
                }
                return workingDays;
            }
        }

        public JsonResult SaveWorkingDays(List<WorkingDayViewModel> model)
        {
            if (model != null && model.Count > 0)
            {
               
                foreach (var workingDay in model)
                {
                    var entry = _context.WorkingDays.Where(s => s.isactive == true && s.academicyear == GetAcademicYear() &&
                                s.std == workingDay.std && s.month == workingDay.month).FirstOrDefault();
                    if (entry == null)
                    {
                        _context.WorkingDays.Add(new Models.Database.Exams.WorkingDayModel
                        {
                            academicyear = GetAcademicYear(),
                            std = workingDay.std,
                            createdby = GetUsername(),
                            createdon = DateTime.Now,
                            isactive = true,
                            lastupdatedby = GetUsername(),
                            lastupdatedon = DateTime.Now,
                            month = workingDay.month,
                            totaldays = workingDay.totaldays,
                        });
                    }
                    else
                    {
                        entry.totaldays = workingDay.totaldays;
                        _context.WorkingDays.Update(entry);
                    }
                }
                _context.SaveChanges();
                return Json(new JsonResultModel { status = ResponseMessages.success, });
            }
            return Json(new JsonResultModel { status = ResponseMessages.nodata, });
        }
    }
}
