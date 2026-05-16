using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using RanksLibrary;
using RanksLibrary.Heroes;
using PlayerDataLibrary;
using PlayerDataLibrary.Hero_Data;
using ManagersLibrary;
using static PlayerDataLibrary.Hero_Data.HeroStat;
using System.Net;
using static OverwatchDetailsApp.Pages.HeroDetailModel;
using OverwatchDetailsApp.Pages.CsFiles;
using SharedLibrary.Interface;
using System.Globalization;

namespace OverwatchDetailsApp.Pages
{

    public class GlobalStatistics : PageModel
    {
        private HeroStats? data;
        private int maxTime;
        private Full_Hero_Stats full_Hero_Stats = new Full_Hero_Stats();
        private PlayerManager playerManager;
        private HeroManager heroManager;

        public GlobalStatistics(IDBGetPlayerData getPlayerData, IDBInsertPlayerData insertPlayerData, 
                                IDBGetAllHeroes getAllHeroes, IDBInsertHeroInfo insertHeroInfo)
        {
            this.playerManager = new PlayerManager(insertPlayerData, getPlayerData);
            this.heroManager = new HeroManager(insertHeroInfo, getAllHeroes);
        }

        public IActionResult? OnGet()
        {
            using (var w = new WebClient())
            {
                try
                {

                }
                catch (WebException ex)
                {
                    var resp = (HttpWebResponse)ex.Response!;
                    if (resp.StatusCode == HttpStatusCode.NotFound)
                    {
                        return new RedirectToPageResult("/NotFound", new { error_code = "noresults" });
                    }
                }
                return null;
            }
        }

        public List<string[]> GetAllHeroesTime()
        {
            return playerManager.OrderByPlayTime(heroManager.GetAllHeroes());
        }

        public List<string[]> GetAllHeroesWinrate()
        {
            return playerManager.OrderByWinrate();
        }

        public int GetMaxTime()
        {
            return playerManager.GetMaxTimePlayed();
        }

        public HeroDetails GetHeroDetails(string key)
        {
            return heroManager.GetHero(key);
        }
        public HeroStats? GetHeroStats()
        {
            return data;
        }

        public Dictionary<string,int> GetPlayerMaxTime()
        {
            return playerManager.GetPlayerMaxTime();
        }
    }
}
