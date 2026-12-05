namespace YourEasyWebsite.Models.PublicSite
{
    public class UploadFileRequest
    {
        public Guid userComponenetId { get; set; }
        public IFormFile iFormFile { get; set; }
    }
}
