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

        public List<YouTubeVideoViewModel>? VideosList { get; set; } = new List<YouTubeVideoViewModel>();

        public VideosOrderParam VideosOrderParam { get; set; }

        private const int dsecriptionLengthLimit = 150;

        public UserYoutubeViewModel() { }

        public UserYoutubeViewModel(UserYoutube userYoutube, bool isEditable, int pageIndex, List<StylableComponent> styles) 
            : base(userYoutube, UserComponentType.userYoutube, "_UserYoutube", isEditable, pageIndex, styles)
        {
            ChannelId = userYoutube.ChannelId;
            ChannelName = userYoutube.ChannelName;
            Followers = userYoutube.Followers;
            PhotoUrl = userYoutube.PhotoUrl;
            Handle = userYoutube.Handle;
            Description = userYoutube.Description;
            VideosAmount = userYoutube.VideosAmount;
            foreach (YouTubeVideo userYoutubeVideo in  userYoutube.YouTubeVideos)
            {
                VideosList.Add(new YouTubeVideoViewModel(userYoutubeVideo));
            }
            VideosOrderParam = userYoutube.VideosOrderParam;
        }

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

        public string ResumeDescription()
        {
            if (Description.Length > dsecriptionLengthLimit)
            {
                return Description.Substring(0, dsecriptionLengthLimit) + "...";
            }
            return Description;
        }
    }
}
