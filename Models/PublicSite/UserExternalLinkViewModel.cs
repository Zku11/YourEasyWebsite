using System.ComponentModel.DataAnnotations;

namespace YourEasyWebsite.Models.PublicSite
{
    public class UserExternalLinkViewModel : UserExternalApplicationViewModel
    {
        public Guid Id { get; set; }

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
