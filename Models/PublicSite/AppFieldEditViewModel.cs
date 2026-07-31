using YourEasyWebsite.Entities;

namespace YourEasyWebsite.Models.PublicSite
{
    public class AppFieldEditViewModel
    {
        public Guid UserComponentId { get; set; }
        public UserComponentType UserComponentType { get; set; }
        public string FieldName { get; set; }
        public string Value { get; set; }
        public string Classes { get; set; } = string.Empty;
        public bool IsEditable { get; set; }
        public string CssStyle { get; set; } = string.Empty;
    }

    public class YoutubeVideoEditField
    {
        public Guid UserComponentId { get; set; }
        public UserComponentType UserComponentType { get; set; }
        public string FieldName { get; set; }
        public VideosOrderParam Value { get; set; }
        public string Classes { get; set; } = string.Empty;
        public bool IsEditable { get; set; } = false;
        public string CssStyle { get; set; } = string.Empty;
    }

    /*public class PageHeaderEditViewModel
    {
        public Guid UserComponentId { get; set; }
        public UserComponentType UserComponentType { get; set; }
        public string FieldName { get; set; }
        public byte[] Value { get; set; }
        public string Classes { get; set; } = string.Empty;
        public bool IsEditable { get; set; }
        public string CssStyle { get; set; } = string.Empty;
    }*/
}
