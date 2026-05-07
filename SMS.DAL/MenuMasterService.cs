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

     

        public Task<List<MenuMasterModel>> GetMenuAsync()
        {
            throw new NotImplementedException();
        }
    }
}
