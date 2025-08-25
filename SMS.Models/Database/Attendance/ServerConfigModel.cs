using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.Attendance
{
    [Table("ServerConfig")]
    public class ServerConfigModel
    {
        [Key]
        public int id { get; set; }
        public string? databasepath { get; set; }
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
