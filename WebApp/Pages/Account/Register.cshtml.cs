using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp.Data;
using WebApp.Models;
using WebApp.Models.Authentication;
using WebApp.Services.Authentication;

namespace WebApp.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly AppDbContext _db;
        private readonly IPasswordHasher _passwordHasher;

        public RegisterModel(AppDbContext db, IPasswordHasher passwordHasher)
        {
            _db = db;
            _passwordHasher = passwordHasher;
        }

        [BindProperty]
        public RegisterInputDto Input { get; set; } = new();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            bool emailExists = _db.Users.Any(u => u.Email == Input.Email);
            if (emailExists)
            {
                ModelState.AddModelError(string.Empty, "Użytkownik o tym adresie email już istnieje");
                return Page();
            }

            var user = new User
            {
                Email = Input.Email,
                PasswordHash = _passwordHasher.Hash(Input.Password), // Zapisanie hasha obliczonego na podstawie hasła
                MfaEnabled = false, // MFA domyślnie wyłączone
                TotpSecret = null // Bez MFA nie ma sekretu TOTP
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return RedirectToPage("/Account/Login");
        }
    }
}
