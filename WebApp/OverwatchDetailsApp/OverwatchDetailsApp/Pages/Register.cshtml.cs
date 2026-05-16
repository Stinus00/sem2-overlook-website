using DatabaseInsertLibrary;
using DatabaseInsertLibrary.Users;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SharedLibrary.Interface;
using SharedLibrary.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;
using System.Xml.Linq;
using UsersLibrary;

namespace OverwatchDetailsApp.Pages
{
    public class RegisterModel : PageModel
    {
        [BindProperty]
        [Display(Name = "Username"), Required]
        public string? Username { get; set; }

        [BindProperty]
        [Display(Name = "Email"), Required]
        public string? Email { get; set; }

        [BindProperty]
        [Display(Name = "Password"), Required]
        public string? Password { get; set; }

        [NotMapped]
        [BindProperty]
        [Display(Name = "ConfirmPassword"), Required]
        public string? ConfirmPassword { get; set; }

        [TempData]
        public string? StatusMessage { get; set; }

        private UserManager userManager;

        public RegisterModel (IDBChangeUserData changeUserData, IDBGetUserData getUserData)
        {
            this.userManager = new UserManager(changeUserData, getUserData);
        }

        public IActionResult OnGet()
        {
            StatusMessage = string.Empty;
            //DBHashPassword testhash = new DBHashPassword();
            //testhash.HashTest();
            return Page();
        }

        public IActionResult OnPost()
        {
            if (Password == ConfirmPassword)
            {
                try
                {
                    StatusMessage = string.Empty;
                    userManager.RegisterUser(Username!, Password!, Email!);

                    HttpContext.Session.SetString("email", Email!);
                    return new RedirectToPageResult("/Account");
                }
                catch (Exception ex)
                {
                    return new RedirectToPageResult("/NotFound", new { error_code = ex.Message });
                }
            }
            else
            {
                StatusMessage = "Password and ConfirmPassword not the same!";
                return Page();
            }
        }
    }
}
