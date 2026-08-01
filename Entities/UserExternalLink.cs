using System.ComponentModel.DataAnnotations;

namespace YourEasyWebsite.Entities
{
    public class UserExternalLink : UserExternalApplication
    {
        [Required]
        [MaxLength(2048)]
        public string Link { get; set; }

        [StringLength(200)]
        public string? Description { get; set; }

        [MaxLength(2048)]
        public string? ImageLink { get; set; }


        public static UserExternalLink CreateNewDefault(Guid id, List<UserPage> Pages)
        {
            return new UserExternalLink
            {
                Id = id,
                Pages = Pages,
                Name = "Nuevo enlace",
                Link = "www.example.com",
                Description = "Agregar descripción",
                ImageLink = null,
                UserSiteId = Pages[0].UserSiteId
            };
        }
    }
}
