using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PlayerDataLibrary.Hero_Data;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SharedLibrary.Interface
{
    public interface IDBGetPlayerData
    {
        public List<HeroStat> GetHeroDataPlayer(string battleTag);

        public int GetMaxTimePlayed();

        public bool GetPlayerDataBattletag(string battleTag);
        public DateTime GetPlayerDateChanged(string battleTag);

        public int GetTimePlayed(string name);

        public Dictionary<string, int> GetPlayerTimePlayed();

        public Dictionary<string, double> GetWinrate();
    }
}
