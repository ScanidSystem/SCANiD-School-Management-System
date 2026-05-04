using Microsoft.EntityFrameworkCore;
using SMS.DAL.Interfaces;
using SMS.Models.Database.Masters;
using SMS.Models.IActiveInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SMS.EF.Filters
{
    public static class DynamicTenantFilter
    {
        //public static void ApplyOrgFilters(this ModelBuilder modelBuilder, ICurrentUserService currentUser)
        //{
        //    foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        //    {
        //        if (typeof(IOrgId).IsAssignableFrom(entityType.ClrType))
        //        {
        //            var method = typeof(DynamicTenantFilter)
        //                .GetMethod(nameof(SetOrgFilter), BindingFlags.NonPublic | BindingFlags.Static)
        //                ?.MakeGenericMethod(entityType.ClrType);

        //            method?.Invoke(null, new object[] { modelBuilder, currentUser });
        //        }
        //    }
        //}
        //private static void SetOrgFilter<TEntity>(ModelBuilder modelBuilder, ICurrentUserService currentUser)
        //where TEntity : class, IOrgId
        //{
        //    if (currentUser?.OrgIdNew == null || currentUser.OrgIdNew == 0)
        //        return;
        //    Expression<Func<TEntity, bool>> filter = e => e.OrgId == currentUser.OrgIdNew;
        //    modelBuilder.Entity<TEntity>().HasQueryFilter(filter);
        //}



        public static void ApplyOrgFilters(this ModelBuilder modelBuilder, ICurrentUserService currentUser)
        {
            // Loop through all entity types in the model
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {

                if (typeof(IOrgId).IsAssignableFrom(entityType.ClrType))
                {
                    var method = typeof(DynamicTenantFilter)
                        .GetMethod(nameof(SetOrgFilter), BindingFlags.NonPublic | BindingFlags.Static)
                        ?.MakeGenericMethod(entityType.ClrType);

                    method?.Invoke(null, new object[] { modelBuilder, currentUser });
                }
            }
        }

        private static void SetOrgFilter<TEntity>(ModelBuilder modelBuilder, ICurrentUserService currentUser)
       where TEntity : class, IOrgId
        {
            Expression<Func<TEntity, bool>> filter = e => e.OrgId == currentUser.OrgIdNew;
            modelBuilder.Entity<TEntity>().HasQueryFilter(filter);
        }
    }
}
