using System.ComponentModel.DataAnnotations;
using YourEasyWebsite.Entities;

namespace YourEasyWebsite.Models.PublicSite
{
    public class UserGenericNetworkProfileViewModel : UserExternalApplicationViewModel
    {
        public NetworkTypes NetworkType { get; set; }

        [MaxLength(2048)]
        public string ProfileLink { get; set; }

        public int Followers { get; set; }

        public int Following { get; set; }

        public int Publications { get; set; }

        public int Likes { get; set; }

        public string PublicUserName { get; set; }

        public string Description { get; set; }

        public List<UserNetworkFeaturedContentViewModel> UserNetworkFeaturedContentsVM { get; set; } = new List<UserNetworkFeaturedContentViewModel>();

        public UserGenericNetworkProfileViewModel() { }

        public UserGenericNetworkProfileViewModel(UserGenericNetworkProfile userGenericNetworkProfile , bool isEditable, int pageIndex, List<StylableComponent> styles)
            : base(userGenericNetworkProfile, UserComponentType.userNetwork, "_UserGenericNetwork", isEditable, pageIndex, styles)
        {
            NetworkType = userGenericNetworkProfile.NetworkType;
            Followers = userGenericNetworkProfile.Followers;
            Following = userGenericNetworkProfile.Following;
            Publications = userGenericNetworkProfile.Publications;
            PublicUserName = userGenericNetworkProfile.PublicUserName;
            Description = userGenericNetworkProfile.Description;
            ProfileLink = userGenericNetworkProfile.ProfileLink;
            foreach (var userContent in userGenericNetworkProfile.UserNetworkFeaturedContents)
            {
                UserNetworkFeaturedContentsVM.Add(new UserNetworkFeaturedContentViewModel(userContent));
            }
        }
    }
}
