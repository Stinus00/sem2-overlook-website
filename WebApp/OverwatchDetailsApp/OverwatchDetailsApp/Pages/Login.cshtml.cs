
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net;
using SharedLibrary;
using SharedLibrary.Models;
using UsersLibrary;
using SharedLibrary.Interface;
using System.ComponentModel.DataAnnotations;

namespace OverwatchDetailsApp.Pages
{
    public class LoginModel : PageModel
    {

        [BindProperty]
        [Display(Name = "Email"),Required]
        public string? Email { get; set; }

        [BindProperty]
        [Display(Name = "Password"),Required]
        public string? Password { get; set; }

        public string? ErrorCode { get; set; }

        private UserManager userManager;

        public LoginModel(IDBChangeUserData changeUserData, IDBGetUserData getUserData) 
        { 
            this.userManager = new UserManager(changeUserData, getUserData);
        }

        public IActionResult? OnGet()
        {
            using (var w = new WebClient())
            {
                if (HttpContext.Session.Get("email") != null)
                {
                    return new RedirectToPageResult("/Account");
                }
                return null;
            }
        }

        public IActionResult? OnPost()
        {
            try
            {
            User user = userManager.GetUserByEmail(Email!, Password!);

            string email = user.GetEmail();

            HttpContext.Session.SetString("email", email);
                ErrorCode = null;
            return new RedirectToPageResult("/Account");
            }
            catch
            {
                ErrorCode = "Incorrect Email or Password";
                return null;
            }
        }
    }
}
