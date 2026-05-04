using AutoMapper;

using Microsoft.AspNetCore.Mvc;
using SMS.DAL.Interfaces;
using SMS.EF;
using SMS.Models.Database.Masters;
using SMS.Models.Database.StudentPromotion;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;
using SMS.Models.ViewModels.StudentPromotion;
using System.Collections.Generic;
using System.Data;
using Microsoft.Extensions.Configuration;

namespace SMS.Controllers
{
    public class PromoteStandardController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;
        private readonly IStudentPromoteStandard _studentPromote;

        public PromoteStandardController(IConfiguration configuration, IMapper mapper, SMSAppDBContext context,IStudentPromoteStandard studentPromote)
        {
            _configuration = configuration;
            _mapper = mapper;
            _context = context;
            _studentPromote = studentPromote;
        }

        [HttpGet]
        public IActionResult All()
        {
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }
            ViewBag.Standards = GetList().Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).Distinct().OrderBy(a => a.Name).ToList();
            ViewBag.PromotedStandards = GetList().Select(s => new ValuePairModel
            {
                Name = s.promotedstd,
                Value = s.promotedstd,
            }).Distinct().OrderBy(a => a.Name).ToList();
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

            var searchModel = new PromotedStandardSearchModel
            {
                Standard = (!string.IsNullOrEmpty(Request.Form["Standard"])) ? Convert.ToString(Request.Form["Standard"]).Trim() : string.Empty,
                PromotedStandard = (!string.IsNullOrEmpty(Request.Form["PromotedStandard"])) ? Convert.ToString(Request.Form["PromotedStandard"]).Trim() : string.Empty,
            };
            var entities = GetPromotedStandards(searchModel);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(PromotedStandardViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<PromotedStandardViewModel> GetPromotedStandards(PromotedStandardSearchModel searchModel)
        {
          
            if (!string.IsNullOrEmpty(searchModel.Standard) || !string.IsNullOrEmpty(searchModel.PromotedStandard))
            {
                return _mapper.Map<List<PromotedStandardViewModel>>(GetList().Where(x => (!string.IsNullOrWhiteSpace(searchModel.Standard) ? x.std == searchModel.Standard : x.std == x.std)
                                                    && (!string.IsNullOrWhiteSpace(searchModel.PromotedStandard) ? x.promotedstd == searchModel.PromotedStandard : x.promotedstd == x.promotedstd)).ToList());
            }
            else
            {
                return _mapper.Map<List<PromotedStandardViewModel>>(GetList());
                //return _mapper.Map<List<PromotedStandardViewModel>>(_context.PromotedStandards.Where(m => m.isactive == true).OrderBy(o => o.std).ToList());
            }
        }
        public List<PromotedStandardViewModel> GetList()
        {
            DataTable dt = _studentPromote.GetPromotedList();
            List<PromotedStandardViewModel> promotedStudents = new List<PromotedStandardViewModel>();

            foreach (DataRow row in dt.Rows)
            {
                promotedStudents.Add(new PromotedStandardViewModel
                {
                   id = Convert.ToInt32(row["ID"]),
                   std = row["std"].ToString(),
                   promotedstd = row["promotedstd"].ToString(),
                   StdId = row["stdId"] != DBNull.Value ? Convert.ToInt32(row["stdId"]) : 0,
                   promotedstdId = row["promotedstdId"] != DBNull.Value ? Convert.ToInt32(row["promotedstdId"]) : 0,
                   createdon = row["createdon"] != DBNull.Value ? Convert.ToDateTime(row["createdon"]) : null,
                   createdby = row["createdby"] != DBNull.Value ? row["createdby"].ToString() : null,
                   lastupdatedby = row["lastupdatedby"].ToString(),
                   lastupdatedon = row["lastupdatedon"] != DBNull.Value ? Convert.ToDateTime(row["lastupdatedon"]) : null,
                   isactive = row["isactive"] != DBNull.Value ? Convert.ToBoolean(row["isactive"]) : null,
                });
                
            }

            return promotedStudents;
        }

       
        public IActionResult Create()
        {
            return View(new PromotedStandardViewModel { standards = getStadnadards() });
        }

        [HttpPost]
        public IActionResult Create(PromotedStandardViewModel model)
        {
            if (ModelState.IsValid)
            {
              
                //if (_context.PromotedStandards.Where(s => s.StdId.ToLower() == model.StdId && s.promotedstd == model.promotedstd).FirstOrDefault() != null)
                //{
                //    ViewBag.ErrorMessage = "Same standard and promoted standard mapping is already done.";
                //    model.standards = getStadnadards();
                //    return View(model);
                //}
                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdatedby = GetUsername();
                _context.PromotedStandards.Add(_mapper.Map<PromotedStandardModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "New mapping for Standard and Promoted Standard created successfully";
                return RedirectToAction("all");
            }
            model.standards = getStadnadards();
            return View(model);
        }

        [HttpGet]
        [Route("promotestandard/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var query= _context.PromotedStandards.ToList();
            var model = _mapper.Map<PromotedStandardViewModel>(_context.PromotedStandards.Where(s => s.id == id).FirstOrDefault());
            model.standards = getStadnadards();
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(PromotedStandardViewModel model)
        {
            if (ModelState.IsValid)
            {
               
                //if (_context.PromotedStandards.Where(s => s.id != model.id && s.std.ToLower() == model.std.ToLower() && s.promotedstd == model.promotedstd).FirstOrDefault() != null)
                //{
                //    ViewBag.ErrorMessage = "Same standard and promoted standard mapping is already done.";
                //    model.standards = getStadnadards();
                //    return View(model);
                //}
                model.lastupdatedon = DateTime.Now;
                model.lastupdatedby = GetUsername();
                _context.PromotedStandards.Update(_mapper.Map<PromotedStandardModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Mapping for Standard and Promoted Standard updated successfully";
                return RedirectToAction("all");
            }
            model.standards = getStadnadards();
            return View(model);
        }

        private List<ValuePairModelId> getStadnadards()
        {
            return _context.Standards.Where(a => a.isactive == true).Select(s => new ValuePairModelId
            {
                Name = s.std,
                Id = s.id,
            }).OrderBy(a => a.Name).ToList();
        }
    }
}
