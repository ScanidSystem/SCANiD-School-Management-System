using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.IdCards
{
    public class DataCorrectionExportModel
    {
        public string grno {  get; set; }
        public string? std { get; set; }
        public string? div { get; set; }
        public string? rollno { get; set; }
        public string? fname { get; set; }
        public string? mname { get; set; }
        public string? lname { get; set; }
        public string? mobile { get; set; }
        public string? contact2 { get; set; }
        public string? photopath { get; set; }
        public string? cardid { get; set; }
        public string? dob { get; set; }
        public string? address { get; set; }
        public string? academicyear { get; set; }
    }
}
