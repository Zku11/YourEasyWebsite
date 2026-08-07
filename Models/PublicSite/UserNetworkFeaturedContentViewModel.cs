using System.ComponentModel.DataAnnotations;
using YourEasyWebsite.Entities;

namespace YourEasyWebsite.Models.PublicSite
{
    public class UserNetworkFeaturedContentViewModel
    {
        public Guid Id { get; set; }

        public NetworkTypes NetworkType { get; set; }

        public UserNetworContentTypes UserNetworContentType { get; set; }

        [MaxLength(2048)]
        public string ContentUrl { get; set; }

        public Guid UserGenericNetworkProfileId { get; set; }

        public int PageIndex { get; set; }

        public UserNetworkFeaturedContentViewModel(){}

        public UserNetworkFeaturedContentViewModel(UserNetworkFeaturedContent userNetworkFeaturedContent)
        {
            Id = userNetworkFeaturedContent.Id;
            NetworkType = userNetworkFeaturedContent.NetworkType;
            UserNetworContentType = userNetworkFeaturedContent.UserNetworContentType;
            ContentUrl = userNetworkFeaturedContent.ContentUrl;
            UserGenericNetworkProfileId = userNetworkFeaturedContent.UserGenericNetworkProfileId;
        }
    }
}
