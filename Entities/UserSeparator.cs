using System.ComponentModel.DataAnnotations;

namespace YourEasyWebsite.Entities
{
    public class UserSeparator : UserExternalApplication
    {
        [StringLength(200)]
        public string? Description { get; set; }
    }
}
