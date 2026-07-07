namespace YourEasyWebsite.Models
{
    public enum ServiceStatus { Success, Error }

    public class GenericServiceResponse<T>
    {
        public ServiceStatus Status { get; set; }
        public string? Message { get; set; }
        public T? Data;
    }
}
