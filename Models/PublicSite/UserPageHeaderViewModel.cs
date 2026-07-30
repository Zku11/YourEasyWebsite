using System.ComponentModel.DataAnnotations;
using YourEasyWebsite.Entities;

namespace YourEasyWebsite.Models.PublicSite
{
    public class UserPageHeaderViewModel : UserExternalApplicationViewModel
    {
        [StringLength(200)]
        public string Description { get; set; }

        public IFormFile BackgroundImageFile { get; set; }

        public string Base64Image { get; set; }

        public UserPageHeaderViewModel() {}

        public UserPageHeaderViewModel(UserPageHeader userPageHeader, bool isEditable, int pageIndex, string base64Image, List<StylableComponent> styles)
            : base(userPageHeader, isEditable, pageIndex, styles)
        {
            Description = userPageHeader.Description;
            Base64Image = base64Image;
        }
    }
}
