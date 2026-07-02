using System.ComponentModel.DataAnnotations;

namespace YourEasyWebsite.Entities
{
    public class UserExternalLink : UserExternalApplication
    {
        [Required]
        [MaxLength(2048)]
        public string Link { get; set; }

        [StringLength(200)]
        public string? Description { get; set; }

        [MaxLength(2048)]
        public string? ImageLink { get; set; }
    }
}
