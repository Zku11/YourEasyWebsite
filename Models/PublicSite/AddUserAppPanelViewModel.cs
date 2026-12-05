using YourEasyWebsite.Entities;

namespace YourEasyWebsite.Models.PublicSite
{
    public class AddUserAppPanelViewModel
    {
        public string PanelName { get; set; }
        public Guid PageId { get; set; }
        public int PageIndex { get; set; }
        public IEnumerable<UserExternalApplicationViewModel> UserApplications { get; set; }
        public UserComponentType applicationType { get; set; }
    }
}
