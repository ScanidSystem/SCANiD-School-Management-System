using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
<<<<<<< HEAD
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
=======
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
>>>>>>> 54f603a8ba0f036f147877ed838b31cdefe783f8
using Microsoft.IdentityModel.Tokens;
using Microsoft.Net.Http.Headers;
using Rotativa.AspNetCore;
using SMS.DAL;
using SMS.DAL.Interfaces;
<<<<<<< HEAD
=======
using SMS.Data;
>>>>>>> 54f603a8ba0f036f147877ed838b31cdefe783f8
using SMS.EF;
using SMS.Filters;
using SMS.Helpers;
using SMS.Models.IActiveInterface;
using SMS.Models.Lookups;
using SMS.Models.ViewModels;
using SMS.Notification;
using SMS.Services;
using SMS.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Sachin - Enable Session
builder.Services.AddSession(options => options.Cookie.HttpOnly = true);
builder.Services.AddSession(options => options.Cookie.SecurePolicy = Microsoft.AspNetCore.Http.CookieSecurePolicy.SameAsRequest);
builder.Services.AddSession(options => options.Cookie.SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Strict);

// Sachin - Automapper
builder.Services.AddAutoMapper(typeof(Program));

// Sachin - Authentication with JWT
builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultScheme = "MultiAuthSchemes";
    x.DefaultChallengeScheme = "MultiAuthSchemes";
})
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login/";
        options.AccessDeniedPath = "/Account/Forbidden/";
        options.ExpireTimeSpan= TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = Microsoft.AspNetCore.Http.CookieSecurePolicy.SameAsRequest;
        options.Cookie.SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Strict;

    })
       .AddJwtBearer(o =>
       {
           var Key = Encoding.UTF8.GetBytes(builder.Configuration.GetValue<string>("JWT:Key"));
           o.SaveToken = true;
           o.TokenValidationParameters = new TokenValidationParameters
           {
               ValidateIssuer = false,
               ValidateAudience = false,
               ValidateLifetime = true,
               ValidateIssuerSigningKey = true,
               ValidIssuer = builder.Configuration.GetValue<string>("JWT:Issuer"),
               ValidAudience = builder.Configuration.GetValue<string>("JWT:Audience"),
               IssuerSigningKey = new SymmetricSecurityKey(Key)
           };
       })
    .AddJwtBearer("MMEJwtScheme", o =>
    {
        var Key = Encoding.UTF8.GetBytes(builder.Configuration.GetValue<string>("JWT:Key"));
        o.SaveToken = true;
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration.GetValue<string>("JWT:Issuer"),
            ValidAudience = builder.Configuration.GetValue<string>("JWT:Audience"),
            IssuerSigningKey = new SymmetricSecurityKey(Key)
        };
    }).AddPolicyScheme("MultiAuthSchemes", JwtBearerDefaults.AuthenticationScheme, options =>
    {
        options.ForwardDefaultSelector = context =>
        {
            string authorization = context.Request.Headers[HeaderNames.Authorization];
            if (!string.IsNullOrEmpty(authorization) && authorization.StartsWith("Bearer "))
            {
                var token = authorization.Substring("Bearer ".Length).Trim();
                var jwtHandler = new JwtSecurityTokenHandler();
                return (jwtHandler.CanReadToken(token) && jwtHandler.ReadJwtToken(token).Issuer.Equals(builder.Configuration.GetValue<string>("JWT:Issuer")))
                    ? JwtBearerDefaults.AuthenticationScheme : "MMEJwtScheme";
            }
            return CookieAuthenticationDefaults.AuthenticationScheme;
        };
    });


DateFormat_Lookup.IST = builder.Configuration.GetValue<string>("DateFormt");
DateFormat_Lookup.JqueryIST = builder.Configuration.GetValue<string>("DateFormtJquery");
DateFormat_Lookup.SQLDateFormat = builder.Configuration.GetValue<string>("SQLDateFormat");

builder.Services.AddAuthorization(options =>
{
    var onlySecondJwtSchemePolicyBuilder = new AuthorizationPolicyBuilder("MMEJwtScheme");
    options.AddPolicy("MMEJwtScheme", onlySecondJwtSchemePolicyBuilder
        .RequireAuthenticatedUser()
        .Build());
    var onlyCookieSchemePolicyBuilder = new AuthorizationPolicyBuilder(CookieAuthenticationDefaults.AuthenticationScheme);
    options.AddPolicy("MMECookieScheme", onlyCookieSchemePolicyBuilder
        .RequireAuthenticatedUser()
        .Build());
});

