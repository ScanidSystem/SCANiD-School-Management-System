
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

        /// <summary>
        /// Identifies metadata fields that should not be logged as business-value changes.
        /// </summary>
        private bool IsSystemField(string propertyName)
        {
            return new[]
            {
                "createdon", "createdby", "lastupdatedon", "lastupdatedby","isactive","id","Id","AuditKey","OrgId","academicyear","subjectCode"
             }.Contains(propertyName, StringComparer.OrdinalIgnoreCase);
        }
        /// <summary>
        /// Populates audit and ownership fields for pending entity changes before EF Core writes them.
        /// </summary>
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
        /// <summary>
        /// Adds audit entries for inserted or modified entity values that are meaningful to users.
        /// </summary>
        public void AuditLogAdd(EntityEntry modifiedEntity,string AuditId,int PrimaryId)
        {

            if (modifiedEntity.State == EntityState.Added)
            {
                foreach (var property in modifiedEntity.OriginalValues.Properties)
                {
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
                        AuditKey = AuditId,
                        ColumnName = columnName,
                        NewValues = currentValue,
                        UserId = GetUserName(),
                        CreateDate = DateTime.Now   
                    });
                }
            }

            if (modifiedEntity.State == EntityState.Modified)
            {
                var dbValues = modifiedEntity.GetDatabaseValues();

                if (dbValues != null)
                {
                  
                    var auditKeyProperty = modifiedEntity.Properties
                        .FirstOrDefault(p => p.Metadata.Name == "AuditKey");
                    var AuditLogId = auditKeyProperty?.CurrentValue?.ToString() ?? "";

                  
                    foreach (var prop in modifiedEntity.Properties)
                    {
                        if (IsSystemField(prop.Metadata.Name))
                            continue;

                        var propertyName = prop.Metadata.Name;
                        var originalValue = dbValues[propertyName];
                        var currentValue = prop.CurrentValue;       

                        if (!Equals(originalValue, currentValue))
                        {
                            auditlist.Add(new AuditLog
                            {
                                OldValues = originalValue?.ToString(),
                                NewValues = currentValue?.ToString(),
                                ColumnName = propertyName,
                                AuditKey = AuditLogId,
                                KeyId = Convert.ToInt32(PrimaryId),
                                TableName = modifiedEntity.Metadata.DisplayName(),
                                ActionType = modifiedEntity.State.ToString(),
                                CreateDate = DateTime.Now,
                                UserId = GetUserName(),
                            });
                        }
                    }
                }
            }

        }
        /// <summary>
        /// Persists generated audit rows independently from the tracked business entity changes.
        /// </summary>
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
        /// <summary>
        /// Sets create/update metadata and protects immutable system fields from accidental modification.
        /// </summary>
        private void DeleteManager(EntityEntry entityEntry)
        {
            if (entityEntry.Entity is IEntity entity)
            {
                if (entityEntry.State == EntityState.Added)
                {
                    if (string.IsNullOrEmpty(entity.AuditKey))
                        entity.AuditKey = entity.GetNextValue();
                    AuditLogAdd(entityEntry, entity.AuditKey,0);
                   
                    entity.createdby = GetUserName();
                    entity.createdon = DateTime.Now;
                    entity.isactive = true;
                    entity.OrgId=Convert.ToInt32(GetOrgId());

                }
                else if (entityEntry.State == EntityState.Modified)
                {
                    entity.lastupdatedby = GetUserName();
                    entity.lastupdatedon = DateTime.Now;

                    SetNotModifiedIfExists(entityEntry, nameof(IEntity.OrgId));
                    SetNotModifiedIfExists(entityEntry, nameof(IEntity.isactive));
                    SetNotModifiedIfExists(entityEntry, nameof(IEntity.createdon));
                    SetNotModifiedIfExists(entityEntry, nameof(IEntity.createdby));
                    SetNotModifiedIfExists(entityEntry, nameof(IEntity.AuditKey));
                }

            }
        }

        /// <summary>
        /// Marks a property as unchanged when it exists on the tracked entity.
        /// </summary>
        private void SetNotModifiedIfExists(EntityEntry entityEntry, string propertyName)
        {
            if (entityEntry.Metadata.FindProperty(propertyName) != null)
            {
                entityEntry.Property(propertyName).IsModified = false;
            }
        }







    }
}


