using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.IActiveInterface
{
    public interface IEntity:IActiveCheck, AuditId
    {
         DateTime? createdon { get; set; }
         string? createdby { get; set; }
         DateTime? lastupdatedon { get; set; }
         string? lastupdatedby { get; set; }
        int? OrgId { get; set; }
    
    }
}
