using DocumentFormat.OpenXml.Office2010.CustomUI;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Mvc.Razor.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using SMS.DAL.Interfaces;
using SMS.EF;

namespace SMS.Helpers
{
    public static class DBContextFactory
    {

        //public static SMSAppDBContext Create(string connid)
        //{
        //    // Load configuration from appsettings.json
        //    var config = new ConfigurationBuilder()
        //        .SetBasePath(Directory.GetCurrentDirectory()) // Or AppContext.BaseDirectory
        //        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
        //        .Build();

        //    // Get the connection string by name
        //    var connStr = config.GetConnectionString(connid);

        //    if (string.IsNullOrEmpty(connStr))
        //    {
        //        throw new InvalidOperationException($"Connection string '{connid}' not found.");
        //    }

        //    // Build options with the connection string
        //    var optionsBuilder = new DbContextOptionsBuilder<SMSAppDBContext>();
        //    optionsBuilder.UseSqlServer(connStr);

        //    return new SMSAppDBContext(optionsBuilder.Options);
        //}


        //public static SMSAppDBContext Create(string connid)
        //{
        //    var connstr = ConfigurationManager.ConnectionStrings["SMSAppDBContext"]?.ConnectionString;

        //    if (string.IsNullOrEmpty(connstr))
        //    {
        //        throw new InvalidOperationException($"Connection string '{connid}' not found.");
        //    }

        //    var optionsBuilder = new DbContextOptionsBuilder<SMSAppDBContext>();
        //    optionsBuilder.UseSqlServer(connstr);

        //    return new SMSAppDBContext(optionsBuilder.Options);
        //}


        //public static SMSAppDBContext Create(string connid)
        //{
        //    //var connstr = ConfigurationManager.ConnectionStrings[""]?.ConnectionString;
        //    var optionsbuilder = new DbContextOptionsBuilder<SMSAppDBContext>();
        //    optionsbuilder.UseSqlServer("SMSAppDBContext");
        //    return new SMSAppDBContext(optionsbuilder.Options);

        //}
    }
}
