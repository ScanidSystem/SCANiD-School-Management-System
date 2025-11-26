using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SMS.Models.ViewModels.Student;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DAL.Interfaces
{
    public interface IStudentMasterDbService
    {
       List<StudentViewModel> GetStudents(string academicyear,int OrgId);

    }
}
