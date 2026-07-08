namespace YourEasyWebsite.Models.PublicSite
{
    public class AppFieldEditViewModel
    {
        public Guid UserAppId { get; set; }
        public UserApplicationType userApplicationType { get; set; }
        public string FieldName { get; set; }
        public string Value { get; set; }
        public string InputStyle { get; set; }
    }
}
