using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Exams
{
    public class GraceMarkViewModel
    {
        public int id { get; set; }
        public int student { get; set; }
        public int std { get; set; }
        public int div { get; set; }
        public string? gracemrk { get; set; }
        public string? academicyear { get; set; }
        public int subjectname { get; set; }
        public int examname { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public string? rollno {  get; set; }
        public string? grno { get; set; }
        public string? studentname { get; set; }
        public int number { get; set; }
    }
}
