namespace YourEasyWebsite.Models.PublicSite
{
    public class AppFieldEdit
    {
        public Guid UserComponentId { get; set; }
        public UserComponentType UserComponentType { get; set; }
        public string FieldName { get; set; }
        public Object Value { get; set; }
        public string Classes { get; set; } = string.Empty;
        public bool IsEditable { get; set; }
        public string CssStyle { get; set; } = string.Empty;

        public AppFieldEdit(AppFieldEditViewModel appFieldEditView)
        {
            UserComponentId = appFieldEditView.UserComponentId;
            UserComponentType = appFieldEditView.UserComponentType;
            FieldName = appFieldEditView.FieldName;
            Value = appFieldEditView.Value;
            Classes = appFieldEditView.Classes;
            IsEditable = appFieldEditView.IsEditable;
            CssStyle = appFieldEditView.CssStyle;
        }

        public AppFieldEdit(YoutubeVideoFieldEditViewModel youtubeVideoEditField)
        {
            UserComponentId = youtubeVideoEditField.UserComponentId;
            UserComponentType = youtubeVideoEditField.UserComponentType;
            FieldName = youtubeVideoEditField.FieldName;
            Value = youtubeVideoEditField.Value;
            Classes = youtubeVideoEditField.Classes;
            IsEditable = youtubeVideoEditField.IsEditable;
            CssStyle = youtubeVideoEditField.CssStyle;
        }
    }
}
