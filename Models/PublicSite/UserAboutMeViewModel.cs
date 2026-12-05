using System.ComponentModel.DataAnnotations;
using YourEasyWebsite.Entities;

namespace YourEasyWebsite.Models.PublicSite
{
    public class UserAboutMeViewModel : UserExternalApplicationViewModel
    {
        [StringLength(200)] public string? Description { get; set; }
        public IFormFile ProfileImageFile { get; set; }
        public string Base64Image { get; set; }

        public UserAboutMeViewModel() {}

        public UserAboutMeViewModel(UserAboutMe userAboutMe, bool isEditable, int pageIndex, List<StylableComponent> styles)
            : base(userAboutMe, UserComponentType.userAboutMe, "_AboutMe", isEditable, pageIndex, styles)
        {
            Description = userAboutMe.Description;
            string base64;
            if (userAboutMe.ProfileImageData != null)
            {
                base64 = $"data:{userAboutMe.ImageFileContentType};base64,{Convert.ToBase64String(userAboutMe.ProfileImageData)}";
            }
            else
            {
                base64 = "";
            }
            Base64Image = base64;
        }
    }
}
