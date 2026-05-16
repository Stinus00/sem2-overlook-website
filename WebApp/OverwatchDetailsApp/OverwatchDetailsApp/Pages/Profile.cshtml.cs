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

namespace OverwatchDetailsApp.Pages
{

    public class ProfileModel : PageModel
    {
        private HeroStats? data;
        private Full_Hero_Stats full_Hero_Stats = new Full_Hero_Stats();
        private PlayerManager? playerManager;
        private HeroManager? heroManager;

        public ProfileModel(IDBGetPlayerData getPlayerData, IDBInsertPlayerData insertPlayerData, 
                            IDBInsertHeroInfo insertHeroInfo, IDBGetAllHeroes getAllHeroes)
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
                    string searchTag = HttpContext.Request.Query["searchTag"].ToString();
                    data = full_Hero_Stats.GetPlayerStatsData(searchTag);
                    
                }
                catch (WebException ex)
                {
                    var resp = (HttpWebResponse)ex.Response;
                    if (resp.StatusCode == HttpStatusCode.NotFound)
                    {
                        return new RedirectToPageResult("/NotFound", new { error_code = "noresults" });
                    }
                }
                return null;
            }
        }

        public List<HeroStat> GetHeroListData(HeroStats data)
        {
            string searchTag = HttpContext.Request.Query["searchTag"].ToString();
            if (!playerManager!.CheckBattleTag(searchTag))
            {
                List<HeroStat> playerDataList = full_Hero_Stats.MakeList(data);
                foreach (HeroStat hero in playerDataList)
                {
                    playerManager.InsertPlayerData(searchTag, hero);
                }
            }
            else if (playerManager.GetDateChangedPlayer(searchTag) < DateTime.Now.AddDays(-3))
            {
                List<HeroStat> playerDataList = full_Hero_Stats.MakeList(data);
                foreach (HeroStat hero in playerDataList)
                {
                    playerManager.UpdatePlayerData(searchTag, hero);
                }
            }
            return playerManager.GetPlayerData(searchTag);
        }

        public HeroDetails GetHeroDetails(string key)
        {
            return heroManager!.GetHero(key);
        }
        public PlayerData GetPlayerData()
        {
            PlayerData playerData;
            using (var w = new WebClient())
            {
                string key = HttpContext.Request.Query["searchTag"].ToString();
                var link = $"https://overfast-api.tekrop.fr/players/{key}/summary";
                string json = w.DownloadString(link);
                playerData = JsonConvert.DeserializeObject<PlayerData>(json)!;
            }
            return playerData;
        }
        public HeroStats? GetHeroStats()
        {
            return data;
        }

        public void IfNull()
        {

        }
    }
}
