using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Routing.Constraints;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using OverwatchDetailsApp.Pages.CsFiles;
using System.Net;
using System.Security.Cryptography.Xml;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static OverwatchDetailsApp.Pages.HeroDetailModel;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OverwatchDetailsApp.Pages
{
    [IgnoreAntiforgeryToken(Order = 1001)]

    // Change Post request to Get request

    public class SearchModel : PageModel
    {
        private readonly ILogger<SearchModel> _logger;

        [BindProperty]
        public Search_Link? Search_Link { get; set; }

        public SearchModel(ILogger<SearchModel> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
        }

        public IActionResult OnGetSearch()
        {
            // Make this OnGet() !!! //
            using (var w = new WebClient())
            {
                string srchLnk = HttpContext.Request.Query["Search_Link"].ToString(); ;
                if (srchLnk.Contains("#"))
                {
                    try
                    {
                        var extraLink = srchLnk.Replace("#", "-");
                        var link = $"https://overfast-api.tekrop.fr/players/{extraLink}/summary";
                        string json = w.DownloadString(link);
                        return new RedirectToPageResult("/Profile", new { searchTag = extraLink });
                    }
                    catch (WebException ex)
                    {
                        var resp = (HttpWebResponse)ex.Response!;
                        if (resp.StatusCode == HttpStatusCode.NotFound)
                        {
                            return new RedirectToPageResult("/NotFound", new { error_code = "noresults" });
                        }
                    }
                }
                return new RedirectToPageResult("/ProfileSearch", new { searchTag = srchLnk });
            }
        }
    }
}
