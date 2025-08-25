using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DAL.Interfaces
{
    public interface ICertificateDBService
    {
        DataTable GetBonafideDetails(int BonafideId);
        DataTable GetLeavingCertificateDetails(int LeavingCertificateId);
    }
}
