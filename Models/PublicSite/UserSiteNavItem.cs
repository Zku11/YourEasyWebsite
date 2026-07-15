using YourEasyWebsite.Entities;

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
        public List<StylableComponent> Styles { get; set; }

        public UserSiteNavItem() { }

        public UserSiteNavItem(UserPage userPage, string userId, bool selected, bool isEditable, List<StylableComponent> styles)
        {
            Name = userPage.Name;
            Selected = selected;
            Order = userPage.Order;
            UserId = userId;
            PageId = userPage.Id;
            IsEditable = isEditable;
            Styles = styles;
        }
    }
}
