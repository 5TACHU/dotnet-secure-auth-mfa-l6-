using System.ComponentModel.DataAnnotations;

namespace WebApp.Models.Authentication
{
    public class RegisterInputDto
    {
        [Required(ErrorMessage = "Adres e-mail jest wymagany")]
        [EmailAddress(ErrorMessage = "Nieprawidłowy format adresu e-mail")]
        [StringLength(100, ErrorMessage = "Adres e-mail nie może przekraczać 100 znaków")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;


        [Required(ErrorMessage = "Hasło jest wymagane")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Hasło musi mieć od 8 do 100 znaków")]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).+$",
            ErrorMessage = "Hasło musi zawierać co najmniej jedną wielką literę, jedną cyfrę i jeden znak specjalny")]
        [DataType(DataType.Password)]
        [Display(Name = "Hasło")]
        public string Password { get; set; } = string.Empty;


        [Required(ErrorMessage = "Potwierdzenie hasła jest wymagane")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Potwierdzenie hasła musi mieć od 8 do 100 znaków")]
        [Compare("Password", ErrorMessage = "Hasła nie są identyczne")]
        [DataType(DataType.Password)]
        [Display(Name = "Potwierdź Hasło")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
