using Microsoft.AspNetCore.Authorization;

namespace ASP.NET_Core_Web_API.Authorization
{
    public class EndpointAuthorizationAttribute : AuthorizeAttribute
    {
        public EndpointAuthorizationAttribute()
        {
            Policy = "EndpointPolicy";
        }
    }
}
