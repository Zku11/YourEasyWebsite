using System.ComponentModel.DataAnnotations;

namespace YourEasyWebsite.Entities
{
    public class UserSeparator : UserExternalApplication
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(200)]
        public string? Description { get; set; }
    }
}
