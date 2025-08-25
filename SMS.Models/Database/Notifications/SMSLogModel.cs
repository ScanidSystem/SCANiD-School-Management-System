using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.Notifications
{
    [Table("smslog")]
    public class SMSLogModel
    {
        public string? cardid { get; set; }
        public string? smsdate { get; set; }
        public string? message { get; set; }
        public string? studentname { get; set; }
        public string? std { get; set; }
        public string? div { get; set; }
        public string? smstime { get; set; }
        public string? mob { get; set; }
        public string? totsms { get; set; }
        public string? insms { get; set; }
        public string? outsms { get; set; }
        public string? absentee { get; set; }
        public string? systemerror { get; set; }
        public string? inpunch { get; set; }
        public string? outpunch { get; set; }
        public string? smsresponse { get; set; }
        public bool messagesent { get; set; }
        public string? othersms { get; set; }
        public string? birthdaysms { get; set; }
        public string? sentby { get; set; }
        public string? notificationtype { get; set; }
    }
}
