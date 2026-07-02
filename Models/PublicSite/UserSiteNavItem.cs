namespace YourEasyWebsite.Models.PublicSite
{
    public class UserSiteNavItem
    {
        public string Name { get; set; }
        public bool Selected { get; set; }
        public int Order { get; set; }
        public string UserId { get; set; }
        public bool IsEditable { get; set; }
        public Guid PageId { get; set; }
    }
}
