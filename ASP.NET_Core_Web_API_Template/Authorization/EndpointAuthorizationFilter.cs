using ASP.NET_Core_Web_API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace ASP.NET_Core_Web_API.Authorization
{
    public static class StringExtensions
    {
        public static string Join(this IEnumerable<string> parts, string separator)
        {
            return string.Join(separator, parts);
        }
    }

    public class EndpointAuthorizationFilter : IAsyncAuthorizationFilter
    {
        private readonly AppDbContext _context;

        public EndpointAuthorizationFilter(AppDbContext context, ILogger<EndpointAuthorizationFilter> logger)
        {
            _context = context;
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var endpoint = context.HttpContext.GetEndpoint();
            if (endpoint?.Metadata.GetMetadata<AllowAnonymousAttribute>() != null)
            {
                return;
            }

            var user = context.HttpContext.User;
            if (!user.Identity?.IsAuthenticated ?? true)
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            var path = context.HttpContext.Request.Path.Value?.ToLower();
            var method = context.HttpContext.Request.Method.ToUpper();

            var userRoles = user.Claims
                .Where(c => c.Type == ClaimTypes.Role)
                .Select(c => c.Value)
                .ToList();

            if (!userRoles.Any())
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            var requestPathWithoutParam = path.Split('/').Take(4).Join("/");
            
            var matchingEndpoints = await _context.EndPointRoleMapping
                .Include(e => e.APIEndpoint)
                .Where(e => e.APIEndpoint.Path.ToLower().StartsWith(requestPathWithoutParam) &&
                           e.APIEndpoint.HttpMethod.ToUpper() == method)
                .ToListAsync();

            var hasAccess = matchingEndpoints.Any(e => userRoles.Contains(e.RoleID));

            if (!hasAccess)
            {
                context.Result = new ForbidResult();
                return;
            }

        }
    }
}
