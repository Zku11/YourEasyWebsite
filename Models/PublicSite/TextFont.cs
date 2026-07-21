namespace YourEasyWebsite.Models.PublicSite
{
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
