namespace YourEasyWebsite.Entities
{
    public class YouTubeVideo
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Channel { get; set; }
        public string ThumbnailUrl { get; set; }
        public Guid UserYoutubeId { get; set; }
        public UserYoutube UserYoutube { get; set; }
    }
}
