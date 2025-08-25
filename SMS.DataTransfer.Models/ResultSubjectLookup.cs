using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DataTransfer.Models
{
    public class ResultSubjectLookup
    {
        public const string eng = "English";
        public const string mar = "Marathi";
        public const string hindi = "Hindi";
        public const string sanskrit = "Hindi_Sanskrit_Comp";
        public const string maths = "Maths";
        public const string sci = "Science";
        public const string socstudy = "Social Studies";
        public const string art = "Art";
        public const string we = "W.E.";
        public const string pt = "P.T.";
        public const string evs = "EVS";
        public static string physicaleducation = "Physical Education";
        public static string sdaa = "SDAA";
        public static string ds = "DS";
        public static string waterrducation = "Water Service";
    }

    public class ResultCollageSubjectLookup
    {
        public const string english = "English";
        public const string marathi = "Marathi";
        public const string hindi = "Hindi";
        public const string it = "IT";
        public const string oc = "OC";
        public const string bk = "B.K";
        public const string eco = "Economics";
        public const string sp = "S.P";
        public const string math = "Maths";
        public const string evs = "E.V.S";
        public const string pt = "P.T";
        public const string geog = "Geography";
        public const string physics = "Physics";
        public const string chemistry = "Chemistry";
        public const string biology = "Biology";
    }

    public class ResultExamLookup
    {
        public const string First_Term = "I Term";
        public const string Second_Term = "II Term";
        public const string Regular = "Regular";
        public const string SemesterI = "I Semester";
        public const string SemesterII = "II Semester";
    }

    public class ResultCollageExamLookup
    {
        public const string u1 = "Unit I";
        public const string u2 = "Unit II";
        public const string sem1 = "Semester I";
        public const string sem2 = "Semester II";
    }

    public class ResultRemarkLookup
    {
        public const string Pass = "Pass";
        public const string Fail = "Fail";
        public const string ReExam = "Re-Exam";
    }
}
