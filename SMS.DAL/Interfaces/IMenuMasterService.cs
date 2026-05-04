using SMS.Models.Database.Menu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DAL.Interfaces
{
    public interface IMenuMasterService
    {
        Task<List<MenuMasterModel>> GetMenuAsync();
    }
}
