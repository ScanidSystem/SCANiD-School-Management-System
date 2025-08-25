using SMS.DataTransfer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Services.Interfaces
{
    public interface IResultService
    {
        string GetCollageFinalResult(string url, CollegeStudentReportViewModel model);
        string GetResult(string url, StudentReportCardViewModel model);
        string GetFinalResult(string url, StudentReportCardViewModel model);
        ApiResponseModel GetFinalResultVIII(string url, StudentReportCardViewModel model);
    }
}
