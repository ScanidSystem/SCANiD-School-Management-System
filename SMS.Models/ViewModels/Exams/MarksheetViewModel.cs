using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Exams
{
    public class MarksheetViewModel
    {
        public string? rollno { get; set; }
        public string? grno { get; set; }
        public string? studentname { get; set; }
        public int studentid { get; set; }
        public string? writeen { get; set; }
        public string? dailyobservation { get; set; }
        public string? oral { get; set; }
        public string? practical { get; set; }
        public string? activity { get; set; }
        public string? project { get; set; }
        public string? unittest { get; set; }
        public string? selfstudy { get; set; }
        public string? other { get; set; }
        public string? formativetotal { get; set; }
        public string? summativewriteen { get; set; }
        public string? summativeoral { get; set; }
        public string? summativetotal { get; set; }
        public string? grandtotal { get; set; }
        public string? average { get; set; }
        public string? grade { get; set; }
        public string? std { get; set; }
        public string? div { get; set; }
        public string? exam { get; set; }
        public string? subject { get; set; }
        public string? academicyear { get; set; }
        public int number {  get; set; }
    }
}
