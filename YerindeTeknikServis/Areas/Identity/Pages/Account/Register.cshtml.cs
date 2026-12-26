using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using YerindeTeknikServis.Data;
using YerindeTeknikServis.Models;

namespace YerindeTeknikServis.Areas.Identity.Pages.Account
{

    [Authorize(Roles = "Admin")]
    public class RegisterModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<RegisterModel> _logger;

        public RegisterModel(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<IdentityRole> roleManager,
            ApplicationDbContext context,
            ILogger<RegisterModel> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _context = context;
            _logger = logger;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public string? ReturnUrl { get; set; }
        public List<ApplicationUser> Users { get; set; } = new();
        public List<string> Roles { get; set; } = new();//AspNetRoles tablosunda roleri çekmek için yazdık.Aşağıda Role olarak tanımldaık oda ayrı karıştırma

        //Tüm bu propertyler AspNetUser tablosuna veri eklemek için kullanılır
        public class InputModel
        {
            [Required(ErrorMessage = "Ad gereklidir")]
            [Display(Name = "Ad")]
            [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir")]
            public string Name { get; set; } = "";

            [Required(ErrorMessage = "Soyad gereklidir")]
            [Display(Name = "Soyad")]
            [StringLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir")]
            public string SurName { get; set; } = "";

            [Required(ErrorMessage = "Kullanıcı adı gereklidir")]
            [Display(Name = "Kullanıcı Adı")]
            [StringLength(30, ErrorMessage = "Kullanıcı adı en fazla 30 karakter olabilir", MinimumLength = 3)]
            public string UserName { get; set; } = "";

            [Required(ErrorMessage = "E-posta gereklidir")]
            [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz")]
            [Display(Name = "E-posta")]
            public string Email { get; set; } = "";

            [Required(ErrorMessage = "Şifre gereklidir")]
            [StringLength(100, ErrorMessage = "{0} en az {2} ve en fazla {1} karakter olmalıdır.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "Şifre")]
            public string Password { get; set; } = "";

            [DataType(DataType.Password)]
            [Display(Name = "Şifre Tekrarı")]
            [Compare("Password", ErrorMessage = "Şifre ve şifre tekrarı uyuşmuyor.")]
            public string ConfirmPassword { get; set; } = "";

            [Required(ErrorMessage = "Rol seçimi gereklidir")]
            [Display(Name = "Rol")]
            public string Role { get; set; } = "";
        }


        public async Task OnGetAsync(string? returnUrl = null)
        {
            ReturnUrl = returnUrl;
            await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            //context.user bilgisi AspNetUSer tablosundan gelir
            //roleManager.Roles AspNetRolesden gelir bilgiler role bilgilerini seçerim sonra rol olarakkayıt ederim
            Users = await _context.Users.OrderBy(u => u.UserName).ToListAsync();
            Roles = await _roleManager.Roles.Select(r => r.Name!).OrderBy(r => r).ToListAsync();
        }

        // Kullanıcı ekleme (AJAX)
       
        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            try
            {
                // AJAX isteği kontrolü
                bool isAjaxRequest = Request.Headers["X-Requested-With"] == "XMLHttpRequest" ||
                                   Request.ContentType?.Contains("multipart/form-data") == true;

                returnUrl ??= Url.Content("~/");

                if (ModelState.IsValid)
                {
                    // Kullanıcı adı benzersiz mi?
                    var existingUserByUsername = await _userManager.FindByNameAsync(Input.UserName);
                    if (existingUserByUsername != null)
                    {
                        if (isAjaxRequest)
                            return new JsonResult(new { success = false, message = "Bu kullanıcı adı zaten kullanılıyor!" });

                        ModelState.AddModelError(string.Empty, "Bu kullanıcı adı zaten kullanılıyor!");
                        await LoadDataAsync();
                        return Page();
                    }

                    // E-posta benzersiz mi?
                    var existingUserByEmail = await _userManager.FindByEmailAsync(Input.Email);
                    if (existingUserByEmail != null)
                    {
                        if (isAjaxRequest)
                            return new JsonResult(new { success = false, message = "Bu e-posta adresi zaten kullanılıyor!" });

                        ModelState.AddModelError(string.Empty, "Bu e-posta adresi zaten kullanılıyor!");
                        await LoadDataAsync();
                        return Page();
                    }

                    // Rol var mı?
                    if (!await _roleManager.RoleExistsAsync(Input.Role))//AspNetUser tablosunda Role değerini kontrol eder
                    {
                        if (isAjaxRequest)
                            return new JsonResult(new { success = false, message = "Seçilen rol mevcut değil!" });

                        ModelState.AddModelError(string.Empty, "Seçilen rol mevcut değil!");
                        await LoadDataAsync();
                        return Page();
                    }

                    var user = new ApplicationUser
                    {
                         
                        UserName = Input.UserName,
                        Email = Input.Email,
                        Name = Input.Name,
                        Surname = Input.SurName,
                        Role = Input.Role,
                        EmailConfirmed = true,
                    };

                    var result = await _userManager.CreateAsync(user, Input.Password);
                    if (result.Succeeded)
                    {
                        _logger.LogInformation($"Admin kullanıcısı {user.UserName} adlı yeni hesabı oluşturdu.");

                        // Rol ataması
                        if (!string.IsNullOrEmpty(Input.Role))
                        {
                            var roleResult = await _userManager.AddToRoleAsync(user, Input.Role);
                            if (!roleResult.Succeeded)
                                _logger.LogWarning($"Kullanıcı {user.UserName} için rol ataması başarısız oldu.");
                        }

                        if (isAjaxRequest)
                            return new JsonResult(new { success = true, message = "Kullanıcı başarıyla eklendi!" });

                        // Normal sayfa yönlendirmesi
                        return LocalRedirect(returnUrl);
                    }

                    var errors = string.Join(", ", result.Errors.Select(x => x.Description));
                    _logger.LogError($"Kullanıcı oluşturma hatası: {errors}");

                    if (isAjaxRequest)
                        return new JsonResult(new { success = false, message = errors });

                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }

                // Model validation hataları
                if (isAjaxRequest)
                {
                    var modelErrors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                    return new JsonResult(new { success = false, message = modelErrors });
                }

                await LoadDataAsync();
                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kullanıcı kayıt işleminde hata oluştu");

                bool isAjaxRequest = Request.Headers["X-Requested-With"] == "XMLHttpRequest" ||
                                   Request.ContentType?.Contains("multipart/form-data") == true;

                if (isAjaxRequest)
                    return new JsonResult(new { success = false, message = "Bir hata oluştu. Lütfen tekrar deneyin." });

                ModelState.AddModelError(string.Empty, "Bir hata oluştu. Lütfen tekrar deneyin.");
                await LoadDataAsync();
                return Page();
            }
        }

        // Yeni rol oluşturma (AJAX)
    
        public async Task<IActionResult> OnPostCreateRoleAsync([FromBody] CreateRoleRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.RoleName))
                    return new JsonResult(new { success = false, message = "Rol adı boş olamaz!" });

                var roleName = request.RoleName.Trim();

                if (roleName.Length < 2)
                    return new JsonResult(new { success = false, message = "Rol adı en az 2 karakter olmalıdır!" });

                if (roleName.Length > 50)
                    return new JsonResult(new { success = false, message = "Rol adı en fazla 50 karakter olabilir!" });

                if (await _roleManager.RoleExistsAsync(roleName))
                    return new JsonResult(new { success = false, message = "Bu rol zaten mevcut!" });

                var result = await _roleManager.CreateAsync(new IdentityRole(roleName));
                if (result.Succeeded)
                {
                    _logger.LogInformation($"Yeni rol oluşturuldu: {roleName}");
                    var roles = await _roleManager.Roles.Select(r => r.Name!).OrderBy(r => r).ToListAsync();
                    return new JsonResult(new { success = true, message = "Rol başarıyla oluşturuldu!", roles = roles });
                }

                var errors = string.Join(", ", result.Errors.Select(x => x.Description));
                return new JsonResult(new { success = false, message = $"Rol oluşturulamadı: {errors}" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Rol oluşturma işleminde hata oluştu");
                return new JsonResult(new { success = false, message = "Rol oluşturulamadı!" });
            }
        }

       
        public async Task<IActionResult> OnPostAddRoleAsync(string roleName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(roleName))
                {
                    return new JsonResult(new { success = false, message = "Rol adı boş olamaz!" });
                }

                // Rol zaten var mı kontrolü
                if (await _roleManager.RoleExistsAsync(roleName))
                {
                    return new JsonResult(new { success = false, message = "Bu rol zaten mevcut!" });
                }

                var role = new IdentityRole(roleName);
                var result = await _roleManager.CreateAsync(role);

                if (result.Succeeded)
                {
                    _logger.LogInformation($"Yeni rol oluşturuldu: {roleName}");
                    return new JsonResult(new { success = true, message = "Rol başarıyla eklendi!" });
                }

                var errors = string.Join(", ", result.Errors.Select(x => x.Description));
                return new JsonResult(new { success = false, message = errors });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Rol oluşturulurken hata oluştu: {roleName}");
                return new JsonResult(new { success = false, message = "Rol eklenirken hata oluştu." });
            }
        }

        public async Task<IActionResult> OnGetGetUsersAsync()
        {
            try
            {
                var users = await _context.Users
                    .OrderBy(u => u.UserName)
                    .Select(u => new
                    {
                        u.Id,  // ID eklendi
                        u.UserName,
                        u.Name,
                        u.Surname,
                        u.Email,
                        u.Role
                    })
                    .ToListAsync();

                return new JsonResult(new { success = true, users = users });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kullanıcı listesi getirilirken hata oluştu");
                return new JsonResult(new { success = false, message = "Kullanıcı listesi yüklenirken hata oluştu." });
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        public async Task<IActionResult> OnPostUpdateUserRoleAsync([FromBody] UpdateUserRoleRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.UserId) || string.IsNullOrEmpty(request.NewRole))
                    return new JsonResult(new { success = false, message = "Geçersiz istek parametreleri!" });

                var user = await _userManager.FindByIdAsync(request.UserId);
                if (user == null)
                    return new JsonResult(new { success = false, message = "Kullanıcı bulunamadı!" });

                if (!await _roleManager.RoleExistsAsync(request.NewRole))
                    return new JsonResult(new { success = false, message = "Seçilen rol mevcut değil!" });

                var currentRoles = await _userManager.GetRolesAsync(user);
                if (currentRoles.Any())
                    await _userManager.RemoveFromRolesAsync(user, currentRoles);

                var result = await _userManager.AddToRoleAsync(user, request.NewRole);
                if (result.Succeeded)
                {
                    user.Role = request.NewRole;
                    await _userManager.UpdateAsync(user);

                    _logger.LogInformation($"Kullanıcı {user.UserName} rolü {request.NewRole} olarak güncellendi");
                    return new JsonResult(new { success = true, message = "Kullanıcı rolü başarıyla güncellendi!" });
                }

                var errors = string.Join(", ", result.Errors.Select(x => x.Description));
                return new JsonResult(new { success = false, message = $"Rol güncellenemedi: {errors}" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kullanıcı rol güncelleme işleminde hata oluştu");
                return new JsonResult(new { success = false, message = "Rol güncellenemedi!" });
            }
        }

        // Kullanıcı silme (AJAX)
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OnPostDeleteUserAsync([FromBody] DeleteUserRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.UserId))
                    return new JsonResult(new { success = false, message = "Geçersiz kullanıcı ID'si!" });

                var user = await _userManager.FindByIdAsync(request.UserId);
                if (user == null)
                    return new JsonResult(new { success = false, message = "Kullanıcı bulunamadı!" });

                // Kendini silmeye çalışıyor mu?
                var currentUser = await _userManager.GetUserAsync(User);
                if (currentUser != null && currentUser.Id == user.Id)
                    return new JsonResult(new { success = false, message = "Kendi hesabınızı silemezsiniz!" });

                var result = await _userManager.DeleteAsync(user);
                if (result.Succeeded)
                {
                    _logger.LogInformation($"Kullanıcı {user.UserName} silindi");
                    return new JsonResult(new { success = true, message = "Kullanıcı başarıyla silindi!" });
                }

                var errors = string.Join(", ", result.Errors.Select(x => x.Description));
                return new JsonResult(new { success = false, message = $"Kullanıcı silinemedi: {errors}" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kullanıcı silme işleminde hata oluştu");
                return new JsonResult(new { success = false, message = "Kullanıcı silinemedi!" });
            }
        }

        // --- Request DTO'ları ---
        public class CreateRoleRequest
        {
            public string RoleName { get; set; } = "";
        }

        public class UpdateUserRoleRequest
        {
            public string UserId { get; set; } = "";
            public string NewRole { get; set; } = "";
        }




        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OnPostUpdateUserPasswordAlternativeAsync([FromBody] UpdateUserPasswordRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.UserId) || string.IsNullOrEmpty(request.NewPassword))
                {
                    return new JsonResult(new { success = false, message = "Geçersiz istek parametreleri!" });
                }

                if (request.NewPassword.Length < 6)
                {
                    return new JsonResult(new { success = false, message = "Şifre en az 6 karakter olmalıdır!" });
                }

                var user = await _userManager.FindByIdAsync(request.UserId);
                if (user == null)
                {
                    return new JsonResult(new { success = false, message = "Kullanıcı bulunamadı!" });
                }

                // Password reset token oluştur
                var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);

