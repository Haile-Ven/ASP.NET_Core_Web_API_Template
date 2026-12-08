using ASP.NET_Core_Web_API.Data;
using ASP.NET_Core_Web_API.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace ASP.NET_Core_Web_API.Authorization
{
    public class EndpointAuthorizationRequirement : IAuthorizationRequirement { }

    public class EndpointAuthorizationHandler : AuthorizationHandler<EndpointAuthorizationRequirement>
    {
        private readonly AppDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public EndpointAuthorizationHandler(
            AppDbContext context,
            IHttpContextAccessor httpContextAccessor,
            ILogger<EndpointAuthorizationHandler> logger)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }
        private bool IsPathMatch(string templatePath, string actualPath)
        {
            var templateParts = templatePath.Trim('/').Split('/');
            var actualParts = actualPath.Trim('/').Split('/');

            if (templateParts.Length != actualParts.Length)
                return false;

            for (int i = 0; i < templateParts.Length; i++)
            {
                if (templateParts[i].StartsWith("{") && templateParts[i].EndsWith("}"))
                    continue;

                if (!string.Equals(templateParts[i], actualParts[i], StringComparison.OrdinalIgnoreCase))
                    return false;
            }

            return true;
        }
        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            EndpointAuthorizationRequirement requirement)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext == null)
            {
                return;
            }

            var path = httpContext.Request.Path.Value?.ToLower();
            var method = httpContext.Request.Method.ToUpper();

            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            var fullPath = path;

            var pathParts = path.Split('/');
            var basePath = string.Join("/", pathParts.Take(3));
            var pathWithParam = basePath;

            if (pathParts.Length > 3)
            {
                pathWithParam = fullPath;
            }

            var userRoles = context.User.Claims
                .Where(c => c.Type == ClaimTypes.Role)
                .Select(c => c.Value)
                .ToList();

            if (!userRoles.Any())
            {
                return;
            }

            var roleIds = await _context.Roles
                .Where(r => userRoles.Contains(r.Name))
                .Select(r => r.Id)
                .ToListAsync();

            var endpoint = await _context.APIEndpoint
                .FirstOrDefaultAsync(e =>
                    e.Path.ToLower() == fullPath.ToLower() &&
                    e.HttpMethod.ToUpper() == method &&
                    e.State);

            if (endpoint == null)
            {
                var candidates = await _context.APIEndpoint
                    .Where(e => e.HttpMethod.ToUpper() == method && e.State)
                    .ToListAsync();

                endpoint = candidates.FirstOrDefault(e =>
                    IsPathMatch(e.Path.ToLower(), fullPath.ToLower()));
            }

            if (endpoint == null)
            {
                return;
            }


            EndPointRoleMapping roleMapping = null;
            foreach (var roleId in roleIds)
            {
                roleMapping = await _context.EndPointRoleMapping
                    .Include(e => e.APIEndpoint)
                    .Where(e => e.RoleID == roleId && e.EndPointID == endpoint.APIEndpointID)
                    .FirstOrDefaultAsync();

                if (roleMapping != null)
                {
                    break;
                }
            }

            if (roleMapping == null)
            {
                var allMappings = await _context.EndPointRoleMapping
                    .Where(e => e.EndPointID == endpoint.APIEndpointID)
                    .Select(e => e.RoleID)
                    .ToListAsync();

                return;
            }

            context.Succeed(requirement);
        }
    }
}