using System.ComponentModel.DataAnnotations;

namespace YourEasyWebsite.Entities
{
    public class UserPageHeader : UserExternalApplication
    {
        [StringLength(200)]
        public string Description { get; set; } = string.Empty;

        public string BackgroundImageUrl { get; set; } = string.Empty;

        public static UserPageHeader CreateNewDefault(Guid id, List<UserPage> Pages)
        {
            return new UserPageHeader
            {
                Id = id,
                Pages = Pages,
                Name = "Nuevo Encabezado",
                Description = "Descripción"
            };
        }
    }
}
