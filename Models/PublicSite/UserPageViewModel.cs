using System.ComponentModel.DataAnnotations;
using YourEasyWebsite.Entities;

namespace YourEasyWebsite.Models.PublicSite
{
    public class UserPageViewModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public Guid UserSiteId { get; set; }

        public int Order { get; set; }

        public UserSite UserSite { get; set; }

        public List<UserExternalApplicationViewModel>? ExternalApplications { get; set; }

        [MaxLength(2048)]
        public string? AvatarUrl { get; set; }

        [MaxLength(2048)]
        public string? BackgroundUrl { get; set; }
    }
}
