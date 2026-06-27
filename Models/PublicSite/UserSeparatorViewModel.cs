using System.ComponentModel.DataAnnotations;

namespace YourEasyWebsite.Models.PublicSite
{
    public class UserSeparatorViewModel : UserExternalApplicationViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(200)]
        public string? Description { get; set; }
    }
}
