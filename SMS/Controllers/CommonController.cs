using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SMS.EF;
using SMS.Models.Lookups;
using System.Linq;

namespace SMS.Controllers
{
    public class CommonController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public CommonController(IConfiguration configuration, IMapper mapper, SMSAppDBContext context)
        {
            _configuration = configuration;
            _mapper = mapper;
            this._context = context;
        }

        [HttpPost]
        public IActionResult Delete(int id, string mastertype)
        {
           
            if (id > 0 && !string.IsNullOrWhiteSpace(mastertype))
            {
                switch (mastertype)
                {
                    case Lookup_TableTypes.AcademicYears:
                        {
                            var model = _context.AcademicYears.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.AcademicYears.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.AdmissionTypes:
                        {
                            var model = _context.AdmissionTypes.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.AdmissionTypes.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.Sections:
                        {
                            var model = _context.Sections.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.Sections.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.Castes:
                        {
                            var model = _context.Castes.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.Castes.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.Categories:
                        {
                            var model = _context.Categories.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.Categories.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.States:
                        {
                            var model = _context.States.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.States.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.Religions:
                        {
                            var model = _context.Religions.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.Religions.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.BloodGroups:
                        {
                            var model = _context.BloodGroups.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.BloodGroups.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.Divisions:
                        {
                            var model = _context.Divisions.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.Divisions.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.FreeshipTypes:
                        {
                            var model = _context.FreeshipTypes.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.FreeshipTypes.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.Shifts:
                        {
                            var model = _context.Shifts.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.Shifts.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.Standards:
                        {
                            var model = _context.Standards.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.Standards.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.SubCastes:
                        {
                            var model = _context.SubCastes.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.SubCastes.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.FeesStandard:
                        {
                            var model = _context.FeesStandard.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.FeesStandard.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.House:
                        {
                            var model = _context.Houses.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.Houses.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.PromotedStandards:
                        {
                            var model = _context.PromotedStandards.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.PromotedStandards.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.DivisionMappings:
                        {
                            var model = _context.StandardDivisionMappings.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.StandardDivisionMappings.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.FeesAccounts:
                        {
                            var model = _context.FeesAccounts.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.FeesAccounts.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.IdCardSettings:
                        {
                            var model = _context.IdCardSettings.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.IdCardSettings.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.FeeCategory:
                        {
                            var model = _context.FeeCategories.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.FeeCategories.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.FeesFine:
                        {
                            var model = _context.FineCategories.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.FineCategories.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.FeeAccountHeader:
                        {
                            var model = _context.FeesAccountHeaders.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.FeesAccountHeaders.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.FreeshipRule:
                        {
                            var model = _context.FreeshipRules.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.FreeshipRules.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.Designation:
                        {
                            var model = _context.Designations.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.Designations.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.Staff:
                        {
                            var model = _context.Staffs.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.Staffs.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.SMSSettings:
                        {
                            var model = _context.SmsSettings.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.SmsSettings.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.MessageTemplates:
                        {
                            var model = _context.MessageTemplates.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.MessageTemplates.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.EmailSettings:
                        {
                            var model = _context.EmailSettings.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.EmailSettings.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.FourthChild:
                        {
                            var model = _context.FourthChildMasters.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.FourthChildMasters.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.Role:
                        {
                            var model = _context.Roles.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.Roles.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.Right:
                        {
                            var model = _context.Rights.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.Rights.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.RoleRight:
                        {
                            var model = _context.RoleAndRights.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.RoleAndRights.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.WhatsappSettings:
                        {
                            var model = _context.WhatsappSettings.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.WhatsappSettings.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.PTAMembers:
                        {
                            var model = _context.PTAMembers.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.PTAMembers.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.BusGroup:
                        {
                            var model = _context.BusGroups.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.BusGroups.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.BusNumber:
                        {
                            var model = _context.BusNumbers.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.BusNumbers.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.BusStudent:
                        {
                            var model = _context.BusStudents.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.BusStudents.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.ReportSettings:
                        {
                            var model = _context.ReportSettings.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.ReportSettings.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.Subjects:
                        {
                            var model = _context.Subjects.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.Subjects.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.Exams:
                        {
                            var model = _context.Exams.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.Exams.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.SubjectMarks:
                        {
                            var model = _context.SubjectMarks.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.SubjectMarks.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.ClassTeacher:
                        {
                            var model = _context.TeacherDetails.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.TeacherDetails.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.SubjectTeacher:
                        {
                            var model = _context.SubjectTeachers.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.SubjectTeachers.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.WorkingDays:
                        {
                            var model = _context.WorkingDays.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.WorkingDays.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.Grade:
                        {
                            var model = _context.Grades.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.Grades.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    case Lookup_TableTypes.StandardGrade:
                        {
                            var model = _context.StandardGrades.Where(a => a.id == id && a.isactive == true).FirstOrDefault();
                            if (model != null)
                            {
                                model.isactive = false;
                                _context.StandardGrades.Update(model);
                                _context.SaveChanges();
                            }
                        }
                        break;
                    default:
                        break;
                }
                return Json("success");
            }
            return Json("error");
        }
    }
}
