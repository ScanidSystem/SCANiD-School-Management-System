using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Lookups
{
    public class ApiLookup
    {
        // Fees Reports
        public const string Report_Receipt_Cash = "//FeesReceipts//CashReceipt";
        public const string Report_Receipt_Chqeue = "//FeesReceipts//ChqeueReceipt";
        public const string Report_Fees_DailyCollection = "//FeesReports//DailyCollection";
        public const string Report_Fees_DailyCollectionByPaymentMode = "//FeesReports//DailyCollectionByPaymentMode";
        public const string Report_Fees_FeesOutstandingReport = "//FeesReports//FeesOutstandingReport";
        public const string Report_Fees_FeesOutstandingReportByDateFilter = "//FeesReports//FeesOutstandingReportByDateFilter";
        public const string Report_Fees_DailyRegister_FullReport = "//FeesReports//DailyRegisterFullReport";
        public const string Report_Fees_DailyRegister_AuditReport = "//FeesReports//DailyRegisterAuditReport";
        public const string Report_Fees_SummaryReport = "//FeesReports//SummaryReport";
        public const string Report_Fees_DetailedSummaryReport = "//FeesReports//DetailedSummaryReport";
        public const string Report_Fees_CancelledReceiptsReport = "//FeesReports//CancelledReceiptsReport";
        public const string Report_Fees_StudentFreeshipReport = "//FeesReports//StudentFreeshipReport";
        public const string Report_Fees_StudentConcessionReport = "//FeesReports//StudentConcessionReport";

        // Student Attendance Reports
        public const string Report_Attendance_StudentInOutReport = "//StudentAttendanceReports//InOutReport";
        public const string Report_Attendance_StudentDayBookReport = "//StudentAttendanceReports//DayBook";
        public const string Report_Attendance_StudentWeeklyReport = "//StudentAttendanceReports//StudentWeeklyReport";
        public const string Report_Attendance_StudentEducationalReport = "//StudentAttendanceReports//StudentEducationalReport";
        public const string Report_Attendance_StudentAbsentReport = "//StudentAttendanceReports//StudentAbsentReport";
        public const string Report_Attendance_StudentLateComersReport = "//StudentAttendanceReports//StudentLateComersReport";
        public const string Report_Attendance_StudentEarlyGoersReport = "//StudentAttendanceReports//StudentEarlyGoersReport";
        public const string Report_Attendance_StudentConsolidatedReport = "//StudentAttendanceReports//StudentConsolidatedReport";
        public const string Report_Attendance_StudentMonthlyReport = "//StudentAttendanceReports//StudentMonthlyReport";
        public const string Report_Attendance_StudentMonthlyInOutPunchReport = "//StudentAttendanceReports//StudentMonthlyInOutPunchReport";

        // Staff Attendance Reports
        public const string Report_StaffAttendance_PresentisomReport = "//StaffAttendanceReports//PresentisomReport";
        public const string Report_StaffAttendance_AbsentisomReport = "//StaffAttendanceReports//AbsentisomReport";
        public const string Report_StaffAttendance_LateComers = "//StaffAttendanceReports//LateComers";
        public const string Report_StaffAttendance_EarlyGoers = "//StaffAttendanceReports//EarlyGoers";
        public const string Report_StaffAttendance_MonthlyReport = "//StaffAttendanceReports//MonthlyReport";
        public const string Report_StaffAttendance_MonthlyInOutPunchReport = "//StaffAttendanceReports//MonthlyInOutPunchReport";
        public const string Report_StaffAttendance_ConsolidatedReport = "//StaffAttendanceReports//ConsolidatedReport";

        // Student Notification Reports
        public const string Report_StudentNotification_PreviewReport = "//StudentNotification//PreviewReport";
        public const string Report_StudentNotification_SMSNotSentReport = "//StudentNotification//SMSNotSentReport";
        public const string Report_StudentNotification_InOutReport = "//StudentNotification//InOutReport";
        public const string Report_StudentNotification_PunchReport = "//StudentNotification//PunchReport";
        public const string Report_StudentNotification_TotalReport = "//StudentNotification//TotalReport";
        public const string Report_StudentNotification_AutoPreviewReport = "//StudentNotification//AutoPreviewReport";
        public const string Report_StudentNotification_AutoInOutReport = "//StudentNotification//AutoInOutReport";

        // Staff Notification Reports
        public const string Report_StaffNotification_StaffReport = "//StaffNotification//StaffReport";

        // certificates
        public const string Report_Certificates_BonafideReport = "//Certificates//BonafideReport";
        public const string Report_Certificates_BulkBonafideReport = "//Certificates//BulkBonafideReport";
        public const string Report_Certificates_LeavingCertificateReport = "//Certificates//LeavingCertificateReport";
        public const string Report_Certificates_BulkLeavingCertificateReport = "//Certificates//BulkLeavingCertificateReport";
        public const string Report_Certificates_LeavingCertificateGenerationReport = "//Certificates//LeavingCertificateGenerationReport";

        public const string Report_Marksheet_ExamResult = "//Marksheet//ExamResult";
        public const string Report_Marksheet_FinalExamResult = "//Marksheet//FinalExamResult";
        public const string Report_Marksheet_Std5ExamResult = "//Marksheet//Std5ExamResult";
        public const string Report_Marksheet_Sdt5FinalExamResult = "//Marksheet//Sdt5FinalExamResult";
        public const string Report_Marksheet_Std8ExamResult = "//Marksheet//Std8ExamResult";
        public const string Report_Marksheet_Sdt8FinalExamResult = "//Marksheet//Sdt8FinalExamResult";
        public const string Report_Marksheet_Std9ExamResult = "//Marksheet//Std9ExamResult";
        public const string Report_Marksheet_Sdt9FinalExamResult = "//Marksheet//Sdt9FinalExamResult";
        public const string Report_Marksheet_CollageFinalExamResult = "//Marksheet//CollageFinalExamResult";

        public const string Report_Marksheet_Teacher_Std8 = "//MarksheetTeacherReports//TeacherReportStd8";
        public const string Report_Marksheet_Teacher_Std6_7 = "//MarksheetTeacherReports//TeacherReportStd6_7";
        public const string Report_Marksheet_Teacher_Std6_7_Final = "//MarksheetTeacherReports//TeacherReportStd6_7_Final";
        public const string Report_Marksheet_Teacher_Std5 = "//MarksheetTeacherReports//TeacherReportStd5";
        public const string Report_Marksheet_Teacher_Std5Final = "//MarksheetTeacherReports//TeacherReportStd5Final";
        public const string Report_Marksheet_Teacher_Std3_4 = "//MarksheetTeacherReports//TeacherReportStd3_4";
        public const string Report_Marksheet_Teacher_Std3_4Final = "//MarksheetTeacherReports//TeacherReportStd3_4Final";
        public const string Report_Marksheet_Teacher_Std1_2 = "//MarksheetTeacherReports//TeacherReportStd1_2";
        public const string Report_Marksheet_Teacher_Std1_2Final = "//MarksheetTeacherReports//TeacherReportStd1_2Final";
        public const string Report_Marksheet_Teacher_XI_Commerce = "//MarksheetTeacherReports//XICommerce";
        public const string Report_Marksheet_Teacher_XI_SCIENCE = "//MarksheetTeacherReports//XISCIENCE";

        public const string Report_Marksheet_EGrade_STD_1To7 = "//MarksheetGradeReport//STD_1To7";
        public const string Report_Marksheet_EGrade_STD8 = "//MarksheetGradeReport//STD8";

        public const string Report_Marksheet_SubjectReport_STD_1To7 = "//MarksheetSubjectReport//STD_1To7";
        public const string Report_Marksheet_SubjectReport_STD_9 = "//MarksheetSubjectReport//STD_9";
        public const string Report_Marksheet_SubjectReport_Collage = "//MarksheetSubjectReport//Collage";

        public const string Report_Marksheet_AverageReport_STD_9 = "//MarksheetAverageReport//STD_9";
        public const string Report_Marksheet_AverageReport_XICommerce = "//MarksheetAverageReport//XICommerce";
        public const string Report_Marksheet_AverageReport_XIScience = "//MarksheetAverageReport//XIScience";

        public const string Report_Marksheet_ConsolidatedReport_STD_9 = "//MarksheetConsolidatedReport//STD9";

        public const string Report_Marksheet_MarkListReport_XICommerce = "//MarksheetMarksReport//XICommerce";
        public const string Report_Marksheet_MarkListReport_XIScience = "//MarksheetMarksReport//XIScience";


        public const string Report_Marksheet_SummaryReport_XICasteReport = "//MarksheetSummaryReport//XICasteReport";
        public const string Report_Marksheet_SummaryReport_XILearningOutcome = "//MarksheetSummaryReport//XILearningOutcome";

        public const string Report_Marksheet_SummaryReport_IXCasteReport = "//MarksheetSummaryReport//IXCasteReport";
        public const string Report_Marksheet_SummaryReport_IXPerformanceKeySubjectReport = "//MarksheetSummaryReport//IXPerformanceKeySubjectReport";
        public const string Report_Marksheet_SummaryReport_IXLearningOutcome = "//MarksheetSummaryReport//IXLearningOutcome";

        public const string Report_Marksheet_SummaryReport_VIIIClassTeacherReport = "//MarksheetSummaryReport//VIIIClassTeacherReport";
        public const string Report_Marksheet_SummaryReport_VIIILearningOutcome = "//MarksheetSummaryReport//VIIILearningOutcomeReport";
        public const string Report_Marksheet_SummaryReport_VIIIOverallSummaryReport = "//MarksheetSummaryReport//VIIIOverallSummaryReport";
        public const string Report_Marksheet_SummaryReport_VIIICasteReport = "//MarksheetSummaryReport//VIIICasteReport";

        public const string Report_Marksheet_SummaryReport_IToVIIStandardGradeReport = "//MarksheetSummaryReport//IToVIIStandardGradeReport";
        public const string Report_Marksheet_SummaryReport_IToVIICasteReport = "//MarksheetSummaryReport//IToVIICasteReport";
        public const string Report_Marksheet_SummaryReport_IToIIOverallSummaryReport = "//MarksheetSummaryReport//IToIIOverallSummaryReport";
        public const string Report_Marksheet_SummaryReport_IIIToVOverallSummaryReport = "//MarksheetSummaryReport//IIIToVOverallSummaryReport";
        public const string Report_Marksheet_SummaryReport_VIToVIIOverallSummaryReport = "//MarksheetSummaryReport//VIToVIIOverallSummaryReport";

        public const string Report_Marksheet_SummaryReport_ItoVIIClassTeacherReport = "//MarksheetSummaryReport//ItoVIIClassTeacherReport";

        public const string Report_Marksheet_SummaryReport_ItoVIILearningOutcome = "//MarksheetSummaryReport//ItoVIILearningOutcome";
        public const string Report_Marksheet_SummaryReport_VLearningOutcome = "//MarksheetSummaryReport//VLearningOutcome";

        public const string Report_Marksheet_ReExamVTeacherReport = "//MarksheetReExamReports//ReExamVTeacherReport";
        public const string Report_Marksheet_ReExamVIIITeacherReport = "//MarksheetReExamReports//ReExamVIIITeacherReport";
    }
}
