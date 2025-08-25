using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Exams
{
    public class ResultReportViewModel
    {
        public int Standard { get; set; }
        public int Division { get; set; }
        public int Exam { get; set; }
        public int Subject { get; set; }
        public string? ReportType { get; set; }
        public string? DynamicReportType { get; set; }
        public bool GeneratePercentage { get; set; }
    }
}
