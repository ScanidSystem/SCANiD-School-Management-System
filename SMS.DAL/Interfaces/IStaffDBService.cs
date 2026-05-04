using SMS.Models.Database.Audite;
using SMS.Models.ViewModels.Audit;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DAL.Interfaces
{
    public interface IStaffDBService
    {
        DataTable GetStaffList();
        DataTable GetById(int id);
        DataTable Search(string q);
        Task<int> DeleteAsync(string tblName, int id);
        Task<List<AuditLogViewModel>> AuditAsync(string tblName, string id);
        int  Delete(string tblName, int id);
    }
}
