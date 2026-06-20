using YourEasyWebsite.Entities;

namespace YourEasyWebsite.Models
{
    public class UserSiteIndexViewModel
    {
        public UserSiteViewModel UserSite { get; set; }
        public List<string> UserPagesNames { get; set; }
        public UserPageViewModel UserPage { get; set; }
    }
}
