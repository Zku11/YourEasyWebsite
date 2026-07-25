using YourEasyWebsite.Entities;

namespace YourEasyWebsite.Models.PublicSite
{
    public class UserYoutubeViewModel : UserExternalApplicationViewModel
    {
        public string? ChannelId { get; set; }

        public string? ChannelName { get; set; }

        public string? Handle { get; set; }

        public string? Description { get; set; }

        public long? Followers { get; set; }

        public ulong? VideosAmount { get; set; }

        public string? PhotoUrl { get; set; }

        public string ChannelUrl => $"https://youtube.com/{Handle}";

        public string FormatFollowers()
        {
            if (Followers >= 1000000000)
                return (Followers / 1000000000) + "B";

            if (Followers >= 1000000)
                return (Followers / 1000000) + "M";

            if (Followers >= 1000)
                return (Followers / 1000) + "k";

            return Followers.ToString();
        }

        public UserYoutubeViewModel() { }

        public UserYoutubeViewModel(UserYoutube userYoutube, bool isEditable, int pageIndex, List<StylableComponent> styles) 
            : base(userYoutube, isEditable, pageIndex, styles)
        {
            ChannelId = userYoutube.ChannelId;
            ChannelName = userYoutube.ChannelName;
            Followers = userYoutube.Followers;
            PhotoUrl = userYoutube.PhotoUrl;
            Handle = userYoutube.Handle;
            Description = userYoutube.Description;
            VideosAmount = userYoutube.VideosAmount;
        }
    }
}
