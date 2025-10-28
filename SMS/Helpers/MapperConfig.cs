using AutoMapper;
using SMS.Models.Database.Attendance;
using SMS.Models.Database.Audite;
using SMS.Models.Database.Bus;
using SMS.Models.Database.Certificates;
using SMS.Models.Database.Exams;
using SMS.Models.Database.Fees;
using SMS.Models.Database.IdCards;
using SMS.Models.Database.Masters;
using SMS.Models.Database.Menu;
using SMS.Models.Database.Notifications;
using SMS.Models.Database.RolesAndRights;
using SMS.Models.Database.Staff;
using SMS.Models.Database.Student;
using SMS.Models.Database.StudentPromotion;
using SMS.Models.Database.Users;
using SMS.Models.Reports;
using SMS.Models.ViewModels.Attendance;
using SMS.Models.ViewModels.Audit;
using SMS.Models.ViewModels.Bus;
using SMS.Models.ViewModels.Certificates;
using SMS.Models.ViewModels.Exams;
using SMS.Models.ViewModels.Fees;
using SMS.Models.ViewModels.IdCards;
using SMS.Models.ViewModels.Masters;
using SMS.Models.ViewModels.Notifications;
using SMS.Models.ViewModels.Reports;
using SMS.Models.ViewModels.RolesAndRights;
using SMS.Models.ViewModels.Staff;
using SMS.Models.ViewModels.Student;
using SMS.Models.ViewModels.StudentPromotion;
using SMS.Models.ViewModels.Users;

