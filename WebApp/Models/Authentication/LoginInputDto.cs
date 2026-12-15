using System.ComponentModel.DataAnnotations;

namespace WebApp.Models.Authentication
{
    public class LoginInputDto
    {
        [Required(ErrorMessage = "Adres e-mail jest wymagany")]
        [EmailAddress(ErrorMessage = "Nieprawidłowy format adresu e-mail")]
        [StringLength(100, ErrorMessage = "Adres e-mail nie może przekraczać 100 znaków")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Hasło jest wymagane")]
        [DataType(DataType.Password)]
        [Display(Name = "Hasło")]
        public string Password { get; set; }
    }
}
