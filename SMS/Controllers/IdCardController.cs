using AutoMapper;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Office.CustomUI;
using DocumentFormat.OpenXml.Office2010.CustomUI;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.EF;
using SMS.Models.Database.IdCards;
using SMS.Models.Database.Student;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.IdCards;
using SMS.Models.ViewModels.Masters;
using SMS.Models.ViewModels.Student;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SMS.Controllers
{
    public class IdCardController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;
        readonly IWebHostEnvironment _hostingEnvironment;

        public IdCardController(IConfiguration configuration, IMapper mapper, IWebHostEnvironment hostingEnvironment, SMSAppDBContext context)
        {
            _configuration = configuration;
            _mapper = mapper;
            _hostingEnvironment = hostingEnvironment;
            _context = context;
        }

        public IActionResult Print()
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
            if (entities != null && entities.Count > 0)
            {
                entities.ForEach(e => e.photopath = _configuration.GetSection("StudentsPhotoPath").Value + GetSchoolName() + "//" + e.photopath);
            }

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
           // var _context = GetContext(); 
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
                                                    && (!string.IsNullOrWhiteSpace(searchModel.StudentName) ? x.fullname == searchModel.StudentName : x.fullname == x.fullname)
                                                    && ((searchModel.CheckCards == true) ? x.cardid == null || x.cardid == "" : x.cardid == x.cardid)
                                                    && ((searchModel.CheckPhotos == true) ? x.photopath == null || x.photopath == "" : x.cardid == x.cardid)
                                                    ).OrderBy(s => s.std).ThenBy(s => s.div).ToList();
            }
            else
            {
                // return _context.IdCards.Where(x => x.academicyear == GetAcademicYear()).OrderBy(s => s.std).ThenBy(s => s.div).ToList();
                return new List<IdCardDataModel>();
            }
        }

        [RequestFormLimits(ValueCountLimit = Int32.MaxValue)]

        public IActionResult PrintRead(string draw, string start, int length)
        {
            // Sort Column Name  
            var sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
            // Sort Column Direction ( asc ,desc)  
            var sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
            // Search Value from (Search box)  
            var searchValue = Request.Form["search[value]"].FirstOrDefault();

            int skip = start != null ? Convert.ToInt32(start) : 0;
            int recordsTotal = 0;

            var Ids = (!string.IsNullOrEmpty(Request.Form["StudentIds"])) ? Convert.ToString(Request.Form["StudentIds"]).Trim() : string.Empty;
            var entities = GetStudentByIds(Ids);
            if (entities != null && entities.Count > 0)
            {
                entities.ForEach(e => e.photopath = _configuration.GetSection("StudentsPhotoPath").Value  + GetSchoolName() + "//" + e.photopath);
            }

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

        public List<IdCardDataModel> GetStudentByIds(string Ids)
        {
            var studentIds = Ids.Split(",").ToList<string>();
            if (studentIds != null && studentIds.Count > 0)
            {
                return _context.IdCards
                         .Where(x => x.academicyear == GetAcademicYear()
                                     && studentIds.Contains(x.Id.ToString())).ToList();
            }
            return new List<IdCardDataModel>();
        }

        public IActionResult ExportToExcel(string Students)
        {
            var students = GetStudentByIds(Students);
            var dtTable = ToDataTable(students);
            if (dtTable != null && dtTable.Rows.Count > 0)
            {
                dtTable.Columns.Remove("ID");
                dtTable.Columns.Remove("STUDENTID");
                dtTable.Columns.Remove("ISACTIVE");
                dtTable.Columns.Remove("CREATEDON");
                dtTable.Columns.Remove("CREATEDBY");
                dtTable.Columns.Remove("LASTUPDATEDON");
                dtTable.Columns.Remove("LASTUPDATEDBY");
            }
            var fileBytes = ExportToCSVFileOpenXML(dtTable);
            string fileName = "Student_IdCards_Data_Export_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";
            string path = System.IO.Path.Combine(_configuration.GetSection("ExportAttachments").Value, fileName);
            System.IO.File.WriteAllBytes(path, fileBytes);
            return Json(new ExportFileRespoonse { status = "success", file = fileName });
        }

        public IActionResult DownloadExcel(string FileName)
        {
            return File(System.IO.File.ReadAllBytes(System.IO.Path.Combine(_configuration.GetSection("ExportAttachments").Value, FileName)), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", FileName);
        }

        [AllowAnonymous]
        [HttpPost]
        public IActionResult PrintCards(StudentSearchModel searchModel)
        {
            var s_jobname = string.Empty;
            if (!string.IsNullOrEmpty(searchModel.jobname) && !string.IsNullOrEmpty(searchModel.jobtype))
            {
                s_jobname = DateTime.Now.ToString(_configuration.GetSection("DateFormt").Value) + "_" + searchModel.jobname;

                var jobentries = _context.IdCardJobs.Where(j => j.jobname == s_jobname && j.jobtype == searchModel.jobtype);
                if (jobentries != null && jobentries.Count() > 0)
                {
                    foreach (var jobentry in jobentries)
                    {
                        _context.Remove(jobentry);
                    }
                    _context.SaveChanges();
                }

                foreach (var studentid in searchModel.StudentIds.Split(","))
                {

                    _context.IdCardJobs.Add(new IdCardJobModel
                    {
                        comment = (!string.IsNullOrEmpty(searchModel.jobcomment)) ? searchModel.jobcomment : string.Empty,
                        createdon = DateTime.Now,
                        createdby = GetUsername(),
                        jobname = s_jobname,
                        jobtype = searchModel.jobtype,
                        academicyear = GetAcademicYear(),
                        studentid = Convert.ToInt16(studentid),
                    });
                }
                _context.SaveChanges();
            }

            var idCardViewModel = new IdCardViewModel();
            idCardViewModel.Students = _mapper.Map<List<IdCardDataViewModel>>(GetStudentByIds(searchModel.StudentIds));
            idCardViewModel.SchoolDetails = _mapper.Map<SchoolMasterViewModel>(_context.Schools.FirstOrDefault());
            idCardViewModel.Logo = string.Empty;
            idCardViewModel.Sign = string.Empty;
            idCardViewModel.Card = string.Empty;
            idCardViewModel.JobName = s_jobname;
            if (idCardViewModel.Students == null || idCardViewModel.Students.Count == 0)
            {
                return Json("NoRecords");
            }
            else
            {
                var cardorientation = string.Empty;

                foreach (var student in idCardViewModel.Students)
                {
                    idCardViewModel.Color = string.Empty;
                    idCardViewModel.Font = string.Empty;
                    student.photopath = _configuration.GetSection("StudentsPhotoPath").Value + GetSchoolName() + "//" + student.photopath;
                    if (!string.IsNullOrEmpty(student.dob))
                    {
                        student.dob = DateTime.Parse(student.dob).ToString(_configuration.GetSection("DateFormt").Value);
                    }
                    var idcardsettings = _context.IdCardSettings.Where(i => i.std == student.std).FirstOrDefault();
                    if (idcardsettings != null)
                    {
                        idCardViewModel.Color = idcardsettings.color;
                        idCardViewModel.Font = idcardsettings.font;
                        idCardViewModel.FontSize = (idcardsettings.fontsize == null) ? string.Empty : Convert.ToUInt16(idcardsettings.fontsize).ToString();

                        var cardPath = _hostingEnvironment.WebRootPath + _configuration.GetSection("SchoolDocs").Value + GetSchoolName() + "\\" + idcardsettings.backgroundimage;
                        if (System.IO.File.Exists(cardPath))
                        {
                            byte[] imageArray = System.IO.File.ReadAllBytes(cardPath);
                            idCardViewModel.Card = "data:image/jpeg;base64," + Convert.ToBase64String(imageArray);
                        }
                        else
                        {
                            // idCardViewModel.Logo = "data:image/png;base64,/img/SCANIDlogo.png";
                        }
                        cardorientation = idcardsettings.orientation;
                    }
                }

                if (cardorientation == "Horizontal")
                {
                    return new Rotativa.AspNetCore.ViewAsPdf("Horizontal", idCardViewModel)
                    {
                        PageSize = Rotativa.AspNetCore.Options.Size.A4,
                        PageMargins = new Rotativa.AspNetCore.Options.Margins(2, 8, 2, 8),
                        CustomSwitches = "--disable-smart-shrinking"
                    };
                }
                else
                {
                    return new Rotativa.AspNetCore.ViewAsPdf("Vertical", idCardViewModel)
                    {
                        PageSize = Rotativa.AspNetCore.Options.Size.A4,
                        PageOrientation = Rotativa.AspNetCore.Options.Orientation.Landscape,
                        PageMargins = new Rotativa.AspNetCore.Options.Margins(2, 2, 2, 2),
                        CustomSwitches = "--disable-smart-shrinking"
                    };
                }
            }
        }


        //[AllowAnonymous]
        //[HttpPost]
        //public IActionResult PrintCards(StudentSearchModel searchModel)
        //{
        //    var idCardViewModel = new IdCardViewModel();
        //    idCardViewModel.Students = _mapper.Map <List<StudentViewModel>>(GetStudents(searchModel));
        //    idCardViewModel.SchoolDetails = _mapper.Map<SchoolMasterViewModel>(_context.Schools.FirstOrDefault());
        //    idCardViewModel.Logo = string.Empty;
        //    idCardViewModel.Sign = string.Empty;
        //    idCardViewModel.Card = string.Empty;
        //    if (idCardViewModel.SchoolDetails != null && !string.IsNullOrEmpty(idCardViewModel.SchoolDetails.logopath))
        //    {
        //        var logoPath = _hostingEnvironment.WebRootPath + _configuration.GetSection("SchoolDocs").Value + idCardViewModel.SchoolDetails.logopath;
        //        if (System.IO.File.Exists(logoPath))
        //        {
        //            byte[] imageArray = System.IO.File.ReadAllBytes(logoPath);
        //            idCardViewModel.Logo = "data:image/png;base64," + Convert.ToBase64String(imageArray);
        //        }
        //        else
        //        {
        //            idCardViewModel.Logo = "data:image/png;base64,/img/SCANIDlogo.png";
        //        }
        //    }
        //    if (idCardViewModel.SchoolDetails != null && !string.IsNullOrEmpty(idCardViewModel.SchoolDetails.cardbackground))
        //    {
        //        var cardPath = _hostingEnvironment.WebRootPath + _configuration.GetSection("SchoolDocs").Value + idCardViewModel.SchoolDetails.cardbackground;
        //        if (System.IO.File.Exists(cardPath))
        //        {
        //            byte[] imageArray = System.IO.File.ReadAllBytes(cardPath);
        //            idCardViewModel.Card = "data:image/jpeg;base64," + Convert.ToBase64String(imageArray);
        //        }
        //        else
        //        {
        //            // idCardViewModel.Logo = "data:image/png;base64,/img/SCANIDlogo.png";
        //        }
        //    }
        //    if (idCardViewModel.SchoolDetails != null && !string.IsNullOrEmpty(idCardViewModel.SchoolDetails.principalsignpath))
        //    {
        //        var signPath = _hostingEnvironment.WebRootPath + _configuration.GetSection("SchoolDocs").Value + idCardViewModel.SchoolDetails.principalsignpath;
        //        if (System.IO.File.Exists(signPath))
        //        {
        //            byte[] imageArray = System.IO.File.ReadAllBytes(signPath);
        //            idCardViewModel.Sign = "data:image/png;base64," + Convert.ToBase64String(imageArray);
        //        }
        //        else
        //        {
        //            // idCardViewModel.Sign = "data:image/png;base64,/img/SCANIDlogo.png";
        //        }
        //    }
        //    if (idCardViewModel.Students == null || idCardViewModel.Students.Count == 0)
        //    {
        //        return Json("NoRecords");
        //    }
        //    else
        //    {
        //        idCardViewModel.Students.ForEach(e => e.photopath = _configuration.GetSection("StudentsPhotoPath").Value + e.photopath);
        //        return new Rotativa.AspNetCore.ViewAsPdf("PrintCards", idCardViewModel)
        //        {
        //            PageMargins = new Rotativa.AspNetCore.Options.Margins(0, 0, 0, 0)
        //        };
        //    }
        //}

        private StudentSearchModel getSearchMasters(StudentSearchModel model)
        {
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
                Name = s.std,
                Value = s.std,
            }).Distinct().OrderBy(a => a.Name).ToList();

            model.Divisions = students.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).Distinct().OrderBy(a => a.Name).ToList();

            model.GrNos = students.Where(s => !string.IsNullOrEmpty(s.grno)).Select(s =>
            new ValuePairModel
            {
                Name = s.grno,
                Value = s.grno,
            }).OrderBy(a => a.Name).Distinct().ToList();

            model.FullNames = students.Where(s => !string.IsNullOrEmpty(s.fullname)).Select(s =>
            new ValuePairModel
            {
                Name = s.fullname,
                Value = s.fullname,
            }).OrderBy(a => a.Name).Distinct().ToList();

            model.JobTypes = new List<ValuePairModel>
            {
                new ValuePairModel{ Name = "Print", Value = "Print"},
                new ValuePairModel{ Name = "Reprint", Value = "Reprint"},
            };

            model.Jobs = _context.IdCardJobs.Where(s => s.academicyear == GetAcademicYear()).OrderBy(c => c.createdon).Select(s =>
            new ValuePairModel
            {
                Name = s.jobname,
                Value = s.jobname.ToString(),
            }).Distinct().ToList();

            return model;
        }

    }
}
