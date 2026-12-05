using System.ComponentModel.DataAnnotations;

namespace YourEasyWebsite.Entities
{
    public class UserPageHeader : UserExternalApplication
    {
        [StringLength(200)] public string Description { get; set; } = string.Empty;
        [MaxLength(5242880)] public byte[] BackgroundImageData { get; set; }
        public string ImageFileContentType { get; set; }

        public static UserPageHeader CreateNewDefault(Guid id, List<UserPage> Pages)
        {
            return new UserPageHeader
            {
                Id = id,
                Pages = Pages,
                Name = "Nuevo Encabezado",
                Description = "Descripción",
                UserSiteId = Pages[0].UserSiteId,
                ImageFileContentType = "none"
            };
        }
    }
}
