using System.ComponentModel.DataAnnotations;
using YourEasyWebsite.Entities;

namespace YourEasyWebsite.Models.PublicSite
{
    public class UserExternalLinkViewModel : UserExternalApplicationViewModel
    {
        [Required]
        [MaxLength(2048)]
        public string Link { get; set; }

        [StringLength(200)]
        public string? Description { get; set; }

        [MaxLength(2048)]
        public string? ImageLink { get; set; }

        public UserExternalLinkViewModel() { }

        public UserExternalLinkViewModel(UserExternalLink userExternalLink, bool isEditable, int pageIndex, List<StylableComponent> styles)
        {
            Id = userExternalLink.Id;
            Name = userExternalLink.Name;
            this.isEditable = isEditable;
            Link = userExternalLink.Link;
            Description = userExternalLink.Description;
            ImageLink = userExternalLink.ImageLink;
            this.pageIndex = pageIndex;
            this.styles = styles;
        }
    }
}
