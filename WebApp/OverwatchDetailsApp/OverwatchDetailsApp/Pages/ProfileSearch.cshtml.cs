using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Routing.Constraints;
using Newtonsoft.Json;
using RanksLibrary;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static OverwatchDetailsApp.Pages.HeroesModel;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace OverwatchDetailsApp.Pages
{
    public class ProfileSearchModel : PageModel
    {
        private readonly ILogger<ProfileSearchModel> _logger;

        public ProfileSearchModel(ILogger<ProfileSearchModel> logger)
        {
            _logger = logger;
        }

        public void OnPost()
        {

        }

        public SearchResults GetDataFromLink()
        {
            string fullString = "";
            using (var w = new WebClient())
            {
                string key = HttpContext.Request.Query["searchTag"].ToString();
                string json = w.DownloadString($"https://overfast-api.tekrop.fr/players?name={key}&order_by=name%3Aasc&offset=0&limit=20");
                var profileList = JsonConvert.DeserializeObject<SearchResults>(json);
                return profileList;

            }
        }
    }
}
