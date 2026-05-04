using AutoMapper;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using SMS.DAL.Interfaces;
using SMS.EF;
using SMS.Helpers;
using SMS.Models.Database.Masters;
using SMS.Models.Database.Staff;
using SMS.Models.Lookups;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;
using SMS.Models.ViewModels.Staff;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;

namespace SMS.Controllers
{
    public class StaffController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;
        private readonly SMSAppDBContext _context;
        private readonly IStaffDBService _staffDBService;


        public StaffController(IConfiguration configuration, IMapper mapper, SMSAppDBContext context, IStaffDBService staffDBService)
        {
            _configuration = configuration;
            _mapper = mapper;
            _context = context;
            _staffDBService = staffDBService;
        }

        public IActionResult ResetPassword()
        {
            
            var staff = _context.Staffs.Where(s => s.isactive == true).ToList();
            ViewBag.Users = staff.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.fname + " - " + s.empcode,
                Value = s.id.ToString(),
            }).Distinct().OrderBy(a => a.Name).ToList();
            return View();
        }

        public IActionResult SetPassowrd(int id, string password)
        {
            if (string.IsNullOrEmpty(password) || id == 0)
            {
                return Json("error");
            }
            
            var staff = _context.Staffs.Where(i => i.id == id).FirstOrDefault();
            if (staff == null) return Json("error");
            string salt = PasswordHelper.GenerateSalt(70);
            string pwdHashed = PasswordHelper.HashPassword(password, salt, 10101, 70);
            staff.password = pwdHashed;
            staff.passwordsalt = salt;
            staff.lastupdatedon = DateTime.Now;
            staff.lastupdatedby = GetUsername();
            _context.Update(staff);
            _context.SaveChanges();
            return Json("success");
        }

        public IActionResult All()
        {
            
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            var staff = _context.Staffs.Where(s => s.isactive == true).ToList();
            if (staff.Any())
            {
                ViewBag.Names = staff.Where(a => a.isactive == true).Select(s => new ValuePairModel
                {
                    Name = s.fname,
                    Value = s.fname,
                }).Distinct().OrderBy(a => a.Name).ToList();
                ViewBag.EmpCodes = staff.Where(a => a.isactive == true).Select(s => new ValuePairModel
                {
                    Name = s.empcode,
                    Value = s.empcode,
                }).Distinct().OrderBy(a => a.Name).ToList();
                ViewBag.Designations = staff.Where(a => a.isactive == true).Select(s => new ValuePairModel
                {
                    Name = s.designation,
                    Value = s.designation,
                }).Distinct().OrderBy(a => a.Name).ToList();
            }
            else
            {
                ViewBag.Names = new List<ValuePairModel>();
                ViewBag.EmpCodes = new List<ValuePairModel>();
                ViewBag.Designations = new List<ValuePairModel>();
            }
          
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

            var searchModel = new StaffSearchModel
            {
                name = (!string.IsNullOrEmpty(Request.Form["name"])) ? Convert.ToString(Request.Form["name"]).Trim() : string.Empty,
                empcode = (!string.IsNullOrEmpty(Request.Form["empcode"])) ? Convert.ToString(Request.Form["empcode"]).Trim() : string.Empty,
                designation = (!string.IsNullOrEmpty(Request.Form["designation"])) ? Convert.ToString(Request.Form["designation"]).Trim() : string.Empty,
            };
            var entities = GetStaffs(searchModel);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(StaffMasterViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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




        private List<StaffMasterViewModel> GetStaffs(StaffSearchModel searchModel)
        {
            
            if (!string.IsNullOrEmpty(searchModel.name) || !string.IsNullOrEmpty(searchModel.designation) || !string.IsNullOrEmpty(searchModel.empcode))
            {
                return _mapper.Map<List<StaffMasterViewModel>>(_context.Staffs.Where(x => x.isactive == true
                                                                && (!string.IsNullOrWhiteSpace(searchModel.name) ? x.fname == searchModel.name : x.fname == x.fname)
                                                                && (!string.IsNullOrWhiteSpace(searchModel.designation) ? x.designation == searchModel.designation : x.designation == x.designation)
                                                                && (!string.IsNullOrWhiteSpace(searchModel.empcode) ? x.empcode == searchModel.empcode : x.empcode == x.empcode)
                                                              ).OrderBy(o => o.empcode).ToList());
            }
            else
            {
                return GetStaff();
                //return _mapper.Map<List<StaffMasterViewModel>>(_context.Staffs.Where(m => m.isactive == true).OrderBy(o => o.empcode).ToList());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.country = new SelectList(_context.countries.Where(x => x.isactive == true).ToList(), "Id", "CountryName");
            ViewBag.state = new SelectList(Enumerable.Empty<dynamic>(), "Id", "State");
            ViewBag.city = new SelectList(Enumerable.Empty<dynamic>(), "Id", "CityName");
            ViewBag.CategoryId = new SelectList(_context.Categories.Where(x => x.isactive == true).ToList(), "id", "category");
            ViewBag.ReligionId= new SelectList(_context.Religions.Where(x => x.isactive == true).ToList(), "id", "religion");
            ViewBag.DesignationId = new SelectList(_context.Designations.Where(x => x.isactive == true).ToList(), "id", "desig");
            ViewBag.CastId = new SelectList(_context.Castes.Where(x => x.isactive == true).ToList(), "id", "caste");
            ViewBag.BloodgroupId = new SelectList(_context.BloodGroups.Where(x => x.isactive == true).ToList(), "id", "bloodgrp");
            ViewBag.ShiftId = new SelectList(_context.Shifts.Where(x => x.isactive == true).ToList(), "id", "shiftname");
            return View(GetMasters(new StaffMasterViewModel()));
        }

        private string AddStudentPhoto(IFormFile StudentImage)
        {
            var studentimage = Guid.NewGuid().ToString();
            var FolderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot" + _configuration["StaffPhotoFolder"].ToString() + "\\" + GetSchoolName());
            studentimage = studentimage + System.IO.Path.GetExtension(StudentImage.FileName);
            var storepath = Path.Combine(FolderPath, studentimage);
            using (Stream fileStream = new FileStream(storepath, FileMode.Create, FileAccess.Write))
            {
                StudentImage.CopyTo(fileStream);
            }
            return studentimage;
        }

        [HttpPost]
        public IActionResult Create(StaffMasterViewModel model)
        {
            if (ModelState.IsValid)
            {
                
                if (_context.Staffs.Where(s => s.isactive == true && s.empcode.ToLower() == model.empcode.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Staff entry with same empcode already exists";
                    return View(GetMasters(model));
                }

                string photo = string.Empty;
                if (model.StudentImage != null && model.StudentImage.Length > 0)
                {
                    photo = AddStudentPhoto(model.StudentImage);
                    model.photopath = (!string.IsNullOrEmpty(photo)) ? photo : string.Empty;
                    model.webphotopath = (!string.IsNullOrEmpty(photo)) ? Path.Combine(_configuration["StaffPhotoPath"].ToString() + GetSchoolName() + "//", photo) : string.Empty;
                }
                else
                {
                    model.photopath = string.Empty;
                    model.webphotopath = string.Empty;
                }

                if (model.classteacher) model.isclassteacher = "Yes";
                else
                    model.isclassteacher = "No";

                string salt = PasswordHelper.GenerateSalt(70);
                string pwdHashed = PasswordHelper.HashPassword(model.password, salt, 10101, 70);
                model.password = pwdHashed;
                model.passwordsalt = salt;
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.Staffs.Add(_mapper.Map<StaffMasterModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Staff entry created successfully";
                return RedirectToAction("all");
            }
            ViewBag.country = new SelectList(_context.countries.Where(x => x.isactive == true).ToList(), "Id", "CountryName", model.CountryId);
            ViewBag.state = new SelectList(Enumerable.Empty<dynamic>(), "Id", "State", model.StateId);
            ViewBag.city = new SelectList(Enumerable.Empty<dynamic>(), "Id", "CityName", model.CityId);
            ViewBag.CategoryId = new SelectList(_context.Categories.Where(x => x.isactive == true).ToList(), "id", "category",model.CategoryId);
            ViewBag.ReligionId = new SelectList(_context.Religions.Where(x => x.isactive == true).ToList(), "id", "religion", model.ReligionId);
            ViewBag.DesignationId = new SelectList(_context.Designations.Where(x => x.isactive == true).ToList(), "id", "desig", model.DesignationId);
            ViewBag.CastId = new SelectList(_context.Castes.Where(x => x.isactive == true).ToList(), "id", "caste", model.CastId);
            ViewBag.BloodgroupId = new SelectList(_context.BloodGroups.Where(x => x.isactive == true).ToList(), "id", "bloodgrp", model.BloodgroupId);
            ViewBag.ShiftId = new SelectList(_context.Shifts.Where(x => x.isactive == true).ToList(), "id", "shiftname", model.ShiftId);
            return View(GetMasters(model));
        }

        [HttpGet]
        [Route("staff/edit/{id}")]
        public IActionResult Edit(int id)
        {

            var model = _mapper.Map<StaffMasterViewModel>(_context.Staffs.Where(s => s.id == id).FirstOrDefault());
            ViewBag.country = new SelectList(_context.countries.Where(x => x.isactive == true).ToList(), "Id", "CountryName", model.CountryId);
            if (model != null)
            {
                if (!string.IsNullOrEmpty(model.isclassteacher) && model.isclassteacher == "Yes")
                    model.classteacher = true;
                else
                    model.classteacher = false;

                if (string.IsNullOrEmpty(model.password))
                {
                    string salt = PasswordHelper.GenerateSalt(70);
                    string pwdHashed = PasswordHelper.HashPassword("123", salt, 10101, 70);
                    model.password = pwdHashed;
                    model.passwordsalt = salt;
                }
            }

            ViewBag.CategoryId = new SelectList(_context.Categories.Where(x => x.isactive == true).ToList(), "id", "category", model.CategoryId);
            ViewBag.state = new SelectList(Enumerable.Empty<dynamic>(), "Id", "State", model.StateId);
            ViewBag.city = new SelectList(Enumerable.Empty<dynamic>(), "Id", "CityName", model.CityId);
            ViewBag.ReligionId = new SelectList(_context.Religions.Where(x => x.isactive == true).ToList(), "id", "religion", model.ReligionId);
            ViewBag.DesignationId = new SelectList(_context.Designations.Where(x => x.isactive == true).ToList(), "id", "desig", model.DesignationId);
            ViewBag.CastId = new SelectList(_context.Castes.Where(x => x.isactive == true).ToList(), "id", "caste", model.CastId);
            ViewBag.BloodgroupId = new SelectList(_context.BloodGroups.Where(x => x.isactive == true).ToList(), "id", "bloodgrp", model.BloodgroupId);
            ViewBag.ShiftId = new SelectList(_context.Shifts.Where(x => x.isactive == true).ToList(), "id", "shiftname", model.ShiftId);
            return View(GetMasters(model));
        }

        [HttpPost]
        public IActionResult Edit(StaffMasterViewModel model)
        {
            ModelState.Remove("password");
            ModelState.Remove("passwordsalt");
            if (ModelState.IsValid)
            {
                if (_context.Staffs.Where(s => s.id != model.id && s.isactive == true && s.empcode.ToLower() == model.empcode.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Staff entry with same name already exists";
                    return View(GetMasters(model));
                }

                string photo = string.Empty;
                if (model.StudentImage != null && model.StudentImage.Length > 0)
                {
                    photo = AddStudentPhoto(model.StudentImage);
                    model.photopath = (!string.IsNullOrEmpty(photo)) ? photo : string.Empty;
                    model.webphotopath = (!string.IsNullOrEmpty(photo)) ? Path.Combine(_configuration["StaffPhotoPath"].ToString() + GetSchoolName() + "//", photo) : string.Empty;
                }

                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.Staffs.Update(_mapper.Map<StaffMasterModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Staff record updated successfully";
                return RedirectToAction("all");
            }
            ViewBag.country = new SelectList(_context.countries.Where(x => x.isactive == true).ToList(), "Id", "CountryName", model.CountryId);
            ViewBag.state = new SelectList(Enumerable.Empty<dynamic>(), "Id", "State", model.StateId);
            ViewBag.city = new SelectList(Enumerable.Empty<dynamic>(), "Id", "CityName", model.CityId);
            ViewBag.CategoryId = new SelectList(_context.Categories.Where(x => x.isactive == true).ToList(), "id", "category", model.CategoryId);
            ViewBag.ReligionId = new SelectList(_context.Religions.Where(x => x.isactive == true).ToList(), "id", "religion", model.ReligionId);
            ViewBag.DesignationId = new SelectList(_context.Designations.Where(x => x.isactive == true).ToList(), "id", "desig", model.DesignationId);
            ViewBag.CastId = new SelectList(_context.Castes.Where(x => x.isactive == true).ToList(), "id", "caste", model.CastId);
            ViewBag.BloodgroupId = new SelectList(_context.BloodGroups.Where(x => x.isactive == true).ToList(), "id", "bloodgrp", model.BloodgroupId);
            ViewBag.ShiftId = new SelectList(_context.Shifts.Where(x => x.isactive == true).ToList(), "id", "shiftname", model.ShiftId);
            return View(GetMasters(model));
        }

        [HttpGet]
        [Route("staff/view/{id}")]
        public IActionResult View(int id)
        {

            //var model =_mapper.Map<StaffMasterViewModel>(_context.Staffs.Where(x => x.id == id).FirstOrDefault());
            var model = GetStaff().Where(x => x.id == id).FirstOrDefault();
            if (model != null)
            {
                if (!string.IsNullOrEmpty(model.isclassteacher) && model.isclassteacher == "Yes")
                    model.classteacher = true;
                else
                    model.classteacher = false;
            }
            return View(model);
        }

        public StaffMasterViewModel GetMasters(StaffMasterViewModel model)
        {
            
            model.Stds = _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).Distinct().OrderBy(a => a.Name).ToList();
            model.Divs = _context.Divisions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.div,
                Value = s.div,
            }).Distinct().OrderBy(a => a.Name).ToList();
            //model.Castes = _context.Castes.Where(a => a.isactive == true).Select(s => new ValuePairModel
            //{
            //    Name = s.caste,
            //    Value = s.caste,
            //}).Distinct().OrderBy(a => a.Name).ToList();
            //model.Categories = _context.Categories.Where(a => a.isactive == true).Select(s => new ValuePairModel
            //{
            //    Name = s.category,
            //    Value = s.category,
            //}).Distinct().OrderBy(a => a.Name).ToList();
            //model.Religions = _context.Religions.Where(a => a.isactive == true).Select(s => new ValuePairModel
            //{
            //    Name = s.religion,
            //    Value = s.religion,
            //}).Distinct().OrderBy(a => a.Name).ToList();
            //model.Shifts = _context.Shifts.Where(a => a.isactive == true).Select(s => new ValuePairModel
            //{
            //    Name = s.shiftname,
            //    Value = s.shiftname,
            //}).Distinct().OrderBy(a => a.Name).ToList();
            model.States = _context.States.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.state,
                Value = s.state,
            }).Distinct().OrderBy(a => a.Name).ToList();
            //model.BloodGroups = _context.BloodGroups.Where(a => a.isactive == true).Select(s => new ValuePairModel
            //{
            //    Name = s.bloodgrp,
            //    Value = s.bloodgrp,
            //}).Distinct().OrderBy(a => a.Name).ToList();
            model.InitialsList = new List<ValuePairModel>
            {
               new ValuePairModel{ Name = "Mr.", Value = "Mr."},
               new ValuePairModel{ Name = "Mrs.", Value = "Mrs."},
               new ValuePairModel{ Name = "Miss..", Value = "Miss.."},
               new ValuePairModel{ Name = "Mst.", Value = "Mst."},
            };
            model.Genders = new List<ValuePairModel>
                {
                   new ValuePairModel{ Name = Gender_Lookup.Female, Value = Gender_Code_Lookup.Female },
                    new ValuePairModel{ Name = Gender_Lookup.Male, Value = Gender_Code_Lookup.Male },
                };
            //model.Designations = _context.Designations.Where(a => a.isactive == true).Select(s => new ValuePairModel
            //{
            //    Name = s.desig,
            //    Value = s.desig,
            //}).Distinct().OrderBy(a => a.Name).ToList();
            model.Roles = _context.Roles.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.role,
                Value = s.id.ToString(),
            }).Distinct().OrderBy(a => a.Name).ToList();
            return model;
        }
        

        public List<StaffMasterViewModel> GetStaff()
        {
            DataTable dt= _staffDBService.GetStaffList();
            var model = new List<StaffMasterViewModel>();
            
            foreach(DataRow row in dt.Rows)
            {
                model.Add(new StaffMasterViewModel
                {
                    id = Convert.ToInt32(row["ID"]),
                   fname = string.IsNullOrEmpty(row["FNAME"].ToString()) ? null : row["FNAME"].ToString(),
                   designation = string.IsNullOrEmpty(row["Designation"].ToString()) ? null : row["Designation"].ToString(),
                   CountryName = string.IsNullOrEmpty(row["Country"].ToString()) ? null : row["Country"].ToString(),
                   stateName = string.IsNullOrEmpty(row["State"].ToString()) ? null : row["State"].ToString(),
                   CityName = string.IsNullOrEmpty(row["City"].ToString()) ? null : row["City"].ToString(),
                   religion = string.IsNullOrEmpty(row["Religion"].ToString()) ? null : row["Religion"].ToString(),
                   category = string.IsNullOrEmpty(row["Category"].ToString()) ? null : row["Category"].ToString(),
                   bloodgroup = string.IsNullOrEmpty(row["BloodGroup"].ToString()) ? null : row["BloodGroup"].ToString(),
                   shiftname = string.IsNullOrEmpty(row["Shift"].ToString()) ? null : row["Shift"].ToString(),
                   caste = string.IsNullOrEmpty(row["Caste"].ToString()) ? null : row["Caste"].ToString(),
                   subcaste = string.IsNullOrEmpty(row["SubCaste"].ToString()) ? null : row["SubCaste"].ToString(),
                   RoleName = string.IsNullOrEmpty(row["RoleName"].ToString()) ? null : row["RoleName"].ToString(),
                   doa = string.IsNullOrEmpty(row["DOA"].ToString()) ? null : row["DOA"].ToString(),
                   empcode = string.IsNullOrEmpty(row["EMPCODE"].ToString()) ? null : row["EMPCODE"].ToString(),
                   mobile = string.IsNullOrEmpty(row["MOBILE"].ToString()) ? null : row["MOBILE"].ToString(),
                   email = string.IsNullOrEmpty(row["EMAIL"].ToString()) ? null : row["EMAIL"].ToString(),
                   address = string.IsNullOrEmpty(row["ADDRESS"].ToString()) ? null : row["ADDRESS"].ToString(),
                   pin = string.IsNullOrEmpty(row["PIN"].ToString()) ? null : row["PIN"].ToString(),
                   cardid = string.IsNullOrEmpty(row["CARDID"].ToString()) ? null : row["CARDID"].ToString(),
                   contact2 = string.IsNullOrEmpty(row["CONTACT2"].ToString()) ? null : row["CONTACT2"].ToString(),
                   initials = string.IsNullOrEmpty(row["INITIALS"].ToString()) ? null : row["INITIALS"].ToString(),
                   DesignationId = row["DesignationId"] != DBNull.Value ? Convert.ToInt32(row["DesignationId"]) : 0,
                   CountryId = row["CountryId"] != DBNull.Value ? Convert.ToInt32(row["CountryId"]) : 0,
                   StateId = row["StateId"] != DBNull.Value ? Convert.ToInt32(row["StateId"]) : 0,
                   CityId = row["CityId"] != DBNull.Value ? Convert.ToInt32(row["CityId"]) : 0,
                   ReligionId = row["ReligionId"] != DBNull.Value ? Convert.ToInt32(row["ReligionId"]) : 0,
                   CategoryId = row["CategoryId"] != DBNull.Value ? Convert.ToInt32(row["CategoryId"]) : 0,
                   BloodgroupId = row["BloodgroupId"] != DBNull.Value ? Convert.ToInt32(row["BloodgroupId"]) : 0,
                   ShiftId = row["ShiftId"] != DBNull.Value ? Convert.ToInt32(row["ShiftId"]) : 0,
                   CastId = row["CastId"] != DBNull.Value ? Convert.ToInt32(row["CastId"]) : 0,
                   roleid = row["roleid"] != DBNull.Value ? Convert.ToInt32(row["roleid"]) : 0,
                   dob = string.IsNullOrEmpty(row["DOB"].ToString()) ? null : row["DOB"].ToString(),
                   dateofjoining = string.IsNullOrEmpty(row["dateofjoining"].ToString()) ? null : row["dateofjoining"].ToString(),
                    dateofretirement = string.IsNullOrEmpty(row["dateofretirement"].ToString()) ? null : row["dateofretirement"].ToString(),
                    isclassteacher = string.IsNullOrEmpty(row["ISCLASSTEACHER"].ToString()) ? null : row["ISCLASSTEACHER"].ToString(),
                   gender = string.IsNullOrEmpty(row["gender"].ToString()) ? null : row["gender"].ToString(),
                   createdon = row["createdon"] != DBNull.Value ? Convert.ToDateTime(row["createdon"]) : (DateTime?)null,
                   lastupdatedon = row["lastupdatedon"] != DBNull.Value ? Convert.ToDateTime(row["lastupdatedon"]) : (DateTime?)null,
                    createdby = string.IsNullOrEmpty(row["createdby"].ToString()) ? null : row["createdby"].ToString(),
                    lastupdatedby = string.IsNullOrEmpty(row["lastupdatedby"].ToString()) ? null : row["lastupdatedby"].ToString(),
                    isactive = row["isactive"] != DBNull.Value ? Convert.ToBoolean(row["isactive"]) : null,

                });
            }
            return model;
        }

        //[HttpPost]
        //public IActionResult Delete(int Id)
        //{
        //   int i= _staffDBService.Delete("staffmaster", Id);
        //    return RedirectToAction("All");
        //}


    }
}
