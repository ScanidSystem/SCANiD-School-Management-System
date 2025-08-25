using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.SearchModels
{
    public class StudentSearchModel
    {
        public string? RFID { get; set; }
        public string? GrNo { get; set; }
        public string? Class { get; set; }
        public string? Division { get; set; }
        public string? FName { get; set; }
        public string? MName { get; set; }
        public string? LName { get; set; }
        public bool? CheckCards { get; set; }
        public bool? CheckPhotos { get; set; }
        public string? StudentName { get; set; }
        public string? StudentIds { get; set; }
        public string? JobId { get; set; }
        public string? jobname { get; set; }
        public string? jobtype { get; set; }
        public string? jobcomment { get; set; }
        public string? AttendanceDate { get; set; }
        public string? SearchShift { get; set; }
        public string? Filter { get; set; }
        public List<ValuePairModel>? RFIDs { get; set; }
        public List<ValuePairModel>? GrNos { get; set; }
        public List<ValuePairModel>? Shifts { get; set; }
        public List<ValuePairModel>? Classes { get; set; }
        public List<ValuePairModel>? Divisions { get; set; }
        public List<ValuePairModel>? FNames { get; set; }
        public List<ValuePairModel>? MNames { get; set; }
        public List<ValuePairModel>? LNames { get; set; }
        public List<ValuePairModel>? FullNames { get; set; }
        public List<ValuePairModel>? JobTypes { get; set; }
        public List<ValuePairModel>? Jobs { get; set; }

        public List<ValuePairModel>? Filters { get; set; }
    }
}
