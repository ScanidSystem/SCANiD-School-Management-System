using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Certificates
{
    public class LeavingCertificateReportModel
    {
        public string? lcno { get; set; }
        public string saralid { get; set; }
        public string? aadharcardno { get; set; }
        public string? cardid { get; set; }
        public string? std { get; set; }
        public string? div { get; set; }
        public string? name { get; set; }
        public string? grno { get; set; }
        public string? fromdate { get; set; }
        public string? todate { get; set;}
        public List<ValuePairModel>? lcnos { get; set; }
        public List<ValuePairModel> saralids { get; set; }
        public List<ValuePairModel>? aadharcardnos { get; set; }
        public List<ValuePairModel>? cardids { get; set; }
        public List<ValuePairModel>? stds { get; set; }
        public List<ValuePairModel>? divs { get; set; }
        public List<ValuePairModel>? names { get; set; }
        public List<ValuePairModel>? grnos { get; set; }
    }
}
