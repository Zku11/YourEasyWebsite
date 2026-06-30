using YourEasyWebsite.Entities;

namespace YourEasyWebsite.Models.PublicSite
{
    public class UserSiteIndexViewModel
    {
        public UserSiteViewModel UserSite { get; set; }
        public List<UserSiteNavItem> UserSiteNavItems { get; set; }
        public UserPageViewModel? UserPage { get; set; }
    }

    public class UserSiteNavItem()
    {
        public string Name { get; set; }
        public bool Selected { get; set; }
    }
}
