using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Exams
{
    public class SubjectReportModel
    {
        public string Rollno { get; set; }
        public string Grno { get; set; }
        public string studentname { get; set; }
        public string mothername { get; set; }

        public string dobs { get; set; }
        public string orlwrk { get; set; }
        public string prect { get; set; }
        public string activity { get; set; }

        public string project { get; set; }
        public string testob { get; set; }
        public string homecw { get; set; }
        public string other { get; set; }

        public string TotalA { get; set; }
        public string theory { get; set; }
        public string oral { get; set; }
        public string TotalB { get; set; }

        public string grandtotal { get; set; }
        public string grade { get; set; }
        public string remark { get; set; }
        public string sem2writ2 { get; set; }
        public string sem2oral2 { get; set; }
    }
}
