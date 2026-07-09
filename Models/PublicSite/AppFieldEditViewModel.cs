namespace YourEasyWebsite.Models.PublicSite
{
    public class AppFieldEditViewModel
    {
        public Guid UserComponentId { get; set; }
        public UserComponentType UserComponentType { get; set; }
        public string FieldName { get; set; }
        public string Value { get; set; }
        public string InputStyle { get; set; }
        public bool IsEditable { get; set; }
    }
}
