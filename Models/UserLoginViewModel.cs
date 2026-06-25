using System.ComponentModel.DataAnnotations;

namespace YourEasyWebsite.Models
{
    public class UserLoginViewModel
    {
        [Required(ErrorMessage = "required.error")]
        [EmailAddress(ErrorMessage = "email.error")]
        public string Email { get; set; }
        [Required(ErrorMessage = "required.error")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Display(Name = "Recuérdame")]
        public bool RememberMe { get; set; }
    }
}
