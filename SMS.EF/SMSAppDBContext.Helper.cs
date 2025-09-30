
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using SMS.Models.Database.Audite;
using SMS.Models.IActiveInterface;
using SMS.Models.IdManager;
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
                "createdon", "createdby", "lastupdatedon", "lastupdatedby","isactive","Id","id"
             }.Contains(propertyName, StringComparer.OrdinalIgnoreCase);
        }
        public void OnBeforeSaveChanges()
        {
            var modifiedEntities = ChangeTracker.Entries().Where(e => e.State == EntityState.Added || e.State == EntityState.Modified || e.State == EntityState.Deleted).ToList();

            foreach (var entry in modifiedEntities)
            {
                var primaryKeys = entry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey());
                var tableName = entry.Metadata.GetType().Name;
                int primaryKey = Convert.ToInt32(entry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey())?.CurrentValue?.ToString());
                if (entry.State == EntityState.Added)
                {
                    DeleteManager(entry, "");
                }
                if (entry.State == EntityState.Modified)
                {
                    AuditLogAdd(entry,"",primaryKey);
                }
            }
            AuditeSaveChanges(auditlist);
            base.SaveChanges();
        }

        


        public void AuditLogAdd(EntityEntry modifiedEntity,string AuditId,int PrimaryId)
        {
            foreach (var property in modifiedEntity.OriginalValues.Properties)
            {
              
                if (IsSystemField(property.Name))
                    continue;

                if(property.Name== "AuditKey" && string.IsNullOrEmpty(AuditId))
                {
                    AuditId = modifiedEntity.OriginalValues[property]?.ToString() ?? "null";
                    continue;
                }
                var originalValue = modifiedEntity.OriginalValues[property]?.ToString() ?? "null";
                var currentValue = modifiedEntity.CurrentValues[property]?.ToString() ?? "null";
                var Ids = modifiedEntity.Metadata.ToString();
                if (originalValue != currentValue)
                {
                    auditlist.Add(new AuditLog
                    {
                        TableName = modifiedEntity.Metadata.DisplayName(),
                        ActionType = modifiedEntity.State.ToString(),
                        KeyId = string.IsNullOrEmpty(PrimaryId.ToString()) ? 0 : Convert.ToInt32(PrimaryId),
                        AuditKey =  AuditId,
                        OldValues = originalValue,
                        NewValues = currentValue,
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
                        KeyId = string.IsNullOrEmpty(PrimaryId.ToString()) ? 0 : Convert.ToInt32(PrimaryId),
                        AuditKey =  AuditId,
                        OldValues = originalValue,
                        NewValues = currentValue,
                        UserId = "Admin" ?? "Unknown",
                        CreateDate = DateTime.UtcNow
                    });
                }
            }

            //DeleteManager(modifiedEntity, "");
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
        private void DeleteManager(EntityEntry entityEntry, string UserId)
        {
            if (entityEntry.Entity is IEntity entity)
            {
                if (entityEntry.State == EntityState.Added)
                {
                    if (string.IsNullOrEmpty(entity.AuditKey))
                        entity.AuditKey = entity.GetNextValue();
                    AuditLogAdd(entityEntry, entity.AuditKey,0);
                   

                    entity.createdby = "Admin"; ;
                    entity.createdon = DateTime.Now;
                    entity.isactive = true;

                }
                else if (entityEntry.State ==EntityState.Modified)
                {
                    entity.isactive = true;
                    entity.lastupdatedby = UserId;
                    entity.lastupdatedon = DateTime.Now;
                    entityEntry.Property(nameof(IEntity.createdon)).IsModified = false;
                    entityEntry.Property(nameof(IEntity.createdby)).IsModified = false;
                }
               
            }
        }







    }
}


