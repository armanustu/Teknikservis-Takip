using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using YerindeTeknikServis.Models;

namespace YerindeTeknikServis.Areas.Identity.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<LoginModel> _logger;

        public LoginModel(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager, ILogger<LoginModel> logger)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _logger = logger;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public IList<AuthenticationScheme> ExternalLogins { get; set; } = new List<AuthenticationScheme>();

        public string? ReturnUrl { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "Kullanıcı adı gereklidir")]
            [Display(Name = "Kullanıcı Adı")]
            public string UserName { get; set; } = "";

            [Required(ErrorMessage = "Şifre gereklidir")]
            [DataType(DataType.Password)]
            [Display(Name = "Şifre")]
            public string Password { get; set; } = "";

            [Display(Name = "Beni hatırla?")]
            public bool RememberMe { get; set; }
        }

        public async Task OnGetAsync(string? returnUrl = null)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }

            returnUrl ??= Url.Content("~/");

            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            ReturnUrl = returnUrl;
        }
        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            if (ModelState.IsValid)
            {
                // Kullanıcı adı boş kontrolü
                if (string.IsNullOrWhiteSpace(Input.UserName))
                {
                    ModelState.AddModelError(nameof(Input.UserName), "Kullanıcı adı boş olamaz");
                    ViewData["ErrorMessage"] = "Kullanıcı adı boş olamaz";
                    ViewData["KeepForm"] = true;
                    return Page();
                }

                // Şifre boş kontrolü
                if (string.IsNullOrWhiteSpace(Input.Password))
                {
                    ModelState.AddModelError(nameof(Input.Password), "Şifre boş olamaz");
                    ViewData["ErrorMessage"] = "Şifre boş olamaz";
                    ViewData["KeepForm"] = true;
                    return Page();
                }

                var user = await _userManager.FindByNameAsync(Input.UserName);

                if (user == null)
                {
                    // Kullanıcı bulunamadı
                    ModelState.AddModelError(nameof(Input.UserName), "Kullanıcı adı bulunamadı");
                    ModelState.AddModelError(string.Empty, "Geçersiz kullanıcı adı veya şifre");
                    ViewData["ErrorMessage"] = "Kullanıcı adı bulunamadı";
                    ViewData["KeepForm"] = true;
                    return Page();
                }

                var result = await _signInManager.PasswordSignInAsync(Input.UserName, Input.Password, Input.RememberMe, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    _logger.LogInformation("Kullanıcı giriş yaptı: {UserName}", Input.UserName);

                    // Admin kontrolü
                    var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");
                    if (isAdmin)
                    {
                        ViewData["SuccessMessage"] = "Admin olarak giriş yaptınız. Yönlendiriliyorsunuz...";
                        ViewData["RedirectUrl"] = Url.Page("/Account/Register", new { area = "Identity" });
                        ViewData["KeepForm"] = true;
                        return Page();
                    }

                    ViewData["SuccessMessage"] = "Giriş başarılı. Yönlendiriliyorsunuz...";
                    ViewData["RedirectUrl"] = returnUrl;
                    ViewData["KeepForm"] = true;
                    return Page();
                }

                if (result.RequiresTwoFactor)
                {
                    return RedirectToPage("./LoginWith2fa", new { ReturnUrl = returnUrl, RememberMe = Input.RememberMe });
                }

                if (result.IsLockedOut)
                {
                    _logger.LogWarning("Kullanıcı hesabı kilitlendi: {UserName}", Input.UserName);
                    ModelState.AddModelError(string.Empty, "Hesabınız geçici olarak kilitlenmiştir");
                    ViewData["ErrorMessage"] = "Hesabınız geçici olarak kilitlenmiştir";
                    return RedirectToPage("./Lockout");
                }

                // Şifre yanlış
                ModelState.AddModelError(nameof(Input.Password), "Şifre yanlış");
                ModelState.AddModelError(string.Empty, "Geçersiz kullanıcı adı veya şifre");
                ViewData["ErrorMessage"] = "Şifre yanlış";
                ViewData["KeepForm"] = true;
                _logger.LogWarning("Başarısız giriş denemesi: {UserName}", Input.UserName);
            }
            else
            {
                // ModelState geçerli değil
                ViewData["ErrorMessage"] = "Lütfen gerekli alanları doldurun";
                ViewData["KeepForm"] = true;
            }

            // Hata durumunda aynı sayfayı döndür
            return Page();
        }


        //public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        //{
        //    returnUrl ??= Url.Content("~/");

        //    ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

        //    if (ModelState.IsValid)
        //    {
        //        //
        //        // adı boş kontrolü
        //        if (string.IsNullOrWhiteSpace(Input.UserName))
        //        {
        //            ModelState.AddModelError(nameof(Input.UserName), "Kullanıcı adı boş olamaz");
        //            return Page();
        //        }

        //        // Şifre boş kontrolü
        //        if (string.IsNullOrWhiteSpace(Input.Password))
        //        {
        //            ModelState.AddModelError(nameof(Input.Password), "Şifre boş olamaz");
        //            return Page();
        //        }

        //        var user = await _userManager.FindByNameAsync(Input.UserName);

        //        if (user == null)
        //        {
        //            // Kullanıcı bulunamadı
        //            ModelState.AddModelError(nameof(Input.UserName), "Kullanıcı adı bulunamadı");
        //            ModelState.AddModelError(string.Empty, "Geçersiz kullanıcı adı veya şifre");
        //            return Page();
        //        }

        //        var result = await _signInManager.PasswordSignInAsync(Input.UserName, Input.Password, Input.RememberMe, lockoutOnFailure: false);

        //        if (result.Succeeded)
        //        {
        //            _logger.LogInformation("Kullanıcı giriş yaptı: {UserName}", Input.UserName);
        //            TempData["SuccessMessage"] = "Giriş başarılı. Yönlendiriliyorsunuz...";

        //            // Admin kontrolü
        //            var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");
        //            if (isAdmin)
        //            {
        //                return RedirectToPage("/Account/Register", new { area = "Identity" });
        //            }

        //            return LocalRedirect(returnUrl);
        //        }

        //        if (result.RequiresTwoFactor)
        //        {
        //            return RedirectToPage("./LoginWith2fa", new { ReturnUrl = returnUrl, RememberMe = Input.RememberMe });
        //        }

        //        if (result.IsLockedOut)
        //        {
        //            _logger.LogWarning("Kullanıcı hesabı kilitlendi: {UserName}", Input.UserName);
        //            ModelState.AddModelError(string.Empty, "Hesabınız geçici olarak kilitlenmiştir");
        //            return RedirectToPage("./Lockout");
        //        }

        //        // Şifre yanlış
        //        ModelState.AddModelError(nameof(Input.Password), "Şifre yanlış");
        //        ModelState.AddModelError(string.Empty, "Geçersiz kullanıcı adı veya şifre");
        //        _logger.LogWarning("Başarısız giriş denemesi: {UserName}", Input.UserName);
        //    }
        //    else
        //    {
        //        // ModelState geçerli değil - validation hatalarını göster
        //        _logger.LogWarning("ModelState geçerli değil. Validation hataları mevcut.");
        //    }

        //    // Hata durumunda aynı sayfayı döndür
        //    return Page();
        //}
    }
}