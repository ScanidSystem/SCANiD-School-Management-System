
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using SMS.Models.Database.Audite;
using SMS.Models.IActiveInterface;
using SMS.Models.IdManager;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.Entity.Core.Metadata.Edm;
using System.Linq;
using System.Linq.Expressions;
using System.Security.AccessControl;
using System.Security.Claims;
using System.Security.Principal;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;



namespace SMS.EF
{
    public partial class SMSAppDBContext
    {
      private readonly List<AuditLog> auditlist = new List<AuditLog>();
         string AuditLogId =null;
        private bool IsSystemField(string propertyName)
        {
            return new[]
            {
                "createdon", "createdby", "lastupdatedon", "lastupdatedby","isactive","id","Id","AuditKey"
             }.Contains(propertyName, StringComparer.OrdinalIgnoreCase);
        }

        public string GetUserName()
        {
            return "Admin";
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
                    DeleteManager(entry);
                }
                if (entry.State == EntityState.Modified)
                {
                    DeleteManager(entry);
                    AuditLogAdd(entry, "", primaryKey);
                }
            }

            AuditeSaveChanges(auditlist);
            base.SaveChanges();
        }

        public void AuditLogAdd(EntityEntry modifiedEntity,string AuditId,int PrimaryId)
        {

            if (modifiedEntity.State == EntityState.Added)
            {
                foreach (var property in modifiedEntity.OriginalValues.Properties)
                {
                    if (property.Name == "AuditKey" && string.IsNullOrEmpty(AuditId))
                    {
                        AuditLogId = modifiedEntity.OriginalValues[property]?.ToString() ?? "null";
                        continue;
                    }
                    if (IsSystemField(property.Name))
                        continue;
                    var originalValue = modifiedEntity.OriginalValues[property]?.ToString() ?? "null";
                    var currentValue = modifiedEntity.CurrentValues[property]?.ToString() ?? "null";
                    var columnName = string.IsNullOrEmpty(property.Name) ? "Not define" : property.Name;

                    auditlist.Add(new AuditLog
                    {
                        TableName = modifiedEntity.Metadata.DisplayName(),
                        ActionType = modifiedEntity.State.ToString(),
                        KeyId = string.IsNullOrEmpty(PrimaryId.ToString()) ? 0 : Convert.ToInt32(PrimaryId),
                        AuditKey = AuditLogId,
                        ColumnName = columnName,
                        // OldValues = originalValue,
                        NewValues = currentValue,
                        UserId = GetUserName(),
                        CreateDate = DateTime.UtcNow
                    });
                }
            }

            if (modifiedEntity.State == EntityState.Modified)
            {
                var dbValues = modifiedEntity.GetDatabaseValues();

                if (dbValues != null)
                {
                    foreach (var prop in modifiedEntity.Properties)
                    {

                        if (prop.Metadata.Name == "AuditKey" && string.IsNullOrEmpty(AuditId))
                        {
                            // AuditLogId = modifiedEntity.OriginalValues[pr]?.ToString() ?? "null";
                            AuditLogId = prop.CurrentValue?.ToString() ?? "null";
                            continue;
                        }
                        if (IsSystemField(prop.Metadata.Name))
                            continue;



                        var propertyName = prop.Metadata.Name;

                        var originalValue = dbValues[propertyName];     // Value from DB (before change)
                        var currentValue = prop.CurrentValue;           // New value being saved

                        // Compare values (considering nulls safely)
                        if (!Equals(originalValue, currentValue))
                        {
                            auditlist.Add(new AuditLog
                            { 
                                OldValues= originalValue?.ToString(),
                                NewValues=currentValue?.ToString(),
                                ColumnName= propertyName ,
                                AuditKey= AuditLogId,
                                KeyId = string.IsNullOrEmpty(PrimaryId.ToString()) ? 0 : Convert.ToInt32(PrimaryId),
                                TableName = modifiedEntity.Metadata.DisplayName(),
                                ActionType = modifiedEntity.State.ToString(),
                                CreateDate = DateTime.UtcNow,
                                UserId= GetUserName(),
                            });
                        }
                    }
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
        private void DeleteManager(EntityEntry entityEntry)
        {
            if (entityEntry.Entity is IEntity entity)
            {
                if (entityEntry.State == EntityState.Added)
                {
                    if (string.IsNullOrEmpty(entity.AuditKey))
                        entity.AuditKey = entity.GetNextValue();
                    AuditLogId=entity.AuditKey;
                    AuditLogAdd(entityEntry, entity.AuditKey,0);
                   
                    entity.createdby = GetUserName();
                    entity.createdon = DateTime.Now;
                    entity.isactive = true;

                }
                else if (entityEntry.State ==EntityState.Modified)
                {
                    entity.lastupdatedby = GetUserName();
                    entity.lastupdatedon = DateTime.Now;
                    entityEntry.Property(nameof(IEntity.isactive)).IsModified = false;
                    entityEntry.Property(nameof(IEntity.createdon)).IsModified = false;
                    entityEntry.Property(nameof(IEntity.createdby)).IsModified = false;
                }
               
            }
        }







    }
}


