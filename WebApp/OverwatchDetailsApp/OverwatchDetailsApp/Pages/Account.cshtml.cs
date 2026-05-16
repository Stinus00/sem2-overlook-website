using DatabaseInsertLibrary.Users;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OverwatchDetailsApp.Pages.CsFiles;
using SharedLibrary.Models;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using UsersLibrary;

namespace OverwatchDetailsApp.Pages
{
    public class AccountModel : PageModel
    {
        [BindProperty]
        public string? BattleTag { get; set; }
        [BindProperty]
        public string? Email { get; set; }
        [BindProperty]
        public string? Password { get; set; }
        [BindProperty]
        public string? NewEmail { get; set; }
        [BindProperty]
        public string? NewPassword { get; set; }

        [BindProperty]
        [Display(Name ="Profile Picture")]
        public IFormFile? ImageUpload { get; set; }

        public FileContentResult? ProfilePicture { get; set; }

        public string? ErrorCode { get; set; }

        private string? email;
        private string? username;

        private UserManager? userManager;


        public AccountModel(UserManager userManager)
        {
            this.userManager = userManager;
        }

        public IActionResult OnGet()
        {
            email = HttpContext.Session.GetString("email");
            if (email == null)
            {
                return new RedirectToPageResult("/Login");
            }

            Email = email;
            TempFileContent? tempfilecontent = userManager!.GetUserPFP(email);

            if (tempfilecontent != null)
            {
                FileContentResult fileResult = new FileContentResult(tempfilecontent.Data, tempfilecontent.FileContentType);
                fileResult.FileDownloadName = tempfilecontent.FileName;
                ProfilePicture = fileResult;
            }
            else
            {
                tempfilecontent = userManager.GetDefaultPFP();
                FileContentResult fileResult = new FileContentResult(tempfilecontent.Data, tempfilecontent.FileContentType);
                fileResult.FileDownloadName = tempfilecontent.FileName;
                ProfilePicture = fileResult;
            }

            return this.Page();
        }

        public string? GetEmail()
        {
            return Email;
        }

        public string GetUsername()
        {
            email = HttpContext.Session.GetString("email");
            if (email != null)
            {
                User user = userManager!.GetUserByEmail(email);
                return user.GetName();
            }
            return "Noone Smile";
        }

        public IActionResult OnPostAddPFP()
        {
            try
            {
                using(MemoryStream ms = new MemoryStream())
                {
                    email = HttpContext.Session.GetString("email");

                    if (email != null)
                    {

                        TempFileContent? tempfilecontent = userManager!.GetUserPFP(email);

                        if (tempfilecontent != null)
                        {
                            FileContentResult fileResult = new FileContentResult(tempfilecontent.Data, tempfilecontent.FileContentType);
                            fileResult.FileDownloadName = tempfilecontent.FileName;
                            ProfilePicture = fileResult;
                        }
                        else
                        {
                            ProfilePicture = null;
                        }

                        if (ProfilePicture == null)
                        {
                            ImageUpload.CopyTo(ms);
                            userManager.AddPFP(ms,
                                email,
                                ImageUpload.Name,
                                ImageUpload.ContentType);
                        }
                        else
                        {
                            ImageUpload.CopyTo(ms);
                            userManager.ChangeUserPFP(ms,
                                email,
                                ImageUpload.Name,
                                ImageUpload.ContentType);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorCode = ex.Message;
            }
            return new RedirectToPageResult("/Account");
        }

        public void OnPostAddBattleTag()
        {
            try
            {
                if (userManager.CheckBattleTag(BattleTag))
                    throw new Exception("Battletag is already taken.");
                email = HttpContext.Session.GetString("email");
                if (email != null)
                {
                    userManager.AddBattleTag(email, BattleTag);
                }
            }
            catch (Exception ex)
            {
                ErrorCode = ex.Message;
            }
        }

        public IActionResult OnPostChangeEmail()
        {
            try
            {
                email = HttpContext.Session.GetString("email");
                if (email == null)
                {
                    throw new Exception("Please Login");
                }
                if (email == Email)
                {
                    userManager!.ChangeUserEmail(Email, Password!, NewEmail!);
                    HttpContext.Session.SetString("email", NewEmail!);
                    Email = NewEmail;
                }
                else
                {
                    throw new Exception("The same email");
                }
            }
            catch (Exception ex)
            {
                ErrorCode = ex.Message;
            }
            finally
            {
                ModelState.Clear();
            }
            return Redirect("/Account");

        }

        public void OnPostChangePassword()
        {
            try
            {
                email = HttpContext.Session.GetString("email");
                if (email == null)
                {
                    throw new Exception("Email is null");
                }
                if (email == Email)
                {
                    userManager!.ChangeUserPassword(Email, Password!, NewPassword!);
                }
                else
                {
                    throw new Exception("Not the same password");
                }
            }
            catch (Exception ex)
            {
                ErrorCode = ex.Message;
            }
        }

        public FileContentResult? GetPFP()
        {
            if(email != null)
            {
                TempFileContent? tempfilecontent = userManager!.GetUserPFP(email);
                if(tempfilecontent != null)
                {
                    FileContentResult fileResult = new FileContentResult(tempfilecontent.Data, tempfilecontent.FileContentType);
                    fileResult.FileDownloadName = tempfilecontent.FileName;
                    ProfilePicture = fileResult;
                    return fileResult;
                }
            }
            return null;
        }

        public FileContentResult? GetDefaultPFP()
        {
            TempFileContent tempfilecontent = userManager!.GetDefaultPFP();
            if (tempfilecontent != null)
            {
                FileContentResult fileResult = new FileContentResult(tempfilecontent.Data, tempfilecontent.FileContentType);
                fileResult.FileDownloadName = tempfilecontent.FileName;
                ProfilePicture = fileResult;
                return fileResult;
            }

            return null;
        }

        public string GetBattleTag()
        {
            email = HttpContext.Session.GetString("email");
            User user = userManager!.GetUserByEmail(email!);
            return user.GetBattleTag();
        }

        public IActionResult OnPostLogOut()
        {
            HttpContext.Session.Remove("email");
            return new RedirectToPageResult("/Login");
        }
    }
}
