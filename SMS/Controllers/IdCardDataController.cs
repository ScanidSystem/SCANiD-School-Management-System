using AutoMapper;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Extensions.Configuration;
using SMS.EF;
using SMS.Models.Database.IdCards;
using SMS.Models.Database.Masters;
using SMS.Models.Database.Student;
using SMS.Models.Lookups;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Generic;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.IdCards;
using SMS.Models.ViewModels.Masters;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace SMS.Controllers
{
    public class IdCardDataController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;
        readonly IWebHostEnvironment _hostingEnvironment;

        public IdCardDataController(IConfiguration configuration, IMapper mapper, IWebHostEnvironment hostingEnvironment, SMSAppDBContext context)
        {
            _configuration = configuration;
            _mapper = mapper;
            _hostingEnvironment = hostingEnvironment;
            _context = context;
        }

        public IActionResult Import()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Import(ExcelImportModel model)
        {
            //var _context = GetContext();
            var fileId = Guid.NewGuid();
            string FileExtension = Path.GetExtension(model.Attachment.FileName);

            string fileName = "Student_IdCards_Data_Import_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";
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

                    var items = ConvertToList<IdCardDataModel>(dataTable);

                    if (items.Count > 0)
                    {
                        if (ErrorMessage.Count == 0)
                        {
                            foreach (var item in items)
                            {

                                var existingEntry = _context.IdCards.Where(i => i.std == item.std && i.grno == item.grno && i.academicyear == item.academicyear).FirstOrDefault();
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
                                    item.city = (!string.IsNullOrEmpty(item.city)) ? item.city : string.Empty;
                                    item.pin = (!string.IsNullOrEmpty(item.pin)) ? item.pin : string.Empty;
                                    item.state = (!string.IsNullOrEmpty(item.state)) ? item.state : string.Empty;

                                    item.isactive = true;
                                    item.createdon = DateTime.Now;
                                    item.createdby = GetUsername();
                                    item.lastupdatedon = DateTime.Now;
                                    item.lastupdatedby = GetUsername();
                                    _context.IdCards.Add(item);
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
                                    existingEntry.city = item.city;
                                    existingEntry.state = item.state;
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
                                    existingEntry.birthstate = item.birthstate;
                                    existingEntry.birthcountry = item.birthcountry;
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
                                    existingEntry.house = item.house;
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
                                    existingEntry.city = (!string.IsNullOrEmpty(item.city)) ? item.city : string.Empty;
                                    existingEntry.pin = (!string.IsNullOrEmpty(item.pin)) ? item.pin : string.Empty;
                                    existingEntry.state = (!string.IsNullOrEmpty(item.state)) ? item.state : string.Empty;
                                    existingEntry.isactive = true;
                                    existingEntry.lastupdatedon = DateTime.Now;
                                    existingEntry.lastupdatedby = GetUsername();
                                    _context.IdCards.Update(existingEntry);
                                }
                            }
                            _context.SaveChanges();
                            string message = "Total records affected with File Import = " + items.Count;
                            TempData["SuccessMessage"] = message;
                            return RedirectToAction("datacorrection", "idcarddata");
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

        public IActionResult DataCorrection()
        {
            if (TempData["SuccessMessage"] != null && !string.IsNullOrEmpty(TempData["SuccessMessage"].ToString()))
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"];
            }
            var model = getSearchMasters(new StudentSearchModel());
            return View(model);
        }

        [HttpPost]
        public IActionResult DataCorrection(List<IdCardDataModel> students)
        {
            if (students != null && students.Count > 0)
            {
                //var _context = GetContext();
                var imagePrefixEntry = _context.IdCardImageSettings.FirstOrDefault();
                foreach (var student in students)
                {
                    var existingentry = _context.IdCards.Where(i => i.Id == student.Id).FirstOrDefault();
                    if (existingentry != null)
                    {
                        existingentry.grno = student.grno;
                        existingentry.std = (!string.IsNullOrEmpty(student.std)) ? student.std : string.Empty;
                        existingentry.div = (!string.IsNullOrEmpty(student.div)) ? student.div : string.Empty;
                        existingentry.rollno = (!string.IsNullOrEmpty(student.rollno)) ? student.rollno : string.Empty;
                        existingentry.contact2 = (!string.IsNullOrEmpty(student.contact2)) ? student.contact2 : string.Empty;
                        existingentry.fname = (!string.IsNullOrEmpty(student.fname)) ? char.ToUpper(student.fname[0]) + student.fname.Substring(1).ToLower() : string.Empty;
                        existingentry.mname = (!string.IsNullOrEmpty(student.mname)) ? char.ToUpper(student.mname[0]) + student.mname.Substring(1).ToLower() : string.Empty;
                        existingentry.lname = (!string.IsNullOrEmpty(student.lname)) ? char.ToUpper(student.lname[0]) + student.lname.Substring(1).ToLower() : string.Empty;
                        existingentry.fullname = existingentry.fname + " " + existingentry.mname + " " + existingentry.lname;
                        existingentry.mobile = (!string.IsNullOrEmpty(student.mobile)) ? student.mobile : string.Empty;
                        if (!string.IsNullOrEmpty(student.photopath))
                        {
                            if (imagePrefixEntry != null)
                            {
                                if (!student.photopath.Contains(imagePrefixEntry.prefix))
                                {
                                    existingentry.photopath = (!string.IsNullOrEmpty(student.photopath)) ? imagePrefixEntry.prefix + student.photopath + imagePrefixEntry.imageextension : string.Empty;
                                    existingentry.webphotopath = (!string.IsNullOrEmpty(existingentry.photopath)) ? Path.Combine(_configuration["StudentsPhotoPath"].ToString() + GetSchoolName() + "//", existingentry.photopath) : string.Empty;
                                }
                            }
                            else
                            {
                                existingentry.photopath = (!string.IsNullOrEmpty(student.photopath)) ? student.photopath : string.Empty;
                                existingentry.webphotopath = (!string.IsNullOrEmpty(existingentry.photopath)) ? Path.Combine(_configuration["StudentsPhotoPath"].ToString() + GetSchoolName() + "//", existingentry.photopath) : string.Empty;
                            }
                        }
                        else
                        {
                            existingentry.photopath = string.Empty;
                            existingentry.webphotopath = string.Empty;
                        }
                        existingentry.cardid = (!string.IsNullOrEmpty(student.cardid)) ? student.cardid : string.Empty;
                        existingentry.dob = (!string.IsNullOrEmpty(student.dob)) ? student.dob : string.Empty;
                        existingentry.address = (!string.IsNullOrEmpty(student.address)) ? student.address : string.Empty;
                        _context.IdCards.Update(existingentry);
                    }
                }
                _context.SaveChanges();
                return Json(ResponseMessages.success);
            }
            return Json(ResponseMessages.error);
        }

        [HttpGet]
        public IActionResult DataCorrectionImport()
        {
            return View();
        }

        [HttpPost]
        public IActionResult DataCorrectionImport(ExcelImportModel model)
        {
            //var _context = GetContext();
            var fileId = Guid.NewGuid();
            string FileExtension = Path.GetExtension(model.Attachment.FileName);

            string fileName = "DataCorrection_Data_Import_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";
            string filePath = Path.Combine(_configuration.GetSection("ExportAttachments").Value, fileName);
            using (var fstream = new FileStream(filePath, FileMode.Create))
            {
                model.Attachment.CopyTo(fstream);
                fstream.Flush();
            }
            List<string> ErrorMessage = new List<string>();
            try
            {
                var imagePrefixEntry = _context.IdCardImageSettings.FirstOrDefault();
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
                    if (!dataTable.Columns.Contains("CONTACT2"))
                        ErrorMessage.Add("Excel file is missing CONTACT2 column");

                    //
                    if (!dataTable.Columns.Contains("PHOTOPATH"))
                        ErrorMessage.Add("Excel file is missing PHOTOPATH column");
                    if (!dataTable.Columns.Contains("CARDID"))
                        ErrorMessage.Add("Excel file is missing CARDID column");
                    if (!dataTable.Columns.Contains("ADDRESS"))
                        ErrorMessage.Add("Excel file is missing ADDRESS column");
                    if (!dataTable.Columns.Contains("DOB"))
                        ErrorMessage.Add("Excel file is missing DOB column");

                    dataTable = dataTable.Rows
                    .Cast<DataRow>()
                    .Where(row => !row.ItemArray.All(field => field is DBNull ||
                                                     string.IsNullOrWhiteSpace(field as string)))
                    .CopyToDataTable();

                    var items = ConvertToList<IdCardDataModel>(dataTable);

                    if (items.Count > 0)
                    {
                        var grMissings = items.Where(s => string.IsNullOrEmpty(s.grno));
                        if (grMissings.Any())
                        {
                            ErrorMessage.Add("Gr Numbers are missing for some of the records");
                        }

                        var stdMissings = items.Where(s => string.IsNullOrEmpty(s.std));
                        if (stdMissings.Any())
                        {
                            ErrorMessage.Add("Std is missing for some of the records");
                        }

                        var divMissings = items.Where(s => string.IsNullOrEmpty(s.div));
                        if (divMissings.Any())
                        {
                            ErrorMessage.Add("Std is missing for some of the records");
                        }

                        var mobileMissing = items.Where(s => string.IsNullOrEmpty(s.mobile)
                                            || s.mobile.Length < 10);
                        if (mobileMissing.Any())
                        {
                            ErrorMessage.Add("Mobile No can not be blank and less than 10 digits");
                        }

                        var duplicateCards = items.Where(c => c.cardid != "0").GroupBy(x => x.cardid)
                                          .Where(g => g.Count() > 1)
                                          .Select(y => y.Key)
                                          .ToList();

                        if (duplicateCards.Any())
                        {
                            ErrorMessage.Add("Card Ids are duplicate for some of the gr number");
                        }

                        var duplicatePhotos = items.Where(a => !string.IsNullOrEmpty(a.photopath))
                                          .GroupBy(x => x.photopath)
                                          .Where(g => g.Count() > 1)
                                          .Select(y => y.Key)
                                          .ToList();

                        if (duplicatePhotos.Any())
                        {
                            ErrorMessage.Add("Photopaths are duplicate for some of the gr number");
                        }

                        //var missingPhotos = items.Where(a => string.IsNullOrEmpty(a.photopath));
                        //if(missingPhotos.Any())
                        //{
                        //    ErrorMessage.Add("Photopath is blank for some of the gr number");
                        //}

                        if (ErrorMessage.Count == 0)
                        {
                            foreach (var item in items)
                            {
                                var existingEntry = _context.IdCards.Where(i => i.std == item.std && i.grno == item.grno && i.academicyear == item.academicyear).FirstOrDefault();
                                if (existingEntry != null)
                                {
                                    existingEntry.fname = (!string.IsNullOrEmpty(item.fname)) ? char.ToUpper(item.fname[0]) + item.fname.Substring(1).ToLower() : string.Empty;
                                    existingEntry.mname = (!string.IsNullOrEmpty(item.mname)) ? char.ToUpper(item.mname[0]) + item.mname.Substring(1).ToLower() : string.Empty;
                                    existingEntry.lname = (!string.IsNullOrEmpty(item.lname)) ? char.ToUpper(item.lname[0]) + item.lname.Substring(1).ToLower() : string.Empty;
                                    existingEntry.fullname = item.fname + " " + item.mname + " " + item.lname;

                                    existingEntry.std = (!string.IsNullOrEmpty(item.std)) ? item.std : string.Empty;
                                    existingEntry.div = (!string.IsNullOrEmpty(item.div)) ? item.div : string.Empty;
                                    existingEntry.rollno = item.rollno;

                                    existingEntry.address = (!string.IsNullOrEmpty(item.address)) ? item.address : string.Empty;
                                    existingEntry.academicyear = item.academicyear;

                                    existingEntry.mobile = (!string.IsNullOrEmpty(item.mobile)) ? item.mobile : string.Empty;
                                    existingEntry.contact2 = (!string.IsNullOrEmpty(item.contact2)) ? item.contact2 : string.Empty;

                                    // existingEntry.photopath = (!string.IsNullOrEmpty(item.photopath)) ? item.photopath : string.Empty;
                                    if (!string.IsNullOrEmpty(item.photopath))
                                    {
                                        if (imagePrefixEntry != null)
                                        {
                                            if (!item.photopath.Contains(imagePrefixEntry.prefix))
                                            {
                                                existingEntry.photopath = (!string.IsNullOrEmpty(item.photopath)) ? imagePrefixEntry.prefix + item.photopath + imagePrefixEntry.imageextension : string.Empty;
                                                existingEntry.webphotopath = (!string.IsNullOrEmpty(existingEntry.photopath)) ? Path.Combine(_configuration["StudentsPhotoPath"].ToString() + GetSchoolName() + "//", existingEntry.photopath) : string.Empty;
                                            }
                                        }
                                        else
                                        {
                                            existingEntry.photopath = (!string.IsNullOrEmpty(item.photopath)) ? item.photopath : string.Empty;
                                            existingEntry.webphotopath = (!string.IsNullOrEmpty(existingEntry.photopath)) ? Path.Combine(_configuration["StudentsPhotoPath"].ToString() + GetSchoolName() + "//", existingEntry.photopath) : string.Empty;
                                        }
                                    }
                                    else
                                    {
                                        existingEntry.photopath = string.Empty;
                                        existingEntry.webphotopath = string.Empty;
                                    }
                                    existingEntry.cardid = (!string.IsNullOrEmpty(item.cardid)) ? item.cardid : string.Empty;
                                    existingEntry.dob = (!string.IsNullOrEmpty(item.dob)) ? item.dob : string.Empty;

                                    existingEntry.isactive = true;
                                    existingEntry.lastupdatedon = DateTime.Now;
                                    existingEntry.lastupdatedby = GetUsername();
                                    _context.IdCards.Update(existingEntry);
                                }
                            }
                            _context.SaveChanges();
                            string message = "Total records affected with File Import = " + items.Count;
                            TempData["SuccessMessage"] = message;
                            return RedirectToAction("datacorrection", "idcarddata");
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

        public IActionResult ExportDataCorrectionExcel(StudentSearchModel searchModel)
        {
            if (searchModel == null) searchModel = new StudentSearchModel();
            var students = _mapper.Map<List<DataCorrectionExportModel>>(GetStudents(searchModel));
            var dtTable = ToDataTable(students);
            var fileBytes = ExportToCSVFileOpenXML(dtTable);
            string fileName = "DataCorrection_Data_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";
            string path = Path.Combine(_configuration.GetSection("ExportAttachments").Value, fileName);
            System.IO.File.WriteAllBytes(path, fileBytes);
            return Json(new ExportFileRespoonse { status = "success", file = fileName });
        }

        public IActionResult DownloadDataCorrectionExcel(string FileName)
        {
            return File(System.IO.File.ReadAllBytes(Path.Combine(_configuration.GetSection("ExportAttachments").Value, FileName)), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", FileName);
        }

        private StudentSearchModel getSearchMasters(StudentSearchModel model)
        {
            var _context = GetContext();
            var students = _context.IdCards.Where(s => s.academicyear == GetAcademicYear() && s.isactive == true);

            //model.RFIDs = students.Where(s => !string.IsNullOrEmpty(s.cardid)).Select(s =>
            //new ValuePairModel
            //{
            //    Name = s.cardid,
            //    Value = s.cardid,
            //}).OrderBy(a => a.Name).Distinct().ToList();

            // model.FNames = students.Where(s => !string.IsNullOrEmpty(s.fname)).Select(s =>
            //new ValuePairModel
            //{
            //    Name = s.fname,
            //    Value = s.fname,
            //}).OrderBy(a => a.Name).Distinct().ToList();


            // model.MNames = students.Where(s => !string.IsNullOrEmpty(s.mname)).Select(s =>
            //new ValuePairModel
            //{
            //    Name = s.mname,
            //    Value = s.mname,
            //}).OrderBy(a => a.Name).Distinct().ToList();

            // model.LNames = students.Where(s => !string.IsNullOrEmpty(s.lname)).Select(s =>
            //new ValuePairModel
            //{
            //    Name = s.lname,
            //    Value = s.lname,
            //}).OrderBy(a => a.Name).Distinct().ToList();

            model.Classes = students.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std ?? string.Empty,
                Value = s.std ?? string.Empty,
            }).Distinct().OrderBy(a => a.Name).ToList();

            model.Divisions = students.Where(a => a.isactive == true).Select(s => new ValuePairModel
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

            model.Jobs = _context.IdCardJobs.Where(s => s.academicyear == GetAcademicYear()).OrderBy(c => c.createdon).Select(s =>
            new ValuePairModel
            {
                Name = s.jobname ?? string.Empty,
                Value = s.jobname ?? string.Empty.ToString(),
            }).Distinct().ToList();

            return model;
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
                StudentName = (!string.IsNullOrEmpty(Request.Form["StudentName"])) ? Convert.ToString(Request.Form["StudentName"]).Trim() : string.Empty,
                CheckPhotos = (!string.IsNullOrEmpty(Request.Form["CheckPhotos"])) ? Convert.ToBoolean(Request.Form["CheckPhotos"].ToString()) : false,
                CheckCards = (!string.IsNullOrEmpty(Request.Form["CheckCards"])) ? Convert.ToBoolean(Request.Form["CheckCards"].ToString()) : false,
                JobId = (!string.IsNullOrEmpty(Request.Form["JobId"])) ? Convert.ToString(Request.Form["JobId"]).Trim() : string.Empty,
            };

            var entities = GetStudents(searchModel);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(IdCardDataModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<IdCardDataModel> GetStudents(StudentSearchModel searchModel)
        {
            var _context = GetContext();
            if (!string.IsNullOrEmpty(searchModel.JobId))
            {
                var jobdetails = _context.IdCardJobs.Where(j => j.jobname == searchModel.JobId).Select(j => j.studentid).ToList();
                if (jobdetails.Any())
                {
                    return _context.IdCards
                         .Where(x => x.academicyear == GetAcademicYear()
                                     && ((searchModel.CheckCards == true) ? x.cardid == "" : x.cardid == x.cardid)
                                     && ((searchModel.CheckPhotos == true) ? x.photopath == "" : x.photopath == x.photopath)
                                     && jobdetails.Contains(x.Id)).ToList();
                }
                else
                    return new List<IdCardDataModel>();
            }
            if (!string.IsNullOrEmpty(searchModel.GrNo) || !string.IsNullOrEmpty(searchModel.Class) || !string.IsNullOrEmpty(searchModel.Division)
               || !string.IsNullOrEmpty(searchModel.StudentName) || searchModel.CheckCards == true || searchModel.CheckPhotos == true)
            {
                return _context.IdCards.Where(x => x.academicyear == GetAcademicYear() && (!string.IsNullOrWhiteSpace(searchModel.GrNo) ? x.grno == searchModel.GrNo : x.grno == x.grno)
                                                    && (!string.IsNullOrWhiteSpace(searchModel.Class) ? x.std == searchModel.Class : x.std == x.std)
                                                    && (!string.IsNullOrWhiteSpace(searchModel.RFID) ? x.cardid == searchModel.RFID : x.cardid == x.cardid)
                                                    && (!string.IsNullOrWhiteSpace(searchModel.Division) ? x.div == searchModel.Division : x.div == x.div)
                                                    && (!string.IsNullOrWhiteSpace(searchModel.FName) ? x.fname == searchModel.FName : x.fname == x.fname)
                                                    && (!string.IsNullOrWhiteSpace(searchModel.MName) ? x.mname == searchModel.MName : x.mname == x.mname)
                                                    && (!string.IsNullOrWhiteSpace(searchModel.LName) ? x.lname == searchModel.LName : x.lname == x.lname)
                                                    && (!string.IsNullOrWhiteSpace(searchModel.StudentName) ? x.fullname.Contains(searchModel.StudentName) : x.fullname == x.fullname)
                                                    && ((searchModel.CheckCards == true) ? x.cardid == "" : x.cardid == x.cardid)
                                                    && ((searchModel.CheckPhotos == true) ? x.photopath == "" : x.photopath == x.photopath)
                                                    ).OrderBy(s => s.std).ThenBy(s => s.div).ThenBy(s => s.rollno).ToList();
            }
            else
            {
                return _context.IdCards.Where(x => x.academicyear == GetAcademicYear()).OrderBy(s => s.std).ThenBy(s => s.div).ThenBy(s => s.rollno).ToList();
            }
        }

        public IActionResult ImageSettings()
        {
            var _context = GetContext();
            var model = _mapper.Map<IdCardImageSettingsViewModel>(_context.IdCardImageSettings.FirstOrDefault());
            if (model == null) model = new IdCardImageSettingsViewModel();
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            model.ImageExtensions = new List<ValuePairModel>
            {
                new ValuePairModel{ Name =".jpg", Value = ".jpg" },
                new ValuePairModel{ Name =".jpeg", Value = ".jpeg" },
                new ValuePairModel{ Name =".png", Value = ".png" },
                new ValuePairModel{ Name =".gif", Value = ".gif" },
                new ValuePairModel{ Name =".jpg", Value = ".svg" },
                new ValuePairModel{ Name =".jpg", Value = ".webp" },
                new ValuePairModel{ Name =".jpg", Value = ".tiff" },
            }.OrderBy(a => a.Name).ToList();
            return View(model);
        }

        [HttpPost]
        public IActionResult ImageSettings(IdCardImageSettingsViewModel model)
        {
            var _context = GetContext();
            if (model.id == 0)
            {
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.IdCardImageSettings.Add(_mapper.Map<IdCardImageSettingsModel>(model));
                _context.SaveChanges();
            }
            else
            {
                var entry = _context.IdCardImageSettings.Where(m => m.id == model.id).FirstOrDefault();
                if (entry != null)
                {
                    entry.prefix = model.prefix;
                    entry.imageextension = model.imageextension;
                    entry.lastupdatedon = DateTime.Now;
                    entry.lastupdatedby = GetUsername();
                    _context.IdCardImageSettings.Update(entry);
                    _context.SaveChanges();
                }
            }
            TempData["SuccessMessage"] = "Image Settings entry saved successfully";
            return RedirectToAction("ImageSettings");
        }

        public IActionResult ExportToStudentMaster()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ExportToStudents()
        {
            var _context = GetContext();
            var records = _mapper.Map<List<StudentModel>>(_context.IdCards.Where(i => i.academicyear == GetAcademicYear() && i.photopath != null && i.photopath != ""
                         && i.cardid != null && i.cardid != ""));
            var recordsAffected = 0;
            if (records.Any())
            {
                foreach (var student in records)
                {
                    var jobDetails = _context.IdCardJobs.Where(j => j.studentid == student.Id && j.academicyear == GetAcademicYear()).FirstOrDefault();
                    if (jobDetails != null)
                    {
                        recordsAffected++;
                        var existingEntry = _context.Students.Where(s => s.grno == student.grno && s.std == student.std &&
                                            s.academicyear == GetAcademicYear()).FirstOrDefault();
                        if (existingEntry != null)
                        {
                            existingEntry.grno = student.grno;
                            existingEntry.fname = (!string.IsNullOrEmpty(student.fname)) ? char.ToUpper(student.fname[0]) + student.fname.Substring(1).ToLower() : string.Empty;
                            existingEntry.mname = (!string.IsNullOrEmpty(student.mname)) ? char.ToUpper(student.mname[0]) + student.mname.Substring(1).ToLower() : string.Empty;
                            existingEntry.lname = (!string.IsNullOrEmpty(student.lname)) ? char.ToUpper(student.lname[0]) + student.lname.Substring(1).ToLower() : string.Empty;
                            existingEntry.fullname = student.fullname;
                            existingEntry.mobile = (!string.IsNullOrEmpty(student.mobile)) ? student.mobile : string.Empty;
                            existingEntry.photopath = student.photopath;
                            existingEntry.cardid = student.cardid;
                            existingEntry.dob = (!string.IsNullOrEmpty(student.dob)) ? student.dob : string.Empty;
                            existingEntry.address = (!string.IsNullOrEmpty(student.address)) ? student.address : string.Empty;
                            existingEntry.lastupdatedon = DateTime.Now;
                            existingEntry.lastupdatedby = GetUsername();
                            _context.Students.Update(existingEntry);
                        }
                        else
                        {
                            student.Id = 0;
                            student.isactive = true;
                            student.createdon = DateTime.Now;
                            student.createdby = GetUsername();
                            student.lastupdatedon = DateTime.Now;
                            student.lastupdatedby = GetUsername();
                            _context.Students.Add(student);
                        }
                    }
                }
                _context.SaveChanges();
            }
            string message = "Total records affected with Student Export = " + recordsAffected;
            TempData["SuccessMessage"] = message;
            return RedirectToAction("all", "students");
        }
    }
}
