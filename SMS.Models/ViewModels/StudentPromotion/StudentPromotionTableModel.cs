using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.StudentPromotion
{
    public class StudentPromotionTableModel
    {
        public string academicyear { get; set; }
        public string section { get; set; }
        public string standard { get; set; }
        public string division { get; set; }
        public string promotedacademicyear { get; set; }
        public string promotedsection { get; set; }
        public string promotedstd { get; set; }
        public string students { get; set; }
    }
}
