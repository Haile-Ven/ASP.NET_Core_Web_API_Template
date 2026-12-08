using System.ComponentModel.DataAnnotations;
namespace ASP.NET_Core_Web_API.Models
{
    public abstract class BaseModel
    {
        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedDate { get; set; }

        [Required]
        public bool State { get; set; } = true;
    }
}