                // Token ile şifreyi sıfırla
                var result = await _userManager.ResetPasswordAsync(user, resetToken, request.NewPassword);

                if (result.Succeeded)
                {
                    // Güvenlik damgasını güncelle
                    await _userManager.UpdateSecurityStampAsync(user);

                    _logger.LogInformation($"Kullanıcı {user.UserName} (ID: {user.Id}) şifresi başarıyla güncellendi.");

                    return new JsonResult(new
                    {
                        success = true,
                        message = "Şifre başarıyla güncellendi! Kullanıcının yeni şifresi ile giriş yapması gerekecektir."
                    });
                }
                else
                {
                    var errors = string.Join(", ", result.Errors.Select(x => x.Description));
                    _logger.LogError($"Kullanıcı {user.UserName} şifre güncelleme başarısız: {errors}");
                    return new JsonResult(new { success = false, message = $"Şifre güncellenemedi: {errors}" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kullanıcı şifre güncelleme işleminde hata oluştu");
                return new JsonResult(new { success = false, message = "Şifre güncellenirken beklenmeyen bir hata oluştu!" });
            }
            }

            // Normal kullanıcı güncelleme metodu
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OnPostUpdateUserAsync([FromBody] UpdateUserRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.UserId))
                {
                    return new JsonResult(new { success = false, message = "Kullanıcı ID gereklidir!" });
                }

