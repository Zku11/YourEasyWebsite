using System.ComponentModel.DataAnnotations;
using YourEasyWebsite.Entities;

namespace YourEasyWebsite.Models.PublicSite
{
    public class UserPageHeaderViewModel : UserExternalApplicationViewModel
    {
        [StringLength(200)]
        public string Description { get; set; }

        public string BackgroundImageUrl { get; set; } = string.Empty;

        public UserPageHeaderViewModel() {}

        public UserPageHeaderViewModel(UserPageHeader userPageHeader, bool isEditable, int pageIndex, List<StylableComponent> styles)
            : base(userPageHeader, isEditable, pageIndex, styles)
        {
            Description = userPageHeader.Description;
            BackgroundImageUrl = userPageHeader.BackgroundImageUrl;
        }
    }
}
