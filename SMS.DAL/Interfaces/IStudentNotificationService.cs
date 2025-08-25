using SMS.Models.Database.Student;
using SMS.Models.ViewModels.Student;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DAL.Interfaces
{
    public interface IStudentNotificationService
    {
        List<StudentViewModel> GetAbsentStudent(string shift, string standard, string division, DateTime date,
            string academicyear);
        List<StudentViewModel> GetPresentStudent(string shift, string spantime, string gracetime, string endtime
            ,string endtime2, bool inpunch, bool outpunch, DateTime date, string academicyear);
    }
}
