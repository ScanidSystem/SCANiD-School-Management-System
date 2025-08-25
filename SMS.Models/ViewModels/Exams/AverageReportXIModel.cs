using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Exams
{
    public class AverageReportXIModel
    {
        public AverageReportXIModel()
        {
            this.rollno = "-";
            this.grno = "-";
            this.studentname = "-";
            this.std = "-";
            this.div = "-";
            this.english = "-";
            this.hindi = "-";
            this.marathi = "-";
            this.IT = "-";
            this.economics = "-";
            this.bk = "-";
            this.oc = "-";
            this.sp = "-";
            this.maths = "-";
            this.evs = "-";
            this.pt = "-";
            this.total = "-";
            this.percentage = "-";
            this.grade = "-";
            this.remark = "-";

            this.geog = "-";
            this.physics = "-";
            this.chemistry = "-";
            this.biology = "-";
        }

        public string rollno { get; set; }
        public string grno { get; set; }
        public string studentname { get; set; }
        public string std { get; set; }
        public string div { get; set; }
        public string english { get; set; }
        public string hindi { get; set; }
        public string marathi { get; set; }
        public string IT { get; set; }
        public string economics { get; set; }
        public string bk { get; set; }
        public string oc { get; set; }
        public string sp { get; set; }
        public string maths { get; set; }
        public string evs { get; set; }
        public string pt { get; set; }
        public string total { get; set; }
        public string percentage { get; set; }
        public string grade { get; set; }
        public string remark { get; set; }

        public string geog { get; set; }
        public string physics { get; set; }
        public string chemistry { get; set; }
        public string biology { get; set; }
    }
}
