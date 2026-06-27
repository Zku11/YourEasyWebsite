using System.ComponentModel.DataAnnotations;

namespace YourEasyWebsite.Entities
{
    public class UserExternalApplication
    {
        public Guid Id { get; set; }

        public List<UserPage> Pages { get; set; }
    }
}
