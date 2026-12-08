using System.ComponentModel.DataAnnotations;

namespace ASP.NET_Core_Web_API.Models
{
    public class APIEndpoint : BaseModel
    {
        [Key]
        public int APIEndpointID { get; set; }

        [Required]
        [StringLength(100)]
        public string APIName { get; set; }

        [Required]
        [StringLength(10)]
        public string HttpMethod { get; set; }

        [Required]
        [StringLength(255)]
        public string Path { get; set; }

        [Required]
        [StringLength(500)]
        public string APIDescription { get; set; }
    }
}