namespace SMS.Helpers
{
    public class MapperConfig : Profile
    {
        public MapperConfig()
        {
            CreateMap<UserModel,
                UserViewModel>().ReverseMap();
            CreateMap<StudentModel,
                StudentViewModel>().ReverseMap();
            CreateMap<StandardModel,
                StandardViewModel>().ReverseMap();
            CreateMap<DivisionModel,
               DivisionViewModel>().ReverseMap();
            CreateMap<ShiftModel,
               ShiftViewModel>().ReverseMap();
            CreateMap<SectionModel,
               SectionViewModel>().ReverseMap();
            CreateMap<AdmissionTypeModel,
               AdmissionTypeViewModel>().ReverseMap();
            CreateMap<BloodGroupModel,
               BloodGroupViewModel>().ReverseMap();
            CreateMap<CasteModel,
               CasteViewModel>().ReverseMap();
            CreateMap<FreeshipTypeModel,
               FreeshipTypeViewModel>().ReverseMap();
            CreateMap<CategoryModel,
             CategoryViewModel>().ReverseMap();
            CreateMap<ReligionModel,
               ReligionViewModel>().ReverseMap();
            CreateMap<StateModel,
            StateViewModel>().ReverseMap();
            CreateMap<SubCasteModel,
               SubCasteViewModel>().ReverseMap();
            CreateMap<AcademicYearModel,
              AcademicYearViewModel>().ReverseMap();
            CreateMap<FeesStandardModel, FeesStandardViewModel>().ReverseMap();
            CreateMap<HouseModel,
             HouseViewModel>().ReverseMap();
            CreateMap<PromotedDivViewModel,
           PromotedDivModel>().ReverseMap();
            CreateMap<PromotedStandardViewModel,
           PromotedStandardModel>().ReverseMap();
            CreateMap<PromotionViewModel,
           PromotionModel>().ReverseMap();
            CreateMap<StandardDivisionMappingViewModel,
           StandardDivisionMappingModel>().ReverseMap();
            CreateMap<StudentPromotionViewModel,
           StudentPromotionModel>().ReverseMap();
            CreateMap<FeesAccountViewModel,
           FeesAccountModel>().ReverseMap();
            CreateMap<SchoolMasterModel,
           SchoolMasterViewModel>().ReverseMap();
            CreateMap<IdCardSettingModel,
           IdCardSettingViewModel>().ReverseMap();
            CreateMap<FeeCategoryModel,
           FeeCategoryViewModel>().ReverseMap();
            CreateMap<FineCategoryModel,
       FineCategoryViewModel>().ReverseMap();
            CreateMap<FeesHeaderModel,
           FeesHeaderViewModel>().ReverseMap();
            CreateMap<FeesAccountHeaderModel,
           FeesAccountHeaderViewModel>().ReverseMap();
            CreateMap<FreeshipRuleModel,
           FreeshipRuleViewModel>().ReverseMap();
            CreateMap<IdCardDataModel,
          IdCardDataViewModel>().ReverseMap();
            CreateMap<IdCardImageSettingsModel,
          IdCardImageSettingsViewModel>().ReverseMap();
            CreateMap<IdCardDataModel,
          StudentModel>().ReverseMap();
            CreateMap<AttendanceEntryViewModel,
          AttendanceEntryModel>().ReverseMap();
            CreateMap<ServerConfigModel,
          ServerConfigViewModel>().ReverseMap();
            CreateMap<StaffMasterModel,
          StaffMasterViewModel>().ReverseMap();
            CreateMap<DesignationViewModel,
          DesignationModel>().ReverseMap();
            CreateMap<SmsSettingsViewModel,
        SmsSettingsModel>().ReverseMap();
            CreateMap<MessageTemplateViewModel,
        MessageTemplateModel>().ReverseMap();
            CreateMap<EmailSettingsViewModel,
      EmailSettingsModel>().ReverseMap();
            CreateMap<DataCorrectionExportModel,
      IdCardDataModel>().ReverseMap();
            CreateMap<FourthChildViewModel,
     FourthChildModel>().ReverseMap();
            CreateMap<RoleViewModel,
   RoleModel>().ReverseMap();
            CreateMap<RightModel,
   RightViewModel>().ReverseMap();
            CreateMap<RoleRightViewModel,
   RoleRightModel>().ReverseMap();
            CreateMap<WhatsappSettingViewModel,
 WhatsappSettingModel>().ReverseMap();
            CreateMap<PTAMasterViewModel,
 PTAMasterModel>().ReverseMap();
            CreateMap<BusStudentViewModel,
 BusStudentModel>().ReverseMap();
            CreateMap<BusNumberViewModel,
 BusNumberModel>().ReverseMap();
            CreateMap<LeavingCertificateViewModel,
LeavingCertificateModel>().ReverseMap();
            CreateMap<BusNumberViewModel,
BusNumberModel>().ReverseMap();
            CreateMap<BonafideModel,
BonafideViewModel>().ReverseMap();
            CreateMap<ReportSettingsModel,
ReportSettingsViewModel>().ReverseMap();
            CreateMap<ExamModel,
ExamViewModel>().ReverseMap();
            CreateMap<SubjectModel,
SubjectViewModel>().ReverseMap();
            CreateMap<SubjectMarksModel,
SubjectMarksViewModel>().ReverseMap();
            CreateMap<TeacherDetailViewModel,
TeacherDetailModel>().ReverseMap();
            CreateMap<SubjectTeacherDetailViewModel,
SubjectTeacherDetailModel>().ReverseMap();
            CreateMap<WorkingDayViewModel,
WorkingDayModel>().ReverseMap();
            CreateMap<GraceMarkModel,
GraceMarkViewModel>().ReverseMap();
            CreateMap<StandardGradeViewModel,
StandardGradeModel>().ReverseMap();
            CreateMap<GradeViewModel,
GradeModel>().ReverseMap();
            CreateMap<StudentMarksheetViewModel,
StudentMarksheetModel>().ReverseMap();
            CreateMap<StudentReexamMarksheetViewModel,
StudentReexamMarksheetModel>().ReverseMap();
            CreateMap<MarksheetAttendanceViewModel,
MarksheetAttendanceModel>().ReverseMap();
            CreateMap<RemarkModel,
RemarkViewModel>().ReverseMap();
            CreateMap<MarksheetPromotionModel,
MarksheetPromotionViewModel>().ReverseMap();
            CreateMap<SchoolUdiSeViewModel,
SchoolUdiSeModel>().ReverseMap();
            CreateMap<SubjectViewModel, SubjectModel>().ReverseMap();
          
            CreateMap<ExamMasterViewModel,
ExamsMasterModel>().ReverseMap();
            CreateMap<ExamModel, ExamViewModel>().ReverseMap();

            CreateMap<CityModel, CityViewModel>().ReverseMap();
            CreateMap<CountryModel, CountryViewModel>().ReverseMap();
            CreateMap<OrganizationMasterModel, OrganizationViewModel>().ReverseMap();
            CreateMap<BusGroupModel,BusGroupViewModel>().ReverseMap();
            CreateMap<AuditLog, AuditLogViewModel>().ReverseMap();
            CreateMap<DriverMasterModel, DriverMasterViewModel>().ReverseMap();
            CreateMap<MenuMasterModel, MenuMasterViewModel>().ReverseMap();
            CreateMap<UserModel, UserDetailViewModel>().ReverseMap();
          
        }

    }
}
