namespace YourEasyWebsite.Entities
{
    public class UserYoutube : UserExternalApplication
    {
        public string? ChannelId { get; set; }
        
        public string? ChannelName { get; set; }

        public string? Handle { get; set; }

        public string? Description { get; set; }

        public long? Followers { get; set; }

        public ulong? VideosAmount { get; set; }

        public string? PhotoUrl { get; set; }

        public DateTime? LastUpdated { get; set; }

        public static UserYoutube CreateNewDefault(Guid id, List<UserPage> Pages)
        {
            return new UserYoutube
            {
                Id = id,
                Pages = Pages,
                Name = "Mi youtube",
                ChannelName = "Insertar nombre del canal",
                Followers = 0
            };
        }
    }
}
