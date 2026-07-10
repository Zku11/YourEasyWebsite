using System.ComponentModel.DataAnnotations;

namespace YourEasyWebsite.Entities
{
    public class UserApplicationOrder
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public int Order { get; set; }
        [Required]
        public Guid UserPageId { get; set; }
        public UserPage Page { get; set; }
        [Required]
        public Guid UserExternalApplicationId { get; set; }
        public UserExternalApplication ExternalApplication { get; set; }
    }
}