                var user = await _userManager.FindByIdAsync(request.UserId);
                if (user == null)
                {
                    return new JsonResult(new { success = false, message = "Kullanıcı bulunamadı!" });
                }

                // Kullanıcı bilgilerini güncelle
                user.Name = request.Name;
                user.Surname = request.Surname;
                user.UserName = request.UserName;
                user.Email = request.Email;
                user.NormalizedUserName = request.UserName.ToUpper();
                user.NormalizedEmail = request.Email.ToUpper();
                user.Role = request.Role;

                var updateResult = await _userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                {
                    var errors = string.Join(", ", updateResult.Errors.Select(x => x.Description));
                    return new JsonResult(new { success = false, message = $"Kullanıcı güncellenemedi: {errors}" });
                }

                // Rol güncelleme
                var currentRoles = await _userManager.GetRolesAsync(user);
                if (currentRoles.Any())
                {
                    await _userManager.RemoveFromRolesAsync(user, currentRoles);
                }

                if (!string.IsNullOrEmpty(request.Role))
                {
                    await _userManager.AddToRoleAsync(user, request.Role);
                }

                _logger.LogInformation($"Kullanıcı {user.UserName} (ID: {user.Id}) başarıyla güncellendi.");

                return new JsonResult(new
                {
                    success = true,
                    message = "Kullanıcı başarıyla güncellendi!"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kullanıcı güncelleme işleminde hata oluştu");
                return new JsonResult(new { success = false, message = "Kullanıcı güncellenirken beklenmeyen bir hata oluştu!" });
            }
        }



