using YourEasyWebsite.Entities;

namespace YourEasyWebsite.Models.PublicSite
{
    public class ChangeStyleFormViewModel
    {
        public StylableComponent StylableComponent { get; set; }
        public int PageIndex { get; set; }
        public bool SetComponentShape { get; set; }
        public bool SetColor { get; set; }
        public bool SetMargin { get; set; }
        public bool SetImage { get; set; }
        public bool SetBoxCorners { get; set; }
        public bool SetTextFont { get; set; }
    }
}
