using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using WebApp.Data;
using WebApp.Services.TOTP;
using QRCoder;

namespace WebApp.Pages.Account
{
    public class EnableMfaModel : PageModel
    {
        private readonly AppDbContext _db;
        private readonly ITotpService _totpService; // Prywatna właściwość tylko do odczytu _totpService

        public EnableMfaModel(AppDbContext db, ITotpService totpService) // Wstrzyknięcie zależności totpService
        {
            _db = db;
            _totpService = totpService;
        }

        [BindProperty]
        [Required(ErrorMessage = "Kod z aplikacji Google Authenticator jest wymagany")]
        public string Code { get; set; }

        public string QrUri { get; set; }
        public string Secret { get; set; }

        public string QrImageBase64 { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToPage("/Account/Login");

            var user = await _db.Users.FindAsync(userId.Value);
            if (user == null) return RedirectToPage("/Account/Login");

            if (!string.IsNullOrEmpty(user.TotpSecret))
            {
                Secret = user.TotpSecret; // Pobranie sekretu TOTP i zapisanie go do właściwości Secret
            }
            else
            {
                Secret = _totpService.GenerateSecret(); // Wygenerowanie nowego sekretu TOTP
                user.TotpSecret = Secret; // Przypisanie sekretu TOTP użytkownikowi
                await _db.SaveChangesAsync(); // Zapisanie zmian w bazie danych
            }

            // Wygenerowanie QrUri dla sekretu TOTP użytkownika, jego adresu e-mail oraz aplikacji o nazwie "WebApp" i przypisanie wyniku do właściwości QrUri:
            QrUri = _totpService.GenerateQrUri(Secret, user.Email, "WebApp");
            QrImageBase64 = GenerateQrPngBase64(QrUri);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToPage("/Account/Login");

            var user = await _db.Users.FindAsync(userId.Value);
            if (user == null) return RedirectToPage("/Account/Login");

            if (!string.IsNullOrEmpty(user.TotpSecret) && _totpService.VerifyCode(user.TotpSecret, Code)) // Zweryfikowanie kodu w oparciu o sekret TOTP użytkownika
            {
                user.MfaEnabled = true; // Ustawienie statusu MFA na aktywny
                await _db.SaveChangesAsync(); // Zapisanie zmiany w bazie danych
                return RedirectToPage("/Index");
            }

            ModelState.AddModelError(string.Empty, "Nieprawidłowy kod");
            return await OnGetAsync();
        }

        private static string GenerateQrPngBase64(string uri)
        {
            using var generator = new QRCodeGenerator();
            using var data = generator.CreateQrCode(uri, QRCodeGenerator.ECCLevel.Q);
            using var png = new PngByteQRCode(data);
            return Convert.ToBase64String(png.GetGraphic(6));

        }
    }
}
