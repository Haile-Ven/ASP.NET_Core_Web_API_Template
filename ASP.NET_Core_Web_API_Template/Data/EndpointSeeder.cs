using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.EntityFrameworkCore;
using ASP.NET_Core_Web_API.Models;
using System.Reflection;
using System.Text;

namespace ASP.NET_Core_Web_API.Data
{
    public static class EndpointSeeder
    {
        public static async Task SeedEndpointsAsync(AppDbContext context, ILogger logger)
        {
            try
            {
                logger.LogInformation("Starting endpoint seeding...");

                var currentEndpoints = GetCurrentEndpoints();
                var seedCount = 0;

                foreach (var endpoint in currentEndpoints)
                {
                    var existingEndpoint = await context.APIEndpoint
                        .FirstOrDefaultAsync(e => e.Path == endpoint.Path && e.HttpMethod == endpoint.HttpMethod);

                    if (existingEndpoint == null)
                    {
                        endpoint.State = true;
                        endpoint.CreatedDate = DateTime.UtcNow;
                        context.APIEndpoint.Add(endpoint);
                        seedCount++;
                    }
                }

                if (seedCount > 0)
                {
                    await context.SaveChangesAsync();
                    logger.LogInformation("Seeded {SeedCount} new endpoints", seedCount);
                }
                else
                {
                    logger.LogInformation("No new endpoints to seed");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while seeding endpoints");
                throw;
            }
        }

        public static IEnumerable<APIEndpoint> GetCurrentEndpoints()
        {
            var endpoints = new List<APIEndpoint>();
            var assembly = Assembly.GetExecutingAssembly();

            var controllers = assembly.GetTypes()
                .Where(type =>
                    typeof(ControllerBase).IsAssignableFrom(type) &&
                    !type.IsAbstract &&
                    type.Name.EndsWith("Controller"));

            foreach (var controller in controllers)
            {
                var baseRoute = GetControllerRoute(controller);
                var controllerName = controller.Name.Replace("Controller", "");

                var methods = controller.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                    .Where(m => m.GetCustomAttributes<HttpMethodAttribute>(true).Any() ||
                               m.GetCustomAttributes<RouteAttribute>(true).Any());

                foreach (var method in methods)
                {
                    var httpMethods = GetHttpMethods(method);
                    var methodRoute = GetMethodRoute(method);

                    foreach (var httpMethod in httpMethods)
                    {
                        var fullPath = CombineRoutes(baseRoute, methodRoute);
                        var description = GetMethodDescription(method, httpMethod);

                        endpoints.Add(new APIEndpoint
                        {
                            APIName = $"{controllerName}.{method.Name}",
                            HttpMethod = httpMethod,
                            Path = fullPath,
                            APIDescription = description
                        });
                    }
                }
            }

            return endpoints;
        }

        private static string GetControllerRoute(Type controllerType)
        {
            var routeAttribute = controllerType.GetCustomAttribute<RouteAttribute>();
            if (routeAttribute != null)
            {
                return routeAttribute.Template.Replace("[controller]",
                    controllerType.Name.Replace("Controller", ""));
            }
            return string.Empty;
        }

        private static List<string> GetHttpMethods(MethodInfo method)
        {
            var httpMethods = new List<string>();
            var methodAttributes = method.GetCustomAttributes(true)
                .OfType<HttpMethodAttribute>();

            if (!methodAttributes.Any())
            {
                httpMethods.Add("GET");
            }
            else
            {
                foreach (var attr in methodAttributes)
                {
                    if (attr is HttpGetAttribute) httpMethods.Add("GET");
                    else if (attr is HttpPostAttribute) httpMethods.Add("POST");
                    else if (attr is HttpPutAttribute) httpMethods.Add("PUT");
                    else if (attr is HttpDeleteAttribute) httpMethods.Add("DELETE");
                    else if (attr is HttpPatchAttribute) httpMethods.Add("PATCH");
                }
            }

            return httpMethods;
        }

        private static string GetMethodRoute(MethodInfo method)
        {
            var routeAttribute = method.GetCustomAttribute<RouteAttribute>();
            if (routeAttribute != null)
                return routeAttribute.Template;

            var httpMethodAttribute = method.GetCustomAttributes()
                .OfType<HttpMethodAttribute>()
                .FirstOrDefault();

            if (httpMethodAttribute?.Template != null)
                return httpMethodAttribute.Template;

            return method.Name;
        }

        public static string GetMethodDescription(MethodInfo method, string httpMethod)
        {
            var methodName = method.Name;
            var commonPrefixes = new[] { "Get", "Post", "Put", "Delete", "Patch", "Update", "Create", "Remove", "Add" };
            foreach (var prefix in commonPrefixes)
            {
                if (methodName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    methodName = methodName.Substring(prefix.Length);
                    break;
                }
            }

            var words = new List<string>();
            var currentWord = new StringBuilder();

            foreach (var c in methodName)
            {
                if (char.IsUpper(c) && currentWord.Length > 0)
                {
                    words.Add(currentWord.ToString());
                    currentWord.Clear();
                }
                currentWord.Append(c);
            }
            if (currentWord.Length > 0)
                words.Add(currentWord.ToString());

            var formattedWords = words.Select(w =>
            {
                if (w.Equals("Id", StringComparison.OrdinalIgnoreCase))
                    return "ID";
                if (w.Equals("Pdf", StringComparison.OrdinalIgnoreCase))
                    return "PDF";
                if (w.Equals("Csv", StringComparison.OrdinalIgnoreCase))
                    return "CSV";
                if (w.Equals("Xlsx", StringComparison.OrdinalIgnoreCase))
                    return "Excel";
                if (w.Equals("Api", StringComparison.OrdinalIgnoreCase))
                    return "API";
                if (w.Equals("Qr", StringComparison.OrdinalIgnoreCase))
                    return "QR";

                if (w.Equals("By", StringComparison.OrdinalIgnoreCase))
                    return "by";

                if (w.Equals("For", StringComparison.OrdinalIgnoreCase))
                    return "for";

                if (w.Equals("From", StringComparison.OrdinalIgnoreCase))
                    return "from";

                if (w.Equals("To", StringComparison.OrdinalIgnoreCase))
                    return "to";

                if (w.Equals("With", StringComparison.OrdinalIgnoreCase))
                    return "with";

                return w.Length <= 1 ? w.ToUpper() : char.ToUpper(w[0]) + w.Substring(1).ToLower();
            });

            var formattedMethodName = string.Join(" ", formattedWords);

            var actionVerb = httpMethod.ToUpper() switch
            {
                "GET" => "Read",
                "POST" => "Insert",
                "PUT" => "Edit",
                "DELETE" => "Delete",
                "PATCH" => "Edit",
                _ => httpMethod
            };

            var hasFormParameters = method.GetParameters()
                .Any(p => p.GetCustomAttributes(typeof(FromFormAttribute), true).Length > 0);

            var suffix = hasFormParameters ? " (Form)" : "";

            return $"{formattedMethodName}{suffix} ( {actionVerb} )";
        }

        private static string CombineRoutes(string baseRoute, string methodRoute)
        {
            var parts = new[] { baseRoute, methodRoute }
                .Where(r => !string.IsNullOrEmpty(r))
                .Select(r => r.Trim('/'));

            return "/" + string.Join("/", parts);
        }
    }
}