        // UpdateUserPasswordRequest sınıfı (eğer tanımlı değilse)
        public class UpdateUserPasswordRequest
        {
            public string UserId { get; set; } = "";
            public string NewPassword { get; set; } = "";
        }

        // Alternatif yöntem - Password Reset Token kullanarak (daha güvenli)
        //public async Task<IActionResult> OnPostUpdateUserPasswordAlternativeAsync([FromBody] UpdateUserPasswordRequest request)
        //{
        //    try
        //    {
        //        if (string.IsNullOrEmpty(request.UserId) || string.IsNullOrEmpty(request.NewPassword))
        //        {
        //            return new JsonResult(new { success = false, message = "Geçersiz istek parametreleri!" });
        //        }

        //        if (request.NewPassword.Length < 6)
        //        {
        //            return new JsonResult(new { success = false, message = "Şifre en az 6 karakter olmalıdır!" });
        //        }

        //        var user = await _userManager.FindByIdAsync(request.UserId);
        //        if (user == null)
        //        {
        //            return new JsonResult(new { success = false, message = "Kullanıcı bulunamadı!" });
        //        }

        //        // Password reset token oluştur
        //        var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);

        //        // Token ile şifreyi sıfırla
        //        var result = await _userManager.ResetPasswordAsync(user, resetToken, request.NewPassword);

