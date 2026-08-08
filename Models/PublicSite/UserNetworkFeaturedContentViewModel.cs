using System.ComponentModel.DataAnnotations;
using YourEasyWebsite.Entities;

namespace YourEasyWebsite.Models.PublicSite
{
    public class UserNetworkFeaturedContentViewModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public NetworkTypes NetworkType { get; set; }

        public IFormFile ImageFile { get; set; }

        public string Base64Image { get; set; } = string.Empty;

        [MaxLength(2048)]
        public string ContentUrl { get; set; }

        public Guid UserGenericNetworkProfileId { get; set; }

        public int PageIndex { get; set; }

        public UserNetworkFeaturedContentViewModel(){}

        public UserNetworkFeaturedContentViewModel(UserNetworkFeaturedContent userNetworkFeaturedContent)
        {
            Id = userNetworkFeaturedContent.Id;
            NetworkType = userNetworkFeaturedContent.NetworkType;
            ContentUrl = userNetworkFeaturedContent.ContentUrl;
            UserGenericNetworkProfileId = userNetworkFeaturedContent.UserGenericNetworkProfileId;
            if (userNetworkFeaturedContent.ImageData is not null)
            {
                Base64Image = $"data:{userNetworkFeaturedContent.ImageFileContentType};base64,{Convert.ToBase64String(userNetworkFeaturedContent.ImageData)}";
            }
        }
    }
}
