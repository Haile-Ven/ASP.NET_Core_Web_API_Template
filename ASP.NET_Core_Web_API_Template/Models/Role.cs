using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace ASP.NET_Core_Web_API.Models
{
    public class Role : IdentityRole<string>
    {

        [Column(TypeName = "timestamp with time zone")]
        public DateTime CreatedDate { get; set; }

        [Column(TypeName = "timestamp with time zone")]
        public DateTime UpdatedDate { get; set; }

        public bool State { get; set; }

        [Column(TypeName = "varchar(50)")]
        public string Status { get; set; }

        public Role() : base()
        {
            Id = Guid.NewGuid().ToString();
            CreatedDate = DateTime.UtcNow;
            UpdatedDate = DateTime.UtcNow;
            State = true;
        }

        public Role(string roleName) : base(roleName)
        {
            Id = Guid.NewGuid().ToString();
            CreatedDate = DateTime.UtcNow;
            UpdatedDate = DateTime.UtcNow;
            State = true;

        }
    }
}
