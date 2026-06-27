using System.ComponentModel.DataAnnotations;
using YourEasyWebsite.Migrations;

namespace YourEasyWebsite.Entities
{
    public class UserExternalLink : UserExternalApplication
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [MaxLength(2048)]
        public string Link { get; set; }

        [StringLength(200)]
        public string? Description { get; set; }

        [MaxLength(2048)]
        public string? ImageLink { get; set; }
    }
}
