using AutoMapper;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;
using SMS.EF;
using SMS.Models.Database.Masters;
using SMS.Models.ViewModels.Fees;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.Masters;
using System.Collections.Generic;

namespace SMS.Controllers
{
    public class FeesHeaderMapsController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public FeesHeaderMapsController(IConfiguration configuration, IMapper mapper)
        {
            _configuration = configuration;
            _mapper = mapper;
        }

        public IActionResult Index()
        {
            var _context = GetContext();
            ViewBag.FeesAccounts = _context.FeesAccounts.Where(a => a.isactive == true && a.accountname == GetFeesAccount()).Select(s => new ValuePairModel
            {
                Name = s.accountname,
                Value = s.accountname,
            }).OrderBy(a => a.Name).ToList();
            if (string.IsNullOrEmpty(GetFeesAccount()))
                ViewBag.FeesAccountValidation = "You have not selected fees account, please select to continue using this feaure.";
            return View();
        }

        public IActionResult ReadAccountHeaders(string draw, string start, int length)
        {
            // Sort Column Name  
            var sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
            // Sort Column Direction ( asc ,desc)  
            var sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
            // Search Value from (Search box)  
            var searchValue = Request.Form["search[value]"].FirstOrDefault();

            int skip = start != null ? Convert.ToInt32(start) : 0;
            int recordsTotal = 0;

            var AccountName = (!string.IsNullOrEmpty(Request.Form["AccountName"])) ? Convert.ToString(Request.Form["AccountName"]).Trim() : string.Empty;
            var FeeCategory = (!string.IsNullOrEmpty(Request.Form["FeeCategory"])) ? Convert.ToString(Request.Form["FeeCategory"]).Trim() : string.Empty;
            var entities = GetFeeHeaders(AccountName);

            //total number of rows count 
            recordsTotal = entities.Count();
            //Paging   
            var data = entities.Skip(skip).Take(length).ToList();

            //Returning Json Data  
            return Json(new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = data });
        }

        private List<FeesHeaderViewModel> GetFeeHeaders(string AccountName)
        {
            var _context = GetContext();
            var headers = _mapper.Map<List<FeesHeaderViewModel>>(_context.FeesHeaders.Where(m => m.isactive == true && m.accountname == AccountName).OrderBy(o => o.accountname).ToList());
            if (headers.Any())
            {
                foreach (var header in headers)
                {
                    var mapping = _mapper.Map<FeesAccountHeaderViewModel>(_context.FeesAccountHeaders.Where(c => c.accountname == AccountName && c.feeheader == header.fee_header).FirstOrDefault());
                    if (mapping != null)
                    {
                        header.srno = (!string.IsNullOrEmpty(mapping.srno)) ? Convert.ToInt16(mapping.srno) : 0;
                        header.selected = true;
                    }
                }
            }
            return headers.OrderBy(r => (r.srno == 0)? int.MaxValue : r.srno).ToList();
        }

        public IActionResult ReadStandards(string draw, string start, int length)
        {
            // Sort Column Name  
            var sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
            // Sort Column Direction ( asc ,desc)  
            var sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
            // Search Value from (Search box)  
            var searchValue = Request.Form["search[value]"].FirstOrDefault();

            int skip = start != null ? Convert.ToInt32(start) : 0;
            int recordsTotal = 0;

            var AccountName = (!string.IsNullOrEmpty(Request.Form["AccountName"])) ? Convert.ToString(Request.Form["AccountName"]).Trim() : string.Empty;
            var entities = GetStandards(AccountName);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(StandardViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<StandardViewModel> GetStandards(string AccountName)
        {
            var _context = GetContext();
            var standards = _mapper.Map<List<StandardViewModel>>(_context.Standards.Where(m => m.isactive == true).OrderBy(o => o.std).ToList());
            if (standards.Any())
            {
                foreach (var standard in standards)
                {
                    var mapping = _context.FeesStandards.Where(c => c.accountname == AccountName && c.std == standard.std).FirstOrDefault();
                    if (mapping != null)
                        standard.Tick = true;
                }
            }
            return standards;
        }

        public IActionResult MapFeesHeaders(string AccountName, string Headers)
        {
            if (!string.IsNullOrEmpty(AccountName))
            {
                var _context = GetContext();
                var existingItems = _context.FeesAccountHeaders.Where(a => a.accountname == AccountName).ToList();
                if (existingItems.Any())
                {
                    foreach (var item in existingItems)
                    {
                        _context.Remove(item);
                    }
                    _context.SaveChanges();
                }

                // headers
                if (!string.IsNullOrEmpty(Headers))
                {
                    var headerlist = Headers.Split(',');
                    int i = 1;
                    foreach (var headerandsr in headerlist)
                    {
                        var header = headerandsr.Split('|')[0];
                        var srno = headerandsr.Split('|')[1];
                        _context.FeesAccountHeaders.Add(new Models.Database.Fees.FeesAccountHeaderModel
                        {
                            accountname = AccountName,
                            feeheader = header,
                            createdby = GetUsername(),
                            createdon = DateTime.Now,
                            lastupdatedby = GetUsername(),
                            lastupdatedon = DateTime.Now,
                            isactive = true,
                            srno = srno,
                        });
                        i++;
                    }
                    _context.SaveChanges();
                }
                return Json("success");
            }
            return Json("Validation");
        }

        public IActionResult MapStudents(string AccountName, string Standards)
        {
            if (!string.IsNullOrEmpty(AccountName))
            {
                var _context = GetContext();
                var existingItems = _context.FeesStandards.Where(a => a.accountname == AccountName).ToList();
                if (existingItems == null || existingItems.Count == 0)
                {
                    return Json("notfound");
                }
                foreach (var standard in existingItems)
                {
                    var students = _context.Students.Where(a => a.std == standard.std && a.academicyear == GetAcademicYear() && a.isactive == true);
                    if (students.Any())
                    {
                        foreach (var student in students)
                        {
                            student.accountname = AccountName;
                            _context.Update(student);
                        }
                    }
                }
                _context.SaveChanges();
                return Json("success");
            }
            return Json("Validation");
        }

        public IActionResult MapStandards(string AccountName, string Standards)
        {
            if (!string.IsNullOrEmpty(AccountName))
            {
                var _context = GetContext();
                var existingItems = _context.FeesStandards.Where(a => a.accountname == AccountName).ToList();
                if (existingItems.Any())
                {
                    foreach (var item in existingItems)
                    {
                        _context.Remove(item);
                    }
                    _context.SaveChanges();
                }

                // headers
                if (!string.IsNullOrEmpty(Standards))
                {
                    var standardlist = Standards.Split(',');
                    int i = 1;
                    foreach (var standard in standardlist)
                    {
                        _context.FeesStandards.Add(new FeesStandardModel
                        {
                            accountname = AccountName,
                            std = standard,
                            createdby = GetUsername(),
                            createdon = DateTime.Now,
                            lastupdatedby = GetUsername(),
                            lastupdatedon = DateTime.Now,
                            isactive = true,
                        });
                        i++;
                    }
                    _context.SaveChanges();
                }
                return Json("success");
            }
            return Json("Validation");
        }
    }
}
