using SMS.Models.ViewModels.Student;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DAL.Interfaces
{
    public interface IAttendanceDBService
    {
        void MoveStudentAttendanceEntriesFromTempToTable(string date);
        void MoveStaffAttendanceEntriesFromTempToTable(string date);
        int CheckIfStaffIsPresent(string cardid, string date);
        int CheckIfStudentIsPresent(string cardid, string date);
        string GetMinInTimeByCardAndDate(string cardid, string date);
        int GetAttendanceEntryCountsByCardAndDate(string cardid, string date);
        int GetShiftCountBySpanTime(string section, string time);
        int GetShiftCountByEndTime(string section, string time);
        int GetShiftCountsByGraceAndEndTime(string section, string time);
        int GetShiftCountsBySpanAndGraceTime(string section, string time);
        int GetShiftCountsByGraceTime(string section, string time);
        void UpdateAttendancePresentStatus(string date, string cardid);
        void UpdateStaffAttendancePresentStatus(string date, string cardid);
        int GetShiftCounts(string section, string time);
        void AddEntryToTempAttendanceTable(string cardid, string date, string time, int ispresent, int isStudent, string attstatus, string std, string div, string stddiv, string gender, string fullname, string shiftname, string grno, string _deviceid, int studentid, string createdby);
        void AddStaffEntryToTempAttendanceTable(string cardid, string date, string time, int ispresent, int isStudent, string attstatus, string std, string div, string stddiv, string gender, string fullname, string shiftname, string empcode, string _deviceid, int staffid, string createdby);
        void GetAttendanceStatusWithIntime(string cardid, string date, ref string minintime);
        void GetAttendanceStatus(string cardid, string date, ref int carddate);
        int GetAttendanceEntryCounts(string cardid, string date, string intime);
        void GetStaffRfIdDetails(string cardid, string academicyear, ref int rfidcount2, ref string staffsection,
           ref string empcode, ref int isStudent);
        void GetStudentRfIdDetails(string cardid, string academicyear, ref int rfidcount, ref string section,
            ref string grno, ref int isStudent);

        List<StudentViewModel> GetStudents(string academicyear);
        void ClearTempAttendance();
    }
}
