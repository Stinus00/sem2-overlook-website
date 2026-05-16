using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OverwatchDetailsApp.Pages.CsFiles;

namespace OverwatchDetailsApp.Pages
{
    public class ContactModel : PageModel
    {
        public const string MessageKey = nameof(MessageKey);
        [BindProperty]
        public Contact_Info Contact_Info { get; set; }
        public void OnGet()
        {
        }

        public IActionResult OnPost() 
        {
            TempData[MessageKey] = $"Hello {Contact_Info.Name}, thank you for contacting us! We will respond within 2 working days to {Contact_Info.Email}";
            return RedirectToAction(Request.Path);
        }
    }
}
