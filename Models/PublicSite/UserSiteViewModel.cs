using System.ComponentModel.DataAnnotations;

namespace YourEasyWebsite.Models.PublicSite
{
    public class UserSiteViewModel
    {
        public Guid Id { get; set; }

        public string UserId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public List<UserPageViewModel>? Pages { get; set; }

    }
}
