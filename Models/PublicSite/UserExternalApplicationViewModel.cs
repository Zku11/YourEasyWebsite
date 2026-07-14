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
        public Guid currentPageId { get; set; }
        public int pageIndex { get; set; }
        public List<StylableComponent>? styles { get; set; }

        public UserExternalApplicationViewModel() { }

        public UserExternalApplicationViewModel(UserExternalApplication userExternalApplication, bool isEditable, int pageIndex, List<StylableComponent> styles)
        {
            Id = userExternalApplication.Id;
            Name = userExternalApplication.Name;
            this.isEditable = isEditable;
            this.pageIndex = pageIndex;
            this.styles = styles;
        }
    }
}
