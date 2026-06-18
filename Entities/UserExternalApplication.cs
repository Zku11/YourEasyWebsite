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

        [Required]
        [MaxLength(2048)]
        public string Link { get; set; }
    }
}
