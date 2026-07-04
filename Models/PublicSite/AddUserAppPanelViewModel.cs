using YourEasyWebsite.Entities;

namespace YourEasyWebsite.Models.PublicSite
{
    public class AddUserAppPanelViewModel
    {
        public string PanelName { get; set; }
        public Guid PageId { get; set; }
        public int PageIndex { get; set; }
        public List<UserExternalApplicationViewModel> AllUserApplications { get; set; }
        public UserApplicationType applicationType { get; set; }
    }
}
