using Microsoft.EntityFrameworkCore.ChangeTracking;
using Newtonsoft.Json;
using SMS.Models.Database.Audite;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.Audite
{
    [Table("AuditLog")]
    public class AuditLog
    {
        [Key]
        public int Id { get; set; }
        public string? AuditKey { get; set; }
        public string? TableName { get; set; }
        public string? ActionType { get; set; }
        public int KeyId { get; set; }   // Primary key(s)
        public string? OldValues { get; set; }   
        public string? NewValues { get; set; }  
        public string? UserId { get; set; }
        public DateTime? CreateDate { get; set; }
        //[NotMapped]
      
        //public Dictionary<string, object> KeyIds { get; }
    }
}



