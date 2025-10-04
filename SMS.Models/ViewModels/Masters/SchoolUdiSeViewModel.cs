using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Masters
{
    public class SchoolUdiSeViewModel
    {
        public int id { get; set; }
        public int std { get; set; }
        public string schoolname { get; set; }
        public string schooludise { get; set; }
        public string academicyear { get; set; }
        public bool? isactive { get; set; }
        public string? AuditKey { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
    }
}
