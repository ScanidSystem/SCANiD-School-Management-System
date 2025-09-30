using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.IActiveInterface
{
    public interface IActiveCheck
    {
        bool isactive { get; set; }
    }

    public interface AuditId
    {
        string? AuditKey { get; set; }
    }
}
