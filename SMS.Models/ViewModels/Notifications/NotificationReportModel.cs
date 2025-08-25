using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Notifications
{
    public class NotificationReportModel
    {
        public List<ValuePairModel>? months { get; set; }
        public List<ValuePairModel>? shifts { get; set; }
        public List<ValuePairModel>? stds { get; set; }
        public List<ValuePairModel>? divs { get; set; }
        public List<ValuePairModel>? students { get; set; }
        public List<ValuePairModel>? staffs { get; set; }
        public bool smstype { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
    }

    public class NotificationRequestModel
    {
        public string? ReportType { get; set; }
        public string? Month { get; set; }
        public string? FromDate { get; set; }
        public string? ToDate { get; set; }
        public string? Shift { get; set; }
        public string? Standard { get; set; }
        public string? Division { get; set; }
        public string StudentId { get; set; }
        public string Staff { get; set; }
        public string? SMSType { get; set; }
    }
}
