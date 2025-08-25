using SMS.DataTransfer.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Services.Interfaces
{
    public interface IMarksheetReportService
    {
        string GetReexamVTeacerReport(string url, DataTable datatable, string schoolname, string academicyear, string teachername);
        string GetLearingOutcomeItoVII(string url, string standard,
         string division, string lessthirty, string thirtythree, string fourtyone,
         string fiftyone, string sixtyone, string seventyone, string eightyone,
         string nintyone, string schoolname, string teacername, int classstrenth, string year);
        string GetVIToVIIOverallSummaryReport(string url, DataTable table,
                        string standard, string division, string teachername, string hm_name, string schoolname,
                        string scitr, string sstr, string pttr, string hintr,
                        string martr, string engtr, string mathtr, string wrktr, string arttr, string year);
        string GetIIIToVOverallSummaryReport(string url, DataTable table,
                        string standard, string division, string teachername, string hm_name,
                        string schoolname, string pttr, string hintr, string martr, string engtr,
                        string mathtr, string evstr, string wrktr, string arttr, string year);
        string GetIToIIOverallSummaryReport(string url, DataTable table, string standard, string division,
            string teachername, string hm_name, string schoolname, string pttr, string martr,
            string engtr, string mathtr, string evstr, string wrktr, string arttr, string year);
        string GetStandardGradeReportStdItoVII(string url, DataTable datatable, string schoolname,
            string academicyear, string hm_name);
        string GetOverallSummaryReport(string url, DataTable datatable, string std, string div, string
            teachername, string hm_name, string scitr, string sstr, string pttr,
            string hintr, string martr, string engtr, string mathtr, string santr, string wrktr,
            string arttr, string year);
        string GetDynamicClassTeacherReport(string url, DataTable datatable, string std, string div, string
            teachername, string academicyear, string schoolname, string hmname);
        string GetPerformanceKeySubjectReport(string url, MarksheetPerformanceReportViewModel
            marksheetPerformance);
        string GetLearingOutcomeCollage(string url, string standard,
             string division, string lessthirty, string thirtythree, string fourtyone,
             string fiftyone, string sixtyone, string seventyone, string eightyone,
             string nintyone, string schoolname, string teacername, int classstrenth);
        string GetCastePercentageCollage(string url, DataTable datatable, string standard,
                string division, string teachername, string totalgirls, string totalboys,
                string totalstud, string year, string schoolname);

        string GetMarkListReport(string url, DataTable datatable, string schoolname,
        string academicyear);
        string GetConsolidatedReport(string url, DataTable datatable, string schoolname,
        string academicyear, string teachername, string sddaorwe);
        string GetAverageReportCollage(string url, DataTable datatable, string schoolname,
        string academicyear, string teachername, int outoftotal);
        string GetAverageReport(string url, DataTable datatable, string schoolname,
        string academicyear, string teachername);
        string GetSubjectReport(string url, DataTable datatable, string schoolname,
        string academicyear, string teachername, string subjectname, string standard,
        string div, string examname, string subjectteacher = "");
        string GetEGradeReport(string url, DataTable datatable, string schoolname, string academicyear);
        string GetTeacerReport(string url, DataTable datatable, string schoolname, string academicyear, string teachername);
        string GetTeacerReport_Collage(string url, DataTable datatable, string schoolname, string academicyear, string teachername, int outoftotal);
    }
}
