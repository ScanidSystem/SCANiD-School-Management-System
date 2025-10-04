using Microsoft.EntityFrameworkCore.ChangeTracking;
using Newtonsoft.Json;
using SMS.Models.Database.Audite;
using SMS.Models.IActiveInterface;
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
        public string? ColumnName { get; set; }
        public DateTime? CreateDate { get; set; }
        [NotMapped]
        public string? Keyprimary { get; set; }
        //public Dictionary<string, object> KeyIds { get; }
    }



}


public class AuditEntry
{
    public AuditEntry(EntityEntry entry)
    {
        Entry = entry;
    }
    public EntityEntry Entry { get; }
    public string UserId { get; set; }
    public string TableName { get; set; }
    public string? ColumnName { get; set; }
    public Dictionary<string, object> KeyValues { get; } = new Dictionary<string, object>();
   // public string KeyValues { get; set; }
    public Dictionary<string, object> OldValues { get; } = new Dictionary<string, object>();
    public Dictionary<string, object> NewValues { get; } = new Dictionary<string, object>();
    public string ActionType { get; set; }
    public string? AuditKey { get; set; }
    public List<string> ChangedColumns { get; } = new List<string>();
    public AuditLog ToAudit()
    {
        var audit = new AuditLog();
        audit.UserId = UserId;
        audit.ActionType = ActionType;
        audit.TableName = TableName;
        audit.CreateDate = DateTime.Now;
        audit.ColumnName = ColumnName;
        audit.Keyprimary = OldValues.Count == 0 ? null : JsonConvert.SerializeObject(KeyValues); ;
        audit.AuditKey = AuditKey;
        audit.OldValues = OldValues.Count == 0 ? null : JsonConvert.SerializeObject(OldValues);
        audit.NewValues = NewValues.Count == 0 ? null : JsonConvert.SerializeObject(NewValues);
        return audit;
    }
}




