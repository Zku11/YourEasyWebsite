using System.ComponentModel.DataAnnotations;
using YourEasyWebsite.Entities;

namespace YourEasyWebsite.Models.PublicSite
{
    public class UserSeparatorViewModel : UserExternalApplicationViewModel
    {
        [StringLength(200)]
        public string? Description { get; set; }

        public UserSeparatorViewModel() { }

        public UserSeparatorViewModel(UserSeparator userSeparator, bool isEditable, int pageIndex, List<StylableComponent> styles)
        {
            Id = userSeparator.Id;
            Name = userSeparator.Name;
            this.isEditable = isEditable;
            Description = userSeparator.Description;
            this.pageIndex = pageIndex;
            this.styles = styles;
        }
    }
}
