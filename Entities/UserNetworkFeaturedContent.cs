using System.ComponentModel.DataAnnotations;
using YourEasyWebsite.Models.PublicSite;

namespace YourEasyWebsite.Entities
{
    public class UserNetworkFeaturedContent
    {
        public Guid Id { get; set; }

        public NetworkTypes NetworkType { get; set; }

        public UserNetworContentTypes UserNetworContentType { get; set; }

        [MaxLength(2048)]
        public string ContentUrl { get; set; }

        public UserGenericNetworkProfile UserGenericNetworkProfile { get; set; }

        public Guid UserGenericNetworkProfileId { get; set; }

    }
}
