using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.SearchModels
{
    public class StudentPromotionSearchModel
    {
        public string AcademicYear { get; set; }
        public string Section { get; set; }
        public string Standard { get; set; }
        public string Division { get; set; }
        public string PromotedAcademicYear { get; set; }
        public string PromotedStd { get; set; }
        public string PromotedSection { get; set; }
        public bool GenerateGr { get; set; }
    }
}
