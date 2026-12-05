using System.ComponentModel.DataAnnotations;

namespace YourEasyWebsite.Entities
{
    public class UserAboutMe : UserExternalApplication
    {
        [StringLength(200)] public string? Description { get; set; }
        [MaxLength(5242880)] public byte[] ProfileImageData { get; set; }
        public string ImageFileContentType { get; set; }

        public static UserAboutMe CreateNewDefault(Guid id, List<UserPage> Pages)
        {
            return new UserAboutMe
            {
                Id = id,
                Pages = Pages,
                Name = "Sobre mí",
                Description = "Agregar descripción",
                UserSiteId = Pages[0].UserSiteId,
                ImageFileContentType = ""
            };
        }
    }
}
