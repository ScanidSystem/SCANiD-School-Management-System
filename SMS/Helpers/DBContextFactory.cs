using Microsoft.EntityFrameworkCore;
using SMS.EF;

namespace SMS.Helpers
{
    public static class DBContextFactory
    {
        public static Dictionary<string, string> ConnectionStrings { get; set; }

        public static void SetConnectionString(Dictionary<string, string> connectionStrings)
        {
            ConnectionStrings = connectionStrings;
        }

        public static SMSAppDBContext Create(string connid)
        {
            if(!string.IsNullOrEmpty(connid))
            {
                //var connstr = ConnectionStrings[connid];
                var optionsbuilder = new DbContextOptionsBuilder<SMSAppDBContext>();
                optionsbuilder.UseSqlServer("SMSAppDBContext");
                return new SMSAppDBContext(optionsbuilder.Options);
            }
            else
            {
                throw new ArgumentException("SQL Connection ID");
            }
        }
    }
}
