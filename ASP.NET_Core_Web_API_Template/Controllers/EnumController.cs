using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ASP.NET_Core_Web_API.Models;

namespace ASP.NET_Core_Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnumController : ControllerBase
    {
        [HttpGet]
        [AllowAnonymous]
        public ActionResult<Dictionary<string, object>> GetAllEnums()
        {
            var enums = new Dictionary<string, object>();

            var enumTypes = typeof(Enums).GetNestedTypes()
                .Where(type => type.IsEnum)
                .ToList();

            foreach (var enumType in enumTypes)
            {
                var method = typeof(EnumController).GetMethod(nameof(GetEnumValues),
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                var genericMethod = method.MakeGenericMethod(enumType);
                var values = genericMethod.Invoke(this, null);

                enums.Add(enumType.Name, values);
            }

            return Ok(enums);
        }

        [HttpGet("{enumName}")]
        [AllowAnonymous]
        public ActionResult<object> GetEnum(string enumName)
        {
            var enumType = typeof(Enums).GetNestedType(enumName);
            if (enumType == null || !enumType.IsEnum)
            {
                return NotFound($"Enum '{enumName}' not found");
            }

            var method = typeof(EnumController).GetMethod(nameof(GetEnumValues), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var genericMethod = method.MakeGenericMethod(enumType);
            var values = genericMethod.Invoke(this, null);

            var result = new Dictionary<string, object>
            {
                { enumName, values }
            };

            return Ok(result);
        }

        private Dictionary<int, string> GetEnumValues<T>() where T : Enum
        {
            return Enum.GetValues(typeof(T))
                .Cast<T>()
                .ToDictionary(t => Convert.ToInt32(t), t => t.ToString());
        }
    }
}
