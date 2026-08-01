using System.ComponentModel.DataAnnotations;

namespace YourEasyWebsite.Entities
{
    public class UserExternalApplication
    {
        public Guid Id { get; set; }

        public List<UserPage> Pages { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public Guid UserSiteId { get; set; }

        public UserSite UserSite { get; set; }
    }
}
