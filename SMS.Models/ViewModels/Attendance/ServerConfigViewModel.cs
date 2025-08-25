using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Attendance
{
    public class ServerConfigViewModel
    {
        public int id { get; set; }
        [Display(Name = "Database Path")]
        [Required]
        [MaxLength(100)]
        public string? databasepath { get; set; }
        [Display(Name = "IO Data Path")]
        [Required]
        [MaxLength(100)]
        public string? iodatapath { get; set; }
        public string? photopath { get; set; }
        public string? downloadpath { get; set; }
        public string? backuppath { get; set; }
        public string? backuptime { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? updatedon { get; set; }
        public string? updatedby { get; set; }
    }
}
