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
       public SMSExceptionFilter(SMSAppDBContext context)
        {
            this._context = context;
        }

        public override void OnException(ExceptionContext context)
        {

          
            var school = string.Empty;
            if (context.HttpContext.User.Identity.IsAuthenticated)
                school = context.HttpContext.User.Claims.Where(i => i.Type == ClaimTypes.Locality).FirstOrDefault().Value;
            if (!string.IsNullOrEmpty(school))
            {
               // var _context = DBContextFactory.Create(school);
                var username = string.Empty;
                if (context.HttpContext != null && context.HttpContext.User != null && context.HttpContext.User.Claims.Where(i => i.Type == ClaimTypes.Name).FirstOrDefault() != null)
                {
                    username = context.HttpContext.User.Claims.Where(i => i.Type == ClaimTypes.Name).FirstOrDefault().Value;
                }
                string action = context.ActionDescriptor.RouteValues["Action"];
                string controller = context.ActionDescriptor.RouteValues["Controller"];
                var query = context.HttpContext.Request.Path.Value;
                _context.ErrorLogs.Add(new ErrorLogModel
                {
                    action = action,
                    controller = controller,
                    query = query,
                    createdon = DateTime.Now,
                    errordetails = context.Exception.StackTrace,
                    message = context.Exception.Message,
                    username = username,
                });
                _context.SaveChanges();
            }
            context.Result = new ViewResult()
            {
                ViewName = "Error",
            };
        }
    }
}
