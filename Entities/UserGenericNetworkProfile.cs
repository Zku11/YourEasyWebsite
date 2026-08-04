using System.ComponentModel.DataAnnotations;
using YourEasyWebsite.Models.PublicSite;

namespace YourEasyWebsite.Entities
{
    public class UserGenericNetworkProfile : UserExternalApplication
    {
        public NetworkTypes NetworkType { get; set; }

        [MaxLength(2048)]
        public string ProfileLink { get; set; }

        public int Followers { get; set; }

        public int Following { get; set; }

        public int Publications { get; set; }

        public string PublicUserName { get; set; }

        public string Description { get; set; }

        public List<UserNetworkFeaturedContent> UserNetworkFeaturedContents { get; set; } 
    }
}
