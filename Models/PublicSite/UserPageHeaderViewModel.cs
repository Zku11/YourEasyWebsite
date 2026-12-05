using System.ComponentModel.DataAnnotations;
using YourEasyWebsite.Entities;

namespace YourEasyWebsite.Models.PublicSite
{
    public class UserPageHeaderViewModel : UserExternalApplicationViewModel
    {
        [StringLength(200)] public string Description { get; set; }
        public IFormFile BackgroundImageFile { get; set; }
        public string Base64Image { get; set; }

        public UserPageHeaderViewModel() {}

        public UserPageHeaderViewModel(UserPageHeader userPageHeader, bool isEditable, int pageIndex, List<StylableComponent> styles)
            : base(userPageHeader, UserComponentType.pageHeader, "_UserPageHeader", isEditable, pageIndex, styles)
        {
            Description = userPageHeader.Description;
            string base64;
            if(userPageHeader.BackgroundImageData != null)
            {
                base64 = $"data:{userPageHeader.ImageFileContentType};base64,{Convert.ToBase64String(userPageHeader.BackgroundImageData)}";
            }
            else
            {
                base64 = "";
            }
            Base64Image = base64;
        }
    }
}
