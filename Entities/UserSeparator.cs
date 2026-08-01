using System.ComponentModel.DataAnnotations;

namespace YourEasyWebsite.Entities
{
    public class UserSeparator : UserExternalApplication
    {
        [StringLength(200)]
        public string? Description { get; set; }


        public static UserSeparator CreateNewDefault(Guid id, List<UserPage> Pages)
        {
            return new UserSeparator
            {
                Id = id,
                Pages = Pages,
                Name = "Nuevo separador",
                Description = "Agregar descripción",
                UserSiteId = Pages[0].UserSiteId
            };
        }
    }
}
