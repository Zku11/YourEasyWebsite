using System.ComponentModel.DataAnnotations;
using YourEasyWebsite.Entities;

namespace YourEasyWebsite.Models.PublicSite
{
    public class UserExternalApplicationViewModel
    {
        public Guid Id { get; set; }
        public bool isEditable = true;
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public UserExternalApplicationViewModel ConvertFrom(UserExternalApplication userExternalApplication)
        {
            if (userExternalApplication is UserExternalLink)
            {
                var externalLinkApp = (UserExternalLink)userExternalApplication;
                return new UserExternalLinkViewModel()
                {
                    Id = userExternalApplication.Id,
                    Name = userExternalApplication.Name,
                    Link = externalLinkApp.Link,
                    Description = externalLinkApp.Description,
                    ImageLink = externalLinkApp.ImageLink
                };
            }
            else if(userExternalApplication is UserSeparator)
            {
                var userSeparator = (UserSeparator)userExternalApplication;
                return new UserSeparatorViewModel()
                {
                    Id = userExternalApplication.Id,
                    Name = userExternalApplication.Name,
                    Description = userSeparator.Description
                };
            }
            else
            {
                return null;
            }
        }
    }
}
