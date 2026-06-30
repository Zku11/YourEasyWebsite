using System.ComponentModel.DataAnnotations;

namespace YourEasyWebsite.Entities
{
    public class UserPage
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public int Order { get; set; }

        public Guid UserSiteId { get; set; }

        public UserSite UserSite { get; set; }

        public List<UserExternalApplication>? ExternalApplications { get; set; }

        [MaxLength(2048)]
        public string? AvatarUrl { get; set; }

        [MaxLength(2048)]
        public string? BackgroundUrl { get; set; }
    }
}
