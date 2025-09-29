
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using SMS.Models.Database.Audite;
using SMS.Models.IActiveInterface;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Claims;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace SMS.EF
{
    public partial class SMSAppDBContext
    {
      private readonly List<AuditLog> auditlist = new List<AuditLog>();

        private bool IsSystemField(string propertyName)
        {
            return new[]
            {
                "createdon", "createdby", "lastupdatedon", "lastupdatedby","Id","id","isactive"
             }.Contains(propertyName, StringComparer.OrdinalIgnoreCase);
        }

        public void OnBeforeSaveChanges()
        {
            
            var modifiedEntities = ChangeTracker.Entries().Where(e => e.State == EntityState.Added || e.State == EntityState.Modified || e.State == EntityState.Deleted).ToList();
          
            foreach (var modifiedEntity in modifiedEntities)
            {
                var primaryKeys = modifiedEntity.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey());
                var tableName = modifiedEntity.Metadata.GetType().Name;
                int primaryKey =Convert.ToInt32(modifiedEntity.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey())?.CurrentValue?.ToString());
                if(modifiedEntity.State==EntityState.Added)
                {
                    AuditLogAdd(modifiedEntity, primaryKey);
                }
                if (modifiedEntity.State == EntityState.Modified)
                {
                    AuditLogAdd(modifiedEntity, primaryKey);
                }
            }
         
            AuditeSaveChanges(auditlist);
            base.SaveChanges();
        }


        public void AuditLogAdd(EntityEntry modifiedEntity,int KeyId)
        {
            foreach (var property in modifiedEntity.OriginalValues.Properties)
            {
                if (IsSystemField(property.Name))
                    continue;

                var originalValue = modifiedEntity.OriginalValues[property]?.ToString() ?? "null";
                var currentValue = modifiedEntity.CurrentValues[property]?.ToString() ?? "null";
                if (originalValue != currentValue)
                {
                    auditlist.Add(new AuditLog
                    {
                        TableName = modifiedEntity.Metadata.DisplayName(),
                        ActionType = modifiedEntity.State.ToString(),
                        KeyId = KeyId,
                        OldValues = originalValue,
                        //NewValues = currentValue,
                        UserId = "Admin" ?? "Unknown",
                        CreateDate = DateTime.UtcNow
                    });
                }
                else
                {
                    auditlist.Add(new AuditLog
                    {
                        TableName = modifiedEntity.Metadata.DisplayName(),
                        ActionType = modifiedEntity.State.ToString(),
                        KeyId = KeyId,
                        OldValues = originalValue,
                        NewValues = currentValue,
                        UserId = "Admin" ?? "Unknown",
                        CreateDate = DateTime.UtcNow
                    });
                }
            }

            DeleteManager(modifiedEntity,"");
        }
    
      
        private void AuditeSaveChanges(List<AuditLog> auditLogs)
        {
            try
            {
                foreach(var item in auditLogs)
                {
                    AuditLog.Add(item);
                    base.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
       
        private void DeleteManager(EntityEntry item, string UserId)
        {
            if (item.Entity is IEntity entity)
            {
                if (item.State == EntityState.Added)
                {
                    entity.createdby = "Admin"; ;
                    entity.createdon = DateTime.Now;
                    entity.isactive = true;
                }
                else if (item.State ==EntityState.Modified)
                {
                    entity.lastupdatedby = UserId;
                    entity.lastupdatedon = DateTime.Now;
                    item.Property(nameof(IEntity.createdon)).IsModified = false;
                    item.Property(nameof(IEntity.createdby)).IsModified = false;
                }
               
            }
        }

    }
}
