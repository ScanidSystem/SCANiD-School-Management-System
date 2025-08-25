using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.Generic
{
    [Table("errorlogs")]
    public class ErrorLogModel
    {
        [Key]
        public int id { get; set; }
        public string? action { get; set; }
        public string? controller { get; set; }
        public string? query { get; set; }
        public string message { get; set; }
        public string? errordetails { get; set; }
        public DateTime? createdon { get; set; }
        public string? username { get; set; }
    }
}
