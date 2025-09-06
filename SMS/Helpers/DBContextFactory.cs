using Microsoft.EntityFrameworkCore;
using SMS.EF;

namespace SMS.Helpers
{
    public static class DBContextFactory
    {
        public static SMSAppDBContext Create(string connid)
        {
            //var connstr = ConnectionStrings[connid];
            var optionsbuilder = new DbContextOptionsBuilder<SMSAppDBContext>();
            optionsbuilder.UseSqlServer("SMSAppDBContext");
            return new SMSAppDBContext(optionsbuilder.Options);
          
        }
    }
}
