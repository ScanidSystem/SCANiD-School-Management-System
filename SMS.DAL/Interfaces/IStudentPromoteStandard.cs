using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DAL.Interfaces
{
    public interface IStudentPromoteStandard
    {
        DataTable GetPromotedList();
    }
}
