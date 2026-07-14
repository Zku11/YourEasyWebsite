using Microsoft.AspNetCore.Identity;
using YourEasyWebsite.Models.PublicSite;

namespace YourEasyWebsite.Entities
{
    public enum StylableComponentType { containerBox, formInput, titleText, descriptionText }

    public enum Margins { m0, m1, m2, m3, m4, m5 }

    public enum Corners { r1, r2, r3, r4, r5, pill, circle }

    public enum Shadow { none, small, medium, large }

    public class StylableComponent
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public IdentityUser User { get; set; }
        public UserComponentType UserComponentType { get; set; }
        public StylableComponentType StylableComponentType { get; set; }
        public string Color { get; set; } = "#fff";
        public Margins Margin { get; set; }
        public string? BackGroundImage { get; set; }
    }
}
