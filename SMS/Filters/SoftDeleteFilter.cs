using Microsoft.EntityFrameworkCore;
using SMS.Models.IActiveInterface;
using System.Linq.Expressions;
using System.Reflection;

namespace SMS.Filters
{
    public class SoftDeleteFilter
    {
        public SoftDeleteFilter() { }

        private void ApplyFilters(ModelBuilder modelBuilder)
        {
            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(IActiveCheck).IsAssignableFrom(entity.ClrType))
                {
                    var parm = Expression.Parameter(entity.ClrType, "e");
                    var filter = Expression.Lambda(Expression.Equal(Expression.Property(parm, nameof(IActiveCheck.isactive)), Expression.Constant(true)), parm);
                    modelBuilder.Entity(entity.ClrType).HasQueryFilter(filter);
                }
                // var entityType = entity.GetType();
            }
        }
    }
}
