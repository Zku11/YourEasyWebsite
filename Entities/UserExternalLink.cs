using System.ComponentModel.DataAnnotations;
using YourEasyWebsite.Migrations;

namespace YourEasyWebsite.Entities
{
    public class UserExternalLink : UserExternalApplication
    {
        [Required]
        [MaxLength(2048)]
        public string Link { get; set; }
    }
}
