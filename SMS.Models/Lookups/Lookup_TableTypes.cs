using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Lookups
{
    public class Lookup_TableTypes
    {
        public const string AcademicYears = "AcademicYears";
        public const string AdmissionTypes = "AdmissionTypes";
        public const string BloodGroups = "BloodGroups";
        public const string Castes = "Castes";
        public const string Categories = "Categories";
        public const string Divisions = "Divisions";
        public const string FreeshipTypes = "FreeshipTypes";
        public const string Religions = "Religions";
        public const string Sections = "Sections";
        public const string Shifts = "Shifts";
        public const string Standards = "Standards";
        public const string States = "States";
        public const string SubCastes = "SubCastes";
        public const string FeesStandards = "FeesStandards";
        public const string House = "House";
        public const string PromotedStandards = "PromotedStandards";
        public const string DivisionMappings = "DivisionMappings";
        public const string FeesAccounts = "FeesAccounts";
        public const string IdCardSettings = "IdCardSettings";
        public const string FeeCategory = "FeeCategory";
        public const string FeesFine = "FeesFine";
        public const string FeeAccountHeader = "FeeAccountHeader";
        public const string FreeshipRule = "FreeshipRule";
        public const string Staff = "Staff";
        public const string Designation = "Designation";
        public const string SMSSettings = "SMSSettings";
        public const string EmailSettings = "EmailSettings";
        public const string WhatsappSettings = "WhatsappSettings";
        public const string MessageTemplates = "MessageTemplates";
        public const string FourthChild = "FourthChild";
        public const string Role = "Role";
        public const string Right = "Right";
        public const string RoleRight = "RoleRight";
        public const string PTAMembers = "PTAMembers";
        public const string BusGroup = "BusGroup";
        public const string BusNumber = "BusNumber";
        public const string BusStudent = "BusStudent";
        public const string ReportSettings = "ReportSettings";
        public const string Subjects = "Subjects";
        public const string Exams = "Exams";
        public const string SubjectMarks = "SubjectMarks";
        public const string ClassTeacher = "ClassTeacher";
        public const string SubjectTeacher = "SubjectTeacher";
        public const string WorkingDays = "WorkingDays";
        public const string Grade = "Grade";
        public const string StandardGrade = "StandardGrade";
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
