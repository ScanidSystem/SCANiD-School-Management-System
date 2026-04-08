using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Lookups
{
    public class Lookup_TableTypes
    {
        public const string AcademicYears = "AcademicYear";
        public const string AdmissionTypes = "AdmissionTypes";
        public const string BloodGroups = "BloodGroup";
        public const string Castes = "Caste";
        public const string Categories = "Category";
        public const string Divisions = "Divisions";
        public const string Div = "Div";
        public const string FreeshipTypes = "FreeshipTypes";
        public const string Religions = "Religion";
        public const string Sections = "Sections";
        public const string SchoolMaster = "SchoolSectionMaster";
        public const string Shifts = "ShiftMaster";
        public const string Standards = "Standards";
        public const string std = "std";
        public const string States = "States";
        public const string SubCastes = "SubCaste";
        public const string FeesStandard = "FeesStandard";
        public const string House = "houses";
        public const string PromotedStandards = "PromotedStandards";
        public const string DivisionMappings = "DivisionMappings";
        public const string FeesAccounts = "FeesAccount";
        public const string IdCardSettings = "IdCardSettings";
        public const string FeeCategory = "FeeCategory";
        public const string FeesFine = "FeesFine";
        public const string FeeAccountHeader = "FeeAccountHeader";
        public const string FreeshipRule = "FreeshipRules";
        public const string Staff = "Staff";
        public const string Designation = "Designation";
        public const string SMSSettings = "SMSSettings";
        public const string EmailSettings = "EmailSettings";
        public const string WhatsappSettings = "WhatsappSettings";
        public const string MessageTemplates = "MessageTemplates";
        public const string FourthChild = "fourthchildmaster";
        public const string Role = "Roles";
        public const string Right = "Right";
        public const string RoleRight = "RoleRight";
        public const string PTAMembers = "PTAMembers";
        public const string PtaMaster = "ptamaster";
        public const string BusGroup = "BusGroup";
        public const string BusGroupMaster = "BusGroupMaster";
        public const string BusNumber = "BusNumber";
        public const string BusStudent = "BusStudent";
        public const string BusStudentMaster = "BusStudentMaster";
        public const string ReportSettings = "ReportSettings";
        public const string Subjects = "Subjects";
        public const string Exams = "Exams";
        public const string SubjectMarks = "SubjectMarks";
        public const string ClassTeacher = "ClassTeacher";
        public const string SubjectTeacher = "SubjectTeacher";
        public const string WorkingDays = "WorkingDays";
        public const string Grade = "grades";
        public const string StandardGrade = "standardgrades";
        public const string Country = "Country";
        public const string City = "City";
        public const string OrganizationMaster = "OrganizationMaster";
        public const string Stdpromotion = "stdpromotion";
        public const string Stddivmapping = "stddivmapping";
        public const string Freshiptypes = "freshiptypes";
        public const string FineCategory = "FineCategory";
        public const string Exammaster = "exammaster";
        public const string SubjectMaster = "SubjectMaster";
        public const string TeachersDetails = "TeachersDetails";
        public const string Subjectteachersdetails = "subjectteachersdetails";
        public const string Studentmanster = "studentmaster";
        public const string LeavingCertificate = "LeavingCertificate";
        public const string DriverMaster = "DriverMaster";
        public const string MenuMaster = "MenuMaster";
        public const string SchoolMasters = "SchoolMaster";


    }

   

    public enum FeeCategoryTypes
    {
        AdmissionFees,
        AdmissionFee,
        TutionFee,
        TermFee,
        IDCard,
        IT
    }

    public class AdmissionTypes
    {
        public const string regular = "regular";
        public const string newadmission = "newadmission";
    }

    public class PaymentTypes
    {
        public const string Cash = "Cash";
        public const string Cheque = "Cheque";
        public const string NetBanking = "NetBanking";
        public const string UPI = "UPI";
    }

    public enum ChequeStatusTypes
    {
        ChequeCleared,
        ChequeBounce,
        Cancel

    }
}
