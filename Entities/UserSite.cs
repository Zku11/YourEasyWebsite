using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using YourEasyWebsite.Models.PublicSite;

namespace YourEasyWebsite.Entities
{
    public class UserSite
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public List<UserPage>? Pages { get; set; }

        public string UserId { get; set; }

        public IdentityUser User { get; set; }
    }
}