builder.Services.AddControllers();

// Add services to the container.
builder.Services.AddControllersWithViews();
//builder.Services.AddDbContext<SMSAppDBContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("SMSAppDBContext")
//    , provideroptions =>
//    {
//        provideroptions.CommandTimeout(20);
//    }));


builder.Services.AddDbContext<SMSAppDBContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("SMSAppDBContext"),
        sqlOptions =>
        {
            sqlOptions.CommandTimeout(20);
        });
    options.EnableDetailedErrors();
    options.EnableSensitiveDataLogging();

});


builder.Services.AddScoped<IFeeParticularDBService, FeeParticularDBService>();
builder.Services.AddScoped<IFeesDueDBService, FeesDueDBService>();
builder.Services.AddScoped<IFeesPaymentDBService, FeesPaymentDBService>();
builder.Services.AddScoped<IStudentFeesDBService, StudentFeesDBService>();
builder.Services.AddScoped<IFeesService, FeeService>();
builder.Services.AddScoped<IFeesReportDBService, FeesReportDBService>();
builder.Services.AddScoped<IFeesReportService, FeesReportService>();
builder.Services.AddScoped<IAttendanceDBService, AttendanceDBService>();
builder.Services.AddScoped<IStudentAttendanceReportDBService, StudentAttendanceReportDBService>();
builder.Services.AddScoped<IStudentAttendanceReportService, StudentAttendanceReportService>();
builder.Services.AddScoped<IStaffAttendanceReportDBService, StaffAttendanceReportDBService>();
builder.Services.AddScoped<IStaffAttendanceReportService, StaffAttendanceReportService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IStudentNotificationService, StudentNotificationService>();
builder.Services.AddScoped<IStudentNotificationReportDBService, StudentNotificationReportDBService>();
builder.Services.AddScoped<IStudentNotificationReportService, StudentNotificationReportService>();
builder.Services.AddScoped<IStaffNotificationReportDBService, StaffNotificationReportDBService>();
builder.Services.AddScoped<IStaffNotificationReportService, StaffNotificationReportService>();
builder.Services.AddScoped<ICertificateDBService, CertificateDBService>();
builder.Services.AddScoped<ICertificateReportService, CertificateReportService>();
builder.Services.AddScoped<IMarksheetReportService, MarksheetReportService>();
builder.Services.AddScoped<IResultService, ResultService>();
builder.Services.AddScoped<IMarksheetDBReportService, MarksheetDBReportService>();
builder.Services.AddScoped<IStudentPromoteStandard, StudentPromoteStandard>();
builder.Services.AddScoped<ICurrentUserService,CurrentUserService>();
#region Staff Master
builder.Services.AddScoped<IStaffDBService, StaffDBService>();
#endregion
builder.Services.AddScoped<SMSExceptionFilter>();
#region
builder.Services.AddScoped<IStudentMasterDbService, StudentMasterDbService>();
#endregion
<<<<<<< HEAD
//builder.Services.AddHttpContextAccessor();
=======
builder.Services.AddHttpContextAccessor();



>>>>>>> 54f603a8ba0f036f147877ed838b31cdefe783f8
var app = builder.Build();


//using(var scope= app.Services.CreateScope())
//{
//    var context = scope.ServiceProvider.GetRequiredService<SMSAppDBContext>();
//    context.Database.EnsureCreated();
//    var usercredentials = new Usercredentials();
//    usercredentials.Usercreate(context);
    
//}


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

//app.Use(async (context, next) =>
//{
//    var dbContext = context.RequestServices.GetRequiredService<SMSAppDBContext>();
//    var currentUser = context.RequestServices.GetRequiredService<ICurrentUserService>();

//    dbContext.CurrentOrgId = currentUser.OrgIdNew??0; // safe now
//    await next();
//});






IWebHostEnvironment env = app.Environment;
RotativaConfiguration.Setup((Microsoft.AspNetCore.Hosting.IHostingEnvironment)env);

app.UseSession();
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
