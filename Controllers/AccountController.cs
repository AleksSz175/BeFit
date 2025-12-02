using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace BeFit.Controllers
{
    // Kontroler obsługuje logowanie, rejestrację i wylogowanie
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public AccountController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // ----------------------------------------------------------------
        // LOGOWANIE (Login)
        // ----------------------------------------------------------------

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            // Krok 1: Sprawdź walidację po stronie serwera (na podstawie atrybutów w modelu)
            if (ModelState.IsValid)
            {
                // Krok 2: Próba logowania za pomocą SignInManager
                // false - blokada konta w przypadku nieudanego logowania, true - włącza cookies
                var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    // Sukces: Przekierowanie do adresu, z którego przyszła prośba,
                    // lub do strony głównej (Home/Index) jako domyślnej
                    if (Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
                    else
                    {
                        // Poprawne przekierowanie po zalogowaniu na stronę główną
                        return RedirectToAction("Index", "Home"); 
                    }
                }
                
                if (result.IsLockedOut)
                {
                    ModelState.AddModelError(string.Empty, "Konto jest zablokowane. Skontaktuj się z administratorem.");
                    return View(model);
                }

                // W przypadku innych błędów (np. złe hasło lub e-mail)
                ModelState.AddModelError(string.Empty, "Nieprawidłowa próba logowania. Sprawdź e-mail i hasło.");
            }

            // Jeśli walidacja modelu nie powiodła się, wróć do widoku
            return View(model);
        }
        
        // ----------------------------------------------------------------
        // WYLOGOWANIE (Logout)
        // ----------------------------------------------------------------

        // POST: /Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            // Przekieruj na stronę główną lub stronę logowania
            return RedirectToAction("Index", "Home");
        }
        
        // ----------------------------------------------------------------
        // REJESTRACJA (Register) - (wymaga stworzenia modelu RegisterViewModel)
        // ----------------------------------------------------------------

        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            // Załóżmy, że masz model RegisterViewModel
            return View(); 
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            
            if (ModelState.IsValid)
            {
                var user = new IdentityUser { UserName = model.Email, Email = model.Email, EmailConfirmed = true };
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // Użytkownicy rejestrowani automatycznie otrzymują domyślną rolę 'User'
                    // Dla prostoty, na razie pomijamy automatyczne logowanie
                    // (zgodnie z projektem, każdy zarejestrowany user może tworzyć sesje)
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Home");
                }
                
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            
            return View(model);
        }
    }
}