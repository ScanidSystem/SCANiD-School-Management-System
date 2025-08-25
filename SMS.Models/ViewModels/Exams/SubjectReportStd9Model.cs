using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Exams
{
    public class SubjectReportStd9Model
    {
        public SubjectReportStd9Model()
        {
            sem1writ = "0";
            sem1oral = "0";
            sem1total = "0";
            sem2writ = "0";
            sem2oral = "0";
            sem2total = "0";
            grandtotal = "0";
            average = "0";
            sem1writ1 = "0";
            sem1oral1 = "0";
            sem1total1 = "0";
            sem1writ2 = "0";
            sem1oral2 = "0";
            sem2writ1 = "0";
            sem2oral1 = "0";
            sem2writ2 = "0";
            sem2oral2 = "0";
            Grade = "-";
        }

        public string Rollno { get; set; }
        public string Grno { get; set; }
        public string studentname { get; set; }
        public string mothername { get; set; }
        public string Grade { get; set; }
        public string sem1writ { get; set; }
        public string sem1oral { get; set; }
        public string sem1total { get; set; }
        public string sem2writ { get; set; }

        public string sem2oral { get; set; }
        public string sem2total { get; set; }
        public string grandtotal { get; set; }
        public string average { get; set; }

        public string sem1writ1 { get; set; }
        public string sem1oral1 { get; set; }
        public string sem1total1 { get; set; }
        public string sem1writ2 { get; set; }

        public string sem1oral2 { get; set; }
        public string sem2writ1 { get; set; }
        public string sem2oral1 { get; set; }
        public string sem2writ2 { get; set; }
        public string sem2oral2 { get; set; }
    }
}
