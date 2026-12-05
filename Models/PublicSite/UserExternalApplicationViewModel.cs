using System.ComponentModel.DataAnnotations;
using YourEasyWebsite.Entities;

namespace YourEasyWebsite.Models.PublicSite
{
    public class UserExternalApplicationViewModel
    {
        public Guid Id { get; set; }
        public string partialName { get; set; }
        public bool isEditable = true;
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        public Guid currentPageId { get; set; }
        public int pageIndex { get; set; }
        public List<StylableComponent>? styles { get; set; }
        public UserComponentType applicationType { get; set; }

        public UserExternalApplicationViewModel() { }

        public UserExternalApplicationViewModel(UserExternalApplication userExternalApplication, UserComponentType applicationType, string partialName, bool isEditable, int pageIndex, List<StylableComponent> styles)
        {
            this.applicationType = applicationType;
            Id = userExternalApplication.Id;
            this.partialName = partialName; 
            Name = userExternalApplication.Name;
            this.isEditable = isEditable;
            this.pageIndex = pageIndex;
            this.styles = styles;
        }
    }
}
