using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Exams
{
    public class AverageReportStd9Model
    {
        public AverageReportStd9Model()
        {
            engw = "0";
            engia = "0";
            engtotal = "0";
            engavg = "0";

            marw = "0";
            maria = "0";
            martotal = "0";
            maravg = "0";

            hindiw = "0";
            hindiia = "0";
            hinditotal = "0";
            hindiavg = "0";


            hiniw = "0";
            hinia = "0";
            sanw = "0";
            sania = "0";
            hinsantotal = "0";
            hinsanavg = "0";



            sankrittotal = "0";
            sankritavg = "0";

            math1w = "0";
            math1ia = "0";
            math2w = "0";
            math2ia = "0";
            mathstotal = "0";
            mathsavg = "0";

            sci1w = "0";
            sci1ia = "0";
            sci2w = "0";
            sci2ia = "0";
            sciencetotal = "0";
            scienceavg = "0";


            ss1w = "0";
            ss1ia = "0";
            ss2w = "0";
            ss2ia = "0";
            socstudtotal = "0";
            socstudavg = "0";

        }


        public string rollno { get; set; }
        public string grno { get; set; }
        public string studentname { get; set; }
        public string std { get; set; }
        public string div { get; set; }
        public string examname { get; set; }

        public string engw { get; set; }
        public string engia { get; set; }
        public string engtotal { get; set; }
        public string engavg { get; set; }

        public string marw { get; set; }
        public string maria { get; set; }
        public string martotal { get; set; }
        public string maravg { get; set; }

        public string hindiw { get; set; }
        public string hindiia { get; set; }
        public string hinditotal { get; set; }
        public string hindiavg { get; set; }


        public string hiniw { get; set; }
        public string hinia { get; set; }
        public string sanw { get; set; }
        public string sania { get; set; }
        public string hinsantotal { get; set; }
        public string hinsanavg { get; set; }

        public string sankrittotal { get; set; }
        public string sankritavg { get; set; }

        public string math1w { get; set; }
        public string math1ia { get; set; }
        public string math2w { get; set; }
        public string math2ia { get; set; }
        public string mathstotal { get; set; }
        public string mathsavg { get; set; }


        public string sci1w { get; set; }
        public string sci1ia { get; set; }
        public string sci2w { get; set; }
        public string sci2ia { get; set; }
        public string sciencetotal { get; set; }
        public string scienceavg { get; set; }

        public string ss1w { get; set; }
        public string ss1ia { get; set; }
        public string ss2w { get; set; }
        public string ss2ia { get; set; }
        public string socstudtotal { get; set; }
        public string socstudavg { get; set; }

        public string physicalgrade { get; set; }
        public string sdaagrade { get; set; }
        public string dsgrade { get; set; }
        public string total { get; set; }
        public string percentage { get; set; }
        public string grade { get; set; }
        public string remark { get; set; }
    }
}
