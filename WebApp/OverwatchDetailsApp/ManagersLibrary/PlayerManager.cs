using DatabaseInsertLibrary.PlayerData;
using PlayerDataLibrary.Hero_Data;
using RanksLibrary;
using RanksLibrary.Heroes;
using SharedLibrary.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ManagersLibrary
{
    public class PlayerManager
    {
        private IDBInsertPlayerData insertPlayerData;
        private IDBGetPlayerData getPlayerData;

        public PlayerManager(IDBInsertPlayerData insertPlayerData, IDBGetPlayerData getPlayerData)
        {
            this.insertPlayerData = insertPlayerData;
            this.getPlayerData = getPlayerData;
        }

        public void InsertPlayerData(string battleTag, HeroStat hero)
        {
            insertPlayerData.InsertPlayerData(battleTag, hero);
        }

        public void UpdatePlayerData(string battleTag, HeroStat hero)
        {
            insertPlayerData.UpdatePlayerData(battleTag, hero);
        }

        public int GetMaxTimePlayed()
        {
            return getPlayerData.GetMaxTimePlayed();
        }

        public int GetTimePlayed(string name)
        {
            return getPlayerData.GetTimePlayed(name);
        }

        public List<HeroStat> GetPlayerData(string battleTag)
        {
            return getPlayerData.GetHeroDataPlayer(battleTag);
        }

        public DateTime GetDateChangedPlayer(string battleTag)
        {
            return getPlayerData.GetPlayerDateChanged(battleTag);
        }

        public bool CheckBattleTag(string battleTag)
        {
            return getPlayerData.GetPlayerDataBattletag(battleTag);
        }

        public Dictionary<string, int> GetPlayerMaxTime()
        {
            return getPlayerData.GetPlayerTimePlayed();
        }

        public Dictionary<string, double> GetWinrate()
        {
            return getPlayerData.GetWinrate();
        }

        public List<string[]> OrderByWinrate()
        {
            List<string[]> heroes = [];

            Dictionary<string, double> dic = GetWinrate();

            for (int i = 0; i < 5; i++)
            {
                string key = dic.MaxBy(kvp => kvp.Value).Key;
                double value = dic.MaxBy(kvp => kvp.Value).Value;

                string[] hero = [key, value.ToString()];

                dic.Remove(key);

                heroes.Add(hero);
            }
            return heroes;
        }

        public List<string[]> OrderByPlayTime(List<HeroDetails> allHeroes)
        {
            List<string[]> heroes = [];
            foreach (HeroDetails hero in allHeroes)
            {
                string[] heroString = [
                    hero.Key,
                    GetTimePlayed(hero.Key).ToString()
                    ];
                heroes.Add(heroString);
            }
            List<string[]> SortedList = heroes.OrderByDescending(o => Convert.ToInt32(o[1])).ToList();
            return SortedList;
        }
    }
}
