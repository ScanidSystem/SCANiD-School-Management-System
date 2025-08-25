using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Generic
{
    public class SchoolSettingsViewModel
    {
        public string schoolname { get; set; }
        public string dbconnection { get; set; }
    }

    public class AcademicYearSettingsViewModel
    {
        public string year { get; set; }
    }
}
