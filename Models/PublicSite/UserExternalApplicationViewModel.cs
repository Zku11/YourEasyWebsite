using System.ComponentModel.DataAnnotations;
using YourEasyWebsite.Entities;

namespace YourEasyWebsite.Models.PublicSite
{
    public class UserExternalApplicationViewModel
    {
        public Guid Id { get; set; }

        public bool isEditable = true;
    }
}
