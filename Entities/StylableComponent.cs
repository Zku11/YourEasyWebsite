using Microsoft.AspNetCore.Identity;
using YourEasyWebsite.Models.PublicSite;

namespace YourEasyWebsite.Entities
{
    public enum StylableComponentType { containerBox, formInput, titleText, descriptionText }

    public enum ComponentShape {lines, filled, shadow}

    public enum Margins { m0, m1, m2, m3, m4, m5 }

    public enum Corners { r0, r1, r2, r3, r4, r5, pill, circle }

    public enum Shadow { none, small, medium, large }

    public enum FontNames {Roboto, Jersey1OCharted, PlaywriteNewZealandGuides, Courgette, BitcountSingle, Righteous }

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
        public FontNames FontName { get; set; }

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

        public TextFont GetTextFont()
        {
            switch (FontName)
            {
                case FontNames.Roboto:
                    return new TextFont("Roboto", "https://fonts.googleapis.com/css2?family=Archivo+Black&family=Edu+VIC+WA+NT+Hand:wght@400..700&family=Google+Sans:ital,opsz,wght@0,17..18,400..700;1,17..18,400..700&family=Inter:ital,opsz,wght@0,14..32,100..900;1,14..32,100..900&family=Jersey+10+Charted&family=Mona+Sans:ital,wght@0,200..900;1,200..900&family=Noto+Sans:ital,wght@0,100..900;1,100..900&family=Playwrite+NZ+Guides&family=Plus+Jakarta+Sans:ital,wght@0,200..800;1,200..800&family=Roboto+Mono:ital,wght@0,100..700;1,100..700&family=Roboto:ital,wght@0,100..900;1,100..900&display=swap");
                case FontNames.Jersey1OCharted:
                    return new TextFont("Jersey 10 Charted", "https://fonts.googleapis.com/css2?family=Archivo+Black&family=Edu+VIC+WA+NT+Hand:wght@400..700&family=Google+Sans:ital,opsz,wght@0,17..18,400..700;1,17..18,400..700&family=Inter:ital,opsz,wght@0,14..32,100..900;1,14..32,100..900&family=Jersey+10+Charted&family=Mona+Sans:ital,wght@0,200..900;1,200..900&family=Noto+Sans:ital,wght@0,100..900;1,100..900&family=Playwrite+NZ+Guides&family=Plus+Jakarta+Sans:ital,wght@0,200..800;1,200..800&family=Roboto+Mono:ital,wght@0,100..700;1,100..700&family=Roboto:ital,wght@0,100..900;1,100..900&display=swap");
                case FontNames.PlaywriteNewZealandGuides:
                    return new TextFont("Edu VIC WA NT Hand", "https://fonts.googleapis.com/css2?family=Archivo+Black&family=Edu+VIC+WA+NT+Hand:wght@400..700&family=Google+Sans:ital,opsz,wght@0,17..18,400..700;1,17..18,400..700&family=Inter:ital,opsz,wght@0,14..32,100..900;1,14..32,100..900&family=Jersey+10+Charted&family=Mona+Sans:ital,wght@0,200..900;1,200..900&family=Noto+Sans:ital,wght@0,100..900;1,100..900&family=Playwrite+NZ+Guides&family=Plus+Jakarta+Sans:ital,wght@0,200..800;1,200..800&family=Roboto+Mono:ital,wght@0,100..700;1,100..700&family=Roboto:ital,wght@0,100..900;1,100..900&display=swap");
                case FontNames.Courgette:
                    return new TextFont("Courgette", "https://fonts.googleapis.com/css2?family=Archivo+Black&family=Courgette&family=Edu+VIC+WA+NT+Hand:wght@400..700&family=Google+Sans:ital,opsz,wght@0,17..18,400..700;1,17..18,400..700&family=Inter:ital,opsz,wght@0,14..32,100..900;1,14..32,100..900&family=Jersey+10+Charted&family=Mona+Sans:ital,wght@0,200..900;1,200..900&family=Noto+Sans:ital,wght@0,100..900;1,100..900&family=Playwrite+NZ+Guides&family=Plus+Jakarta+Sans:ital,wght@0,200..800;1,200..800&family=Roboto+Mono:ital,wght@0,100..700;1,100..700&family=Roboto:ital,wght@0,100..900;1,100..900&display=swap");
                case FontNames.BitcountSingle:
                    return new TextFont("Bitcount Single", "https://fonts.googleapis.com/css2?family=Archivo+Black&family=Bitcount+Single:wght@100..900&family=Courgette&family=Doto:wght@100..900&family=Edu+VIC+WA+NT+Hand:wght@400..700&family=Google+Sans:ital,opsz,wght@0,17..18,400..700;1,17..18,400..700&family=Inter:ital,opsz,wght@0,14..32,100..900;1,14..32,100..900&family=Jersey+10+Charted&family=Mona+Sans:ital,wght@0,200..900;1,200..900&family=Noto+Sans:ital,wght@0,100..900;1,100..900&family=Playwrite+NZ+Guides&family=Plus+Jakarta+Sans:ital,wght@0,200..800;1,200..800&family=Roboto+Mono:ital,wght@0,100..700;1,100..700&family=Roboto:ital,wght@0,100..900;1,100..900&display=swap");
                case FontNames.Righteous:
                    return new TextFont ("Righteous", "https://fonts.googleapis.com/css2?family=Archivo+Black&family=Bitcount+Single:wght@100..900&family=Courgette&family=Doto:wght@100..900&family=Edu+VIC+WA+NT+Hand:wght@400..700&family=Google+Sans:ital,opsz,wght@0,17..18,400..700;1,17..18,400..700&family=Inter:ital,opsz,wght@0,14..32,100..900;1,14..32,100..900&family=Jersey+10+Charted&family=Mona+Sans:ital,wght@0,200..900;1,200..900&family=Noto+Sans:ital,wght@0,100..900;1,100..900&family=Playwrite+NZ+Guides&family=Plus+Jakarta+Sans:ital,wght@0,200..800;1,200..800&family=Righteous&family=Roboto+Mono:ital,wght@0,100..700;1,100..700&family=Roboto:ital,wght@0,100..900;1,100..900&display=swap");
                default:
                    return new TextFont("Jersey 10 Charted", "https://fonts.googleapis.com/css2?family=Archivo+Black&family=Edu+VIC+WA+NT+Hand:wght@400..700&family=Google+Sans:ital,opsz,wght@0,17..18,400..700;1,17..18,400..700&family=Inter:ital,opsz,wght@0,14..32,100..900;1,14..32,100..900&family=Jersey+10+Charted&family=Mona+Sans:ital,wght@0,200..900;1,200..900&family=Noto+Sans:ital,wght@0,100..900;1,100..900&family=Playwrite+NZ+Guides&family=Plus+Jakarta+Sans:ital,wght@0,200..800;1,200..800&family=Roboto+Mono:ital,wght@0,100..700;1,100..700&family=Roboto:ital,wght@0,100..900;1,100..900&display=swap");
            }
        }
    }

    public class TextFont
    {
        public string DisplayName { get; set; }
        public string GoogleFontsUrl { get; set; }

        public TextFont(string displayName, string googleFontsUrl)
        {
            DisplayName = displayName;
            GoogleFontsUrl = googleFontsUrl;
        }
    }
}
