using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using WebApp.Data;
using WebApp.Services.TOTP;

namespace WebApp.Pages.Account
{
    public class VerifyMfaModel : PageModel
    {
        private readonly AppDbContext _db;
        private readonly ITotpService _totpService;

        public VerifyMfaModel(AppDbContext db, ITotpService totpService)
        {
            _db = db;
            _totpService = totpService;
        }

        [BindProperty]
        [Required(ErrorMessage = "Kod z aplikacji Google Authenticator jest wymagany")]
        public string Code { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            var pendingUserId = HttpContext.Session.GetInt32("PendingUserId");
            if (pendingUserId == null)
            {
                ModelState.AddModelError(string.Empty, "Sesja MFA wygasła. Zaloguj się ponownie");
                return RedirectToPage("/Account/Login");
            }
            var user = await _db.Users.FindAsync(pendingUserId);

            if (user == null) return RedirectToPage("/Account/Login");

            if (!string.IsNullOrWhiteSpace(Code) && !string.IsNullOrWhiteSpace(user.TotpSecret))
            {
                if (_totpService.VerifyCode(user.TotpSecret, Code))
                {
                    HttpContext.Session.Remove("PendingUserId");
                    HttpContext.Session.SetInt32("UserId", user.Id);
                    return RedirectToPage("/Index");
                }
            }

            ModelState.AddModelError(string.Empty, "Nieprawidłowy kod TOTP");

            HttpContext.Session.Remove("PendingUserId");
            HttpContext.Session.SetInt32("PendingUserId", pendingUserId.Value);

            return Page();
        }
    }
}
