using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SMS.EF;
using SMS.Helpers;
using SMS.Models.Database;
using SMS.Models.Database.Generic;
using System;
using System.Linq;
using System.Security.Claims;

namespace SMS.Filters
{
    public class SMSExceptionFilter : ExceptionFilterAttribute
    {
        private readonly SMSAppDBContext _context;
       public SMSExceptionFilter(SMSAppDBContext contexts)
        {
            this._context = contexts;
        }

        public override void OnException(ExceptionContext context)
        {



            if (!context.HttpContext.User.Identity?.IsAuthenticated ?? true)
                return;

            var userClaims = context.HttpContext.User.Claims;

            var school = userClaims.FirstOrDefault(c => c.Type == ClaimTypes.Locality)?.Value ?? string.Empty;
            if (string.IsNullOrEmpty(school))
                return;

            var username = userClaims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value ?? "Unknown";

            string action = context.ActionDescriptor.RouteValues["Action"];
          string controller = context.ActionDescriptor.RouteValues["Controller"];
            var query = context.HttpContext.Request?.Path.Value ?? string.Empty;

           if(!string.IsNullOrEmpty(school) )
            {

                var errorLog = new ErrorLogModel
                {
                    action = action,
                    controller = controller,
                    query = query,
                    createdon = DateTime.Now,
                    errordetails = context.Exception.StackTrace ?? string.Empty,
                    message = context.Exception.Message ?? string.Empty,
                    username = username
                };

                _context.ErrorLogs.Add(errorLog);
                _context.SaveChanges();
            }
            context.Result = new ViewResult()
            {
                ViewName = "views\\shared\\error.cshtml",
            };
        }
    }
}
