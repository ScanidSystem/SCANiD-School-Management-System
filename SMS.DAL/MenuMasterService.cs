using Microsoft.Extensions.Configuration;
using SMS.DAL.Interfaces;
using SMS.Models.Database.Menu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DAL
{
    public class MenuMasterService : IMenuMasterService
    {
        //private readonly string _connectionString;
        //public MenuMasterService(IConfiguration configuration)
        //{
        //    _connectionString = configuration.GetConnectionString("SMSAppDBContext");
        //}

     

        public Task<List<MenuMasterModel>> GetMenuAsync()
        {
            throw new NotImplementedException();
        }
    }
}
