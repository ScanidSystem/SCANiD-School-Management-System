using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Infrastucture
{
    public class JsonResultModel
    {
        public string status { get; set; }
        public string filename { get; set; } 
        public string data { get; set; }
        public List<string> allFiles { get; set; }
    }

    public class NotificationResultModel
    {
        public string status { get; set; }
        public string message { get; set; }
        public bool result { get; set; }
    }
}
