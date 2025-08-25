using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Notifications
{
    public class NotificationPunchModel
    {
        public string month { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string section { get; set; }
        public string std { get; set; }
        public string div { get; set; }
        public string classstrength { get; set; }
        public string totalinpunch { get; set; }
        public string totaloutpunch { get; set; }
        public string totalinsms { get; set; }
        public string totaloutsms { get; set; }
        public string totalabsent { get; set; }
        public string schoolname { get; set; }
        public string address { get; set; }
        public string logopath { get; set; }
    }
}
