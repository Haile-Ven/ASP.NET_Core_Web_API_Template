using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using ASP.NET_Core_Web_API.Data;
using ASP.NET_Core_Web_API.Models;

namespace ASP.NET_Core_Web_API.Services
{
    public interface IEndpointDiscoveryService
    {
        Task RegisterApiEndpoints();
    }

    public class EndpointDiscoveryService : IEndpointDiscoveryService
    {
        private readonly AppDbContext _context;

        public EndpointDiscoveryService(AppDbContext context, ILogger<EndpointDiscoveryService> logger)
        {
            _context = context;
        }

        public async Task RegisterApiEndpoints()
        {
            try
            {
                var endpoints = DiscoverEndpoints();
                await UpdateEndpointsInDatabase(endpoints);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private List<APIEndpoint> DiscoverEndpoints()
        {
            var endpoints = new List<APIEndpoint>();
            var assembly = Assembly.GetExecutingAssembly();

            var controllers = assembly.GetTypes()
                .Where(type => typeof(ControllerBase).IsAssignableFrom(type) && !type.IsAbstract);

            foreach (var controller in controllers)
            {
                var baseRoute = GetControllerRoute(controller);

                var methods = controller.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

                foreach (var method in methods)
                {
                    var httpMethods = GetHttpMethods(method);
                    var methodRoute = GetMethodRoute(method);

                    foreach (var httpMethod in httpMethods)
                    {
                        var fullPath = CombineRoutes(baseRoute, methodRoute);
                        var description = EndpointSeeder.GetMethodDescription(method, httpMethod);

                        endpoints.Add(new APIEndpoint
                        {
                            APIName = $"{controller.Name}.{method.Name}",
                            HttpMethod = httpMethod,
                            Path = fullPath,
                            APIDescription = description,
                            CreatedDate = DateTime.UtcNow,
                            UpdatedDate = DateTime.UtcNow,
                            State = true
                        });
                    }
                }
            }

            return endpoints;
        }

        private async Task UpdateEndpointsInDatabase(List<APIEndpoint> discoveredEndpoints)
        {
            var existingEndpoints = await _context.APIEndpoint.ToListAsync();

            var endpointsToAdd = discoveredEndpoints
                .Where(discovered => !existingEndpoints.Any(existing =>
                    existing.Path == discovered.Path &&
                    existing.HttpMethod == discovered.HttpMethod))
                .ToList();

            var endpointsToRemove = existingEndpoints
                .Where(existing => !discoveredEndpoints.Any(discovered =>
                    discovered.Path == existing.Path &&
                    discovered.HttpMethod == existing.HttpMethod))
                .ToList();

            if (endpointsToAdd.Any())
            {
                await _context.APIEndpoint.AddRangeAsync(endpointsToAdd);
            }

            if (endpointsToRemove.Any())
            {
                _context.APIEndpoint.RemoveRange(endpointsToRemove);
            }

            if (endpointsToAdd.Any() || endpointsToRemove.Any())
            {
                await _context.SaveChangesAsync();
            }
        }

        private string GetControllerRoute(Type controllerType)
        {
            var routeAttribute = controllerType.GetCustomAttribute<RouteAttribute>();
            if (routeAttribute != null)
            {
                return routeAttribute.Template.Replace("[controller]",
                    controllerType.Name.Replace("Controller", ""));
            }
            return string.Empty;
        }

        private List<string> GetHttpMethods(MethodInfo method)
        {
            var httpMethods = new List<string>();

            if (method.GetCustomAttribute<HttpGetAttribute>() != null) httpMethods.Add("GET");
            if (method.GetCustomAttribute<HttpPostAttribute>() != null) httpMethods.Add("POST");
            if (method.GetCustomAttribute<HttpPutAttribute>() != null) httpMethods.Add("PUT");
            if (method.GetCustomAttribute<HttpDeleteAttribute>() != null) httpMethods.Add("DELETE");
            if (method.GetCustomAttribute<HttpPatchAttribute>() != null) httpMethods.Add("PATCH");

            return httpMethods;
        }

        private string GetMethodRoute(MethodInfo method)
        {
            var routeAttribute = method.GetCustomAttribute<RouteAttribute>();
            if (routeAttribute != null)
                return routeAttribute.Template;

            var httpMethodAttributes = method.GetCustomAttributes()
                .OfType<HttpMethodAttribute>()
                .FirstOrDefault();

            if (httpMethodAttributes?.Template != null)
                return httpMethodAttributes.Template;

            return string.Empty;
        }

        private string CombineRoutes(string baseRoute, string methodRoute)
        {
            var parts = new[] { baseRoute, methodRoute }
                .Where(r => !string.IsNullOrEmpty(r))
                .Select(r => r.Trim('/'));

            var combined = "/" + string.Join("/", parts);
            return combined;
        }
    }
}
