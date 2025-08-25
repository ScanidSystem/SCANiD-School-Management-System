using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.Exams
{
    [Table("studentreexammarksheets")]
    public class StudentReexamMarksheetModel
    {
        [Key]
        public int id { get; set; }
        public int student { get; set; }
        public int examsubject { get; set; }
        public int exam { get; set; }
        public string? writeen { get; set; }
        public string? oral { get; set; }
        public string? practical { get; set; }
        public string? project { get; set; }
        public string? dailyobservation { get; set; }
        public string? activity { get; set; }
        public string? selfstudy { get; set; }
        public string? summativewriteen { get; set; }
        public string? summativeoral { get; set; }
        public string? other { get; set; }
        public string? unittest { get; set; }
        public string? formativetotal { get; set; }
        public string? summativetotal { get; set; }
        public string? grandtotal { get; set; }
        public string? grade { get; set; }
        public string? average { get; set; }
        public string? academicyear { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
    }
}
