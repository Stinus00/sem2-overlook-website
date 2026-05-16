using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Routing.Constraints;
using Newtonsoft.Json;
using System.Net;
using RanksLibrary;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace OverwatchDetailsApp.Pages
{
    public class MapsModel : PageModel
    {
        private readonly ILogger<MapsModel> _logger;

        public MapsModel(ILogger<MapsModel> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {

        }

        public List<Map> GetDataFromLink()
        {
            string fullString = "";
            using (var w = new WebClient())
            {
                string json = w.DownloadString("https://overfast-api.tekrop.fr/maps");
                var mapList = JsonConvert.DeserializeObject<List<Map>>(json);
                return mapList;
            }
        }
    }
}
