using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.IdCards;
using SMS.Models.ViewModels.Masters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Student
{
    public class IdCardViewModel
    {
        public List<IdCardDataViewModel> Students { get; set; }
        public SchoolMasterViewModel SchoolDetails { get; set; }
        public string Logo { get; set; } 
        public string Sign { get; set; }
        public string Card { get; set; }
        public string Color { get; set; }
        public string Font { get; set; }
        public string FontSize { get; set; }
        public string JobName { get; set; }
        public List<ValuePairModel> orientations { get; set; }
        public List<ValuePairModel> stds { get; set; }
    }
}
