using AutoMapper;
using DocumentFormat.OpenXml.Office.Word;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using SMS.DAL;
using SMS.DAL.Interfaces;
using SMS.EF;
using SMS.Models.ViewModels.Fees;
using SMS.Models.ViewModels.Helpers;
using System.Data;
using System.Diagnostics.Metrics;
using System.Text;

namespace SMS.Controllers
{
    public class FeeParticularController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;
        readonly IFeeParticularDBService service;
        readonly IStudentFeesDBService feedbservice;

        public FeeParticularController(IConfiguration configuration, IMapper mapper,
            IFeeParticularDBService _service, IStudentFeesDBService _feedbservice, SMSAppDBContext context)
        {
            _configuration = configuration;
            _mapper = mapper;
            service = _service;
            feedbservice = _feedbservice;
            _context = context;
        }

        [Route("feeparticular/index")]
        public IActionResult Index()
        {
            var model = new FeesParticularScreenViewModel();
             
            model.FeesAccounts = _context.FeesAccounts.Where(a => a.isactive == true && a.accountname == GetFeesAccount()).Select(s => new ValuePairModel
            {
                Name = s.accountname,
                Value = s.accountname,
            }).OrderBy(a => a.Name).ToList();
            model.AcademicYears = _context.AcademicYears.Where(a => a.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.year,
                Value = s.year,
            }).OrderBy(a => a.Name).ToList();
            if (string.IsNullOrEmpty(GetFeesAccount()))
                ViewBag.FeesAccountValidation = "You have not selected fees account, please select to continue using this feaure.";
            return View(model);
        }

        [Route("feeparticular/_FeeParticularView/{AccountName}")]
        public PartialViewResult _FeeParticularView(string AccountName)
        {
            var Particulars = GetParticulars(AccountName);
            return PartialView(Particulars);
        }

        [Route("feeparticular/_FeeParticularEdit/{AccountName}")]
        public PartialViewResult _FeeParticularEdit(string AccountName)
        {
            var Particulars = GetParticulars(AccountName);
            return PartialView(Particulars);
        }

        public IActionResult SaveFeesParticulars(string Data)
        {
            var columns = service.GetFeeParticularColumns();
            Dictionary<string, long> standardandfeesdictionary = new Dictionary<string, long>();
            if (!string.IsNullOrWhiteSpace(Data))
            {
                var rows = Data.Split(',');
                if (rows.Length > 0)
                {
                    foreach (var row in rows)
                    {
                        if (!string.IsNullOrEmpty(row))
                        {
                            var standardcolumnname = row.Split("|")[0];
                            var standard = row.Split("|")[1];
                            var feesheader = row.Split("|")[2];
                            var fees = row.Split("|")[3];

                            if (standardandfeesdictionary.ContainsKey(standard))
                            {
                                var currentTotal = standardandfeesdictionary.Where(s => s.Key == standard).FirstOrDefault().Value + Convert.ToInt64(fees);
                                standardandfeesdictionary.Remove(standard);
                                standardandfeesdictionary.Add(standard, currentTotal);
                            }
                            else
                            {
                                standardandfeesdictionary.Add(standard, Convert.ToInt64(fees));
                            }
                            long Total = standardandfeesdictionary.Where(s => s.Key == standard).FirstOrDefault().Value;
                            if (!string.IsNullOrEmpty(standard) && !string.IsNullOrEmpty(feesheader))
                            {
                                var headers = service.GetFeeParticularDetailsByStandardAndAcademicYear(standard, GetAcademicYear());
                                if (headers == 0)
                                {
                                    service.SaveParticularStandard(standard, GetAcademicYear(), GetUsername());
                                    headers = 1;
                                }
                                if (headers > 0)
                                {
                                    if (!columns.Contains(feesheader))
                                    {
                                        feedbservice.AddFeeParticularColum(feesheader);
                                        columns.Add(feesheader);
                                    }
                                    service.SaveParticularHeader(fees, feesheader, standardcolumnname, standard, GetAcademicYear(), Total.ToString(), GetUsername());
                                }
                            }
                        }
                    }
                }
                return Json("success");
            }
            return Json("validation");
        }

        public IActionResult ImportParticular(string AccountName, string AcademicYear)
        {
            var columnames = service.GetFeeParticularColumns();
            if (columnames.Any())
            {
                var builder = new StringBuilder();
                foreach (string str in columnames)
                {
                    if (builder.Length == 0)
                    {
                        builder.Append("[" + str + "]");
                    }
                    else
                    {
                        builder.Append(",[" + str + "]");
                    }
                }

                DataTable feeparticular = null;
                if (builder != null && builder.Length > 0)
                {
                    feeparticular = service.GetParticularDetails(builder.ToString(), GetAcademicYear());
                    foreach (DataRow row in feeparticular.Rows)
                    {
                        row["academicyear"] = GetAcademicYear();
                    }
                }

                // remove 
                service.RemoveParticularDetails(GetAcademicYear());
                if (feeparticular != null && feeparticular.Rows.Count > 0)
                {
                    for (int i = 0; i < feeparticular.Rows.Count; i++)
                    {
                        StringBuilder colbuilder = new StringBuilder();
                        StringBuilder valbuilder = new StringBuilder();
                        for (int j = 0; j < feeparticular.Columns.Count; j++)
                        {
                            if (colbuilder.Length == 0)
                            {
                                colbuilder.Append("[" + feeparticular.Columns[j].ColumnName + "]");
                            }
                            else
                            {
                                colbuilder.Append(",[" + feeparticular.Columns[j].ColumnName + "]");
                            }

                            if (valbuilder.Length == 0)
                            {
                                valbuilder.Append("'" + feeparticular.Rows[i][j].ToString() + "'");
                            }
                            else
                            {
                                valbuilder.Append(",'" + feeparticular.Rows[i][j].ToString() + "'");
                            }
                        }
                        service.AddParticular(colbuilder.ToString(), valbuilder.ToString());
                        colbuilder = null;
                        valbuilder = null;
                    }
                }

                return Json("success");
            }
            return Json("Validation");
        }

        public DataTable GetParticulars(string AccountName)
        {
            DataTable dt = new DataTable(); if (string.IsNullOrEmpty(AccountName)) { return dt; }
            var headercols = new List<string>();
            var months = new List<string>();
             
            var headers = (from fh in _context.FeesHeaders
                           join fah in _context.FeesAccountHeaders
                           on fh.fee_header.Trim().ToLower() equals fah.feeheader.Trim().ToLower()
                           where fah.accountname == AccountName && fah.isactive == true && fh.isactive == true
                           select new FeesHeaderViewModel { fee_header = fh.fee_header, month = fh.month, srno = Convert.ToInt16(fah.srno) }
                             ).Distinct().ToList();

            if (headers.Any())
            {
                foreach (var header in headers)
                {
                    headercols.Add(header.fee_header);
                    months.Add(header.month);
                }

                dt.Columns.Add("Std-Div", typeof(string));
                if (headers.Any())
                {
                    foreach (var header in headercols)
                    {
                        dt.Columns.Add(header, typeof(string));
                    }
                }

                // dt.Columns.Add("Gender", typeof(string));

                dt.Columns.Add("Total", typeof(string));

                DataRow row = dt.NewRow();
                row[0] = "Month";
                int index = 1;
                foreach (var month in months)
                {
                    row[index] = month;
                    index++;
                }
                row[dt.Columns.Count - 1] = "Month";
                dt.Rows.Add(row);
                var standards = _context.FeesStandards.Where(a => a.isactive == true && a.accountname == AccountName);
                if (standards.Any())
                {
                    foreach (var standard in standards)
                    {
                        DataRow detailsrow = dt.NewRow();
                        detailsrow[0] = standard.std;
                        long total = 0;
                        for (int i = 1; i < dt.Columns.Count; i++)
                        {
                            if (dt.Columns[i].ColumnName != "Total")
                            {
                                var amount = feedbservice.GetFeeParticularByStdAndYear(dt.Columns[i].ColumnName, standard.std, GetAcademicYear());
                                detailsrow[i] = amount;
                                if (!string.IsNullOrEmpty(amount))
                                    total = total + Convert.ToInt32(amount);
                            }
                        }
                        detailsrow[dt.Columns.Count - 1] = total;
                        dt.Rows.Add(detailsrow);
                    }
                }
            }

            return dt;
        }
    }
}
