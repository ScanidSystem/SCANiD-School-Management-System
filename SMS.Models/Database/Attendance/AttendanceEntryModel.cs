using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.Attendance
{
    [Table("AttendanceEntry")]
    public class AttendanceEntryModel
    {
        [Key]
       // public Guid id { get; set; } // change it to int because in attendency entry table it is Int and  auto increment
        public int id { get; set; }
        public string? cardid { get; set; }
        public string? date1 { get; set; }
        public string? intime { get; set; }
        public string? outtime { get; set; }
        public bool? ispresent { get; set; }
        public string? reason { get; set; }
        public bool? isstudent { get; set; }
        public string? att_status { get; set; }
        public string? std { get; set; }
        public string? div { get; set; }
        public string? stddiv { get; set; }
        public string? gender { get; set; }
        public string? stuname { get; set; }
        public string? shiftname { get; set; }
        public string? devid { get; set; }
        public string? verifytype { get; set; }
        public string? att_cardid { get; set; }
        public string? cardtype { get; set; }
        public  bool? ismanualattendance { get; set; }
        public int? studentid { get; set; }
        public int? staffid { get; set; }
        public DateTime? createdon { get; set; }
        public string createdby { get; set; }
    }
}
