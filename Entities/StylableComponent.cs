using Microsoft.AspNetCore.Identity;
using YourEasyWebsite.Models.PublicSite;

namespace YourEasyWebsite.Entities
{
    public enum StylableComponentType { containerBox, formInput, titleText, descriptionText }

    public enum ComponentShape {underlined, filled}

    public enum Margins { m0, m1, m2, m3, m4, m5 }

    public enum Corners { r0, r1, r2, r3, r4, r5, pill, circle }

    public enum Shadow { none, small, medium, large }

    public class StylableComponent
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public IdentityUser User { get; set; }
        public UserComponentType UserComponentType { get; set; }
        public StylableComponentType StylableComponentType { get; set; }
        public ComponentShape ComponentShape { get; set; }
        public string Color { get; set; } = "#fff";
        public Margins Margin { get; set; }
        public string? BackGroundImage { get; set; }
        public Corners BoxCorners { get; set; }

        public string BoxCornersToString()
        {
            switch (BoxCorners)
            {
                case Corners.r0:
                    return "rounded-0";
                case Corners.r1:
                    return "rounded-1";
                case Corners.r2:
                    return "rounded-2";
                case Corners.r3:
                    return "rounded-3";
                case Corners.r4:
                    return "rounded-4";
                case Corners.r5:
                    return "rounded-5";
                case Corners.pill:
                    return "rounded-pill";
                case Corners.circle:
                    return "rounded-circle";
                default:
                    return "rounded-0";
            }
        }

        public string MarginToString()
        {
            switch (Margin)
            {
                case Margins.m0:
                    return "0";
                case Margins.m1:
                    return "0.5em";
                case Margins.m2:
                    return "1em";
                case Margins.m3:
                    return "1.5em";
                case Margins.m4:
                    return "2em";
                case Margins.m5:
                    return "2.5em";
                default:
                    return "0";
            }
        }
    }
}
