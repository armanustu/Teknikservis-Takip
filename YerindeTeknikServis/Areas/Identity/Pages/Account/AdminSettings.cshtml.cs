using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using YerindeTeknikServis.Models;

namespace YerindeTeknikServis.Areas.Identity.Pages.Account
{
    //[Authorize(Roles = "Admin")]
    public class AdminSettingsModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminSettingsModel(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        [BindProperty]
        public UserInputModel UserInput { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnGetUsersListAsync()
        {
            var users = _userManager.Users.ToList();
            var userList = new List<object>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userList.Add(new
                {
                    id = user.Id,
                    userName = user.UserName,
                    name = user.Name,
                    surname = user.Surname,
                    email = user.Email,
                    role = roles.FirstOrDefault() ?? ""
                });
            }

            return new JsonResult(userList);
        }

        public async Task<IActionResult> OnGetGetUserAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return new JsonResult(new { success = false, message = "Kullanýcý bulunamadý." });

            var roles = await _userManager.GetRolesAsync(user);

            return new JsonResult(new
            {
                id = user.Id,
                userName = user.UserName,
                name = user.Name,
                surname = user.Surname,
                email = user.Email,
                role = roles.FirstOrDefault() ?? ""
            });
        }

        public async Task<IActionResult> OnPostAddUserAsync([FromForm] UserInputModel input)
        {
            if (!ModelState.IsValid)
                return new JsonResult(new { success = false, message = "Form doðrulamasý baþarýsýz." });

            if (input.Password != input.ConfirmPassword)
                return new JsonResult(new { success = false, message = "Þifreler eþleþmiyor." });

            if (await _userManager.FindByNameAsync(input.UserName) != null)
                return new JsonResult(new { success = false, message = "Kullanýcý adý zaten mevcut." });

            var user = new ApplicationUser
            {
                UserName = input.UserName,
                Email = input.Email,
                Name = input.Name,
                Surname = input.SurName,
                Role = input.Role
            };

            var result = await _userManager.CreateAsync(user, input.Password);
            if (result.Succeeded)
            {
                if (!await _roleManager.RoleExistsAsync(input.Role))
                    await _roleManager.CreateAsync(new IdentityRole(input.Role));

                await _userManager.AddToRoleAsync(user, input.Role);
                return new JsonResult(new { success = true, message = "Kullanýcý baþarýyla eklendi." });
            }

            return new JsonResult(new { success = false, message = string.Join(", ", result.Errors.Select(x => x.Description)) });
        }

        public async Task<IActionResult> OnPostUpdateUserAsync([FromForm] UpdateUserInputModel input)
        {
            if (!ModelState.IsValid)
                return new JsonResult(new { success = false, message = "Form doðrulamasý baþarýsýz." });

            var user = await _userManager.FindByIdAsync(input.Id);
            if (user == null)
                return new JsonResult(new { success = false, message = "Kullanýcý bulunamadý." });

            user.Name = input.Name;
            user.Surname = input.SurName;
            user.Email = input.Email;
            user.UserName = input.UserName;

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
                return new JsonResult(new { success = false, message = "Güncelleme baþarýsýz." });

            if (!string.IsNullOrEmpty(input.Password))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var result = await _userManager.ResetPasswordAsync(user, token, input.Password);
                if (!result.Succeeded)
                    return new JsonResult(new { success = false, message = "Þifre güncelleme baþarýsýz." });
            }

            var roles = await _userManager.GetRolesAsync(user);
            if (!roles.Contains(input.Role))
            {
                await _userManager.RemoveFromRolesAsync(user, roles);
                if (!await _roleManager.RoleExistsAsync(input.Role))
                    await _roleManager.CreateAsync(new IdentityRole(input.Role));
                await _userManager.AddToRoleAsync(user, input.Role);
            }

            return new JsonResult(new { success = true, message = "Kullanýcý güncellendi." });
        }

        public async Task<IActionResult> OnPostDeleteUserAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return new JsonResult(new { success = false, message = "Kullanýcý bulunamadý." });

            var result = await _userManager.DeleteAsync(user);
            return new JsonResult(new
            {
                success = result.Succeeded,
                message = result.Succeeded ? "Kullanýcý silindi." : string.Join(", ", result.Errors.Select(x => x.Description))
            });
        }

        public class UserInputModel
        {
            [Required]
            public string Name { get; set; }
            [Required]
            public string SurName { get; set; }
            [Required]
            [EmailAddress]
            public string Email { get; set; }
            [Required]
            public string UserName { get; set; }
            [Required]
            [MinLength(6)]
            public string Password { get; set; }
            [Compare("Password")]
            public string ConfirmPassword { get; set; }
            [Required]
            public string Role { get; set; }
        }

        public class UpdateUserInputModel : UserInputModel
        {
            [Required]
            public string Id { get; set; }
            public new string Password { get; set; }
            public new string ConfirmPassword { get; set; }
        }
    }
}
