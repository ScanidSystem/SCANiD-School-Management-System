using SCANiD.MarksheetModule.Datasetxsd;
using SMS.Models.ViewModels.Exams;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DAL.Interfaces
{
    public interface IMarksheetDBReportService
    {
        Std_Grade_ds GetStandardGradeDatasetForStdIToVII(string std, string div, string academicyear);
        void CalcuatePercentageIToVII(string std, string div, string academicyear,
           int stdid, int examid, string examids);
        DataTable GetStudentAndMarksTableByStandardAndDiv(string std, string div, string academicyear);
        void CalcuatePercentageVIII(string std, string div, string academicyear,
            int stdid, int examid, string examids);
        string GetPerformKeyCountByStdAndDiv(string std, string div, string academicyear, string frompercent, string topercent);
        DataTable GetPerformKeyRecordsByStdAndDiv(string std, string div, string academicyear, string frompercent, string topercent);
        void CalcuatePercentageIX(string std, string div, string academicyear, int stdid, int examid, string examids);
        CasteStd GetCastePerecentageDatasetForSchool(string std, string div, string academicyear);
        void CalcuatePercentageXI(string std, string div, string academicyear);
        string GetPercentageCountBetween91to100(string std, string div, string academicyear);
        string GetPercentageCountBetween81to91(string std, string div, string academicyear);
        string GetPercentageCountBetween71to81(string std, string div, string academicyear);
        string GetPercentageCountBetween61to71(string std, string div, string academicyear);
        string GetPercentageCountBetween51to61(string std, string div, string academicyear);
        string GetPercentageCountBetween41to51(string std, string div, string academicyear);
        string GetPercentageCountBetween35to40(string std, string div, string academicyear);
        string GetPercentageCountBetween0to35(string std, string div, string academicyear);
        GirlAndBoysCountModel GetGirlandBoysCounts(string std, string div, string academicyear);
        CasteStd GetCastePerecentageDatasetForCollage(string std, string div, string academicyear);
    }
}
