using YourEasyWebsite.Entities;

namespace YourEasyWebsite.Models.PublicSite
{
    public class UserYoutubeViewModel : UserExternalApplicationViewModel
    {
        public string ChannelId { get; set; }

        public string ChannelName { get; set; }

        public int Followers { get; set; }

        public UserYoutubeViewModel() { }

        public UserYoutubeViewModel(UserYoutube userYoutube, bool isEditable, int pageIndex, List<StylableComponent> styles) 
            : base(userYoutube, isEditable, pageIndex, styles)
        {
            ChannelId = userYoutube.ChannelId;
            ChannelName = userYoutube.ChannelName;
            Followers = userYoutube.Followers;
        }
    }
}
