using Microsoft.AspNetCore.Http;
using SMS.DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DAL
{
    public class CurrentUserService : ICurrentUserService
    {

        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string? UserId =>
                _httpContextAccessor.HttpContext?.User?.FindFirst("UserId")?.Value;

        public string? UserName =>
            _httpContextAccessor.HttpContext?.User?.Identity?.Name;

        public string? OrgId =>
            _httpContextAccessor.HttpContext?.User?.FindFirst("OrgId")?.Value;

        public int? OrgIdNew
        {
            get
            {
                var httpContext = _httpContextAccessor.HttpContext;

                if (httpContext == null)
                    return 0; // fallback if no request context

                var orgIdValue = httpContext.User?.FindFirst("OrgId")?.Value;

                if (int.TryParse(orgIdValue, out var orgId))
                    return orgId;

                return 0; // fallback if claim missing
            }
            set { }
        }




    }
}
