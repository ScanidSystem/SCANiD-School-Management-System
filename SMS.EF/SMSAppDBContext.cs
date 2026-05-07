
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using SMS.DAL;
using SMS.DAL.Interfaces;
using SMS.EF.Filters;
using SMS.Models.Database.Attendance;
using SMS.Models.Database.Audite;
using SMS.Models.Database.Bus;
using SMS.Models.Database.Certificates;
using SMS.Models.Database.Exams;
using SMS.Models.Database.Fees;
using SMS.Models.Database.Generic;
using SMS.Models.Database.IdCards;
using SMS.Models.Database.Masters;
using SMS.Models.Database.Menu;
using SMS.Models.Database.Notifications;
using SMS.Models.Database.RolesAndRights;
using SMS.Models.Database.Staff;
using SMS.Models.Database.Student;
using SMS.Models.Database.StudentPromotion;
using SMS.Models.Database.Users;
using SMS.Models.IActiveInterface;
using SMS.Models.Reports;
using SMS.Models.ViewModels;
using SMS.Models.ViewModels.Exams;
using SMS.Models.ViewModels.IdCards;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Emit;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SMS.EF
{
    /// <summary>
    /// EF Core database context for SCANiD ERP data, including tenant filters and audit preparation.
    /// </summary>
    public partial class SMSAppDBContext : DbContext
    {
      private readonly ICurrentUserService _currentUserService;
     
        /// <summary>
        /// Creates a database context bound to the current user service so query filters can resolve organization scope.
        /// </summary>
        public SMSAppDBContext(DbContextOptions<SMSAppDBContext> options,ICurrentUserService currentUserService) : base(options)
        {
          
            this.ChangeTracker.LazyLoadingEnabled = false;
            _currentUserService=currentUserService;
         
        }
        public int CurrentOrgId { get; set; } = 0;

        /// <summary>
        /// Returns the current authenticated user identifier for audit metadata.
        /// </summary>
        public string? GetUserId()
        {
            return _currentUserService.UserId??string.Empty;

        }

        /// <summary>
        /// Returns the current organization id as an integer for tenant-scoped query filters.
        /// </summary>
        public int CurrentOrg()
        {
            return Convert.ToInt32(_currentUserService.OrgId); 
        }

        /// <summary>
        /// Returns the display name of the current user for audit metadata.
        /// </summary>
        public  string? GetUserName()
        {
            return  _currentUserService.UserName ?? string.Empty;

        }

        /// <summary>
        /// Stores and returns the current organization id from the active user context.
        /// </summary>
        public string? GetOrgId()
        {
            CurrentOrgId=Convert.ToInt32(_currentUserService.OrgId);
            return _currentUserService.OrgId;

        }

        /// <summary>
        /// Configures entity keys, generated values, and tenant/active-record filters for the model.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            ApplyFilters(modelBuilder);
          





            modelBuilder.Entity<HouseModel>().HasQueryFilter(c => c.OrgId == _currentUserService.OrgIdNew);
            modelBuilder.Entity<DivisionModel>().HasQueryFilter(c => c.OrgId == _currentUserService.OrgIdNew);
            modelBuilder.Entity<StandardModel>().HasQueryFilter(c => c.OrgId == _currentUserService.OrgIdNew);
            modelBuilder.Entity<ShiftModel>().HasQueryFilter(c => c.OrgId == _currentUserService.OrgIdNew);
            modelBuilder.Entity<SectionModel>().HasQueryFilter(c => c.OrgId == _currentUserService.OrgIdNew);
            modelBuilder.Entity<CasteModel>().HasQueryFilter(c => c.OrgId == _currentUserService.OrgIdNew);
            modelBuilder.Entity<SubCasteModel>().HasQueryFilter(c => c.OrgId == _currentUserService.OrgIdNew);
            modelBuilder.Entity<CategoryModel>().HasQueryFilter(c => c.OrgId == _currentUserService.OrgIdNew);
            modelBuilder.Entity<BloodGroupModel>().HasQueryFilter(c => c.OrgId == _currentUserService.OrgIdNew);
            modelBuilder.Entity<ReligionModel>().HasQueryFilter(c => c.OrgId == _currentUserService.OrgIdNew);
            modelBuilder.Entity<AdmissionTypeModel>().HasQueryFilter(c => c.OrgId == _currentUserService.OrgIdNew);
            modelBuilder.Entity<AcademicYearModel>().HasQueryFilter(c => c.OrgId == _currentUserService.OrgIdNew);
            modelBuilder.Entity<BusNumberModel>().HasQueryFilter(c => c.OrgId == _currentUserService.OrgIdNew);
            modelBuilder.Entity<BusStudentModel>().HasQueryFilter(c => c.OrgId == _currentUserService.OrgIdNew);
            modelBuilder.Entity<BusGroupModel>().HasQueryFilter(c => c.OrgId == _currentUserService.OrgIdNew);
            modelBuilder.Entity<PTAMasterModel>().HasQueryFilter(c => c.OrgId == _currentUserService.OrgIdNew);
            modelBuilder.Entity<DriverMasterModel>().HasQueryFilter(c => c.OrgId == _currentUserService.OrgIdNew);
            modelBuilder.Entity<DesignationModel>().HasQueryFilter(c => c.OrgId == _currentUserService.OrgIdNew);
            modelBuilder.Entity<AdmissionTypeModel>().HasQueryFilter(c => c.OrgId == _currentUserService.OrgIdNew);
            modelBuilder.Entity<FreeshipTypeModel>().HasQueryFilter(c => c.OrgId == _currentUserService.OrgIdNew);
            modelBuilder.Entity<FeesAccountModel>().HasQueryFilter(c => c.OrgId == _currentUserService.OrgIdNew);
            modelBuilder.Entity<FeesStandardModel>().HasQueryFilter(c => c.OrgId == _currentUserService.OrgIdNew);
            modelBuilder.Entity<PromotedDivModel>().HasQueryFilter(c => c.OrgId == _currentUserService.OrgIdNew);
            modelBuilder.Entity<PromotedStandardModel>().HasQueryFilter(c => c.OrgId == _currentUserService.OrgIdNew);
            modelBuilder.Entity<PromotionModel>().HasQueryFilter(c => c.OrgId == _currentUserService.OrgIdNew);
            modelBuilder.Entity<StandardDivisionMappingModel>().HasQueryFilter(c => c.OrgId == _currentUserService.OrgIdNew);
            modelBuilder.Entity<StudentPromotionModel>().HasQueryFilter(c => c.OrgId == _currentUserService.OrgIdNew);
            modelBuilder.Entity<ApplicationSettingModel>().HasQueryFilter(c => c.OrgId == _currentUserService.OrgIdNew);
            modelBuilder.Entity<BonafideModel>().HasQueryFilter(c => c.OrgId == _currentUserService.OrgIdNew);




            modelBuilder.Entity<OrganizationMasterModel>()
         .HasMany(o => o.Users)
         .WithOne(u => u.organizationMasterModels)
         .HasForeignKey(u => u.OrgId)
         .OnDelete(DeleteBehavior.Cascade);
            modelBuilder
             .Entity<UserModel>()
             .HasKey(d => d.Id);
            modelBuilder.Entity<UserModel>().Property(x => x.Id).ValueGeneratedOnAdd();

            modelBuilder
            .Entity<SchoolMasterModel>()
            .HasKey(d => d.Id);
            modelBuilder.Entity<SchoolMasterModel>().Property(x => x.Id).ValueGeneratedOnAdd();

            modelBuilder
            .Entity<StudentModel>()
            .HasKey(d => d.Id);
            modelBuilder.Entity<StudentModel>().Property(x => x.Id).ValueGeneratedOnAdd();

            modelBuilder
           .Entity<StandardModel>()
           .HasKey(d => d.id);
            modelBuilder.Entity<StandardModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
           .Entity<DivisionModel>()
           .HasKey(d => d.id);
            modelBuilder.Entity<DivisionModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
          .Entity<ShiftModel>()
          .HasKey(d => d.id);
            modelBuilder.Entity<ShiftModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
         .Entity<SectionModel>()
         .HasKey(d => d.id);
            modelBuilder.Entity<SectionModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
         .Entity<CasteModel>()
         .HasKey(d => d.id);
            modelBuilder.Entity<CasteModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
       .Entity<SubCasteModel>()
       .HasKey(d => d.id);
            modelBuilder.Entity<SubCasteModel>().Property(x => x.id).ValueGeneratedOnAdd();


            modelBuilder
         .Entity<CategoryModel>()
         .HasKey(d => d.id);
            modelBuilder.Entity<CategoryModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
         .Entity<BloodGroupModel>()
         .HasKey(d => d.id);
            modelBuilder.Entity<BloodGroupModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
        .Entity<ReligionModel>()
        .HasKey(d => d.id);
            modelBuilder.Entity<ReligionModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
       .Entity<AdmissionTypeModel>()
       .HasKey(d => d.id);
            modelBuilder.Entity<AdmissionTypeModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
        .Entity<FreeshipTypeModel>()
        .HasKey(d => d.id);
            modelBuilder.Entity<FreeshipTypeModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
        .Entity<StateModel>()
        .HasKey(d => d.id);
            modelBuilder.Entity<StateModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
        .Entity<AcademicYearModel>()
        .HasKey(d => d.id);
            modelBuilder.Entity<AcademicYearModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
       .Entity<ErrorLogModel>()
       .HasKey(d => d.id);
            modelBuilder.Entity<ErrorLogModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
         .Entity<FeesStandardModel>()
         .HasKey(d => d.id);
            modelBuilder.Entity<FeesStandardModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
         .Entity<HouseModel>()
         .HasKey(d => d.id);
            modelBuilder.Entity<HouseModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
.Entity<PromotedDivModel>()
.HasKey(d => d.id);
            modelBuilder.Entity<PromotedDivModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
.Entity<PromotedStandardModel>()
.HasKey(d => d.id);
            modelBuilder.Entity<PromotedStandardModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
.Entity<PromotionModel>()
.HasKey(d => d.id);
            modelBuilder.Entity<PromotionModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
.Entity<StandardDivisionMappingModel>()
.HasKey(d => d.id);
            modelBuilder.Entity<StandardDivisionMappingModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
.Entity<StudentPromotionModel>()
.HasKey(d => d.id);
            modelBuilder.Entity<StudentPromotionModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
.Entity<ApplicationSettingModel>()
.HasKey(d => d.id);
            modelBuilder.Entity<ApplicationSettingModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
.Entity<FeesAccountModel>()
.HasKey(d => d.id);
            modelBuilder.Entity<FeesAccountModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
.Entity<IdCardSettingModel>()
.HasKey(d => d.id);
            modelBuilder.Entity<IdCardSettingModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
.Entity<FeeCategoryModel>()
.HasKey(d => d.id);
            modelBuilder.Entity<FeeCategoryModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
.Entity<FineCategoryModel>()
.HasKey(d => d.id);
            modelBuilder.Entity<FineCategoryModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
.Entity<FeesHeaderModel>()
.HasKey(d => d.id);
            modelBuilder.Entity<FeesHeaderModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
.Entity<FeesAccountHeaderModel>()
.HasKey(d => d.id);
            modelBuilder.Entity<FeesAccountHeaderModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
            .Entity<FreeshipRuleModel>()
            .HasKey(d => d.id);
            modelBuilder.Entity<FreeshipRuleModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
           .Entity<StudentFeesModel>()
           .HasNoKey()
           .Property(c => c.receiptdate)
           .HasConversion<string>();

            modelBuilder
           .Entity<IdCardDataModel>()
           .HasKey(d => d.Id);
            modelBuilder.Entity<IdCardDataModel>().Property(x => x.Id).ValueGeneratedOnAdd();

            modelBuilder
           .Entity<IdCardImageSettingsModel>()
           .HasKey(d => d.id);
            modelBuilder.Entity<IdCardImageSettingsModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
             .Entity<IdCardJobModel>()
              .HasKey(d => d.id);
            modelBuilder.Entity<IdCardJobModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
           .Entity<AttendanceEntryModel>()
            .HasKey(d => d.id);
            modelBuilder.Entity<AttendanceEntryModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
          .Entity<ServerConfigModel>()
           .HasKey(d => d.id);
            modelBuilder.Entity<ServerConfigModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
        .Entity<StaffMasterModel>()
        .HasKey(d => d.id);
            modelBuilder.Entity<StaffMasterModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
        .Entity<DesignationModel>()
       .HasKey(d => d.id);
            modelBuilder.Entity<DesignationModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
        .Entity<MessageTemplateModel>()
       .HasKey(d => d.id);
            modelBuilder.Entity<MessageTemplateModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
          .Entity<SmsSettingsModel>()
           .HasKey(d => d.id);
            modelBuilder.Entity<SmsSettingsModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
        .Entity<EmailSettingsModel>()
        .HasKey(d => d.id);
            modelBuilder.Entity<EmailSettingsModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
        .Entity<WhatsappSettingModel>()
        .HasKey(d => d.id);
            modelBuilder.Entity<WhatsappSettingModel>().Property(x => x.id).ValueGeneratedOnAdd();


            modelBuilder
        .Entity<SMSLogModel>(
                eb =>
                {
                    eb.HasNoKey();
                });

            modelBuilder
        .Entity<PTAMasterModel>()
        .HasKey(d => d.id);
            modelBuilder.Entity<PTAMasterModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
        .Entity<BusGroupModel>()
        .HasKey(d => d.id);
            modelBuilder.Entity<BusGroupModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
        .Entity<BusGroupModel>()
        .HasKey(d => d.id);
            modelBuilder.Entity<BusNumberModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
        .Entity<BusGroupModel>()
        .HasKey(d => d.id);
            modelBuilder.Entity<BusStudentModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
    .Entity<BonafideModel>()
    .HasKey(d => d.id);
            modelBuilder.Entity<BonafideModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder
    .Entity<LeavingCertificateModel>()
    .HasKey(d => d.id);
            modelBuilder.Entity<LeavingCertificateModel>().Property(x => x.id).ValueGeneratedOnAdd();

            modelBuilder.Entity<MenuMasterModel>().HasKey(d => d.Id);
            modelBuilder.Entity<MenuMasterModel>().Property(x => x.Id).ValueGeneratedOnAdd();
            modelBuilder.Entity<OrganizationMasterModel>().HasKey(d => d.Id);
            modelBuilder.Entity<OrganizationMasterModel>().Property(x => x.Id).ValueGeneratedOnAdd();

        }

       
        /// <summary>
        /// Applies the shared active-record filter to entities that implement <see cref="IActiveCheck"/>.
        /// </summary>
        private void ApplyFilters(ModelBuilder modelBuilder)
        {
            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(IActiveCheck).IsAssignableFrom(entity.ClrType))
                {
                    var parm = Expression.Parameter(entity.ClrType, "e");
                    var filter = Expression.Lambda(Expression.Equal(Expression.Property(parm, nameof(IActiveCheck.isactive)), Expression.Constant(true)), parm);
                    modelBuilder.Entity(entity.ClrType).HasQueryFilter(filter);
                }
            }
        }
      

        public DbSet<UserModel> Users { get; set; }
        public DbSet<SchoolMasterModel> Schools { get; set; }

        public DbSet<StudentModel> Students { get; set; }
        public DbSet<StandardModel> Standards { get; set; }
        public DbSet<DivisionModel> Divisions { get; set; }
        public DbSet<ShiftModel> Shifts { get; set; }
        public DbSet<SectionModel> Sections { get; set; }
        public DbSet<CasteModel> Castes { get; set; }
        public DbSet<SubCasteModel> SubCastes { get; set; }
        public DbSet<CategoryModel> Categories { get; set; }
        public DbSet<BloodGroupModel> BloodGroups { get; set; }
        public DbSet<ReligionModel> Religions { get; set; }
        public DbSet<AdmissionTypeModel> AdmissionTypes { get; set; }
        public DbSet<FreeshipTypeModel> FreeshipTypes { get; set; }
        public DbSet<StateModel> States { get; set; }
        public DbSet<AcademicYearModel> AcademicYears { get; set; }
        public DbSet<ErrorLogModel> ErrorLogs { get; set; }
        public DbSet<FeesAccountModel> FeesAccounts { get; set; }
        public DbSet<FeesStandardModel> FeesStandard { get; set; }
        public DbSet<HouseModel> Houses { get; set; }
        public DbSet<PromotedDivModel> PromotedDivs { get; set; }
        public DbSet<PromotedStandardModel> PromotedStandards { get; set; }
        public DbSet<PromotionModel> Promotions { get; set; }
        public DbSet<StandardDivisionMappingModel> StandardDivisionMappings { get; set; }
        public DbSet<StudentPromotionModel> StudentPromotions { get; set; }
        public DbSet<ApplicationSettingModel> ApplicationSettings { get; set; }
        public DbSet<IdCardSettingModel> IdCardSettings { get; set; }
        public DbSet<FeeCategoryModel> FeeCategories { get; set; }
        public DbSet<FineCategoryModel> FineCategories { get; set; }
        public DbSet<FeesHeaderModel> FeesHeaders { get; set; }
        public DbSet<FeesAccountHeaderModel> FeesAccountHeaders { get; set; }
        public DbSet<FreeshipRuleModel> FreeshipRules { get; set; }
        public DbSet<StudentFeesModel> StudentFees { get; set; }
        public DbSet<IdCardDataModel> IdCards { get; set; }
        public DbSet<IdCardImageSettingsModel> IdCardImageSettings { get; set; }
        public DbSet<IdCardJobModel> IdCardJobs { get; set; }
        public DbSet<AttendanceEntryModel> AttendanceEntries { get; set; }
        public DbSet<ServerConfigModel> ServerConfigs { get; set; }
        public DbSet<StaffMasterModel> Staffs { get; set; }
        public DbSet<DesignationModel> Designations { get; set; }
        public DbSet<SmsSettingsModel> SmsSettings { get; set; }
        public DbSet<EmailSettingsModel> EmailSettings { get; set; }
        public DbSet<MessageTemplateModel> MessageTemplates { get; set; }
        public DbSet<FourthChildModel> FourthChildMasters { get; set; }
        public DbSet<RoleModel> Roles { get; set; }
        public DbSet<RightModel> Rights { get; set; }
        public DbSet<RoleRightModel> RoleAndRights { get; set; }
        public DbSet<WhatsappSettingModel> WhatsappSettings { get; set; }
        public DbSet<SMSLogModel> SMSLogs { get; set; }
        public DbSet<PTAMasterModel> PTAMembers { get; set; }
        public DbSet<BusGroupModel> BusGroups { get; set; }
        public DbSet<BusNumberModel> BusNumbers { get; set; }
        public DbSet<BusStudentModel> BusStudents { get; set; }
        public DbSet<BonafideModel> Bonafides { get; set; }
        public DbSet<LeavingCertificateModel> LeavingCertificates { get; set; }
        public DbSet<ReportSettingsModel> ReportSettings { get; set; }
        public DbSet<SubjectModel> Subjects { get; set; }
        public DbSet<ExamModel> Exams { get; set; }
        public DbSet<SubjectMarksModel> SubjectMarks { get; set; }
        public DbSet<TeacherDetailModel> TeacherDetails { get; set; }
        public DbSet<SubjectTeacherDetailModel> SubjectTeachers { get; set; }
        public DbSet<WorkingDayModel> WorkingDays { get; set; }
        public DbSet<GraceMarkModel> GraceMarks { get; set; }
        public DbSet<GradeModel> Grades { get; set; }
        public DbSet<StandardGradeModel> StandardGrades { get; set; }
        public DbSet<StudentMarksheetModel> StudentMarksheets { get; set; }
        public DbSet<StudentReexamMarksheetModel> StudentReexamMarksheets { get; set; }
        public DbSet<MarksheetAttendanceModel> MarksheetAttendances { get; set; }
        public DbSet<RemarkModel> Remarks { get; set; }
        public DbSet<MarksheetPromotionModel> ExamPromotions { get; set; }
        public DbSet<SchoolUdiSeModel> SchoolUdis { get; set; }
        public DbSet<ExamsMasterModel> Examsmaster { get; set; }
        public DbSet<CountryModel> countries { get; set; }
        public DbSet<CityModel> cityModels {  get; set; }
        public DbSet<OrganizationMasterModel> organizationMaster { get; set; }
        public DbSet<RefreshToken> RefreshToken { get; set; }
        public DbSet<ExamStdMapping> ExamStdMapping { get; set; }
        public DbSet<AuditLog> AuditLog { get; set; }
        public DbSet<DriverMasterModel> driverMasters { get; set; }
        public DbSet<MenuMasterModel> menuMaster { get; set; }
     
        
        /// <summary>
        /// Applies audit metadata before asynchronously saving pending entity changes.
        /// </summary>
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            OnBeforeSaveChanges();
            return base.SaveChangesAsync(cancellationToken);
        }

        /// <summary>
        /// Applies audit metadata before synchronously saving pending entity changes.
        /// </summary>
        public  override int SaveChanges()
        {
            if (!ChangeTracker.HasChanges())
                return 0;
            OnBeforeSaveChanges();
            var result = base.SaveChanges();


            return result;
        }
    }
}

