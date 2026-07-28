using YourEasyWebsite.Entities;

namespace YourEasyWebsite.Models.PublicSite
{
    public class YouTubeVideoViewModel
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Channel { get; set; }
        public string ThumbnailUrl { get; set; }
        private const int lengthLimit = 30;

        public YouTubeVideoViewModel() { }

        public YouTubeVideoViewModel(YouTubeVideo youTubeVideo)
        {
            Id = youTubeVideo.Id;
            Title = youTubeVideo.Title;
            Channel = youTubeVideo.Channel;
            ThumbnailUrl = youTubeVideo.ThumbnailUrl;
        }

        public string ResumeTitle()
        {
            if(Title.Length > lengthLimit)
            {
                return Title.Substring(0, lengthLimit) + "...";
            }
            return Title;
        }
    }
}
