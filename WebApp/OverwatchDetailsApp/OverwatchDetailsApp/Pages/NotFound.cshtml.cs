using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OverwatchDetailsApp.Pages
{
    public class NotFoundModel : PageModel
    {
        public string? ErrorCode { get; set; }
        public void OnGet()
        {
            ErrorCode = HttpContext.Request.Query["error_code"].ToString();
        }

        public string? GetError()
        {
            switch (ErrorCode)
            {
                case "noresults": { return "No Results Found"; }
                case "nopage": { return "Page Not Found"; }
                default: { return ErrorCode; }
            }
        }
    }
}
