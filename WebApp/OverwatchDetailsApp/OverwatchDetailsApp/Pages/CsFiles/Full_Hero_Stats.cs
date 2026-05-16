using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Newtonsoft.Json;
using static OverwatchDetailsApp.Pages.HeroesModel;
using RanksLibrary;
using RanksLibrary.Heroes;
using PlayerDataLibrary;
using PlayerDataLibrary.Hero_Data;
using static PlayerDataLibrary.Hero_Data.HeroStat;
using System.Net;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.X509Certificates;
using System.Reflection;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Microsoft.AspNetCore.Components.Web;

namespace OverwatchDetailsApp.Pages.CsFiles
{
    public class Full_Hero_Stats
    {
        public HeroStats GetPlayerStatsData(string key)
        {
            using (var w = new WebClient())
            {
                string heroJsonString = $"https://overfast-api.tekrop.fr/players/{key}/stats/summary";
                string json = w.DownloadString(heroJsonString).Replace("-", "_");
                HeroStats heroStats = JsonConvert.DeserializeObject<HeroStats>(json)!;
                return heroStats;
            }
        }

        public List<HeroStat> MakeList(HeroStats heroStats)
        {
            List<HeroStat> list = new List<HeroStat>();
            var props = typeof(HeroStats).GetProperties();

#pragma warning disable CS8604 // Possible null reference argument.
            list.Add(heroStats.heroes.ana);
            list.Add(heroStats.heroes.ashe);
            list.Add(heroStats.heroes.baptiste);
            list.Add(heroStats.heroes.bastion);
            list.Add(heroStats.heroes.brigitte);
            list.Add(heroStats.heroes.cassidy);
            list.Add(heroStats.heroes.doomfist);
            list.Add(heroStats.heroes.dva);
            list.Add(heroStats.heroes.echo);
            list.Add(heroStats.heroes.genji);
            list.Add(heroStats.heroes.hanzo);
            list.Add(heroStats.heroes.illari);
            list.Add(heroStats.heroes.junker_queen);
            list.Add(heroStats.heroes.junkrat);
            list.Add(heroStats.heroes.kiriko);
            list.Add(heroStats.heroes.lucio);
            list.Add(heroStats.heroes.lifeweaver);
            list.Add(heroStats.heroes.moira);
            list.Add(heroStats.heroes.mauga);
            list.Add(heroStats.heroes.mercy);
            list.Add(heroStats.heroes.mei);
            list.Add(heroStats.heroes.orisa);
            list.Add(heroStats.heroes.pharah);
            list.Add(heroStats.heroes.ramattra);
            list.Add(heroStats.heroes.reaper);
            list.Add(heroStats.heroes.reinhardt);
            list.Add(heroStats.heroes.roadhog);
            list.Add(heroStats.heroes.sigma);
            list.Add(heroStats.heroes.sojourn);
            list.Add(heroStats.heroes.soldier_76);
            list.Add(heroStats.heroes.sombra);
            list.Add(heroStats.heroes.symmetra);
            list.Add(heroStats.heroes.torbjorn);
            list.Add(heroStats.heroes.tracer);
            list.Add(heroStats.heroes.venture);
            list.Add(heroStats.heroes.widowmaker);
            list.Add(heroStats.heroes.winston);
            list.Add(heroStats.heroes.wrecking_ball);
            list.Add(heroStats.heroes.zarya);
            list.Add(heroStats.heroes.zenyatta);
#pragma warning restore CS8604 // Possible null reference argument.

            List<HeroStat> newlist = new List<HeroStat>();
            foreach (HeroStat heroStats1 in list)
            {
                if (heroStats1 != null)
                {
                    newlist.Add(heroStats1);
                }
            }
            for (int i = 0; i < list.Count; i++)
            {
                PropertyInfo item = GetProperty()[i];
                if (list[i] != null)
                {
                    HeroStat hero = list[i];
                    hero.name = item.Name;

                }
            }
            List<HeroStat> SortedList = newlist.OrderByDescending(o => o.time_played).ToList();

            return SortedList;
        }
        public PropertyInfo[] GetProperty()
        {
            var props = typeof(Heroes).GetProperties();
            return props;
        }
    }


}
