using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ASP.NET_Core_Web_API.Models
{
    public class EndPointRoleMapping : BaseModel
    {
        [Required]
        public string RoleID { get; set; } = null!;

        [Required]
        public int EndPointID { get; set; }

        [ForeignKey("RoleID")]
        public virtual Role? Role { get; set; }

        [ForeignKey("EndPointID")]
        public virtual APIEndpoint? APIEndpoint { get; set; }
    }
}
