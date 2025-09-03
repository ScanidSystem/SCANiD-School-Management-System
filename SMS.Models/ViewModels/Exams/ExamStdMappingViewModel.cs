using Microsoft.AspNetCore.Mvc.ModelBinding;
using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Exams
{
    public class ExamStdMappingViewModel
    {
        public int StdId { get; set; }
        public string StdName { get; set; }
        public List<ExamCheckBoxViewModel> Exams { get; set; } = new List<ExamCheckBoxViewModel>();

    }

}
