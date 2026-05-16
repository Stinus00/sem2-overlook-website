using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Routing.Constraints;
using Newtonsoft.Json;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

using RanksLibrary;
using RanksLibrary.Heroes;
using PlayerDataLibrary;
using PlayerDataLibrary.Hero_Data;

using static System.Runtime.InteropServices.JavaScript.JSType;
using ManagersLibrary;
using SharedLibrary.Interface;
using System.Reflection;


namespace OverwatchDetailsApp.Pages
{
    public class HeroesModel : PageModel
    {
        private readonly ILogger<HeroesModel> _logger;
        private HeroManager heroManager;

        public HeroesModel(ILogger<HeroesModel> logger, 
                            IDBGetAllHeroes getAllHeroes, IDBInsertHeroInfo insertHeroInfo)
        {
            _logger = logger;
            this.heroManager = new HeroManager(insertHeroInfo, getAllHeroes);
        }

        public void OnGet()
        {
            HeroManager allHeroes = heroManager;
            if (allHeroes.GetDateChanged(-31))
            {
                InsertIntoDatabase();
            }
        }

        public HeroManager GetHeroManager()
        {
            return heroManager;
        }

        public void InsertIntoDatabase()
        {
            using (var w = new WebClient()) //Convert WebClient to HttpClient
            {
                string json = w.DownloadString("https://overfast-api.tekrop.fr/heroes?locale=en-us");
                List<Hero>? heroList = JsonConvert.DeserializeObject<List<Hero>>(json);

                heroManager.DeleteHero();

                foreach (Hero hero1 in heroList!)
                {
                    Thread.Sleep(20);
                    string heroJsonString = "https://overfast-api.tekrop.fr/heroes/" + hero1.key + "?locale=en-us";
                    string json2 = w.DownloadString(heroJsonString);
                    HeroDetails? hero = JsonConvert.DeserializeObject<HeroDetails>(json2);

                    heroManager.InsertHero(hero1.key!, hero!);
                }
            }
        }
    }
}
