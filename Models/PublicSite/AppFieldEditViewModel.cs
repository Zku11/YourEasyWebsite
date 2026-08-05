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
        public int pageIndex { get; set; }
    }

    public class AppFieldEditViewModelInteger
    {
        public Guid UserComponentId { get; set; }
        public UserComponentType UserComponentType { get; set; }
        public string FieldName { get; set; }
        public int Value { get; set; }
        public string Classes { get; set; } = string.Empty;
        public bool IsEditable { get; set; }
        public string CssStyle { get; set; } = string.Empty;
        public int pageIndex { get; set; }
    }

    public class YoutubeVideoFieldEditViewModel
    {
        public Guid UserComponentId { get; set; }
        public UserComponentType UserComponentType { get; set; }
        public string FieldName { get; set; }
        public VideosOrderParam Value { get; set; }
        public string Classes { get; set; } = string.Empty;
        public bool IsEditable { get; set; } = false;
        public string CssStyle { get; set; } = string.Empty;
        public int pageIndex { get; set; }
    }

    public class UserNetworkFieldEditViewModel
    {
        public Guid UserComponentId { get; set; }
        public UserComponentType UserComponentType { get; set; }
        public string FieldName { get; set; }
        public NetworkTypes Value { get; set; }
        public string Classes { get; set; } = string.Empty;
        public bool IsEditable { get; set; } = false;
        public string CssStyle { get; set; } = string.Empty;
        public int pageIndex { get; set; }
    }
}