        //        if (result.Succeeded)
        //        {
        //            // Güvenlik damgasını güncelle
        //            await _userManager.UpdateSecurityStampAsync(user);

        //            _logger.LogInformation($"Kullanıcı {user.UserName} (ID: {user.Id}) şifresi token ile başarıyla güncellendi.");

        //            return new JsonResult(new
        //            {
        //                success = true,
        //                message = "Şifre başarıyla güncellendi! Kullanıcının yeni şifresi ile giriş yapması gerekecektir."
        //            });
        //        }
        //        else
        //        {
        //            var errors = string.Join(", ", result.Errors.Select(x => x.Description));
        //            _logger.LogError($"Kullanıcı {user.UserName} şifre reset işlemi başarısız: {errors}");
        //            return new JsonResult(new { success = false, message = $"Şifre güncellenemedi: {errors}" });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Kullanıcı şifre güncelleme işleminde hata oluştu");
        //        return new JsonResult(new { success = false, message = "Şifre güncellenirken beklenmeyen bir hata oluştu!" });
        //    }
        //}


        public class DeleteUserRequest
        {
            public string UserId { get; set; } = "";
        }
        public class UpdateUserRequest
        {
            public string UserId { get; set; } = "";
            public string Name { get; set; } = "";
            public string Surname { get; set; } = "";
            public string UserName { get; set; } = "";
            public string Email { get; set; } = "";
            public string Role { get; set; } = "";
        }
    }
}