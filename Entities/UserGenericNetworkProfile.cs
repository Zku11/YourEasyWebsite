using System.ComponentModel.DataAnnotations;
using YourEasyWebsite.Models.PublicSite;

namespace YourEasyWebsite.Entities
{
    public class UserGenericNetworkProfile : UserExternalApplication
    {
        public NetworkTypes NetworkType { get; set; }

        [MaxLength(2048)]
        public string ProfileLink { get; set; } = string.Empty;

        public int Followers { get; set; }

        public int Following { get; set; }

        public int Publications { get; set; }

        public int Likes { get; set; }

        public string PublicUserName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public List<UserNetworkFeaturedContent> UserNetworkFeaturedContents { get; set; } = new List<UserNetworkFeaturedContent>();

        public static UserGenericNetworkProfile CreateNewDefault(Guid id, List<UserPage> Pages)
        {
            return new UserGenericNetworkProfile
            {
                Id = id,
                Pages = Pages,
                Name = "Nueva red",
                Description = "Agregar descripción",
                UserSiteId = Pages[0].UserSiteId
            };
        }
    }
}
