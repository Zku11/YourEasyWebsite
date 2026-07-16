using YourEasyWebsite.Entities;

namespace YourEasyWebsite.Models.PublicSite
{
    public class UserSiteIndexViewModel
    {
        public UserSiteViewModel UserSite { get; set; }
        public List<UserSiteNavItem> UserSiteNavItems { get; set; }
        public UserPageViewModel? UserPage { get; set; }
        public string UserId { get; set; }
        public List<UserExternalApplicationViewModel> AllUserApplications { get; set; }
        public bool IsEditable { get; set; }
        public List<StylableComponent> Styles { get; set; }
    }
}
