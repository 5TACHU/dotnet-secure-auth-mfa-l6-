using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Models;
using WebApp.Models.Authentication;
using WebApp.Services.Authentication;

namespace WebApp.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly AppDbContext _db;
        private readonly IPasswordHasher _passwordHasher;

        public LoginModel(AppDbContext db, IPasswordHasher passwordHasher)
        {
            _db = db;
            _passwordHasher = passwordHasher;
        }


        private const int MaxFailedAttempts = 5;
        private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(5);


        [BindProperty]
        public LoginInputDto Input { get; set; } = new();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == Input.Email);

            if (user is not null && user.LockoutEnd > DateTime.UtcNow)
            {
                ModelState.AddModelError(string.Empty, "Konto jest tymczasowo zablokowane. Spróbuj ponownie za kilka minut");
                return Page();
            }

            if (user == null || !_passwordHasher.Verify(Input.Password, user.PasswordHash)) // Zweryfikowanie poprawności hasła przy użyciu serwisu haszującego
            {
                if (user is not null)
                    await RegisterFailedAttemptAsync(user);
                ModelState.AddModelError(string.Empty, "Nieprawidłowy email lub hasło");
                return Page();
            }

            await ResetLockoutAsync(user);

            if (user.MfaEnabled)
            {
                HttpContext.Session.SetInt32("PendingUserId", user.Id);
                return RedirectToPage("/Account/VerifyMfa");
            }

            HttpContext.Session.SetInt32("UserId", user.Id);

            return RedirectToPage("/Index");
        }

        private async Task RegisterFailedAttemptAsync(User user)
        {
            user.FailedLoginAttempts++;
            if (user.FailedLoginAttempts >= MaxFailedAttempts)
            {
                user.LockoutEnd = DateTime.UtcNow.Add(LockoutDuration);
                user.FailedLoginAttempts = 0;
            }
            await _db.SaveChangesAsync();
        }

        private async Task ResetLockoutAsync(User user)
        {
            if (user.FailedLoginAttempts == 0 && user.LockoutEnd is null)
                return;

            user.FailedLoginAttempts = 0;
            user.LockoutEnd = null;
            await _db.SaveChangesAsync();
        }
    }
}
