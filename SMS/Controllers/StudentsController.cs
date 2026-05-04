using AutoMapper;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Office2010.CustomUI;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SMS.DAL.Interfaces;
using SMS.DataTransfer.Models.DataSetXsds.Certificates;
using SMS.EF;
using SMS.Models.Database.IdCards;
using SMS.Models.Database.Masters;
using SMS.Models.Database.Student;
using SMS.Models.Lookups;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Generic;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Student;
using System.Collections.Immutable;
using System.Data;
using System.Dynamic;
using System.Globalization;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace SMS.Controllers
{

    public class StudentsController : BaseController
    {
        private readonly SMSAppDBContext _context;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly IStudentMasterDbService _studentMasterDbService;
        private readonly IWebHostEnvironment _env;

        public StudentsController( SMSAppDBContext context ,IMapper mapper,IConfiguration configuration,IStudentMasterDbService studentMasterDbService, IWebHostEnvironment environment)
        {
            _configuration = configuration;
            _mapper = mapper;
            _context = context;
            _studentMasterDbService = studentMasterDbService;
            _env = environment;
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

        public async Task<IActionResult> Read(string draw, string start, int length)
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

            var entities = await GetStudents(searchModel);
            if (entities != null && entities.Count > 0)
            {
                entities.ForEach(e => e.photopath = _configuration.GetSection("StudentsPhotoPath").Value + GetSchoolName() + "//" + e.photopath);
            }

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(StudentModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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


        private async Task<List<StudentViewModel>> GetStudents(StudentSearchModel searchModel)
        {

            if (!string.IsNullOrEmpty(searchModel.GrNo) || !string.IsNullOrEmpty(searchModel.RFID) || !string.IsNullOrEmpty(searchModel.Class) || !string.IsNullOrEmpty(searchModel.Division)
                || !string.IsNullOrEmpty(searchModel.LName) || !string.IsNullOrEmpty(searchModel.MName) || !string.IsNullOrEmpty(searchModel.FName))
            {
                var studentlist = _mapper.Map<List<StudentViewModel>>(await GetStudentList());
               

                //return _mapper.Map<List<StudentViewModel>>(GetStudent().Where(x => x.isactive == true && (!string.IsNullOrEmpty(searchModel.GrNo) ? x.grno == searchModel.GrNo : x.grno == x.grno)
                //                                    && (!string.IsNullOrEmpty(searchModel.Class) ? x.std == searchModel.Class : x.std == x.std)
                //                                    && (!string.IsNullOrEmpty(searchModel.RFID) ? x.cardid == searchModel.RFID : x.cardid == x.cardid)
                //                                    && (!string.IsNullOrEmpty(searchModel.Division) ? x.div == searchModel.Division : x.div == x.div)
                //                                    && (!string.IsNullOrEmpty(searchModel.FName) ? x.fname == searchModel.FName : x.fname == x.fname)
                //                                    && (!string.IsNullOrEmpty(searchModel.MName) ? x.mname == searchModel.MName : x.mname == x.mname)
                //                                    && (!string.IsNullOrEmpty(searchModel.LName) ? x.lname == searchModel.LName : x.lname == x.lname)
                //                                    ).OrderBy(s => s.std).ThenBy(s => s.div).ThenBy(s => s.rollno).ToList());

                return studentlist.Where(x => x.isactive == true && (!string.IsNullOrEmpty(searchModel.GrNo) ? x.grno == searchModel.GrNo : x.grno == x.grno)
                                                      && (!string.IsNullOrEmpty(searchModel.Class) ? x.std == searchModel.Class : x.std == x.std)
                                                      && (!string.IsNullOrEmpty(searchModel.RFID) ? x.cardid == searchModel.RFID : x.cardid == x.cardid)
                                                      && (!string.IsNullOrEmpty(searchModel.Division) ? x.div == searchModel.Division : x.div == x.div)
                                                      && (!string.IsNullOrEmpty(searchModel.FName) ? x.fname == searchModel.FName : x.fname == x.fname)
                                                      && (!string.IsNullOrEmpty(searchModel.MName) ? x.mname == searchModel.MName : x.mname == x.mname)
                                                      && (!string.IsNullOrEmpty(searchModel.LName) ? x.lname == searchModel.LName : x.lname == x.lname)
                                                      ).OrderBy(s => s.std).ThenBy(s => s.div).ThenBy(s => s.rollno).ToList();
            }
            else
            {
                return await GetStudentList();
            }
        }


        public IActionResult ExportToExcel(string div, string std)
        {
           // StudentViewModel
                
            var students = _context.Students.Where(x => x.academicyear == GetAcademicYear() && x.std == std && x.div == div).ToList();
            var studentViewModels = _mapper.Map<List<StudentViewModel>>(students);

            if (studentViewModels != null && studentViewModels.Count > 0)
            {
                foreach (var student in studentViewModels)
                {
                    student.div = _context.Divisions.Where(x => x.id == student.DivisionId && x.isactive==true).Select(x => x.div).FirstOrDefault();
                    student.caste = _context.Castes.Where(x => x.id == student.CastId && x.isactive==true).Select(x => x.caste).FirstOrDefault();
                    student.CountryName = _context.countries.Where(x => x.Id == student.CountryId && x.isactive==true).Select(x => x.CountryName).FirstOrDefault();
                    student.StateName = _context.States.Where(x => x.id == student.StateId && x.isactive==true).Select(x => x.state).FirstOrDefault();
                    student.CityName = _context.cityModels .Where(x => x.Id == student.CityId && x.isactive==true).Select(x => x.CityName).FirstOrDefault();
                    student.subcaste = _context.SubCastes.Where(x => x.id == student.SubCastId && x.isactive==true).Select(x => x.subcaste).FirstOrDefault();
                    student.category = _context.Categories.Where(x => x.id == student.CategoryId && x.isactive==true).Select(x => x.category).FirstOrDefault();
                    student.shiftname = _context.Shifts.Where(x => x.id == student.ShiftId && x.isactive==true).Select(x => x.shiftname).FirstOrDefault();
                    student.std = _context.Standards.Where(x => x.id == student.StandardId && x.isactive==true).Select(x => x.std).FirstOrDefault();
                    student.religion = _context.Religions.Where(x => x.id == student.ReligionId && x.isactive==true).Select(x => x.religion).FirstOrDefault();
                    student.birthcountry = _context.countries.Where(x => x.Id == student.BirthCountryId && x.isactive==true).Select(x =>x.CountryName).FirstOrDefault();
                    student.birthstate = _context.States.Where(x => x.id == student.BirthStateId && x.isactive==true).Select(x =>x.state).FirstOrDefault();
                    student.bloodgroup = _context.BloodGroups.Where(x => x.id == student.BloodgroupId && x.isactive==true).Select(x =>x.bloodgrp).FirstOrDefault();
                    student.schoolsection = _context.Sections.Where(x => x.id == student.schoolsectionId && x.isactive==true).Select(x =>x.sectionname).FirstOrDefault();
                    student.fathername = student.fname; //_context.Students.Where(x => x.id == student.BloodgroupId && x.isactive==true).Select(x =>x.bloodgrp).FirstOrDefault();


                    
                    student.fullname = student.lname + " " + student.fname + " " + student.mname;
                }
            }
            var dtTable = ToDataTable(studentViewModels);
            if (dtTable != null && dtTable.Rows.Count > 0)
            {

                if (dtTable.Columns.Contains("DIVISIONID"))
                    dtTable.Columns.Remove("DIVISIONID");
                if (dtTable.Columns.Contains("STANDARDID"))
                    dtTable.Columns.Remove("STANDARDID");
                if (dtTable.Columns.Contains("CASTID"))
                    dtTable.Columns.Remove("CASTID");
                if (dtTable.Columns.Contains("SUBCASTID"))
                    dtTable.Columns.Remove("SUBCASTID");
                if (dtTable.Columns.Contains("RELIGIONID"))
                    dtTable.Columns.Remove("RELIGIONID");
                if (dtTable.Columns.Contains("CATEGORYID"))
                    dtTable.Columns.Remove("CATEGORYID");
                if (dtTable.Columns.Contains("SHIFTID"))
                    dtTable.Columns.Remove("SHIFTID");
                if (dtTable.Columns.Contains("BIRTHSTATEID"))
                    dtTable.Columns.Remove("BIRTHSTATEID");
                if (dtTable.Columns.Contains("COUNTRYID"))
                    dtTable.Columns.Remove("COUNTRYID");
                if (dtTable.Columns.Contains("STATEID"))
                    dtTable.Columns.Remove("STATEID");
                if (dtTable.Columns.Contains("CITYID"))
                    dtTable.Columns.Remove("CITYID");
                if (dtTable.Columns.Contains("SCHOOLSECTIONID"))
                    dtTable.Columns.Remove("SCHOOLSECTIONID");
                if (dtTable.Columns.Contains("BIRTHCOUNTRYID"))
                    dtTable.Columns.Remove("BIRTHCOUNTRYID");
                if (dtTable.Columns.Contains("BLOODGROUPID"))
                    dtTable.Columns.Remove("BLOODGROUPID");
                if (dtTable.Columns.Contains("ADMINSSIONTYPEID"))
                    dtTable.Columns.Remove("ADMINSSIONTYPEID");
                if (dtTable.Columns.Contains("BONAFIDEID"))
                    dtTable.Columns.Remove("BONAFIDEID");
                if (dtTable.Columns.Contains("STUDENTIMAGE"))
                    dtTable.Columns.Remove("STUDENTIMAGE");
                if (dtTable.Columns.Contains("LEAVINGCERTIFICATEID"))
                    dtTable.Columns.Remove("LEAVINGCERTIFICATEID");
                




                if (dtTable.Columns.Contains("ID"))
                    dtTable.Columns.Remove("ID");
                if (dtTable.Columns.Contains("STUDENTID"))
                    dtTable.Columns.Remove("STUDENTID");
                if (dtTable.Columns.Contains("ISACTIVE"))
                    dtTable.Columns.Remove("ISACTIVE");
                if (dtTable.Columns.Contains("CREATEDON"))
                    dtTable.Columns.Remove("CREATEDON");
                if (dtTable.Columns.Contains("CREATEDBY"))
                    dtTable.Columns.Remove("CREATEDBY");
                if (dtTable.Columns.Contains("LASTUPDATEDON"))
                    dtTable.Columns.Remove("LASTUPDATEDON");
                if (dtTable.Columns.Contains("LASTUPDATEDBY"))
                    dtTable.Columns.Remove("LASTUPDATEDBY");

                
                // 
                if (dtTable.Columns.Contains("Photopath"))
                    dtTable.Columns.Remove("Photopath");
                if (dtTable.Columns.Contains("ValidFrom"))
                    dtTable.Columns.Remove("ValidFrom");
                if (dtTable.Columns.Contains("Validto"))
                    dtTable.Columns.Remove("Validto");
                if (dtTable.Columns.Contains("sms"))
                    dtTable.Columns.Remove("sms");
                if (dtTable.Columns.Contains("whatsapp"))
                    dtTable.Columns.Remove("whatsapp");
                if (dtTable.Columns.Contains("photo"))
                    dtTable.Columns.Remove("photo");
                if (dtTable.Columns.Contains("otp"))
                    dtTable.Columns.Remove("otp");

                //
                if (dtTable.Columns.Contains("subjects"))
                    dtTable.Columns.Remove("subjects");
                if (dtTable.Columns.Contains("progress"))
                    dtTable.Columns.Remove("progress");
                if (dtTable.Columns.Contains("counduct"))
                    dtTable.Columns.Remove("counduct");
                if (dtTable.Columns.Contains("remark"))
                    dtTable.Columns.Remove("remark");
                if (dtTable.Columns.Contains("DIGITALNOTEBOOK"))
                    dtTable.Columns.Remove("DIGITALNOTEBOOK");
                if (dtTable.Columns.Contains("childtracker"))
                    dtTable.Columns.Remove("childtracker");
                if (dtTable.Columns.Contains("entrydate"))
                    dtTable.Columns.Remove("entrydate");
                if (dtTable.Columns.Contains("webphotopath"))
                    dtTable.Columns.Remove("webphotopath");
            }
            var fileBytes = ExportToCSVFileOpenXML(dtTable);
            //string fileName = "StudentMaster_Data_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";
            string fileName = "StudentMaster_Data_"
                + DateTime.Now.ToString("yyyyMMddHHmmss")
                + ".xlsx";

            //string path = Path.Combine(_configuration.GetSection("ExportAttachments").Value, fileName);
            string path = _configuration.GetSection("ExportAttachments").Value;
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            string Fullpath = Path.Combine(path, fileName);
            System.IO.File.WriteAllBytes(Fullpath, fileBytes);
            return Json(new ExportFileRespoonse { status = "success", file = fileName });
        }

        public IActionResult DownloadExcel(string FileName)
        {
            return File(System.IO.File.ReadAllBytes(Path.Combine(_configuration.GetSection("ExportAttachments").Value, FileName)), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", FileName);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var country = _context.countries.Where(x => x.isactive == true).ToList();
            ViewBag.country = new SelectList(country, "Id", "CountryName");
            ViewBag.state = new SelectList(Enumerable.Empty<dynamic>(), "Id", "State");
            ViewBag.city = new SelectList(Enumerable.Empty<dynamic>(), "Id", "CityName");
            ViewBag.Cast = new SelectList(_context.Castes.Where(x => x.isactive == true).ToList(), "id", "caste");
            ViewBag.SubCast = new SelectList(_context.SubCastes.Where(x => x.isactive == true).ToList(), "id", "subcaste");
            ViewBag.birthCountry = new SelectList(country, "Id", "CountryName");
            ViewBag.birthState = new SelectList(Enumerable.Empty<dynamic>(), "Id", "State");
            ViewBag.Standard = new SelectList(_context.Standards.Where(x => x.isactive == true).ToList(), "id", "std");
            ViewBag.DivisionId = new SelectList(_context.Divisions.Where(x => x.isactive == true).ToList(), "id", "div");
            ViewBag.Shift = new SelectList(_context.Shifts.Where(x => x.isactive == true).ToList(), "id", "shiftname");
            ViewBag.section = new SelectList(_context.Sections.Where(x => x.isactive == true).ToList(), "id", "sectionname");
            ViewBag.Bloodgroup= new SelectList(_context.BloodGroups.Where(x => x.isactive == true).ToList(), "id", "bloodgrp");
            ViewBag.Religion = new SelectList(_context.Religions.Where(x => x.isactive == true).ToList(), "id", "religion");
            ViewBag.AdminssionType = new SelectList(_context.AdmissionTypes.Where(x => x.isactive == true).ToList(), "id", "admissiontype");
            ViewBag.Category = new SelectList(_context.Categories.Where(x => x.isactive == true).ToList(), "id", "category");
            var model = getStudentMasters(new StudentViewModel() { whatsapp = true, sms = true });
            return View(model);
        }

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async IActionResult Create(StudentViewModel model)
        //{
        //    if (ModelState.IsValid)
        //    {

        //        if (_context.Students.Where(s => s.grno.ToLower() == model.grno.ToLower() && s.schoolsection == model.schoolsection
        //            && s.std == model.std && s.academicyear == model.academicyear).FirstOrDefault() != null)
        //        {
        //            ViewBag.ErrorMessage = "Same GR NO is already belongs to different student";
        //            model = getStudentMasters(model);
        //            return View(model);
        //        }

        //        if (_context.Students.Where(s => s.Id != model.Id && s.std == model.std && s.div == model.div
        //            && s.rollno == model.rollno && s.academicyear == model.academicyear).FirstOrDefault() != null)
        //        {
        //            ViewBag.ErrorMessage = "Same Roll No is already belongs to different student in same std and division";
        //            model = getStudentMasters(model);
        //            return View(model);
        //        }

        //        string photo = string.Empty;
        //        if (model.StudentImage != null && model.StudentImage.Length > 0)
        //        {
        //            photo = AddStudentPhoto(model.StudentImage);
        //            model.photopath = (!string.IsNullOrEmpty(photo)) ? photo : string.Empty;
        //            model.webphotopath = (!string.IsNullOrEmpty(photo)) ? Path.Combine(_configuration["StudentsPhotoPath"].ToString() + GetSchoolName() + "//", photo) : string.Empty;
        //        }
        //        else
        //        {
        //            model.photopath = string.Empty;
        //            model.webphotopath = string.Empty;
        //        }
        //        model.fullname = model.lname + " " + model.fname + " " + model.mname;
        //        model.isactive = true;
        //        model.createdby = GetUsername();
        //        model.createdon = DateTime.Now;
        //        _context.Students.Add(_mapper.Map<StudentModel>(model));
        //    await   _context.SaveChangesAsync();
        //        TempData["SuccessMessage"] = "New Student created successfully";
        //        return RedirectToAction("all");
        //    }
        //    var country = _context.countries.Where(x => x.isactive == true).ToList();
        //    model = getStudentMasters(model);
        //    ViewBag.country = new SelectList(country, "Id", "CountryName",model.CountryId);
        //    ViewBag.state = new SelectList(Enumerable.Empty<dynamic>(), "Id", "State",model.StateId);
        //    ViewBag.city = new SelectList(Enumerable.Empty<dynamic>(), "Id", "CityName",model.CityId);
        //    ViewBag.Cast = new SelectList(_context.Castes.Where(x => x.isactive == true).ToList(), "id", "caste",model.CastId);
        //    ViewBag.SubCast = new SelectList(_context.SubCastes.Where(x => x.isactive == true).ToList(), "id", "subcaste",model.SubCastId);
        //    ViewBag.birthCountry = new SelectList(country, "Id", "CountryName",model.BirthCountryId);
        //    ViewBag.birthState = new SelectList(Enumerable.Empty<dynamic>(), "Id", "State",model.BirthStateId);
        //    ViewBag.Standard = new SelectList(_context.Standards.Where(x => x.isactive == true).ToList(), "id", "std",model.StandardId);
        //    ViewBag.DivisionId = new SelectList(_context.Divisions.Where(x => x.isactive == true).ToList(), "ID", "div",model.DivisionId);
        //    ViewBag.Shift = new SelectList(_context.Shifts.Where(x => x.isactive == true).ToList(), "id", "shiftname",model.ShiftId);
        //    ViewBag.section = new SelectList(_context.Sections.Where(x => x.isactive == true).ToList(), "id", "sectionname",model.schoolsectionId);
        //    ViewBag.Bloodgroup = new SelectList(_context.BloodGroups.Where(x => x.isactive == true).ToList(), "id", "bloodgrp",model.BloodgroupId);
        //    ViewBag.Religion = new SelectList(_context.Religions.Where(x => x.isactive == true).ToList(), "id", "religion",model.ReligionId);
        //    ViewBag.AdminssionType = new SelectList(_context.AdmissionTypes.Where(x => x.isactive == true).ToList(), "id", "admissiontype",model.AdminssionTypeId);
        //    ViewBag.Category = new SelectList(_context.Categories.Where(x => x.isactive == true).ToList(), "id", "category",model.CategoryId);
        //    return View(model);
        //}


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync(model);
                return View(model);
            }

            // Validate Duplicate GR No
            bool duplicateGR = await _context.Students
                .AnyAsync(s =>
                    s.grno.ToLower() == model.grno.ToLower() &&
                    s.schoolsection == model.schoolsection &&
                    s.std == model.std &&
                    s.academicyear == model.academicyear && s.OrgId==_context.CurrentOrg());

            if (duplicateGR)
            {
                ViewBag.ErrorMessage = "Same GR NO already belongs to another student.";
                await LoadDropdownsAsync(model);
                return View(model);
            }

            // Validate Duplicate Roll No
            bool duplicateRoll = await _context.Students
                .AnyAsync(s =>
                    s.Id != model.Id &&
                    s.std == model.std &&
                    s.div == model.div &&
                    s.rollno == model.rollno &&
                    s.academicyear == model.academicyear && s.OrgId == _context.CurrentOrg());

            if (duplicateRoll)
            {
                ViewBag.ErrorMessage = "Same Roll No already exists in same Std & Division.";
                await LoadDropdownsAsync(model);
                return View(model);
            }

            // Upload Photo
            if (model.StudentImage != null)
            {
                //var photoName = AddStudentPhoto(model.StudentImage);
                //model.photopath = photoName ?? string.Empty;
                //model.webphotopath = string.IsNullOrEmpty(photoName)
                //    ? string.Empty
                //    : Path.Combine(_configuration["StudentsPhotoPath"], GetSchoolName(), photoName);


                var photoName = SaveStudentImage(model.StudentImage);
                model.photopath = photoName ?? string.Empty;

                model.webphotopath = string.IsNullOrEmpty(photoName)
                    ? string.Empty
                    : $"studentphotos/{GetSchoolName()}/{photoName}";



            }
            else
            {
                model.photopath = string.Empty;
                model.webphotopath = string.Empty;
            }

            // Additional model values
            model.fullname = $"{model.lname} {model.fname} {model.mname}";
         
            // Save to DB
            var entity = _mapper.Map<StudentModel>(model);
            _context.Students.Add(entity);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "New Student created successfully";
            return RedirectToAction("All");
        }



        private async Task LoadDropdownsAsync(StudentViewModel model)
        {
            var countryList = await _context.countries.Where(x => x.isactive).ToListAsync();

            ViewBag.country = new SelectList(countryList, "Id", "CountryName", model.CountryId);
            ViewBag.birthCountry = new SelectList(countryList, "Id", "CountryName", model.BirthCountryId);

            ViewBag.state = new SelectList(Enumerable.Empty<dynamic>(), "Id", "State", model.StateId);
            ViewBag.city = new SelectList(Enumerable.Empty<dynamic>(), "Id", "CityName", model.CityId);
            ViewBag.birthState = new SelectList(Enumerable.Empty<dynamic>(), "Id", "State", model.BirthStateId);

            ViewBag.Cast = new SelectList(_context.Castes.Where(x => x.isactive), "id", "caste", model.CastId);
            ViewBag.SubCast = new SelectList(_context.SubCastes.Where(x => x.isactive), "id", "subcaste", model.SubCastId);
            ViewBag.Standard = new SelectList(_context.Standards.Where(x => x.isactive), "id", "std", model.StandardId);
            ViewBag.DivisionId = new SelectList(_context.Divisions.Where(x => x.isactive), "ID", "div", model.DivisionId);
            ViewBag.Shift = new SelectList(_context.Shifts.Where(x => x.isactive), "id", "shiftname", model.ShiftId);
            ViewBag.section = new SelectList(_context.Sections.Where(x => x.isactive), "id", "sectionname", model.schoolsectionId);
            ViewBag.Bloodgroup = new SelectList(_context.BloodGroups.Where(x => x.isactive), "id", "bloodgrp", model.BloodgroupId);
            ViewBag.Religion = new SelectList(_context.Religions.Where(x => x.isactive), "id", "religion", model.ReligionId);
            ViewBag.AdminssionType = new SelectList(_context.AdmissionTypes.Where(x => x.isactive), "id", "admissiontype", model.AdminssionTypeId);
            ViewBag.Category = new SelectList(_context.Categories.Where(x => x.isactive), "id", "category", model.CategoryId);
            ViewBag.house = new SelectList(_context.Houses.Where(x => x.isactive == true).ToList(), "id", "house");
            // Load ViewBag from your existing function
            getStudentMasters(model);
        }

        public string SaveStudentImage(IFormFile StudentImage)
        {
            var studentimage = Guid.NewGuid().ToString() + Path.GetExtension(StudentImage.FileName);

            // Inject IWebHostEnvironment into the controller: _env
            string schoolFolder = Path.Combine(_env.WebRootPath, "studentphotos", GetSchoolName());

            if (!Directory.Exists(schoolFolder))
                Directory.CreateDirectory(schoolFolder);

            string filePath = Path.Combine(schoolFolder, studentimage);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                StudentImage.CopyTo(stream);
            }

            return studentimage;
        }




        private string AddStudentPhoto(IFormFile StudentImage)
        {
            var studentimage = Guid.NewGuid().ToString();
            //var FolderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot" + _configuration["StudentsPhotoFolder"].ToString() + "\\" + GetSchoolName());
            var FolderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot" + "/studentphotos/" + "\\" + GetSchoolName());
            if (!System.IO.Directory.Exists(FolderPath)) System.IO.Directory.CreateDirectory(FolderPath);
            studentimage = studentimage + System.IO.Path.GetExtension(StudentImage.FileName);
            var storepath = Path.Combine(FolderPath, studentimage);
            using (Stream fileStream = new FileStream(storepath, FileMode.Create, FileAccess.Write))
            {
                StudentImage.CopyTo(fileStream);
            }
            return studentimage;
        }

        [HttpGet]
        [Route("students/edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {

            //var model = _mapper.Map<StudentViewModel>(_context.Students.Where(s => s.Id == id).FirstOrDefault());
            var model = _mapper.Map<StudentViewModel>(await GetStudentById(id));
            if (model != null)
            {
                if (!string.IsNullOrEmpty(model.photopath))
                    model.photopath = _configuration.GetSection("StudentsPhotoPath").Value + GetSchoolName() + "//" + model.photopath;
                model = getStudentMasters(model);
            }
          
            ViewBag.country = new SelectList(_context.countries.ToList(), "Id", "CountryName",model.CountryId);
            ViewBag.state = new SelectList(Enumerable.Empty<dynamic>(), "Id", "State",model.StateId);
            ViewBag.city = new SelectList(Enumerable.Empty<dynamic>(), "Id", "CityName",model.CityId);
            ViewBag.Cast = new SelectList(_context.Castes.Where(x => x.isactive == true).ToList(), "id", "caste", model.CastId);
            ViewBag.SubCast = new SelectList(_context.SubCastes.Where(x => x.isactive == true).ToList(), "id", "subcaste", model.SubCastId);
            ViewBag.birthCountry = new SelectList(_context.countries.ToList(), "Id", "CountryName", model.birthcountry);
            ViewBag.birthState = new SelectList(Enumerable.Empty<dynamic>(), "Id", "State", model.BirthStateId);
            ViewBag.Standard = new SelectList(_context.Standards.Where(x => x.isactive == true).ToList(), "id", "std", model.StandardId);
            ViewBag.DivisionId = new SelectList(_context.Divisions.Where(x => x.isactive == true).ToList(), "id", "div", model.DivisionId);
            ViewBag.Shift = new SelectList(_context.Shifts.Where(x => x.isactive == true).ToList(), "id", "shiftname", model.ShiftId);
            ViewBag.section = new SelectList(_context.Sections.Where(x => x.isactive == true).ToList(), "id", "sectionname", model.schoolsectionId);
            ViewBag.Bloodgroup = new SelectList(_context.BloodGroups.Where(x => x.isactive == true).ToList(), "id", "bloodgrp", model.BloodgroupId);
            ViewBag.Religion = new SelectList(_context.Religions.Where(x => x.isactive == true).ToList(), "id", "religion", model.ReligionId);
            ViewBag.AdminssionType = new SelectList(_context.AdmissionTypes.Where(x => x.isactive == true).ToList(), "id", "admissiontype", model.AdminssionTypeId);
            ViewBag.Category = new SelectList(_context.Categories.Where(x => x.isactive == true).ToList(), "id", "category", model.CategoryId);
            ViewBag.house = new SelectList(_context.Houses.Where(x => x.isactive == true).ToList(), "id", "house");
            if (model == null)
            {
                return NotFound();
            }
            return View(model);
        }

        // [HttpPost]
        //public IActionResult Edit(StudentViewModel model)
        //{
        //    if (ModelState.IsValid)
        //    {

        //        if (_context.Students.Where(s => s.Id != model.Id && s.grno.ToLower() == model.grno.ToLower() && s.schoolsection == model.schoolsection
        //           && s.std == model.std && s.academicyear == model.academicyear).FirstOrDefault() != null)
        //        {
        //            ViewBag.ErrorMessage = "Same GR NO is already belongs to different student";
        //            model = getStudentMasters(model);
        //            return View(model);
        //        }

        //        if (_context.Students.Where(s => s.Id != model.Id && s.std == model.std && s.div == model.div
        //            && s.rollno == model.rollno && s.academicyear == model.academicyear).FirstOrDefault() != null)
        //        {
        //            ViewBag.ErrorMessage = "Same Roll No is already belongs to different student in same std and division";
        //            model = getStudentMasters(model);
        //            return View(model);
        //        }

        //        model.fullname = model.lname + " " + model.fname + " " + model.mname;
        //        var student = _context.Students.Where(m => m.Id == model.Id).FirstOrDefault();
        //        if (student != null)
        //        {
        //            string photo = string.Empty;
        //            if (model.StudentImage != null && model.StudentImage.Length > 0)
        //            {
        //                photo = AddStudentPhoto(model.StudentImage);
        //                student.photopath = (!string.IsNullOrEmpty(photo)) ? photo : string.Empty;
        //                //student.webphotopath = (!string.IsNullOrEmpty(photo)) ? Path.Combine(_configuration["StudentsPhotoPath"].ToString() + GetSchoolName() + "//", photo) : string.Empty;
        //            }

        //            student.isfourthchild = model.isfourthchild;
        //            student.lname = model.lname;
        //            student.fname = model.fname;
        //            student.mname = model.mname;
        //            student.fullname= model.fullname;
        //            student.mothername = model.mothername;
        //            student.std = model.std??"";
        //            student.div = model.div??"";
        //            student.rollno = model.rollno??"";
        //            student.grno = model.grno;
        //            student.shiftname = model.shiftname;
        //            student.schoolsection = model.schoolsection;
        //            student.gender = model.gender;
        //            student.dob = model.dob;
        //            student.bloodgroup = model.bloodgroup;
        //            student.religion = model.religion;
        //            student.entrydate = model.entrydate;
        //            student.admissiontype = model.admissiontype;
        //            student.caste = model.caste;
        //            student.subcaste = model.subcaste;
        //            student.category = model.category;
        //            student.mobile = model.mobile;
        //            student.contact2 = model.contact2;
        //            student.email = model.email;
        //            student.cardid = model.cardid;
        //            student.uniformid = model.uniformid;
        //            student.address = model.address;
        //            student.CityId = model.CityId;
        //            student.StateId = model.StateId;
        //            student.cardid = model.cardid;
        //            student.placeofbirth = model.placeofbirth;
        //            student.birthtaluka = model.birthtaluka;
        //            student.birthdistrict = model.birthdistrict;
        //            student.BirthStateId = model.BirthStateId;
        //            student.BirthCountryId = model.BirthCountryId;
        //            student.mothertongue = model.mothertongue;
        //            student.nationality = model.nationality;
        //            student.saralid = model.saralid;
        //            student.aadharcard = model.aadharcard;
        //            student.studentid = model.studentid;
        //            student.subjects = model.subjects;
        //            student.freeshiptype = model.freeshiptype;
        //            student.feesinstallment = model.feesinstallment;
        //            student.ispromoted = model.ispromoted;
        //            student.admissionstd = model.admissionstd;
        //            student.lastschool = model.lastschool;
        //            student.HouseId = model.HouseId??0;
        //            student.accountname = model.accountname;
        //            student.whatsapp = model.whatsapp;
        //            student.sms = model.sms;
        //            student.academicyear = model.academicyear;
        //            student.lastupdatedby = GetUsername();
        //            student.lastupdatedon = DateTime.Now;
        //            _context.Students.Update(student);
        //            _context.SaveChanges();
        //            TempData["SuccessMessage"] = "Student record updated successfully";
        //            return RedirectToAction("all");
        //        }
        //    }
        //    var country= _context.countries.Where(x => x.isactive == true).ToList();
        //    ViewBag.country = new SelectList(_context.countries.Where(x => x.isactive == true).ToList(), "Id", "CountryName", model.CountryId);
        //    ViewBag.state = new SelectList(Enumerable.Empty<dynamic>(), "Id", "State", model.StateId);
        //    ViewBag.city = new SelectList(Enumerable.Empty<dynamic>(), "Id", "CityName", model.CityId);
        //    ViewBag.Cast = new SelectList(_context.Castes.Where(x => x.isactive == true).ToList(), "id", "caste", model.CastId);
        //    ViewBag.SubCast = new SelectList(_context.SubCastes.Where(x => x.isactive == true).ToList(), "id", "subcaste", model.SubCastId);
        //    ViewBag.birthCountry = new SelectList(country, "Id", "CountryName",model.BirthCountryId);
        //    ViewBag.birthState = new SelectList(Enumerable.Empty<dynamic>(), "Id", "State", model.BirthStateId);
        //    ViewBag.DivisionId = new SelectList(_context.Divisions.Where(x => x.isactive == true).ToList(), "ID", "div", model.DivisionId);
        //    ViewBag.Shift = new SelectList(_context.Shifts.Where(x => x.isactive == true).ToList(), "id", "shiftname",model.ShiftId);
        //    ViewBag.section = new SelectList(_context.Sections.Where(x => x.isactive == true).ToList(), "id", "sectionname", model.schoolsectionId);
        //    ViewBag.Bloodgroup = new SelectList(_context.BloodGroups.Where(x => x.isactive == true).ToList(), "id", "bloodgrp", model.BloodgroupId);
        //    ViewBag.Religion = new SelectList(_context.Religions.Where(x => x.isactive == true).ToList(), "id", "religion", model.ReligionId);
        //    ViewBag.AdminssionType = new SelectList(_context.AdmissionTypes.Where(x => x.isactive == true).ToList(), "id", "admissiontype", model.AdminssionTypeId);
        //    ViewBag.Category = new SelectList(_context.Categories.Where(x => x.isactive == true).ToList(), "id", "category", model.CategoryId);
        //    ViewBag.house = new SelectList(_context.Houses.Where(x => x.isactive == true).ToList(), "id", "house",model.HouseId);
        //    model = getStudentMasters(model);
        //    return View(model);
        //}

        [HttpPost]
        public async Task<IActionResult> Edit(StudentViewModel model)
        {
            if (ModelState.IsValid)
            {
                // checking  GR No duplicate
                var isDuplicateGrNo = await _context.Students
                    .AnyAsync(s =>
                        s.Id != model.Id &&
                        s.grno.ToLower() == model.grno.ToLower() &&
                        s.schoolsection == model.schoolsection &&
                        s.std == model.std &&
                        s.academicyear == model.academicyear);

                if (isDuplicateGrNo)
                {
                    ViewBag.ErrorMessage = "Same GR NO is already belongs to different student";
                    model = getStudentMasters(model);
                    return View(model);
                }

                // checking  Roll no duplicate
                var isDuplicateRollNo = await _context.Students
                    .AnyAsync(s =>
                        s.Id != model.Id &&
                        s.std == model.std &&
                        s.div == model.div &&
                        s.rollno == model.rollno &&
                        s.academicyear == model.academicyear);

                if (isDuplicateRollNo)
                {
                    ViewBag.ErrorMessage = "Same Roll No is already belongs to different student in same std and division";
                    model = getStudentMasters(model);
                    return View(model);
                }

             // student full name here
                model.fullname = $"{model.lname} {model.fname} {model.mname}".Trim();

             
                var student = await _context.Students.FirstOrDefaultAsync(m => m.Id == model.Id);

                if (student != null)
                {
                    if (model.StudentImage != null && model.StudentImage.Length > 0)
                    {
                        var photo = AddStudentPhoto(model.StudentImage);
                        if (!string.IsNullOrEmpty(photo))
                            student.photopath = photo;
                    }

                
                    student.isfourthchild = model.isfourthchild;
                    student.lname = model.lname;
                    student.fname = model.fname;
                    student.mname = model.mname;
                    student.fullname = model.fullname;
                    student.mothername = model.mothername;
                    student.std = model.std ?? "";
                    student.div = model.div ?? "";
                    student.rollno = model.rollno ?? "";
                    student.grno = model.grno;
                    student.ShiftId = model.ShiftId;
                   student.schoolsectionId = model.schoolsectionId;
                    student.gender = model.gender;
                    student.dob = model.dob;
                    student.BloodgroupId = model.BloodgroupId;
                    student.ReligionId = model.ReligionId;
                    student.entrydate = model.entrydate;
                    student.AdminssionTypeId = model.AdminssionTypeId;
                    student.CastId = model.CastId;
                    student.SubCastId = model.SubCastId;
                    student.CategoryId = model.CategoryId;
                    student.mobile = model.mobile;
                    student.contact2 = model.contact2;
                    student.email = model.email;
                    student.cardid = model.cardid;
                    student.uniformid = model.uniformid;
                    student.address = model.address;
                    student.CityId = model.CityId;
                    student.StateId = model.StateId;
                    student.placeofbirth = model.placeofbirth;
                    student.birthtaluka = model.birthtaluka;
                    student.birthdistrict = model.birthdistrict;
                    student.BirthStateId = model.BirthStateId;
                    student.BirthCountryId = model.BirthCountryId;
                    student.mothertongue = model.mothertongue;
                   
                    student.saralid = model.saralid;
                    student.aadharcard = model.aadharcard;
                    student.studentid = model.studentid;
                    student.subjects = model.subjects;
                    student.freeshiptype = model.freeshiptype;
                    student.feesinstallment = model.feesinstallment;
                    student.ispromoted = model.ispromoted;
                    student.admissionstd = model.admissionstd;
                    student.lastschool = model.lastschool;
                    student.HouseId = model.HouseId ?? 0;
                    student.accountname = model.accountname;
                    student.whatsapp = model.whatsapp;
                    student.sms = model.sms;
                    student.academicyear = model.academicyear;

                    student.lastupdatedby = GetUsername();
                    student.lastupdatedon = DateTime.Now;

                    _context.Students.Update(student);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Student record updated successfully";
                    return RedirectToAction("all");
                }
            }

          
            var country = await _context.countries.Where(x => x.isactive).ToListAsync();
            ViewBag.country = new SelectList(country, "Id", "CountryName", model.CountryId);
            ViewBag.state = new SelectList(Enumerable.Empty<dynamic>(), "Id", "State", model.StateId);
            ViewBag.city = new SelectList(Enumerable.Empty<dynamic>(), "Id", "CityName", model.CityId);

            ViewBag.Cast = new SelectList(await _context.Castes.Where(x => x.isactive).ToListAsync(), "id", "caste", model.CastId);
            ViewBag.SubCast = new SelectList(await _context.SubCastes.Where(x => x.isactive).ToListAsync(), "id", "subcaste", model.SubCastId);

            ViewBag.birthCountry = new SelectList(country, "Id", "CountryName", model.BirthCountryId);
            ViewBag.birthState = new SelectList(Enumerable.Empty<dynamic>(), "Id", "State", model.BirthStateId);

            ViewBag.DivisionId = new SelectList(await _context.Divisions.Where(x => x.isactive).ToListAsync(), "ID", "div", model.DivisionId);
            ViewBag.Shift = new SelectList(await _context.Shifts.Where(x => x.isactive).ToListAsync(), "id", "shiftname", model.ShiftId);
            ViewBag.section = new SelectList(await _context.Sections.Where(x => x.isactive).ToListAsync(), "id", "sectionname", model.schoolsectionId);
            ViewBag.Bloodgroup = new SelectList(await _context.BloodGroups.Where(x => x.isactive).ToListAsync(), "id", "bloodgrp", model.BloodgroupId);
            ViewBag.Religion = new SelectList(await _context.Religions.Where(x => x.isactive).ToListAsync(), "id", "religion", model.ReligionId);
            ViewBag.AdminssionType = new SelectList(await _context.AdmissionTypes.Where(x => x.isactive).ToListAsync(), "id", "admissiontype", model.AdminssionTypeId);
            ViewBag.Category = new SelectList(await _context.Categories.Where(x => x.isactive).ToListAsync(), "id", "category", model.CategoryId);
            ViewBag.house = new SelectList(await _context.Houses.Where(x => x.isactive).ToListAsync(), "id", "house", model.HouseId);

            model = getStudentMasters(model);
            return View(model);
        }






        [HttpGet]
        [Route("students/view/{id}")]
        public async Task<IActionResult> View(int id)
        {

            if(id == 0)
            {
                ModelState.AddModelError("", "Id Not Found");
            }
            var model = _mapper.Map<StudentViewModel>(await GetStudentById(id));
            if (model != null)
            {
                if (model != null && !string.IsNullOrEmpty(model.photopath))
                    model.webphotopath = $"{Request.Scheme}://{Request.Host}/studentphotos/{GetSchoolName()}/{model.photopath}";

                //model.photopath = _configuration.GetSection("StudentsPhotoPath").Value + GetSchoolName() + "//" + model.photopath;
                return View(model);
            }
            return View();
        }
        private StudentSearchModel getSearchMasters(StudentSearchModel model)
        {
            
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

        private StudentViewModel getStudentMasters(StudentViewModel model)
        {
            
            model.academicyears = _context.AcademicYears.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.year,
                Value = s.year,
            }).OrderBy(a => a.Name).ToList();
            //model.sections = _context.Sections.Where(s => s.isactive == true).Select(s => new ValuePairModel
            //{
            //    Name = s.sectionname,
            //    Value = s.sectionname,
            //}).OrderBy(a => a.Name).ToList();
            model.genders = new List<ValuePairModel>
                {
                    new ValuePairModel{ Name = Gender_Lookup.Female, Value = Gender_Code_Lookup.Female },
                    new ValuePairModel{ Name = Gender_Lookup.Male, Value = Gender_Code_Lookup.Male },
                };
            //model.bloodgroups = _context.BloodGroups.Where(s => s.isactive == true).Select(s => new ValuePairModel
            //{
            //    Name = s.bloodgrp,
            //    Value = s.bloodgrp,
            //}).OrderBy(a => a.Name).ToList();
            //model.religions = _context.Religions.Where(s => s.isactive == true).Select(s => new ValuePairModel
            //{
            //    Name = s.religion,
            //    Value = s.religion,
            //}).OrderBy(a => a.Name).ToList();
            //model.admissiontypes = _context.AdmissionTypes.Where(s => s.isactive == true).Select(s =>
            //new ValuePairModel
            //{
            //    Name = s.admissiontype,
            //    Value = s.admissiontype,
            //}).OrderBy(a => a.Name).ToList();
            //model.categories = _context.Categories.Where(s => s.isactive == true).Select(s => new ValuePairModel
            //{
            //    Name = s.category,
            //    Value = s.category,
            //}).OrderBy(a => a.Name).ToList();
            //model.states = _context.States.Where(s => s.isactive == true).Select(s => new ValuePairModel
            //{
            //    Name = s.state,
            //    Value = s.state,
            //}).OrderBy(a => a.Name).ToList();
            model.subjectslist = new List<ValuePairModel>();
            model.freeshiptypes = _context.FreeshipTypes.Where(s => s.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.freeshiptype,
                Value = s.freeshiptype,
            }).OrderBy(a => a.Name).ToList();
            model.feeinstallments = new List<ValuePairModel>();
            model.ispromotedlist = new List<ValuePairModel>();
            model.admissionstds = _context.Standards.Where(s => s.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).OrderBy(a => a.Name).ToList();
          
            model.houselist = _context.Houses.Where(s => s.isactive == true).Select(s =>
            new ValuePairModel
            {
                Name = s.house,
                Value = s.house,
            }).OrderBy(a => a.Name).Distinct().ToList();
            model.accountnamelist = _context.FeesStandard.Where(s => s.isactive == true).Select(s =>
            new ValuePairModel
            {
                Name = s.accountname,
                Value = s.accountname,
            }).OrderBy(a => a.Name).Distinct().ToList();
            return model;
        }

        public IActionResult Import()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Import(ExcelImportModel model)
        {
            
            var fileId = Guid.NewGuid();
            string FileExtension = Path.GetExtension(model.Attachment.FileName);

            string fileName = "Student_Master_Data_Import_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";
            string filePath = Path.Combine(_configuration.GetSection("ExportAttachments").Value, fileName);
            using (var fstream = new FileStream(filePath, FileMode.Create))
            {
                model.Attachment.CopyTo(fstream);
                fstream.Flush();
            }
            List<string> ErrorMessage = new List<string>();
            try
            {
                var dataTable = ReadExcelFile(filePath, out ErrorMessage);
                int Updates = 0;
                int Inserts = 0;
                if (dataTable.Rows.Count > 0)
                {
                    //
                    if (!dataTable.Columns.Contains("FNAME"))
                        ErrorMessage.Add("Excel file is missing FNAME column");
                    if (!dataTable.Columns.Contains("MNAME"))
                        ErrorMessage.Add("Excel file is missing MNAME column");
                    if (!dataTable.Columns.Contains("LNAME"))
                        ErrorMessage.Add("Excel file is missing LNAME column");
                    if (!dataTable.Columns.Contains("STD"))
                        ErrorMessage.Add("Excel file is missing STD column");
                    if (!dataTable.Columns.Contains("DIV"))
                        ErrorMessage.Add("Excel file is missing DIV column");
                    if (!dataTable.Columns.Contains("ROLLNO"))
                        ErrorMessage.Add("Excel file is missing ROLLNO column");
                    if (!dataTable.Columns.Contains("MOBILE"))
                        ErrorMessage.Add("Excel file is missing MOBILE column");

                    //
                    if (!dataTable.Columns.Contains("ADDRESS"))
                        ErrorMessage.Add("Excel file is missing ADDRESS column");
                    if (!dataTable.Columns.Contains("CITY"))
                        ErrorMessage.Add("Excel file is missing CITY column");
                    if (!dataTable.Columns.Contains("PIN"))
                        ErrorMessage.Add("Excel file is missing PIN column");
                    if (!dataTable.Columns.Contains("STATE"))
                        ErrorMessage.Add("Excel file is missing STATE column");
                    if (!dataTable.Columns.Contains("fullname"))
                        ErrorMessage.Add("Excel file is missing fullname column");
                    if (!dataTable.Columns.Contains("DOB"))
                        ErrorMessage.Add("Excel file is missing DOB column");

                    dataTable = dataTable.Rows
                    .Cast<DataRow>()
                    .Where(row => !row.ItemArray.All(field => field is DBNull ||
                                                     string.IsNullOrWhiteSpace(field as string)))
                    .CopyToDataTable();

                    var items = ConvertToList<StudentModel>(dataTable);

                    if (items.Count > 0)
                    {
                        if (ErrorMessage.Count == 0)
                        {
                            foreach (var item in items)
                            {

                                var existingEntry = _context.Students.Where(i => i.std == item.std && i.grno == item.grno && i.academicyear == item.academicyear).FirstOrDefault();
                                if (existingEntry == null)
                                {
                                    item.fname = (!string.IsNullOrEmpty(item.fname)) ? char.ToUpper(item.fname[0]) + item.fname.Substring(1).ToLower() : string.Empty;
                                    item.mname = (!string.IsNullOrEmpty(item.mname)) ? char.ToUpper(item.mname[0]) + item.mname.Substring(1).ToLower() : string.Empty;
                                    item.lname = (!string.IsNullOrEmpty(item.lname)) ? char.ToUpper(item.lname[0]) + item.lname.Substring(1).ToLower() : string.Empty;
                                    item.fullname = item.fname + " " + item.mname + " " + item.lname;
                                    item.mobile = (!string.IsNullOrEmpty(item.mobile)) ? item.mobile : string.Empty;
                                    item.photopath = (!string.IsNullOrEmpty(item.photopath)) ? item.photopath : string.Empty;
                                    item.cardid = (!string.IsNullOrEmpty(item.cardid)) ? item.cardid : string.Empty;
                                    item.dob = (!string.IsNullOrEmpty(item.dob)) ? item.dob : string.Empty;
                                    item.address = (!string.IsNullOrEmpty(item.address)) ? item.address : string.Empty;
                                    item.StateId = (!string.IsNullOrEmpty(item.StateId.ToString())) ? item.CityId : 0;
                                    item.pin = (!string.IsNullOrEmpty(item.pin)) ? item.pin : string.Empty;
                                    item.StateId = (!string.IsNullOrEmpty(item.StateId.ToString())) ? item.StateId : 0;

                                    item.isactive = true;
                                    item.createdon = DateTime.Now;
                                    item.createdby = GetUsername();
                                    item.lastupdatedon = DateTime.Now;
                                    item.lastupdatedby = GetUsername();
                                    _context.Students.Add(item);
                                }
                                else
                                {
                                    existingEntry.studentid = item.studentid;
                                    existingEntry.rollno = item.rollno;
                                    existingEntry.gender = item.gender;
                                    existingEntry.bloodgroup = item.bloodgroup;
                                    existingEntry.caste = item.caste;
                                    existingEntry.religion = item.religion;
                                    existingEntry.category = item.category;
                                    existingEntry.address = item.address;
                                    existingEntry.CityId = item.CityId;
                                    existingEntry.StateId = item.StateId;
                                    existingEntry.pin = item.pin;
                                    existingEntry.fathername = item.fathername;
                                    existingEntry.mothername = item.mothername;
                                    existingEntry.email = item.email;
                                    existingEntry.shiftname = item.shiftname;
                                    existingEntry.doa = item.doa;
                                    // existingEntry.cardid = item.cardid;
                                    existingEntry.validfrom = item.validfrom;
                                    existingEntry.validto = item.validto;
                                    existingEntry.sms = item.sms;
                                    existingEntry.subcaste = item.subcaste;
                                    existingEntry.contact2 = item.contact2;
                                    existingEntry.ispromoted = item.ispromoted;
                                    existingEntry.saralid = item.saralid;

                                    existingEntry.aadharcard = item.aadharcard;
                                    existingEntry.bankacc = item.bankacc;
                                    existingEntry.bankname = item.bankname;
                                    existingEntry.cid = item.cid;
                                    existingEntry.fingerid = item.fingerid;
                                    existingEntry.freeshiptype = item.freeshiptype;
                                    existingEntry.status = item.status;
                                    existingEntry.otp = item.otp;
                                    existingEntry.admissiontype = item.admissiontype;
                                    existingEntry.subjects = item.subjects;
                                    existingEntry.placeofbirth = item.placeofbirth;
                                    existingEntry.birthtaluka = item.birthtaluka;
                                    existingEntry.birthdistrict = item.birthdistrict;
                                    existingEntry.BirthStateId = item.BirthStateId;
                                    existingEntry.BirthCountryId = item.BirthCountryId;
                                    existingEntry.mothertongue = item.mothertongue;
                                    existingEntry.nationality = item.nationality;
                                    existingEntry.lastschool = item.lastschool;
                                    existingEntry.progress = item.progress;
                                    existingEntry.dateofleaving = item.dateofleaving;
                                    existingEntry.reasonforleaving = item.reasonforleaving;
                                    existingEntry.lcno = item.lcno;
                                    existingEntry.conduct = item.conduct;
                                    existingEntry.remark = item.remark;

                                    existingEntry.dobwords = item.dobwords;
                                    existingEntry.admissionstd = item.admissionstd;
                                    existingEntry.accountname = item.accountname;
                                    existingEntry.iqld = item.iqld;
                                    existingEntry.schoolsection = item.schoolsection;
                                    existingEntry.leftstatus = item.leftstatus;
                                    existingEntry.academicyear = item.academicyear;
                                    existingEntry.stdstudying = item.stdstudying;
                                    existingEntry.HouseId = item.HouseId??0;
                                    existingEntry.feesinstallment = item.feesinstallment;
                                    existingEntry.uniformid = item.uniformid;
                                    existingEntry.stdstudyinginwords = item.stdstudyinginwords;
                                    existingEntry.entrydate = item.entrydate;
                                    existingEntry.childtracker = item.childtracker;
                                    existingEntry.digitalnotebook = item.digitalnotebook;
                                    existingEntry.digitaluniform = item.digitaluniform;
                                    existingEntry.libraryid = item.libraryid;
                                    existingEntry.whatsapp = item.whatsapp;

                                    existingEntry.fname = (!string.IsNullOrEmpty(item.fname)) ? char.ToUpper(item.fname[0]) + item.fname.Substring(1).ToLower() : string.Empty;
                                    existingEntry.mname = (!string.IsNullOrEmpty(item.mname)) ? char.ToUpper(item.mname[0]) + item.mname.Substring(1).ToLower() : string.Empty;
                                    existingEntry.lname = (!string.IsNullOrEmpty(item.lname)) ? char.ToUpper(item.lname[0]) + item.lname.Substring(1).ToLower() : string.Empty;
                                    existingEntry.fullname = item.fname + " " + item.mname + " " + item.lname;
                                    existingEntry.mobile = (!string.IsNullOrEmpty(item.mobile)) ? item.mobile : string.Empty;
                                    existingEntry.photopath = (!string.IsNullOrEmpty(item.photopath)) ? item.photopath : string.Empty;
                                    existingEntry.cardid = (!string.IsNullOrEmpty(item.cardid)) ? item.cardid : string.Empty;
                                    existingEntry.dob = (!string.IsNullOrEmpty(item.dob)) ? item.dob : string.Empty;
                                    existingEntry.address = (!string.IsNullOrEmpty(item.address)) ? item.address : string.Empty;
                                    existingEntry.CityId = (!string.IsNullOrEmpty(item.CityId.ToString())) ? item.CityId : 0;
                                    existingEntry.pin = (!string.IsNullOrEmpty(item.pin)) ? item.pin : string.Empty;
                                    existingEntry.StateId = (!string.IsNullOrEmpty(item.StateId.ToString())) ? item.StateId : 0;
                                    existingEntry.isactive = true;
                                    existingEntry.lastupdatedon = DateTime.Now;
                                    existingEntry.lastupdatedby = GetUsername();
                                    _context.Students.Update(existingEntry);
                                }
                            }
                            _context.SaveChanges();
                            string message = "Total records affected with File Import = " + items.Count;
                            TempData["SuccessMessage"] = message;
                            return RedirectToAction("all", "students");
                        }
                        else
                        {
                            ViewBag.Message = ErrorMessage;
                        }
                    }
                    else
                    {
                        ErrorMessage.Add("Excel File does not have any rows to insert data");
                        ViewBag.Message = ErrorMessage;
                    }
                }
                else
                {
                    ErrorMessage.Add("Excel File does not have any rows to insert data");
                    ViewBag.Message = ErrorMessage;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage.Add(ex.Message);
                ViewBag.Message = ErrorMessage;
            }

            return View();
        }


        public List<StudentViewModel> GetStudent()
        {
            var academicyear = GetAcademicYear();
            var allStudents = _studentMasterDbService.GetStudents(academicyear,_context.CurrentOrg()).ToList();
            return allStudents;
        }


        public async Task<StudentViewModel> GetStudentById(int Id)
        {
            var studentgetbyId = await (
                from st in _context.Students
                where st.isactive && st.OrgId == _context.CurrentOrg() && st.Id == Id

                join cat in _context.Categories
                    on st.CategoryId equals cat.id into catJoin
                from cat in catJoin.DefaultIfEmpty()

                join std in _context.Standards
                    on st.StandardId equals std.id into stdJoin
                from std in stdJoin.DefaultIfEmpty()

                join div in _context.Divisions
                    on st.DivisionId equals div.id into divJoin
                from div in divJoin.DefaultIfEmpty()

                join bloodgrp in _context.BloodGroups
                    on st.BloodgroupId equals bloodgrp.id into bloodJoin
                from bloodgrp in bloodJoin.DefaultIfEmpty()

                join cast in _context.Castes
                    on st.CastId equals cast.id into castJoin
                from cast in castJoin.DefaultIfEmpty()

                join subcast in _context.SubCastes
                    on st.SubCastId equals subcast.id into subJoin
                from subcast in subJoin.DefaultIfEmpty()

                join religion in _context.Religions
                    on st.ReligionId equals religion.id into relJoin
                from religion in relJoin.DefaultIfEmpty()

                join country in _context.countries
                    on st.CountryId equals country.Id into countryJoin
                from country in countryJoin.DefaultIfEmpty()

                join state in _context.States
                    on st.StateId equals state.id into stateJoin
                from state in stateJoin.DefaultIfEmpty()

                join city in _context.cityModels
                    on st.CityId equals city.Id into cityJoin
                from city in cityJoin.DefaultIfEmpty()

                join shift in _context.Shifts
                    on st.ShiftId equals shift.id into shiftJoin
                from shift in shiftJoin.DefaultIfEmpty()

                join admissiontype in _context.AdmissionTypes
                    on st.AdminssionTypeId equals admissiontype.id into admJoin
                from admissiontype in admJoin.DefaultIfEmpty()

                join birthcountry in _context.countries
                    on st.BirthCountryId equals birthcountry.Id into bCountryJoin
                from birthcountry in bCountryJoin.DefaultIfEmpty()

                join birthstate in _context.States
                    on st.BirthStateId equals birthstate.id into bStateJoin
                from birthstate in bStateJoin.DefaultIfEmpty()

                join schoolsectionmstr in _context.Sections
                    on st.schoolsectionId equals schoolsectionmstr.id into secJoin
                from schoolsectionmstr in secJoin.DefaultIfEmpty()

                join house in _context.Houses
                    on st.HouseId equals house.id into houseJoin
                from house in houseJoin.DefaultIfEmpty()

                select new StudentViewModel
                {
                    Id = st.Id,
                    StandardId = st.StandardId ?? 0,
                    DivisionId = st.DivisionId ?? 0,
                    BloodgroupId = st.BloodgroupId ?? 0,
                    CastId = st.CastId ?? 0,
                    SubCastId = st.SubCastId ?? 0,
                    ReligionId = st.ReligionId ?? 0,
                    CategoryId = st.CategoryId ?? 0,
                    ShiftId = st.ShiftId ?? 0,
                    AdminssionTypeId = st.AdminssionTypeId ?? 0,
                    BirthCountryId = st.BirthCountryId ?? 0,
                    CountryId=st.CountryId??0,
                    StateId =st.StateId??0,
                    CityId=st.CityId??0,
                    BirthStateId = st.BirthStateId ?? 0,
                    schoolsectionId = st.schoolsectionId ?? 0,
                    HouseId = st.HouseId ?? 0,
                    house = house.house ?? "",
                    studentid = st.studentid ?? "",
                  
                    fname = st.fname ?? "",
                    lname = st.lname ?? "",
                    mname = st.mname ?? "",
                    fullname = st.fullname ?? "",
                    category = cat.category ?? "",
                    std = std.std ?? "",
                    div = div.div ?? "",
                    bloodgroup = bloodgrp.bloodgrp ?? "",
                    caste = cast.caste ?? "",
                    subcaste = subcast.subcaste ?? "",
                    religion = religion.religion ?? "",
                    CountryName = country.CountryName ?? "",
                    StateName = state.state ?? "",
                    CityName = city.CityName ?? "",
                    shiftname = shift.shiftname ?? "",
                    admissiontype = admissiontype.admissiontype ?? "",
                    birthcountry = birthcountry.CountryName ?? "",
                    schoolsection = schoolsectionmstr.sectionname ?? "",
                    dob = st.dob,
                    rollno = st.rollno ?? null,
                    grno = st.grno,
                    gender = st.gender,
                    //subjectslist=st.subjects??"",
                    email = st.email ?? null,
                    dobwords = st.dobwords ?? null,
                    address = st.address ?? "",
                    pin = st.pin ?? "",
                    fathername = st.fathername ?? "",
                    mothername = st.mothername,
                    mothertongue = st.mothertongue ?? "",
                    doa = st.doa ?? "",
                    photopath = st.photopath ?? "",
                    cardid = st.cardid ?? "",
                    validfrom = st.validfrom ?? "",
                    validto = st.validto ?? "",
                    sms = st.sms ?? false,
                    contact2 = st.contact2 ?? "",
                    mobile=st.mobile??"",
                    aadharcard = st.aadharcard ?? "",
                    bankname = st.bankname ?? "",
                    bankacc = st.bankacc ?? "",
                    cid = st.cid ?? "",
                    fingerid = st.fingerid ?? "",
                    freeshiptype = st.freeshiptype ?? "",
                    status = st.status ?? "",
                    otp = st.otp ?? "",
                    subjects = st.subjects ?? "",
                    placeofbirth = st.placeofbirth ?? "",
                    birthtaluka = st.birthtaluka ?? "",
                    libraryid = st.libraryid ?? "",
                    uniformid = st.uniformid ?? "",
                    lastschool = st.lastschool ?? "",
                    progress = st.progress ?? "",
                    dateofleaving = st.dateofleaving,
                    lcno = st.lcno ?? "",
                    conduct = st.conduct ?? "",
                    remark = st.remark ?? "",
                    admissionstd = st.admissionstd ?? "",
                    iqld = st.iqld ?? "",
                    academicyear = st.academicyear ?? "",
                    stdstudying = st.stdstudying ?? "",
                    ispromoted = st.ispromoted ?? "",
                    saralid = st.saralid ?? "",
                    reasonforleaving = st.reasonforleaving ?? "",
                    feesinstallment = st.feesinstallment ?? "",
                    digitaluniform = st.digitaluniform ?? "",
                    childtracker = st.childtracker ?? "",
                    entrydate = st.entrydate ?? "",
                    digitalnotebook = st.digitalnotebook ?? "",
                    stdstudyinginwords = st.stdstudyinginwords ?? "",
                    webphotopath = st.webphotopath ?? "",
                    whatsapp = st.whatsapp ?? false,
                    isfourthchild = st.isfourthchild ?? false,
                    OrgId = st.OrgId ?? 0,
                    isactive = st.isactive,
                    accountname=st.accountname??"",
                    AuditKey=st.AuditKey??""
                   
                }
            ).FirstOrDefaultAsync(x => x.isactive == true && x.OrgId == _context.CurrentOrg() && x.Id==Id);
            //if (studentgetbyId == null)
            //    throw new Exception("Student not found");

            return studentgetbyId?? new StudentViewModel();
        }

        public async Task<List<StudentViewModel>> GetStudentList()
        {
            var query = await (
                from st in _context.Students

                join cat in _context.Categories
                    on st.CategoryId equals cat.id into catJoin
                from cat in catJoin.DefaultIfEmpty()

                join std in _context.Standards
                    on st.StandardId equals std.id into stdJoin
                from std in stdJoin.DefaultIfEmpty()

                join div in _context.Divisions
                    on st.DivisionId equals div.id into divJoin
                from div in divJoin.DefaultIfEmpty()

                join bloodgrp in _context.BloodGroups
                    on st.BloodgroupId equals bloodgrp.id into bloodJoin
                from bloodgrp in bloodJoin.DefaultIfEmpty()

                join cast in _context.Castes
                    on st.CastId equals cast.id into castJoin
                from cast in castJoin.DefaultIfEmpty()

                join subcast in _context.SubCastes
                    on st.SubCastId equals subcast.id into subJoin
                from subcast in subJoin.DefaultIfEmpty()

                join religion in _context.Religions
                    on st.ReligionId equals religion.id into relJoin
                from religion in relJoin.DefaultIfEmpty()

                join country in _context.countries
                    on st.CountryId equals country.Id into countryJoin
                from country in countryJoin.DefaultIfEmpty()

                join state in _context.States
                    on st.StateId equals state.id into stateJoin
                from state in stateJoin.DefaultIfEmpty()

                join city in _context.cityModels
                    on st.CityId equals city.Id into cityJoin
                from city in cityJoin.DefaultIfEmpty()

                join shift in _context.Shifts
                    on st.ShiftId equals shift.id into shiftJoin
                from shift in shiftJoin.DefaultIfEmpty()

                join admissiontype in _context.AdmissionTypes
                    on st.AdminssionTypeId equals admissiontype.id into admJoin
                from admissiontype in admJoin.DefaultIfEmpty()

                join birthcountry in _context.countries
                    on st.BirthCountryId equals birthcountry.Id into bCountryJoin
                from birthcountry in bCountryJoin.DefaultIfEmpty()

                join birthstate in _context.States
                    on st.BirthStateId equals birthstate.id into bStateJoin
                from birthstate in bStateJoin.DefaultIfEmpty()

                join schoolsectionmstr in _context.Sections
                    on st.schoolsectionId equals schoolsectionmstr.id into secJoin
                from schoolsectionmstr in secJoin.DefaultIfEmpty()

                join house in _context.Houses
                    on st.HouseId equals house.id into houseJoin
                from house in houseJoin.DefaultIfEmpty()

                select new StudentViewModel
                {
                    Id = st.Id,
                    StandardId=st.StandardId??0,
                    DivisionId=st.DivisionId??0,
                    BloodgroupId=st.BloodgroupId??0,
                    CastId=st.CastId??0,
                    SubCastId=st.SubCastId??0,
                    ReligionId=st.ReligionId??0,
                    CategoryId=st.CategoryId??0,
                    ShiftId=st.ShiftId??0,
                    AdminssionTypeId=st.AdminssionTypeId??0,
                    BirthCountryId=st.BirthCountryId??0,
                    BirthStateId=st.BirthStateId??0,
                    schoolsectionId=st.schoolsectionId??0,
                    HouseId=st.HouseId??0,
                    house = house.house ?? "",
                    studentid = st.studentid??"",
                    fname = st.fname??"",
                    lname = st.lname??"",
                    mname = st.mname??"",
                    fullname = st.fullname??"",
                    category = cat.category ?? "",
                    std = std.std ?? "",
                    div = div.div ?? "",
                    bloodgroup = bloodgrp.bloodgrp ?? "",
                    caste = cast.caste ?? "",
                    subcaste = subcast.subcaste ?? "",
                    religion = religion.religion ?? "",
                    CountryName = country.CountryName ?? "",
                    StateName = state.state ?? "",
                    CityName = city.CityName ?? "",
                    shiftname = shift.shiftname ?? "",
                    admissiontype = admissiontype.admissiontype ?? "",
                    birthcountry = birthcountry.CountryName ?? "",
                    schoolsection = schoolsectionmstr.sectionname ?? "",
                    dob = st.dob,
                    rollno = st.rollno ??null,
                    grno = st.grno,
                    gender = st.gender,
                    //subjectslist=st.subjects??"",
                    email = st.email ?? null,
                    dobwords = st.dobwords ?? null,
                    address = st.address ?? "",
                    pin = st.pin ?? "",
                    fathername = st.fathername??"",
                    mothername = st.mothername,
                    mothertongue = st.mothertongue ?? "",
                    doa = st.doa ??"",
                    photopath = st.photopath??"",
                    cardid = st.cardid??"",
                    validfrom = st.validfrom??"",
                    validto = st.validto??"",
                    sms = st.sms ?? false,      
                    contact2 = st.contact2??"",
                    aadharcard = st.aadharcard??"",
                    bankname = st.bankname ?? "",
                    bankacc = st.bankacc ?? "",
                    cid = st.cid ?? "",
                    fingerid = st.fingerid??"",
                    freeshiptype = st.freeshiptype??"",
                    status = st.status ?? "",
                    otp = st.otp??"",
                    subjects = st.subjects??"",
                    placeofbirth = st.placeofbirth ?? "",
                    birthtaluka = st.birthtaluka ?? "",
                    libraryid = st.libraryid ?? "",
                    uniformid = st.uniformid ?? "",
                    lastschool = st.lastschool ?? "",
                    progress = st.progress ?? "",
                    dateofleaving = st.dateofleaving,
                    lcno = st.lcno ?? "",
                    conduct = st.conduct ?? "",
                    remark = st.remark ?? "",
                    admissionstd = st.admissionstd ?? "",
                    iqld = st.iqld ?? "",
                    academicyear = st.academicyear ?? "",
                    stdstudying = st.stdstudying ?? "",
                   ispromoted=st.ispromoted??"",
                   saralid=st.saralid??"",
                   reasonforleaving=st.reasonforleaving??"",
                  feesinstallment=st.feesinstallment??"",
                  digitaluniform=st.digitaluniform??"",
                  childtracker=st.childtracker??"",
                  entrydate=st.entrydate??"",
                  digitalnotebook=st.digitalnotebook??"",
                  stdstudyinginwords = st.stdstudyinginwords??"",
                  webphotopath=st.webphotopath??"",
                  whatsapp = st.whatsapp??false,
                  isfourthchild=st.isfourthchild??false,
                  OrgId=st.OrgId??0,
                  isactive=st.isactive,
                  AuditKey=st.AuditKey??""
                } 
            ).Where(x=>x.isactive==true && x.OrgId==_context.CurrentOrg()).ToListAsync();

            return query;
        }




    }

}
