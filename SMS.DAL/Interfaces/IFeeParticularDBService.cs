using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DAL.Interfaces
{
    public interface IFeeParticularDBService
    {
        List<string> GetFeeParticularColumns();
        DataTable GetParticularDetails(string builder, string academicyear);
        void RemoveParticularDetails(string academicyear);
        void AddParticular(string colbuilder, string valbuilder);
        int GetFeeParticularDetailsByStandardAndAcademicYear(string stdanard, string academicyear);
        void SaveParticularStandard(string standard, string academicyear, string username);
        void SaveParticularHeader(string fees, string feesheader, string standardcolumnname, string standard, string academicyear, string Total, string Username);
    }
}
