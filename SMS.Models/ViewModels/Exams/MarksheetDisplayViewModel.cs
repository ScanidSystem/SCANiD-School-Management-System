using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Exams
{
    public class MarksheetDisplayViewModel
    {
        //public bool writeen { get; set; }
        public bool oral { get; set; }
        public bool practical { get; set; }
        public bool project { get; set; }
        public bool dailyobservation { get; set; }
        public bool activity { get; set; }
        public bool selfstudy { get; set; }
        public bool summativewriteen { get; set; }
        public bool summativeoral { get; set; }
        public bool other { get; set; }
        public bool unittest { get; set; }
        public bool formativetotal { get; set; }
        public bool summativetotal { get; set; }
        public bool grandtotal { get; set; }
        public bool grade { get; set; }
        public bool average { get; set; }
        public List<int> columns { get; set; }
    }
}
