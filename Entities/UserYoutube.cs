namespace YourEasyWebsite.Entities
{
    public class UserYoutube : UserExternalApplication
    {
        public string ChannelId { get; set; }
        
        public string ChannelName { get; set; }

        public int Followers { get; set; }
    

        public static UserYoutube CreateNewDefault(Guid id, List<UserPage> Pages)
        {
            return new UserYoutube
            {
                Id = id,
                Pages = Pages,
                Name = "Mi youtube",
                ChannelId = "Insertar id canal",
                ChannelName = "Insertar nombre del canal",
                Followers = 0
            };
        }
    }
}
