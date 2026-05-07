using AutoMapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SMS.EF;
using SMS.Models.Database.Masters;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;
using SMS.Models.ViewModels.RolesAndRights;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SMS.Controllers
{
    public class RolesAndRightsController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;
        private readonly SMSAppDBContext _context;

        public RolesAndRightsController(IConfiguration configuration, IMapper mapper, SMSAppDBContext context)
        {
            _configuration = configuration;
            _mapper = mapper;
            _context = context;
        }

        public IActionResult Management()
        {
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            ViewBag.Masters = _context.Roles.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.role,
                Value = s.id.ToString(),
            }).OrderBy(a => a.Name).ToList();
            return View();
        }

        [Route("RolesAndRights/GetRights/{id}")]
        public PartialViewResult GetRights(int id)
        {
             
            var mappings = _context.RoleAndRights.Where(r => r.roleid == id && r.isactive == true);
            var rights = _mapper.Map<List<RightViewModel>>(_context.Rights.Where(i => i.isactive == true));
            if (mappings.Any())
            {
                foreach (var mapping in mappings)
                {
                    var right = _context.Rights.Where(r => r.id == mapping.rightid && r.isactive == true).FirstOrDefault();
                    if (right != null)
                    {
                        var rightenrty = rights.Where(r => r.id == right.id).FirstOrDefault();
                        if (rightenrty != null)
                        {
                            rights.Where(r => r.id == right.id).FirstOrDefault().isselected = true;
                        }
                    }
                }
            }
            return PartialView("_rights", rights);
        }

        public JsonResult SaveRights(int role, string rights)
        {
            if (role == 0 || string.IsNullOrEmpty(rights))
                return Json("error");

             

            var existingRights = _context.RoleAndRights.Where(s => s.roleid == role);
            if (existingRights.Any())
            {
                foreach (var existingRight in existingRights)
                {
                    existingRight.isactive = false;
                    existingRight.lastupdatedby = GetUsername();
                    existingRight.lastupdatedon = DateTime.Now;
                    _context.Update(existingRight);
                }
                _context.SaveChanges();
            }

            foreach (var right in rights.Split(","))
            {
                if(!string.IsNullOrEmpty(right))
                {
                    var rightid = Convert.ToInt16(right);
                    var existingentry = _context.RoleAndRights.Where(r => r.roleid == role && r.rightid == rightid).FirstOrDefault();
                    if(existingentry != null)
                    {
                        existingentry.isactive = true;
                        existingentry.lastupdatedby = GetUsername();
                        existingentry.lastupdatedon = DateTime.Now;
                        _context.Update(existingentry);
                        _context.SaveChanges();
                    }
                    else
                    {
                        _context.RoleAndRights.Add(new Models.Database.RolesAndRights.RoleRightModel
                        {
                            roleid = role,
                            rightid = rightid,
                            isactive = true,
                            createdby = GetUsername(),
                            lastupdatedby = GetUsername(),
                            createdon = DateTime.Now,
                            lastupdatedon = DateTime.Now,
                        });
                        _context.SaveChanges();
                    }
                }
            }
            return Json("success");
        }

        public IActionResult All()
        {
             
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            ViewBag.Masters = _context.Roles.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.role,
                Value = s.role,
            }).OrderBy(a => a.Name).ToList();
            return View();
        }

        public IActionResult Read(string draw, string start, int length)
        {
            var sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
            var sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
            var searchValue = Request.Form["search[value]"].FirstOrDefault();

            int skip = start != null ? Convert.ToInt32(start) : 0;
            int recordsTotal = 0;

            var searchModel = new RoleRightSearchModel
            {
                role = (!string.IsNullOrEmpty(Request.Form["role"])) ? Convert.ToString(Request.Form["role"]).Trim() : string.Empty,
            };
            var entities = GetRoles(searchModel);

            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(RoleViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
                    | System.Reflection.BindingFlags.Public);
                if (sortValue != null)
                {
                    if (sortColumnDirection == "asc")
                        entities = entities.OrderBy(c => sortValue.GetValue(c, null)).ToList();
                    else
                        entities = entities.OrderByDescending(c => sortValue.GetValue(c, null)).ToList();
                }
            }
            recordsTotal = entities.Count();
            var data = entities.Skip(skip).Take(length).ToList();

            return Json(new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = data });
        }

        private List<RoleViewModel> GetRoles(RoleRightSearchModel searchModel)
        {
             
            if (searchModel != null && !string.IsNullOrEmpty(searchModel.role))
            {
                return _mapper.Map<List<RoleViewModel>>(_context.Roles.Where(a => a.role == searchModel.role && a.isactive == true).OrderBy(o => o.role).ToList());
            }
            else
            {
                return _mapper.Map<List<RoleViewModel>>(_context.Roles.Where(m => m.isactive == true).OrderBy(o => o.role).ToList());
            }
        }




    }
}
